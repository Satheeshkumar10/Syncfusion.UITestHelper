# Syncfusion UI Test Helpers - Assert Verification

## Overview

The Assert Verification library provides comprehensive assertion tracking and reporting for UI tests. It captures all assertions made during test execution, including their status, console output, timing information, and generates interactive HTML reports.

## Features

- ✅ **10 Built-in Assert Methods** - Common assertions for UI testing
- 📊 **Automatic Tracking** - All assertions are logged automatically
- 🎯 **Console Output Capture** - Captures console state at each assertion
- ⏱️ **Timing Information** - Tracks duration of each assertion
- 🔍 **Stack Traces** - Full stack traces for failed assertions
- 📈 **Interactive Reports** - Beautiful HTML report with expandable sections
- 🔗 **Integrated with Test Reports** - Links from main dashboard
- 🧵 **Thread-Safe** - Safe for parallel test execution

## Installation

Reference the `Syncfusion.UITestHelpers.AssertVerification` project in your test project.

## Usage

### In Your Test Classes

```csharp
using Syncfusion.UITestHelpers.NUnit;
using Syncfusion.UITestHelpers.AssertVerification;

[TestFixture]
public class MyUITests : UITestBase
{
    [Test]
    public void TestLoginFlow()
    {
        // Use assert methods on the 'app' instance
        app.AssertElementIsDisplayed("LoginButton", "Login button should be visible");
        
        app.Tap("UsernameField");
        app.EnterText("UsernameField", "testuser");
        app.AssertElementText("UsernameField", "testuser", "Username should be entered");
        
        app.Tap("PasswordField");
        app.EnterText("PasswordField", "password123");
        
        app.Tap("LoginButton");
        
        app.AssertElementIsDisplayed("WelcomeMessage", "Welcome message should appear");
        app.AssertIsTrue(isLoggedIn, "User should be logged in");
    }
}
```

## Available Assert Methods

### 1. AssertAreEqual
```csharp
app.AssertAreEqual(expected, actual, "Values should match");
```
Asserts two values are equal.

### 2. AssertIsTrue
```csharp
app.AssertIsTrue(condition, "Condition should be true");
```
Asserts a boolean condition is true.

### 3. AssertIsNotNull
```csharp
app.AssertIsNotNull(value, "Value should not be null");
```
Asserts a value is not null.

### 4. AssertElementText
```csharp
app.AssertElementText("ElementId", "Expected Text", "Element should have correct text");
```
Asserts an element contains specific text.

### 5. AssertElementIsDisplayed
```csharp
app.AssertElementIsDisplayed("ElementId", "Element should be visible");
```
Asserts an element is visible on screen.

### 6. AssertElementExists
```csharp
app.AssertElementExists("ElementId", "Element should exist");
```
Asserts an element exists in the UI (may not be visible).

### 7. AssertCollectionEqual
```csharp
app.AssertCollectionEqual(expectedList, actualList, "Lists should be equal");
```
Asserts two collections contain the same items.

### 8. AssertContains
```csharp
app.AssertContains(item, collection, "Collection should contain item");
```
Asserts a collection contains a specific item.

### 9. AssertGreaterThan
```csharp
app.AssertGreaterThan(value, threshold, "Value should exceed threshold");
```
Asserts a value is greater than a threshold.

### 10. AssertCustom
```csharp
app.AssertCustom(
    () => DateTime.Now.Hour < 12, 
    "Should be morning", 
    "Test runs in AM"
);
```
Custom assertion with a lambda condition.

## Report Features

After running your tests, open `AssertReport.html` to view:

### Test Case Hierarchy
- All test cases listed with pass/fail status
- Pass/Fail/Total assert counts per test
- Test duration

### Assert Actions
- Each assertion listed under its test case
- Action name (automatically captured from calling method)
- Assert type and status
- Timestamp and duration
- Pass/Fail badge

### Console Output
- Click "View Console Output" button to see console state
- Captured at the exact moment of assertion
- Shows all console.WriteLine output up to that point

### Stack Traces
- Automatic stack traces for failed assertions
- Shows exact location of failure
- Helps debug test failures quickly

## Architecture

### Components

1. **AssertHelperExtensions.cs** - Extension methods for IApp
2. **AssertLogger.cs** - Central logging system (thread-safe)
3. **AssertAction.cs** - Model for individual assertions
4. **TestCaseAssertData.cs** - Model for test case data
5. **AssertReportBridge.cs** - Syncs data from UITestExtendReport

### How It Works

1. Test methods call assert extensions (e.g., `app.AssertAreEqual(...)`)
2. Extension captures:
   - Calling method name (via CallerMemberName)
   - Console output (via Console.Out redirect)
   - Timestamp and duration
   - Stack trace on failure
