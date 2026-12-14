# DayPilot Lite for JavaScript

[DayPilot Lite for JavaScript](https://javascript.daypilot.org/open-source/) provides free, open-source scheduling UI components for resource planning, project management, timeline visualization, booking, and time tracking.

Build interactive resource schedules using the Scheduler's horizontal timeline, or display events in day, week, and month calendars. Includes drag-and-drop support and TypeScript definitions. Licensed under Apache 2.0.

[Try the online demo](https://javascript.daypilot.org/demo/lite/) | [Build a project](https://builder.daypilot.org/) | [Get started](#installation)

## What's New

[Release History](https://javascript.daypilot.org/daypilot-lite-history/)

## AI assistants

Use official DayPilot search and retrieval through the Streamable HTTP MCP
endpoint <https://mcp.daypilot.org/mcp>. See [setup and HTTP alternatives](https://mcp.daypilot.org/)
and [machine-readable discovery](https://mcp.daypilot.org/llms.txt).

Before applying current documentation, inspect the installed package's edition,
version, and TypeScript definitions using its package metadata and the project's
lockfile. Current documentation does not establish support in older installed
versions. Preserve the application's existing framework setup and edition;
propose any edition change explicitly. Use [Builder](https://builder.daypilot.org/)
only when deliberately creating a new project.

## UI Builder

Customize the scheduling components using an online [UI Builder](https://builder.daypilot.org/) application and **download** a ready-to-run JavaScript or TypeScript project.

## Online Demo

[![JavaScript Scheduler Demo](https://static.daypilot.org/npm/202512/javascript-scheduler-timeline-open-source.png)](https://javascript.daypilot.org/demo/lite/scheduler/)

[![JavaScript Event Calendar Demo](https://static.daypilot.org/npm/202512/javascript-html5-calendar-drag-drop-open-source.png)](https://javascript.daypilot.org/demo/lite/calendar/)

[Online Demo](https://javascript.daypilot.org/demo/lite/)

## Features

* Resource Scheduler with a horizontal timeline
* Calendar/scheduler views: day, week, work week, month
* Configurable Scheduler time scales, multiple time-header rows, and zoom levels
* Progressive rendering of Scheduler events and resource rows for efficient scrolling
* Business hours and weekend highlighting
* Display a custom number of days (e.g. 4 days)
* Resource calendar for scheduling multiple resources side by side (rooms, employees, tools, etc.)
* Integrated helper for day/week/month switching (with date picker synchronization)
* Drag-and-drop event creation, moving, and resizing
* Integrated delete icon
* Event duration bar with customizable color
* Context menus
* Built-in modal dialogs for editing event details
* Custom icons inside events with extended functionality (context menu, custom event handler)
* Date picker with free/busy days highlighting, free-hand range selection, day cell customization
* Built-in default theme (no separate CSS import required) and customizable CSS themes
* Event customization (text, HTML, colors...)
* Built-in XSS protection
* Localization support
* TypeScript definitions
* [Angular](https://www.npmjs.com/package/@daypilot/daypilot-lite-angular), [React](https://www.npmjs.com/package/@daypilot/daypilot-lite-react), and [Vue](https://www.npmjs.com/package/@daypilot/daypilot-lite-vue) packages available

## Installation

Install the package in your JavaScript or TypeScript project:

```bash
npm install @daypilot/daypilot-lite-javascript
```

## Example

Use a module bundler such as Vite to resolve npm imports, and serve the page through its development server.

`index.html`:

```html
<div id="scheduler"></div>
<script type="module" src="/app.js"></script>
```

`app.js`:

```javascript
import {DayPilot} from "@daypilot/daypilot-lite-javascript";

const scheduler = new DayPilot.Scheduler("scheduler", {
  startDate: "2026-10-05",
  days: 7,
  scale: "Day",
  timeHeaders: [{groupBy: "Day", format: "d"}],
  resources: [
    {name: "Alice", id: "A"},
    {name: "Bob", id: "B"},
    {name: "Carol", id: "C"}
  ],
  events: [
    {id: "1", text: "Task 1", start: "2026-10-05", end: "2026-10-07", resource: "A"},
    {id: "2", text: "Task 2", start: "2026-10-06", end: "2026-10-09", resource: "B"}
  ]
});
scheduler.init();
```

## Tutorials

### JavaScript Scheduler with Horizontal Timeline

[![JavaScript Scheduler with Horizontal Timeline](https://static.daypilot.org/npm/202512/javascript-scheduler-with-horizontal-timeline-open-source.png)](https://code.daypilot.org/73425/javascript-scheduler-with-horizontal-timeline-open-source)

[JavaScript Scheduler with Horizontal Timeline (Open-Source)](https://code.daypilot.org/73425/javascript-scheduler-with-horizontal-timeline-open-source)  
Use the open-source JavaScript Scheduler to build a horizontal timeline for multiple resources: adjust the appearance, add custom controls, configure the timeline, show a context menu, and switch the visible month.

***

### JavaScript Event Calendar Tutorial

[![JavaScript/HTML5 Event Calendar](https://static.daypilot.org/npm/202207/javascript-html5-event-calendar-scheduler-open-source.png)](https://code.daypilot.org/17910/html5-event-calendar-open-source)

[HTML5/JavaScript Event Calendar (Open-Source)](https://code.daypilot.org/17910/html5-event-calendar-open-source)  
Event calendar introduction - week view, loading data, drag and drop, CSS themes, sample PHP REST backend.

***

### JavaScript Resource Calendar Tutorial

[![JavaScript Resource Calendar](https://static.daypilot.org/npm/202207/javascript-resource-calendar-open-source.png)](https://code.daypilot.org/87709/javascript-resource-calendar-tutorial-php-mysql)

[JavaScript Resource Calendar Tutorial - PHP/MySQL (Open-Source)](https://code.daypilot.org/87709/javascript-resource-calendar-tutorial-php-mysql)     
The resource calendar displays custom resources (people, rooms, tools) as columns. This tutorial shows how to load resource data from a PHP/MySQL backend and show custom calendar columns.

***

### HTML5/JavaScript Calendar with Day/Week/Month Views (PHP, MySQL)

[![Calendar with Day/Week/Month Views](https://static.daypilot.org/npm/202304/html5-javascript-calendar-with-day-week-month-views.png)](https://code.daypilot.org/27988/html5-calendar-with-day-week-month-views-javascript-php)

[Open-Source HTML5/JavaScript Calendar with Day/Week/Month Views (PHP, MySQL)](https://code.daypilot.org/27988/html5-calendar-with-day-week-month-views-javascript-php)   
HTML5/JavaScript event calendar with day, week, and month views and integrated date navigator. Includes a sample PHP backend with MySQL database.

***

### ASP.NET Core Weekly Calendar

[![ASP.NET Core Weekly Calendar](https://static.daypilot.org/npm/202306/asp.net-core-weekly-calendar-component-open-source.png)](https://code.daypilot.org/31735/javascript-weekly-calendar-asp-net-core)

[ASP.NET Core Weekly Calendar (Open-Source)](https://code.daypilot.org/31735/javascript-weekly-calendar-asp-net-core)   
Simple ASP.NET Core web application that displays event data in a weekly calendar. Uses Entity Framework Core for data access.

***

### ASP.NET Core Monthly Calendar

[![ASP.NET Core Monthly Calendar](https://static.daypilot.org/npm/202306/asp.net-core-monthly-calendar-component-open-source.png)](https://code.daypilot.org/95109/html5-monthly-calendar-and-asp-net-core)

[ASP.NET Core Monthly Calendar (Open-Source)](https://code.daypilot.org/95109/html5-monthly-calendar-and-asp-net-core)   
ASP.NET Core web application that displays scheduled events in a monthly calendar. Visual Studio project for download.

***

### ASP.NET Core Maintenance Scheduling App

[![ASP.NET Core Maintenance Scheduling App](https://static.daypilot.org/npm/202311/asp.net-core-maintenance-scheduling-open-source.png)](https://code.daypilot.org/92491/asp-net-core-maintenance-scheduling)

[ASP.NET Core Maintenance Scheduling (Open-Source)](https://code.daypilot.org/92491/asp-net-core-maintenance-scheduling)   
How to create a visual, color-coded, and easily adjustable maintenance plan in ASP.NET Core using DayPilot.

***

### ASP.NET Core Resource-Scheduling Calendar

[![ASP.NET Core Resource-Scheduling Calendar](https://static.daypilot.org/npm/202311/asp.net-core-resource-scheduling-calendar-open-source.png)](https://code.daypilot.org/20604/asp-net-core-resource-calendar-open-source)

[ASP.NET Core Resource-Scheduling Calendar (Open-Source)](https://code.daypilot.org/20604/asp-net-core-resource-calendar-open-source)   
How to create a resource-scheduling calendar in ASP.NET Core that displays resources as columns. Add more UI features, such as free/busy highlighting, next/previous date-changing buttons and a modal dialog for editing event details.

***

### Spring Boot Weekly Calendar

[![Spring Boot Weekly Calendar](https://static.daypilot.org/npm/202306/weekly-event-calendar-in-spring-boot-java-open-source.png)](https://code.daypilot.org/41760/using-javascript-html5-event-calendar-in-spring-boot-java)

[Weekly Event Calendar in Spring Boot/Java (Open-Source)](https://code.daypilot.org/41760/using-javascript-html5-event-calendar-in-spring-boot-java)   
Create a Spring Boot scheduling application with a weekly HTML5/JavaScript calendar component.

***

### Spring Boot Monthly Calendar

[![Spring Boot Monthly Calendar](https://static.daypilot.org/npm/202306/spring-boot-monthly-calendar-java-javascript-html5.png)](https://code.daypilot.org/58614/using-javascript-html5-monthly-calendar-in-spring-boot-java)

[Monthly Calendar in Spring Boot/Java (Open-Source)](https://code.daypilot.org/58614/using-javascript-html5-monthly-calendar-in-spring-boot-java)   
Spring Boot web application that displays a monthly calendar with drag and drop support. Implemented using JavaScript monthly calendar control from DayPilot package.

***

### Spring Boot Resource-Scheduling Calendar

[![Spring Boot Resource-Scheduling Calendar](https://static.daypilot.org/npm/202311/spring-boot-resource-scheduling-calendar-open-source-npm.png)](https://code.daypilot.org/89304/spring-boot-resource-scheduling-calendar-open-source)

[Spring Boot Resource-Scheduling Calendar (Open-Source)](https://code.daypilot.org/89304/spring-boot-resource-scheduling-calendar-open-source)   
Spring Boot application that uses a visual resource-scheduling calendar to display plans for multiple resources side by side.

## Documentation

* [Scheduler with horizontal timeline](https://doc.daypilot.org/scheduler/)
* [Weekly calendar](https://doc.daypilot.org/calendar/week-view/)
* [Monthly calendar](https://doc.daypilot.org/month/)
* [Resource calendar](https://doc.daypilot.org/calendar/resources-view/)
* [Date picker](https://doc.daypilot.org/navigator/)

## CSS Themes

The [Theme Designer](https://themes.daypilot.org/) lets you create and download your own CSS theme using an online visual tool.

## License

Apache License 2.0



