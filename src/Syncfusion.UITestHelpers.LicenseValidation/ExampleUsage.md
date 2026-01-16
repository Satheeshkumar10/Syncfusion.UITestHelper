# UITestReport Usage Guide

## Overview

`UITestReport` generates beautiful HTML test reports similar to ExtentReport, but simplified to show **only output images** (no expected/diff comparisons).

## Features

✅ **Modern UI** - ExtentReport-style design with gradient cards and smooth animations  
✅ **Output Image Only** - Shows single screenshot per test (not comparison view)  
✅ **Interactive** - Click tests to view details, filter by status, fullscreen images  
✅ **Keyboard Navigation** - Use arrow keys or j/k to navigate tests  
✅ **Download Screenshots** - Right-click or use toolbar to save images  
✅ **Responsive** - Mobile-friendly design  
✅ **Statistics Dashboard** - Total/Passed/Failed/Duration cards  

---

## Quick Start

### 1. Initialize Report

```csharp
using Syncfusion.UITestHelpers.LicenseValidation;

[OneTimeSetUp]
public void TestFixtureSetup()
{
    // Initialize report with output folder
    var reportFolder = Path.Combine(
        Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? "",
        "TestResults"
    );
    
    // clearExisting: Set to true to clear previous test results
    UITestReport.Initialize(reportFolder, clearExisting: true);
}
```

**Important:** Set `clearExisting: true` when starting a new test run to avoid keeping old results.

### 2. Log Test Results

```csharp
[TearDown]
public void TestTeardown()
{
    var testName = TestContext.CurrentContext.Test.MethodName;
    var status = TestContext.CurrentContext.Result.Outcome.Status.ToString();
    var duration = TestContext.CurrentContext.Result.Duration.TotalSeconds;
    var exception = TestContext.CurrentContext.Result.Message ?? string.Empty;
    
    // Path to output screenshot (if available)
    var outputImagePath = Path.Combine(imagesFolder, $"{testName}.png");
    
    UITestReport.LogTestResult(
        testName: testName,
        status: status,
        exception: exception,
        outputImagePath: outputImagePath,
        durationSeconds: duration
    );
}
```

---

## Complete Example

### Test Class Integration

