#addin nuget:?package=Cake.DotNetTool.Module&version=0.4.0

///////////////////////////////////////////////////////////////////////////////
// ARGUMENTS
///////////////////////////////////////////////////////////////////////////////

var target = Argument("target", "Default");
var configuration = Argument("configuration", "Release");
var verbosity = Argument("verbosity", "Verbose");
var baseVersion = Argument("studioversion", "1.0.0");
var releaseNumber = Argument("PreReleaseNumber", "1");
var sourceBranch = Argument("sourcebranch", "");
var targetBranch = Argument("targetBranch", "");
var nugetServerUrl = Argument("nugetserverurl", "");
var nugetApiKey = Argument("nugetapikey", "");
var publishDate = Argument("publishdate", DateTime.Now.ToString("yyyy-MM-dd"));
var jobLink = Argument("joblink", "");
var isScheduler = Argument("isscheduler", "false");
var machineIP = Argument("machineip", "");

// Append the revision number as the fourth component to create unique versions
// Example: 100.2.1 + revision 185 = 100.2.1.185
var version = $"{baseVersion}.{releaseNumber}";

Information($"Using version: {version} (base: {baseVersion}, revision: {releaseNumber})");


var solutionPath = "../src/Syncfusion.UITestHelpers.sln";
var buildDir = Directory("../artifacts");

///////////////////////////////////////////////////////////////////////////////
// SETUP / TEARDOWN
///////////////////////////////////////////////////////////////////////////////

Setup(ctx =>
{
    Information("Debugging arguments:");
    
    // Replace the foreach with individual argument checks
    Information($"  target = {ctx.Arguments.GetArgument("target")}");
    Information($"  configuration = {ctx.Arguments.GetArgument("configuration")}");
    Information($"  studioversion = {ctx.Arguments.GetArgument("studioversion")}");
    
    // Check all possible variations of the prerelease parameter
    if (ctx.Arguments.HasArgument("PreReleaseNumber"))
        Information($"  PreReleaseNumber = {ctx.Arguments.GetArgument("PreReleaseNumber")}");

   Information("Running build with configuration: {0}", configuration);
   Information("Building version: {0}", version);
   
   // Create artifacts directory if it doesn't exist
   if (!DirectoryExists(buildDir))
   {
      CreateDirectory(buildDir);
   }
});

Teardown(ctx =>
{
   Information("Build completed");
});

///////////////////////////////////////////////////////////////////////////////
// TASKS
///////////////////////////////////////////////////////////////////////////////

Task("Clean")
    .Description("Cleans build directories")
    .Does(() => {
        CleanDirectories("./src/**/bin");
        CleanDirectories("./src/**/obj");
        CleanDirectory(buildDir);
    });

Task("Restore")
    .Description("Restores NuGet packages")
    .IsDependentOn("Clean")
    .Does(() => {
        DotNetCoreRestore(solutionPath);
    });

Task("Build")
    .Description("Builds the solution")
    .IsDependentOn("Restore")
    .Does(() => {
        DotNetCoreBuild(solutionPath, new DotNetCoreBuildSettings {
            Configuration = configuration,
            NoRestore = true,
            ArgumentCustomization = args => args.Append($"/p:Version={version}")
        });
    });

Task("Test")
    .Description("Runs tests")
    .IsDependentOn("Build")
    .Does(() => {
        DotNetCoreTest(solutionPath, new DotNetCoreTestSettings {
            Configuration = configuration,
            NoRestore = true,
            NoBuild = true
        });
    });

Task("Pack")
    .Description("Creates NuGet packages")
    .IsDependentOn("Test")
    .Does(() => {
        var projects = new[] {
            "../src/Syncfusion.UITestHelpers.Appium/Syncfusion.UITestHelpers.Appium.csproj",
            "../src/Syncfusion.UITestHelpers.Core/Syncfusion.UITestHelpers.Core.csproj",
            "../src/Syncfusion.UITestHelpers.NUnit/Syncfusion.UITestHelpers.NUnit.csproj",
            "../src/Syncfusion.UITestHelpers.Screenshot/Syncfusion.UITestHelpers.Screenshot.csproj",
            "../src/Syncfusion.UITestHelpers.ExtendReport/Syncfusion.UITestHelpers.ExtendReport.csproj",
            "../src/Syncfusion.UITestHelpers.AssertVerification/Syncfusion.UITestHelpers.AssertVerification.csproj",
            "../src/Syncfusion.UITestHelpers.LicenseValidation/Syncfusion.UITestHelpers.LicenseValidation.csproj"
        };

        foreach(var project in projects) {
            DotNetCorePack(project, new DotNetCorePackSettings {
                Configuration = configuration,
                NoRestore = true,
                NoBuild = true,
                OutputDirectory = buildDir,
                ArgumentCustomization = args => args.Append($"/p:Version={version}")
            });
        }
    });
    
Task("Publish")
    .Description("Publishes NuGet packages to server")
    .IsDependentOn("Pack")
    .Does(() =>
{
    var packages = GetFiles($"{buildDir}/*.nupkg")
                    .Where(p => !p.FullPath.EndsWith(".symbols.nupkg"));

    if (!packages.Any())
    {
        Warning("No packages found to publish.");
        return;
    }

    Information($"NuGet server URL: {nugetServerUrl}");
    Information($"NuGet API Key: {(string.IsNullOrEmpty(nugetApiKey) ? "<empty>" : "<provided>") }");

    if (string.IsNullOrEmpty(nugetServerUrl))
    {
        Error("NuGet server URL (nugetserverurl) must be specified to publish packages.");
        throw new Exception("NuGet server URL is missing.");
    }

    // Only use the first URL if multiple URLs are provided
    var nugetSources = nugetServerUrl.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                     .Select(s => s.Trim())
                                     .Where(s => !string.IsNullOrEmpty(s))
                                     .ToArray();

    if (nugetSources.Length == 0)
    {
        Error("No valid NuGet server URL found.");
        throw new Exception("NuGet server URL is missing.");
    }

    var publishSource = nugetSources[0];
    if (nugetSources.Length > 1)
    {
        Warning("Multiple NuGet server URLs detected. Only the first one will be used for publishing: " + publishSource);
    }

    foreach (var package in packages)
    {
        try
        {
            Information($"Publishing {package.GetFilename()}...");

            var settings = new DotNetCoreNuGetPushSettings
            {
                Source = publishSource
            };

            if (!string.IsNullOrEmpty(nugetApiKey))
            {
                settings.ApiKey = nugetApiKey;
            }

            DotNetCoreNuGetPush(package.FullPath, settings);
        }
        catch (Exception ex)
        {
            Error($"Failed to publish {package.GetFilename()}: {ex.Message}");
            throw;
        }
    }
});

Task("codeviolation")
    .Does(() =>
{
    Information("Code violation analysis goes here.");
    // Add your code analysis logic here
    // Example: Run dotnet format for code style and analyzer violations
    var projects = GetFiles("../src/**/*.csproj");
    foreach(var project in projects)
    {
        Information($"Running code analysis on {project}");
        StartProcess("dotnet", $"format \"{project}\" --verify-no-changes --severity error");
    }
});

Task("Default")
    .IsDependentOn("Pack");

///////////////////////////////////////////////////////////////////////////////
// EXECUTION
///////////////////////////////////////////////////////////////////////////////
RunTarget(target);