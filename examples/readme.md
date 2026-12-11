# CrystalQuartz usage samples

Only the examples that target **.NET 10** are kept:

1. [x] [ASP.NET Core web application that hosts a Quartz 3 scheduler](09_Quartz3_AspNetCore_Web/CqSamples.Quartz3.AspNetCore.Simple)

The OWIN and System.Web based examples have been removed as they cannot run on .NET 10.

Build everything:

```
dotnet build examples/CrystalQuartz.Samples.slnx -c Release
```