```csharp
using NUnit.Framework;
using Syncfusion.UITestHelpers.Core;
using Syncfusion.UITestHelpers.NUnit;
using Syncfusion.UITestHelpers.LicenseValidation;
using System.Reflection;

[TestFixture(TestDevice.Android)]
[TestFixture(TestDevice.iOS)]
public class MauiAppTests : UITestBase
{
    private string reportFolder;
    private string screenshotsFolder;

    public MauiAppTests(TestDevice testDevice) : base(testDevice)
    {
    }

    public override IConfig GetTestConfig()
    {
        var config = new Config();
        config.AppPath = Device == TestDevice.Android 
            ? "path/to/app.apk" 
            : "path/to/app.app";
        config.ServerUrl = "http://localhost:4723";
        return config;
    }

    [OneTimeSetUp]
    public void TestFixtureSetup()
    {
        // Setup report folder
        var assemblyLocation = Assembly.GetExecutingAssembly().Location;
        reportFolder = Path.Combine(
            Path.GetDirectoryName(assemblyLocation) ?? "",
            "TestResults",
            $"{Device}_Run_{DateTime.Now:yyyyMMdd_HHmmss}"
        );
        
        screenshotsFolder = Path.Combine(reportFolder, "Screenshots");
        Directory.CreateDirectory(screenshotsFolder);
        
        // Initialize UITestReport
        UITestReport.Initialize(reportFolder);
        
        Console.WriteLine($"Report folder: {reportFolder}");
    }

    [SetUp]
    public void TestSetup()
    {
        Console.WriteLine($"▶ Starting: {TestContext.CurrentContext.Test.MethodName}");
    }

    [TearDown]
    public void TestTeardown()
    {
        var testName = TestContext.CurrentContext.Test.MethodName;
        var result = TestContext.CurrentContext.Result;
        var status = result.Outcome.Status.ToString();
        var duration = result.Duration.TotalSeconds;
        var exception = result.Message ?? string.Empty;
        
        // Capture screenshot (output only)
        string screenshotPath = string.Empty;
        try
        {
            screenshotPath = Path.Combine(screenshotsFolder, $"{testName}.png");
            
            // Take screenshot using your preferred method
            // Example: App.TakeScreenshot(screenshotPath);
            // Or use platform-specific screenshot helpers
            
            Console.WriteLine($"Screenshot saved: {screenshotPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to capture screenshot: {ex.Message}");
        }
        
        // Log to UITestReport
        UITestReport.LogTestResult(
            testName: testName,
            status: status,
            exception: exception,
            outputImagePath: screenshotPath,
            durationSeconds: duration
        );
        
        Console.WriteLine($"✓ Completed: {testName} - {status}");
    }

    [Test]
    [Category("Login")]
    public void Test_ValidLogin()
    {
        // Test implementation
        App.WaitForElement("username_entry");
        App.EnterText("username_entry", "testuser@example.com");
        App.EnterText("password_entry", "Password123!");
        App.Tap("login_button");
        
        App.WaitForElement("home_page", timeout: TimeSpan.FromSeconds(10));
        
        // Assertions
        var homeElement = App.FindElement(AppiumQuery.ById("home_page"));
        Assert.IsNotNull(homeElement, "Home page should be displayed");
    }

    [Test]
    [Category("Login")]
    public void Test_InvalidLogin()
    {
        // Test implementation
        App.EnterText("username_entry", "invalid@example.com");
        App.EnterText("password_entry", "wrongpassword");
        App.Tap("login_button");
        
        App.WaitForElement("error_label", timeout: TimeSpan.FromSeconds(5));
        
        var errorElement = App.FindElement(AppiumQuery.ById("error_label"));
        Assert.IsNotNull(errorElement, "Error message should be displayed");
    }

    [OneTimeTearDown]
    public void TestFixtureTeardown()
    {
        // Generate final report
        UITestReport.GenerateReport();
        
        var reportPath = UITestReport.GetReportPath();
        Console.WriteLine($"✓ Test Report generated: {reportPath}");
        
        // Print statistics
        var (total, passed, failed) = UITestReport.GetStatistics();
        Console.WriteLine($"Total: {total}, Passed: {passed}, Failed: {failed}");
    }
}
```

---

## API Reference

### Initialize

```csharp
UITestReport.Initialize(string outputFolder, bool clearExisting = false)
```

Initializes the report system with the output folder path.

**Parameters:**
- `outputFolder` - Directory where report will be generated
- `clearExisting` - Set to `true` to clear previous test results (default: `false`)

**Example:**
```csharp
// Start fresh test run - clear previous results
UITestReport.Initialize(reportFolder, clearExisting: true);

// Continue appending to existing results
UITestReport.Initialize(reportFolder, clearExisting: false);
```

---

### Reset

```csharp
UITestReport.Reset()
```

Clears all test results. Call this at the start of a new test run if you didn't use `clearExisting: true` during initialization.

**Example:**
```csharp
[OneTimeSetUp]
public void Setup()
{
    UITestReport.Initialize(reportFolder);
    UITestReport.Reset(); // Clear previous results
}
```

---

### LogTestResult

```csharp
UITestReport.LogTestResult(
    string testName,
    string status,
    string exception = "",
    string outputImagePath = "",
    double durationSeconds = 0
)
```

Logs a test result with optional screenshot. Automatically generates the report after logging.

**Parameters:**
- `testName` - Name of the test case
- `status` - Test status ("Passed", "Failed", "Error")
- `exception` - Exception message if test failed (optional)
- `outputImagePath` - Path to output screenshot (optional)
- `durationSeconds` - Test execution duration in seconds (optional)

**Note:** This method automatically calls `GenerateReport()` after logging, ensuring the report is always up-to-date.

---

### GenerateReport

```csharp
UITestReport.GenerateReport()
```

Generates the HTML report. Called automatically by `LogTestResult()`, but can be called manually if needed.

---

### GetReportPath

```csharp
string UITestReport.GetReportPath()
```

Returns the path to the generated HTML report.

**Returns:** Full path to TestReport.html

---

### GetStatistics

```csharp
(int total, int passed, int failed) UITestReport.GetStatistics()
```

Returns current test statistics.

**Returns:** Tuple with (total tests, passed tests, failed tests)

---