3. AssertLogger stores all data in thread-safe dictionary
4. AssertReportBridge syncs test metadata from UITestExtendReport
5. GenerateAssertReport() creates interactive HTML
6. Report links from main dashboard navigation

## Example Report Structure

```
Assert Verification Report
├── Test Case: LoginTests.TestValidLogin (✓ Passed)
│   ├── AssertElementIsDisplayed (✓ Passed) - 45ms
│   │   └── Console Output: [Click to view]
│   ├── AssertElementText (✓ Passed) - 23ms
│   │   └── Console Output: [Click to view]
│   └── AssertIsTrue (✓ Passed) - 12ms
│       └── Console Output: [Click to view]
│
├── Test Case: LoginTests.TestInvalidPassword (✗ Failed)
│   ├── AssertElementIsDisplayed (✓ Passed) - 48ms
│   ├── AssertElementText (✗ Failed) - 31ms
│   │   ├── Message: Expected "Error: Invalid credentials", got "Please try again"
│   │   ├── Console Output: [Click to view]
│   │   └── Stack Trace: [Full stack trace shown]
│   └── AssertIsTrue (✗ Failed) - 15ms
```

## Integration with Existing Reports

The Assert Report automatically integrates with your existing UITestExtendReport system:

- Navigation links added to Home and Dashboard pages
- Test case names synced from existing reports
- Pass/Fail counts combined with assert data
- No modifications to UITestBase or existing code

## Thread Safety

AssertLogger uses thread-safe operations to support parallel test execution:

```csharp
private static readonly object _lock = new object();

public static void LogAssert(string testCaseName, AssertAction action)
{
    lock (_lock)
    {
        // Thread-safe operations
    }
}
```

## Console Output Capture

Console output is captured using a custom StringWriter:

```csharp
var consoleCapture = new System.IO.StringWriter();
var originalOut = Console.Out;
Console.SetOut(consoleCapture);

// ... perform assertion ...

Console.SetOut(originalOut);
string output = consoleCapture.ToString();
```

## Customization

### Custom Assert Method

You can create your own assert extension methods:

```csharp
public static void AssertMyCustomCondition(this IApp app, string message)
{
    var startTime = DateTime.Now;
    var consoleCapture = new System.IO.StringWriter();
    var originalOut = Console.Out;
    Console.SetOut(consoleCapture);
    
    try
    {
        // Your custom logic
        bool passed = /* your condition */;
        
        Console.SetOut(originalOut);
        var action = new AssertAction
        {
            ActionName = "AssertMyCustomCondition",
            AssertType = "Custom",
            Status = passed ? "Passed" : "Failed",
            Message = message,
            ConsoleOutput = consoleCapture.ToString(),
            Timestamp = startTime,
            DurationMs = (int)(DateTime.Now - startTime).TotalMilliseconds
        };
        
        AssertLogger.LogAssert(TestContext.CurrentContext.Test.Name, action);
        
        if (!passed)
            throw new AssertionException(message);
    }
    finally
    {
        Console.SetOut(originalOut);
    }
}
```

## Troubleshooting

### Assertions Not Appearing in Report

1. Ensure you're inheriting from `UITestBase`
2. Verify you're using the `app` instance from the base class
3. Check that tests are running with NUnit framework
4. Confirm AssertReport.html is being generated in report folder

### Missing Console Output

- Console output is captured at assertion time
- Only includes output written before the assertion
- Use `Console.WriteLine()` not `Debug.WriteLine()`

### Report Not Loading

1. Check report folder path is configured correctly
2. Ensure jsforreport() is being called after tests
3. Verify project reference to AssertVerification is added

## Best Practices

1. **Use Descriptive Messages** - Make assertions self-documenting
   ```csharp
   app.AssertElementText("Title", "Dashboard", "Dashboard title should be displayed after login");
   ```

2. **Group Related Assertions** - Organize assertions logically in tests
   ```csharp
   // Arrange
   app.Tap("LoginButton");
   
   // Assert - Initial state
   app.AssertElementIsDisplayed("LoadingSpinner");
   
   // Assert - Final state
   app.AssertElementIsDisplayed("Dashboard");
   app.AssertElementText("WelcomeMessage", "Welcome back!");
   ```

3. **Console Context** - Add console output before assertions
   ```csharp
   Console.WriteLine("Checking login button visibility");
   app.AssertElementIsDisplayed("LoginButton");
   ```

4. **Don't Over-Assert** - Balance thoroughness with test execution time
   - Focus on critical functionality
   - Use custom assertions to combine multiple checks

## License

Copyright @ Syncfusion® Inc 2024

## Support

For issues or questions, contact Syncfusion support or file an issue on the repository.
