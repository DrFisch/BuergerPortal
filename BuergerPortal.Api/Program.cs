using BuergerPortal.Api.Extensions;
using BuergerPortal.Api.Push;
using BuergerPortal.Application;
using BuergerPortal.Application.Appointments.BusinessServices;
using BuergerPortal.Infrastructure;
using BuergerPortal.Infrastructure.Database.Persistence;
using BuergerPortal.Infrastructure.Email;
using BuergerPortal.Infrastructure.Persistence;
using BuergerPortal.Infrastructure.Postkorb;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.HttpOverrides; 
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// --- 1. Services registrieren ---
// Diagnose-Controller (api/debug, api/email/test) nur in Development bzw. mit Diagnostics:Enabled=true
builder.Services.AddControllers(o => o.Conventions.Add(new DiagnosticsEndpointConvention(
    DiagnosticsEndpointConvention.IsEnabled(builder.Configuration, builder.Environment))));
builder.Services.AddEndpointsApiExplorer();

// Swagger Konfiguration
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "BürgerPortal API", Version = "v1" });
    
    // JWT Support im Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    // Seit OpenAPI.NET 2 verweist eine Anforderung über OpenApiSecuritySchemeReference auf das
    // oben definierte Schema; Swashbuckle reicht dafür das Dokument herein.
    c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

// Deine Custom Services
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddMailJetEmailSender(builder.Configuration);
// Bestätigungen in das BundID-Postfach (Postkorb-Simulation); Abschnitt "Postkorb", Prüfung beim Start.
builder.Services.AddPostkorbService(builder.Configuration);
builder.Services.AddApplicationServices();
// Buchen/Stornieren/Umbuchen je Person begrenzen (Extensions/BookingRateLimiting.cs)
builder.Services.AddBookingRateLimiting(builder.Configuration);
// Benachrichtigungen aufs Handy (Web Push, Push/); ohne Abschnitt "Push" mit VAPID-Schlüsseln ausgeschaltet
builder.Services.AddWebPush(builder.Configuration);
// Simulierte Antragsbearbeitung mit Statusmeldungen ins Postfach (Antraege/); Abschnitt "AntragSimulation"
builder.Services.Configure<BuergerPortal.Api.Antraege.AntragSimulationOptions>(
    builder.Configuration.GetSection(BuergerPortal.Api.Antraege.AntragSimulationOptions.Section));
builder.Services.AddSingleton<BuergerPortal.Api.Antraege.AntragBearbeitungSimulation>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<BuergerPortal.Api.Antraege.AntragBearbeitungSimulation>());
// Erinnerung vor dem Termin ins Postfach und als Benachrichtigung (Postkorb/TerminErinnerungDienst.cs)
builder.Services.Configure<BuergerPortal.Api.Postkorb.TerminErinnerungOptions>(
    builder.Configuration.GetSection(BuergerPortal.Api.Postkorb.TerminErinnerungOptions.Section));
builder.Services.AddSingleton<BuergerPortal.Api.Postkorb.TerminErinnerungDienst>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<BuergerPortal.Api.Postkorb.TerminErinnerungDienst>());

// -------------------------------------------------------
// 2. Authentication / Authorization (JWT gegen Auth-Server)
// -------------------------------------------------------
var authSection = builder.Configuration.GetSection("Authentication");
var authority = authSection["Authority"]
    ?? throw new InvalidOperationException("Authentication:Authority is not configured.");
var audience = authSection["Audience"]
    ?? throw new InvalidOperationException("Authentication:Audience is not configured.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // OpenID Connect Authority (Discovery-Endpoint)
        options.Authority = authority;

        // In Produktion ist die Authority per HTTPS öffentlich,
        // in Dev auch, aber evtl. mit self-signed Zertifikat
        options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();

        // Claims nicht automatisch umbenennen (sub, name, role etc. bleiben wie im Token)
        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            // Tokens haben typischerweise einen Slash am Ende beim iss
            ValidIssuer = authority.TrimEnd('/') + "/",

            ValidateAudience = true,
            ValidAudience = audience,

            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            NameClaimType = "name",
            RoleClaimType = "role"
        };

        // In Dev: Self-signed Zertifikate akzeptieren (nur lokal!)
        if (builder.Environment.IsDevelopment())
        {
            options.BackchannelHttpHandler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback =
                    HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            };
        }

        // E) Events für Debugging (Optional, kann später raus)
        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = ctx =>
            {
                var logger = ctx.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
                logger.LogError("Authentication Failed: {Message}", ctx.Exception.Message);
                return Task.CompletedTask;
            },
            OnChallenge = ctx =>
            {
                ctx.HandleResponse();
                ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                ctx.Response.ContentType = "application/json";
                return ctx.Response.WriteAsJsonAsync(new 
                { 
                    error = "unauthorized", 
                    message = "Zugriff verweigert. Token fehlt oder ungültig." 
                });
            }
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("appointments.write", policy =>
        policy.RequireAuthenticatedUser()
              .RequireClaim("scope", "buergerportal_api"));

    // Step-up: Policy "trustlevel.substantial" (BundID-Niveau mindestens substanziell)
    options.AddTrustLevelPolicies();
});

// --- 3. App Pipeline ---
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<PortalDbContext>();

    // Im Container (Database:MigrateOnStartup=true) legt die API ihre Datenbank selbst an bzw. aktualisiert sie.
    // Nach einem Neustart der VM startet Docker die Container ohne die Reihenfolge aus Compose (depends_on);
    // SQL Server fährt dann evtl. noch hoch. Bis zu 24 Versuche im Abstand von 5 s – danach scheitert der Start
    // sichtbar (Neustart durch Docker) statt mit leerer Datenbank weiterzulaufen.
    if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
    {
        for (var attempt = 1; ; attempt++)
        {
            try { await context.Database.MigrateAsync(); break; }
            catch (Exception ex) when (attempt < 24)
            {
                app.Logger.LogWarning("Datenbank noch nicht erreichbar (Versuch {Attempt}/24): {Message}", attempt, ex.Message);
                await Task.Delay(TimeSpan.FromSeconds(5));
            }
        }
    }

    try
    {
        DbInitializer.SeedAsync(context).GetAwaiter().GetResult();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ein Fehler ist beim Befüllen der POI-Datenbank aufgetreten.");
    }
}

// -------------------------------------------------------------
// WICHTIG: Forwarded Headers für Nginx
// Muss VOR Authentication stehen!
// -------------------------------------------------------------
// Dem Container-Netz vertrauen (wie Auth und Web): Ohne Clear() gelten nur Proxys auf localhost, die Header des
// Reverse-Proxy-Containers würden ignoriert. Zulässig, weil die Dienste nur über den Proxy erreichbar sind.
var forwardedOptions = new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
};
forwardedOptions.KnownIPNetworks.Clear();   // .NET 10: KnownIPNetworks statt KnownNetworks
forwardedOptions.KnownProxies.Clear();
app.UseForwardedHeaders(forwardedOptions);

// Swagger auch in Production anzeigen (damit du testen kannst)
app.UseSwagger();
app.UseSwaggerUI();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
}

// Kein HttpsRedirection (macht Nginx)
// app.UseHttpsRedirection(); 

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
// nach der Anmeldung: Grenzen je Person (sub aus dem Access-Token)
app.UseRateLimiter();

app.MapControllers();

app.Run();