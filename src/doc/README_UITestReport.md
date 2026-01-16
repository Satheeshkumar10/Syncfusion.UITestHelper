# UITestReport - Automation Test Reporting

A lightweight, beautiful HTML report generator for automation tests showing **output images only** (similar to ExtentReport but simplified).

## Features

✅ **Modern ExtentReport-Style UI** - Beautiful gradient cards, smooth animations, professional design  
✅ **Output Images Only** - Shows single screenshot per test (no expected/diff comparisons)  
✅ **Interactive Dashboard** - Click tests to view details, filter by status, fullscreen images  
✅ **Keyboard Navigation** - Use arrow keys (↑/↓) or j/k to navigate tests  
✅ **Download Screenshots** - Right-click images or use toolbar buttons  
✅ **Responsive Design** - Works on desktop and mobile devices  
✅ **Statistics Cards** - Total/Passed/Failed/Duration with visual indicators  
✅ **Zero Dependencies** - Embedded CSS/JS, no external files needed  
✅ **Lightweight** - Single file HTML report  

---

## Quick Start

```csharp
using Syncfusion.UITestHelpers.LicenseValidation;

// 1. Initialize in OneTimeSetUp
[OneTimeSetUp]
public void TestFixtureSetup()
{
    var reportFolder = Path.Combine(outputDir, "TestResults");
    UITestReport.Initialize(reportFolder);
}

// 2. Log results in TearDown
[TearDown]
public void TestTeardown()
{
    var testName = TestContext.CurrentContext.Test.MethodName;
    var status = TestContext.CurrentContext.Result.Outcome.Status.ToString();
    var screenshotPath = Path.Combine(screenshotsFolder, $"{testName}.png");
    
    UITestReport.LogTestResult(
        testName: testName,
        status: status,
        exception: TestContext.CurrentContext.Result.Message ?? "",
        outputImagePath: screenshotPath,
        durationSeconds: (DateTime.Now - startTime).TotalSeconds
    );
}

// 3. Generate final report in OneTimeTearDown
[OneTimeTearDown]
public void TestFixtureTeardown()
{
    UITestReport.GenerateReport();
    Console.WriteLine($"Report: {UITestReport.GetReportPath()}");
}
```

---

## Report Preview

### Dashboard View
- **Statistics Cards**: Total Tests, Passed, Failed, Duration (colorful gradients)
- **Test List**: Left sidebar with pass/fail icons
- **Details Panel**: Shows selected test with screenshot, info, and exceptions

### Interactive Features
- **Click** test to view details
- **Filter** by All/Passed/Failed
- **Fullscreen** images (click image or expand button)
- **Download** screenshots (toolbar or right-click)
- **Keyboard**: ↑/↓ or j/k to navigate, Esc to close fullscreen

---

## API Reference

### Initialize
```csharp
UITestReport.Initialize(string outputFolder)
```
Initializes report with output folder. Call in `[OneTimeSetUp]`.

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
Logs test result with optional screenshot. Automatically generates report.

### GenerateReport
```csharp
UITestReport.GenerateReport()
```
Generates HTML report. Auto-called by `LogTestResult()`.

### GetReportPath
```csharp
string UITestReport.GetReportPath()
```
Returns path to generated TestReport.html.

### GetStatistics
```csharp
(int total, int passed, int failed) UITestReport.GetStatistics()
```
Returns current test statistics.

---

## Examples

See complete examples in:
- `ExampleTest.cs` - Full test class with UITestReport integration
- `ExampleUsage.md` - Detailed usage guide with multiple scenarios

---

## Output Structure

```
TestResults/
├── TestReport.html          # Main report (open in browser)
└── Screenshots/
    ├── Test_Login.png       # Output screenshots
    ├── Test_Checkout.png
    └── Test_Search.png
```

---

## vs ExtentReport

| Feature | UITestReport | ExtentReport |
|---------|-------------|--------------|
| Output Image | ✅ Yes | ✅ Yes |
| Expected Image | ❌ No | ✅ Yes |
| Diff Image | ❌ No | ✅ Yes |
| Setup | ✅ Simple (3 lines) | ⚠️ Moderate |
| Dependencies | ✅ None | ⚠️ External package |
| File Size | ✅ Small (~500KB) | ⚠️ Larger |
| Customization | ✅ Source code | ⚠️ API limited |

**Use UITestReport when:**
- You only need output screenshots (not comparisons)
- You want a lightweight, dependency-free solution
- You prefer embedded styles (single file)
- You want full control over report generation

---

## Browser Compatibility

- ✅ Chrome/Edge (Recommended)
- ✅ Firefox
- ✅ Safari
- ✅ Mobile browsers

---

## License

Copyright © Syncfusion Inc 2024  
Version: 1.0.6