## Report Features

### Visual Elements

1. **Statistics Dashboard**
   - Total Tests card (purple gradient)
   - Passed Tests card (green gradient)
   - Failed Tests card (red gradient)
   - Duration card (pink/yellow gradient)

2. **Test List (Left Panel)**
   - All tests with pass/fail icons
   - Filter buttons (All/Passed/Failed)
   - Click to view details
   - Keyboard navigation (↑/↓ or j/k)

3. **Test Details (Right Panel)**
   - Test name and status badge
   - Duration, timestamp, status info cards
   - Output screenshot with toolbar
   - Exception details (if failed)

### Screenshot Features

- **Click to Fullscreen** - Click image to view fullscreen
- **Download** - Click download button in toolbar
- **Right-click Save** - Right-click image to save
- **Escape to Close** - Press ESC to exit fullscreen

### Keyboard Shortcuts

| Key | Action |
|-----|--------|
| `↓` or `j` | Next test |
| `↑` or `k` | Previous test |
| `Esc` | Close fullscreen |

---

## Folder Structure

```
TestResults/
├── TestReport.html          # Main report file
└── Screenshots/
    ├── Test_Login.png       # Output screenshot
    ├── Test_Checkout.png
    └── Test_Search.png
```

---

## CI/CD Integration

### Azure DevOps

```yaml
- task: PublishBuildArtifacts@1
  inputs:
    PathtoPublish: '$(Build.SourcesDirectory)/TestResults'
    ArtifactName: 'TestReports'
  displayName: 'Publish Test Reports'
```

### GitHub Actions

```yaml
- name: Upload Test Reports
  uses: actions/upload-artifact@v3
  if: always()
  with:
    name: test-reports
    path: '**/TestResults/**'
```

---

## Customization

The report uses embedded CSS and can be customized by modifying the styles in `UITestReport.cs`:

- **Color Scheme** - Modify gradient colors in `.stat-icon` classes
- **Layout** - Adjust `.content-grid` grid template
- **Font** - Change `font-family` in body style

---

## Best Practices

1. **Always Initialize** - Call `Initialize()` in `[OneTimeSetUp]`
2. **Capture Screenshots** - Take screenshots in `[TearDown]` for consistent results
3. **Descriptive Names** - Use clear test names for better report readability
4. **Include Exceptions** - Pass exception details for failed tests
5. **Organize Output** - Use timestamped folders for multiple test runs

---

## Troubleshooting

### Screenshots Not Showing

**Problem:** Images not displayed in report

**Solution:**
- Verify screenshot file exists at specified path
- Check file permissions
- Ensure relative path calculation is correct
- Use absolute paths during test execution

### Report Not Generated

**Problem:** TestReport.html not created

**Solution:**
```csharp
// Ensure folder exists
Directory.CreateDirectory(reportFolder);

// Call Initialize
UITestReport.Initialize(reportFolder);

// Manually generate if needed
UITestReport.GenerateReport();
```

### CSS/Images Not Loading

**Problem:** Report looks unstyled

**Solution:**
- CSS is embedded - no external files needed
- Check browser console for errors
- Verify HTML file is complete (view source)

---

## Comparison with ExtentReport

| Feature | UITestReport | ExtentReport |
|---------|-------------|--------------|
| Output Image | ✅ Yes | ✅ Yes |
| Expected Image | ❌ No | ✅ Yes |
| Diff Image | ❌ No | ✅ Yes |
| Setup Complexity | ✅ Simple | ⚠️ Moderate |
| Dependencies | ✅ None | ⚠️ External package |
| Customization | ✅ Source code | ⚠️ API limited |
| File Size | ✅ Small | ⚠️ Larger |

**Use UITestReport when:**
- You only need output screenshots
- You want a lightweight solution
- You prefer embedded styles (no external dependencies)
- You want full control over report generation

**Use ExtentReport when:**
- You need visual comparison (expected vs actual vs diff)
- You need advanced reporting features
- You're already using ExtentReport in other projects

---

## Support

For issues or questions:
1. Check this guide for usage examples
2. Review source code in `UITestReport.cs`
3. Contact Syncfusion support

**Version**: 1.0.6  
**Last Updated**: December 2025  
**Copyright**: © Syncfusion Inc 2024
