![](http://guryanovev.github.io/CrystalQuartz/demo_v6.png)

Crystal Quartz Panel is a lightweight, completely pluggable module for displaying Quartz.NET scheduler jobs information.

[![CI Build](https://github.com/guryanovev/CrystalQuartz/actions/workflows/ci.yaml/badge.svg)](https://github.com/guryanovev/CrystalQuartz/actions/workflows/ci.yaml)
[![Join the chat at https://gitter.im/guryanovev/CrystalQuartz](https://badges.gitter.im/Join%20Chat.svg)](https://gitter.im/guryanovev/CrystalQuartz?utm_source=badge&utm_medium=badge&utm_campaign=pr-badge&utm_content=badge)

## [View Demo](http://guryanovev.github.io/CrystalQuartz/demo/?v=6.9.0&utm_source=readme) (serverless, Quartz.NET scheduler is emulated in the browser) ##

# Features #

  * supports **.NET 10** only;
  * embeddable into ASP.NET Core applications via a single middleware;
  * displays basic scheduler information:
    * scheduler state and properties;
    * triggers by jobs and groups;
    * job properties (`JobDataMap`);
  * ability to perform basic scheduler actions:
    * pause/resume/delete triggers, jobs or groups;
    * start/shutdown/standby/resume a scheduler;
    * execute a job on demand ("Trigger Now");
    * add a trigger for jobs;
  * easy integration with a *remote scheduler* (see [examples](https://github.com/guryanovev/CrystalQuartz/tree/master/examples));
  * works with Quartz.NET v2 or v3.

# Pre Requirements #

1. .NET 10 SDK installed on your machine (the SDK version is pinned in [global.json](global.json)).
2. Node.js and npm (for building the web client assets).
3. Quartz.NET v2 or v3 installed to the project you want to use as a CrystalQuartz panel host:

    ```
    dotnet add package Quartz --version 3.6.3
    ```

# Getting started #

CrystalQuartzPanel is an embeddable module that can be plugged into an existing ASP.NET Core application.

1. Install NuGet package

    ```Install-Package CrystalQuartz.AspNetCore -IncludePrerelease```

2. Once you have an ASP.NET Core application you can activate the CrystalQuartz panel:

    ```C#
    using CrystalQuartz.AspNetCore;
    // ...
    /*
     * Alternative 1:
     * app is IApplicationBuilder/WebApplication
     * scheduler is your IScheduler (local or remote)
     */
    app.UseCrystalQuartz(() => scheduler);

    /*
     * Alternative 2:
     * If you are using the AddQuartz() extension method to configure Quartz, e.g.:
     * builder.Services.AddQuartz(q => { ... });
     * then you can add CrystalQuartz for the default scheduler (via DI) this way:
     */
    app.UseCrystalQuartz(() => app.Services.GetRequiredService<ISchedulerFactory>().GetScheduler());
    ```

3. Run your app and navigate to

    ```localhost:YOUR_PORT/quartz```

**Examples**
- [ASP.NET Core Web App](//github.com/guryanovev/CrystalQuartz/tree/master/examples/09_Quartz3_AspNetCore_Web)

# Advanced Configuration #

CrystalQuartz supports some configuration options that could be passed to the panel at startup time to customize its behavior:

```C#
using CrystalQuartz.Application;

//...

app.UseCrystalQuartz(
    () => scheduler,
    new CrystalQuartzOptions
    {
        /* SET OPTIONS HERE */
    });
```

Advanced configuration topics:

- [Detecting failed Quartz.NET runs](https://guryanovev.github.io/CrystalQuartz/advanced-config/detecting-failed-runs/)
- [Configuring Allowed Job Types](https://guryanovev.github.io/CrystalQuartz/advanced-config/configuring-allowed-job-types/)

List of available options:

| Property Name  | Default |  |
| -------------- |---------|---|
| `Path`         | `'quartz'` | Url part for the panel. |
| `CustomCssUrl` | `null`     | Valid absolute or relative url for custom CSS styles for the panel. |
| `LazyInit`     | `false`    | A flag indicating whether CrystalQuartz Panel should be initialized immediately after application start (`false`) or after first call of panel services (`true`). |
| `TimelineSpan` | 1 hour     | Span of timeline events displayed by the panel. |

*Please note:* The options list here is not complete, please check the [options class
source code](https://github.com/guryanovev/CrystalQuartz/blob/master/src/CrystalQuartz.Application/CrystalQuartzOptions.cs) for details.

# Building from source #

Prerequisites:

* .NET 10 SDK
* Node.js (22.x recommended) and npm

1. Build the web client assets (produces the assets embedded into `CrystalQuartz.Application`):

    ```
    cd src/CrystalQuartz.Application.Client2
    npm ci
    npm run build-release
    ```

2. Build and test everything:

    ```
    dotnet build src/CrystalQuartz.sln -c Release
    dotnet test src/CrystalQuartz.sln -c Release
    ```

# Collaboration #

Please use [gitter](https://gitter.im/guryanovev/CrystalQuartz?utm_source=badge&utm_medium=badge&utm_campaign=pr-badge&utm_content=badge) to ask questions. Fill free to report issues and open pull requests.

# Changelog #

**Latest update:**

* timeline tooltip cosmetic fixes
* introduced trigger fire details dialog (opens on timeline item click)

<img src="http://guryanovev.github.io/CrystalQuartz/fire_details_dialog.png" title="Fire details dialog">

[See full changelog](//github.com/guryanovev/CrystalQuartz/wiki/Changelog)