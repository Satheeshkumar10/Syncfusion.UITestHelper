# Assert Verification Implementation Guide for MAUI Appium Scripts

## Overview

This guide shows how to integrate Assert Verification into your MAUI Appium test automation scripts. The Assert Verification library captures all assertions, their results, console output, and generates interactive HTML reports.

## Table of Contents

1. [Project Setup](#project-setup)
2. [Test Class Structure](#test-class-structure)
3. [Using Assert Extensions](#using-assert-extensions)
4. [Generating Reports](#generating-reports)
5. [Complete Example](#complete-example)
6. [Best Practices](#best-practices)

---

## Project Setup

### 1. Add Project References

In your test project's `.csproj` file:

```xml
<ItemGroup>
  <ProjectReference Include="..\Syncfusion.UITestHelpers.Core\Syncfusion.UITestHelpers.Core.csproj" />
  <ProjectReference Include="..\Syncfusion.UITestHelpers.Appium\Syncfusion.UITestHelpers.Appium.csproj" />
  <ProjectReference Include="..\Syncfusion.UITestHelpers.NUnit\Syncfusion.UITestHelpers.NUnit.csproj" />
  <ProjectReference Include="..\Syncfusion.UITestHelpers.AssertVerification\Syncfusion.UITestHelpers.AssertVerification.csproj" />
</ItemGroup>
```

### 2. Required NuGet Packages

```xml
<ItemGroup>
  <PackageReference Include="NUnit" Version="4.1.0" />
  <PackageReference Include="NUnit3TestAdapter" Version="4.5.0" />
  <PackageReference Include="Appium.WebDriver" Version="5.0.0-rc.1" />
</ItemGroup>
```

---

## Test Class Structure

### Framework Setup (Required First Step)

Before creating test classes, you must set up the framework infrastructure:

```csharp
using NUnit.Framework;
using Syncfusion.UITestHelpers.Core;
using Syncfusion.UITestHelpers.NUnit;

[SetUpFixture]
public class AppTestSetupFixture : UITestContextSetupFixture
{
    public override IConfig GetTestConfig()
    {
        var config = new Config();
        config.AppPath = "path/to/your/app.apk";  // Android
        // config.AppPath = "path/to/your/app.app";  // iOS
        config.ServerUrl = "http://localhost:4723";
        return config;
    }

    public override void Initialize()
    {
        // Custom initialization logic if needed
        base.Initialize();
    }
}
```

### Basic Test Class Template

```csharp
using NUnit.Framework;
using Syncfusion.UITestHelpers.Appium;
using Syncfusion.UITestHelpers.Core;
using Syncfusion.UITestHelpers.NUnit;
using Syncfusion.UITestHelpers.AssertVerification;

namespace YourProject.Tests
{
    [TestFixture(TestDevice.Android)]
    [TestFixture(TestDevice.iOS)]
    public class MauiAppTests : UITestBase
    {
        public MauiAppTests(TestDevice testDevice) : base(testDevice)
        {
        }

        public override IConfig GetTestConfig()
        {
            var config = new Config();
            config.AppPath = Device == TestDevice.Android 
                ? "path/to/your/app.apk" 
                : "path/to/your/app.app";
            config.ServerUrl = "http://localhost:4723";
            return config;
        }

        [SetUp]
        public void TestSetup()
        {
            // Start logging for this test - CRITICAL for assert tracking
            var testName = TestContext.CurrentContext.Test.MethodName;
            var className = GetType().Name;
            AssertLogger.StartTestCase(testName, className);
            
            Console.WriteLine($"▶ Starting test: {testName} on {Device}");
        }

        [TearDown]
        public void TestTeardown()
        {
            // End logging for this test - CRITICAL for assert tracking
            var testName = TestContext.CurrentContext.Test.MethodName;
            var className = GetType().Name;
            var result = TestContext.CurrentContext.Result;
            
            AssertLogger.EndTestCase(
                testName, 
                className, 
                result.Outcome.Status.ToString(),
                result.Message, 
                result.Duration.TotalSeconds
            );
            
            Console.WriteLine($"✓ Completed: {testName} - {result.Outcome.Status}");
        }

        [OneTimeTearDown]
        public void OneTimeTeardown()
        {
            // Generate Assert Report
            GenerateAssertReport();
        }

        private void GenerateAssertReport()
        {
            try
            {
                var assemblyLocation = System.Reflection.Assembly.GetExecutingAssembly().Location;
                var reportFolder = Path.Combine(
                    Path.GetDirectoryName(assemblyLocation) ?? "", 
                    "TestResults",
                    $"{Device}_Reports"
                );
                
                Directory.CreateDirectory(reportFolder);
                
                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                var assertReportPath = Path.Combine(reportFolder, $"AssertReport_{timestamp}.html");
                AssertReportBridge.GenerateAssertReport(assertReportPath);
                
                Console.WriteLine($"✓ Assert Report generated at: {assertReportPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Failed to generate Assert Report: {ex.Message}");
            }
        }
    }
}
```

---

## Using Assert Extensions

### Available Assert Methods

All assert methods are extension methods on `IApp` interface. Use them with the `App` property inherited from `UITestBase`:

#### 1. **AssertAreEqual** - Compare Values

```csharp
[Test]
public void Test_UserLogin()
{
    // Use AppiumQuery for element location (framework standard)
    var usernameQuery = AppiumQuery.ById("username_field");
    
    App.EnterText(usernameQuery, "testuser@example.com");
    
    // Get element and verify
    var usernameElement = App.FindElement(usernameQuery);
    var actualUsername = usernameElement.GetText();
    
    // Assert with automatic logging
    App.AssertAreEqual("testuser@example.com", actualUsername, 
        "Username field should display entered username");
}
```

#### 2. **AssertIsTrue** - Verify Condition

```csharp
[Test]
public void Test_LoginButtonEnabled()
{
    // Using framework's query system
    App.EnterText(AppiumQuery.ById("username_field"), "testuser");
    App.EnterText(AppiumQuery.ById("password_field"), "password123");
    
    // Use WaitForElement (framework helper)
    App.WaitForElement("login_button");
    
    var loginButton = App.FindElement(AppiumQuery.ById("login_button"));
    App.AssertIsTrue(loginButton.IsEnabled(), 
        "Login button should be enabled after entering credentials");
}
```

#### 3. **AssertIsNotNull** - Verify Non-Null

```csharp
[Test]
public void Test_WelcomeMessageDisplayed()
{
    // Use Tap helper method (from framework)
    App.Tap("login_button");
    
    // Wait for element with timeout
    App.WaitForElement("welcome_message", timeout: TimeSpan.FromSeconds(10));
    
    var welcomeMessage = App.FindElement(AppiumQuery.ById("welcome_message"));
    App.AssertIsNotNull(welcomeMessage, 
        "Welcome message should be displayed after login");
}
```

#### 4. **AssertCollectionEqual** - Compare Collections

```csharp
[Test]
public void Test_MenuItems()
{
    var expectedItems = new[] { "Home", "Profile", "Settings", "Logout" };
    
    // Use AppiumQuery.ByClass for finding multiple elements
    var menuQuery = AppiumQuery.ByClass("menu_item");
    var menuElements = App.FindElements(menuQuery);
    
    var actualItems = menuElements.Select(e => e.GetText()).ToArray();
    
    App.AssertCollectionEqual(expectedItems, actualItems, 
        "Menu should display all expected items in order");
}
```

#### 5. **AssertContains** - Verify Item in Collection

```csharp
[Test]
public void Test_SearchResults()
{
    // Using framework extension methods
    App.EnterText("search_field", "laptop");
    App.Tap("search_button");
    
    // Wait for results to load
    App.WaitForElement("product_list");
    
    var productQuery = AppiumQuery.ByClass("product_name");
    var productElements = App.FindElements(productQuery);
    var productNames = productElements.Select(e => e.GetText()).ToList();
    
    App.AssertContains("Gaming Laptop", productNames, 
        "Search results should contain Gaming Laptop");
}
```

#### 6. **AssertGreaterThan** - Compare Numeric Values

```csharp
[Test]
public void Test_ItemCount()
{
    // Use framework's DoesElementExist for verification
    if (App.DoesElementExist("cart_item"))
    {
        var cartQuery = AppiumQuery.ByClass("cart_item");
        var cartItems = App.FindElements(cartQuery);
        
        App.AssertGreaterThan(cartItems.Count, 0, 
            "Cart should contain at least one item");
    }
}
```

#### 7. **AssertCustom** - Custom Condition

```csharp
[Test]
public void Test_CustomValidation()
{
    App.AssertCustom(
        () => {
            var priceElement = App.FindElement(AppiumQuery.ById("price"));
            var priceText = priceElement.GetText();
            return decimal.Parse(priceText.Replace("$", "")) > 0;
        },
        "Price should be greater than zero",
        "Price validation passed"
    );
}
```

---

## Generating Reports

### Option 1: In OneTimeTearDown (Recommended)

```csharp
[OneTimeTearDown]
public void GenerateReports()
{
    var reportFolder = Path.Combine(
        Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? "", 
        "TestResults"
    );
    
    Directory.CreateDirectory(reportFolder);
    
    // Generate Assert Report
    var assertReportPath = Path.Combine(reportFolder, "AssertReport.html");
    AssertReportBridge.GenerateAssertReport(assertReportPath);
    
    Console.WriteLine($"Reports generated in: {reportFolder}");
}
```

### Option 2: Custom Report Generator

```csharp
public static class ReportGenerator
{
    public static void GenerateAllReports(string outputFolder)
    {
        Directory.CreateDirectory(outputFolder);
        
        // Generate Assert Report
        var assertReport = Path.Combine(outputFolder, 
            $"AssertReport_{DateTime.Now:yyyyMMdd_HHmmss}.html");
        AssertReportBridge.GenerateAssertReport(assertReport);
        
        // Open report in browser (optional)
        if (OperatingSystem.IsWindows())
        {
            Process.Start(new ProcessStartInfo(assertReport) 
            { 
                UseShellExecute = true 
            });
        }
    }
}
```

---

## Complete Example

### MAUI Login Test with Assert Verification

```csharp
using NUnit.Framework;
using Syncfusion.UITestHelpers.Appium;
using Syncfusion.UITestHelpers.Core;
using Syncfusion.UITestHelpers.NUnit;
using Syncfusion.UITestHelpers.AssertVerification;

namespace MauiApp.Tests
{
    [TestFixture(TestDevice.Android)]
    [TestFixture(TestDevice.iOS)]
    public class LoginTests : UITestBase
    {
        public LoginTests(TestDevice testDevice) : base(testDevice)
        {
        }

        public override IConfig GetTestConfig()
        {
            var config = new Config();
            config.AppPath = Device == TestDevice.Android 
                ? "/path/to/MauiApp.apk" 
                : "/path/to/MauiApp.app";
            config.ServerUrl = "http://localhost:4723";
            return config;
        }

        [SetUp]
        public void TestSetup()
        {
            // CRITICAL: Start assertion logging
            AssertLogger.StartTestCase(
                TestContext.CurrentContext.Test.MethodName, 
                GetType().Name
            );
            Console.WriteLine($"▶ Starting: {TestContext.CurrentContext.Test.MethodName} on {Device}");
        }

        [TearDown]
        public void TestTeardown()
        {
            // CRITICAL: End assertion logging
            var result = TestContext.CurrentContext.Result;
            AssertLogger.EndTestCase(
                TestContext.CurrentContext.Test.MethodName,
                GetType().Name,
                result.Outcome.Status.ToString(),
                result.Message,
                result.Duration.TotalSeconds
            );
            Console.WriteLine($"✓ Completed: {TestContext.CurrentContext.Test.MethodName}");
        }

        [Test]
        [Category("Login")]
        [Description("Verify successful login with valid credentials")]
        public void Test_ValidLogin_Success()
        {
            // Arrange - Use framework's WaitForElement
            Console.WriteLine("Step 1: Verify login page elements");
            App.WaitForElement("username_entry", timeout: TimeSpan.FromSeconds(10));
            
            var usernameField = App.FindElement(AppiumQuery.ById("username_entry"));
            App.AssertIsNotNull(usernameField, "Username field should be visible");
            
            var passwordField = App.FindElement(AppiumQuery.ById("password_entry"));
            App.AssertIsNotNull(passwordField, "Password field should be visible");

            // Act - Use framework's EnterText helper
            Console.WriteLine("Step 2: Enter credentials");
            App.EnterText("username_entry", "testuser@example.com");
            App.EnterText("password_entry", "Password123!");

            // Verify entered text
            var enteredUsername = usernameField.GetText();
            App.AssertAreEqual("testuser@example.com", enteredUsername,
                "Username should be correctly entered");

            Console.WriteLine("Step 3: Tap login button");
            var loginButton = App.FindElement(AppiumQuery.ById("login_button"));
            App.AssertIsTrue(loginButton.IsEnabled(), "Login button should be enabled");
            
            // Use framework's Tap helper
            App.Tap("login_button");

            // Assert - Wait and verify navigation
            Console.WriteLine("Step 4: Verify navigation to home page");
            App.WaitForElement("home_page", timeout: TimeSpan.FromSeconds(10));
            
            var welcomeLabel = App.FindElement(AppiumQuery.ById("welcome_label"));
            var welcomeText = welcomeLabel.GetText();
            App.AssertIsTrue(welcomeText.Contains("Welcome"),
                "Home page should display welcome message");
        }

        [Test]
        [Category("Login")]
        [Description("Verify error message displayed for invalid credentials")]
        public void Test_InvalidLogin_ShowsError()
        {
            // Arrange
            Console.WriteLine("Step 1: Enter invalid credentials");
            App.EnterText("username_entry", "invalid@example.com");
            App.EnterText("password_entry", "wrongpassword");

            // Act
            Console.WriteLine("Step 2: Attempt login");
            App.Tap("login_button");

            // Assert
            Console.WriteLine("Step 3: Verify error message");
            App.WaitForElement("error_label", timeout: TimeSpan.FromSeconds(5));
            
            var errorLabel = App.FindElement(AppiumQuery.ById("error_label"));
            var errorMessage = errorLabel.GetText();
            
            App.AssertIsTrue(errorMessage.Contains("Invalid credentials"),
                "Error message should indicate invalid credentials");
            
            // Verify still on login page using DoesElementExist
            App.AssertIsTrue(App.DoesElementExist("login_title"), 
                "Should remain on login page after failed login");
        }

        [Test]
        [Category("Navigation")]
        [Description("Verify forgot password link navigates to password reset page")]
        public void Test_ForgotPassword_Navigation()
        {
            // Act
            Console.WriteLine("Step 1: Tap forgot password link");
            App.Tap("forgot_password_link");

            // Assert
            Console.WriteLine("Step 2: Verify navigation to password reset");
            App.WaitForElement("reset_password_page", timeout: TimeSpan.FromSeconds(10));
            
            var pageTitleElement = App.FindElement(AppiumQuery.ById("page_title"));
            var pageTitle = pageTitleElement.GetText();
            
            App.AssertAreEqual("Reset Password", pageTitle,
                "Should navigate to Reset Password page");
            
            // Verify email field exists
            var emailField = App.FindElement(AppiumQuery.ById("email_entry"));
            App.AssertIsNotNull(emailField, 
                "Email field should be present on reset password page");
        }

        [Test]
        [Category("Validation")]
        [Description("Verify validation messages for empty login fields")]
        public void Test_ValidationMessages_EmptyFields()
        {
            // Act - Try to login with empty fields
            Console.WriteLine("Step 1: Attempt login with empty fields");
            App.Tap("login_button");

            // Assert
            Console.WriteLine("Step 2: Check validation messages");
            App.WaitForElement("username_error", timeout: TimeSpan.FromSeconds(5));
            
            // Verify username error
            App.AssertIsTrue(App.DoesElementExist("username_error"), 
                "Username validation error should be displayed");
            
            var usernameError = App.FindElement(AppiumQuery.ById("username_error"));
            var usernameErrorText = usernameError.GetText();
            App.AssertIsTrue(usernameErrorText.Contains("required"),
                "Username error should mention field is required");
            
            // Verify password error
            App.AssertIsTrue(App.DoesElementExist("password_error"),
                "Password validation error should be displayed");
        }

        [Test]
        [Category("Scrolling")]
        [Description("Verify scrolling to terms and conditions")]
        public void Test_ScrollToTermsAndConditions()
        {
            // Use framework's ScrollDown helper
            Console.WriteLine("Step 1: Scroll to bottom of login page");
            App.ScrollDown("login_container");
            
            // Wait for terms link to be visible
            App.WaitForElement("terms_link", timeout: TimeSpan.FromSeconds(5));
            
            var termsLink = App.FindElement(AppiumQuery.ById("terms_link"));
            App.AssertIsNotNull(termsLink, "Terms and conditions link should be visible after scrolling");
            App.AssertIsTrue(termsLink.IsDisplayed(), "Terms link should be displayed");
        }

        [OneTimeTearDown]
        public void Cleanup()
        {
            // Generate Assert Report
            Console.WriteLine("Generating test reports...");
            
            var assemblyLocation = System.Reflection.Assembly.GetExecutingAssembly().Location;
            var reportFolder = Path.Combine(
                Path.GetDirectoryName(assemblyLocation) ?? "",
                "TestResults",
                $"{Device}_Run_{DateTime.Now:yyyyMMdd_HHmmss}"
            );
            
            Directory.CreateDirectory(reportFolder);
            
            var assertReportPath = Path.Combine(reportFolder, "AssertReport.html");
            AssertReportBridge.GenerateAssertReport(assertReportPath);
            
            Console.WriteLine($"✓ Assert Report: {assertReportPath}");
        }
    }
}
```

---

## Best Practices

### 1. Use Descriptive Messages

```csharp
// ❌ Bad - Not descriptive
app.AssertIsTrue(condition, "Failed");

// ✅ Good - Clear and descriptive
app.AssertIsTrue(loginButton.Enabled, 
    "Login button should be enabled after entering valid credentials");
```

### 2. Add Console Context

```csharp
[Test]
public void Test_Checkout()
{
    Console.WriteLine("Step 1: Add items to cart");
    app.Tap("add_to_cart");
    app.AssertGreaterThan(GetCartCount(), 0, "Cart should have items");
    
    Console.WriteLine("Step 2: Proceed to checkout");
    app.Tap("checkout_button");
    app.AssertIsNotNull(GetCheckoutPage(), "Should navigate to checkout");
    
    Console.WriteLine("Step 3: Complete payment");
    // ... more steps
}
```

### 3. Group Related Assertions

```csharp
[Test]
public void Test_UserProfile()
{
    // Navigate to profile
    app.Tap("profile_tab");
    
    // Verify profile elements - grouped together
    Console.WriteLine("Verifying profile page elements");
    app.AssertIsNotNull(GetElement("profile_picture"), "Profile picture should exist");
    app.AssertIsNotNull(GetElement("username_label"), "Username should be displayed");
    app.AssertIsNotNull(GetElement("email_label"), "Email should be displayed");
    app.AssertIsNotNull(GetElement("edit_button"), "Edit button should be available");
}
```

### 4. Use WaitForElement Before Assertions

```csharp
[Test]
public void Test_AsyncOperation()
{
    app.Tap("submit_button");
    
    // Wait for loading to complete
    app.WaitForElement(q => q.Id("success_message"), 
        timeout: TimeSpan.FromSeconds(10));
    
    // Now assert
    var message = app.Query(q => q.Id("success_message")).First().Text;
    app.AssertAreEqual("Submitted successfully", message,
        "Should display success message after submission");
}
```

### 5. Clean Test Data in Setup/Teardown

```csharp
[SetUp]
public void TestSetup()
{
    // CRITICAL: Always start assertion logging
    AssertLogger.StartTestCase(
        TestContext.CurrentContext.Test.MethodName,
        GetType().Name
    );
    
    // Clear app data for fresh test using framework helper
    App.ResetApp();
    
    Console.WriteLine($"▶ Started: {TestContext.CurrentContext.Test.MethodName}");
}
```

### 6. Handle Test Failures Gracefully

```csharp
[Test]
public void Test_CriticalFlow()
{
    try
    {
        // Test steps with assertions
        App.WaitForElement("login_page");
        var loginPage = App.FindElement(AppiumQuery.ById("login_page"));
        App.AssertIsNotNull(loginPage, "Login page should load");
        // ... more steps
    }
    catch (Exception ex)
    {
        // Take screenshot on failure using framework helper
        Console.WriteLine($"Test failed: {ex.Message}");
        Console.WriteLine($"Page source: {App.GetNativePageSource()}");
        throw;
    }
}
```

### 7. Use Framework Query System

```csharp
[Test]
public void Test_UsingQueries()
{
    // Create reusable queries
    var loginButtonQuery = AppiumQuery.ById("login_button");
    var usernameQuery = AppiumQuery.ByAccessibilityId("username_field");
    
    // Use queries with framework methods
    App.WaitForElement(loginButtonQuery.ToString());
    
    var usernameElement = App.FindElement(usernameQuery);
    usernameElement.SendKeys("testuser");
    
    // Alternative: Use string-based helpers
    App.EnterText("username_field", "testuser");
    App.Tap("login_button");
    
    // Verify with assertions
    App.AssertIsTrue(App.DoesElementExist("home_page"), 
        "Should navigate to home page after login");
}
```

### 8. Multi-Platform Testing

```csharp
[TestFixture(TestDevice.Android)]
[TestFixture(TestDevice.iOS)]
public class CrossPlatformTests : UITestBase
{
    public CrossPlatformTests(TestDevice testDevice) : base(testDevice)
    {
    }

    [Test]
    public void Test_PlatformSpecific()
    {
        Console.WriteLine($"Running on: {Device}");
        
        // Platform-specific element IDs
        var menuButtonId = Device switch
        {
            TestDevice.Android => "com.app:id/menu_button",
            TestDevice.iOS => "menuButton",
            _ => "menu_button"
        };
        
        App.Tap(menuButtonId);
        
        var menuElement = App.FindElement(AppiumQuery.ById(menuButtonId));
        App.AssertIsNotNull(menuElement, $"Menu button should exist on {Device}");
    }
}
```

---

## Report Features

The generated Assert Report includes:

- ✅ **Test Case Hierarchy** - All tests organized by class
- ✅ **Pass/Fail Statistics** - Overall and per-test counts
- ✅ **Assert Details** - Each assertion with status, timing
- ✅ **Console Output** - Captured output for each assertion (click to view)
- ✅ **Stack Traces** - Full stack traces for failures
- ✅ **Interactive UI** - Expand/collapse test cases
- ✅ **Timing Information** - Duration for tests and assertions

---

## Troubleshooting

### Assertions Not Appearing in Report

**Problem**: No assertions shown in report

**Solution**: 
1. Ensure `AssertLogger.StartTestCase()` is called in `[SetUp]`
2. Ensure `AssertLogger.EndTestCase()` is called in `[TearDown]`
3. Verify you're calling `AssertReportBridge.GenerateAssertReport()` in `[OneTimeTearDown]`

### Report Not Generated

**Problem**: Report file not created

**Solution**:
```csharp
try
{
    var reportPath = Path.Combine(outputFolder, "AssertReport.html");
    Directory.CreateDirectory(Path.GetDirectoryName(reportPath));
    AssertReportBridge.GenerateAssertReport(reportPath);
}
catch (Exception ex)
{
    Console.WriteLine($"Report generation failed: {ex}");
    throw;
}
```

### Console Output Not Captured

**Problem**: Console output missing in assertions

**Solution**: 
- Use `Console.WriteLine()` not `Debug.WriteLine()`
- Ensure output is written BEFORE the assertion is called

### Framework Query Issues

**Problem**: Elements not found with queries

**Solution**:
```csharp
// Use framework's DoesElementExist to check first
if (App.DoesElementExist("element_id"))
{
    var element = App.FindElement(AppiumQuery.ById("element_id"));
    // Work with element
}

// Use WaitForElement with timeout
App.WaitForElement("element_id", timeout: TimeSpan.FromSeconds(10));

// Try multiple query strategies
var queries = new[]
{
    AppiumQuery.ById("element_id"),
    AppiumQuery.ByAccessibilityId("element_id"),
    AppiumQuery.ByName("Element Text")
};

IUIElement? element = null;
foreach (var query in queries)
{
    try
    {
        element = App.FindElement(query);
        break;
    }
    catch { }
}
```

### App Property Null

**Problem**: `App` property is null in tests

**Solution**:
- Ensure test class inherits from `UITestBase`
- Ensure `UITestContextSetupFixture` is properly configured
- Verify `GetTestConfig()` returns valid configuration

---

## CI/CD Integration

### Azure DevOps Pipeline

```yaml
- task: DotNetCoreCLI@2
  displayName: 'Run MAUI Appium Tests'
  inputs:
    command: 'test'
    projects: '**/*Tests.csproj'
    arguments: '--configuration Release --logger trx'

- task: PublishTestResults@2
  inputs:
    testResultsFormat: 'VSTest'
    testResultsFiles: '**/*.trx'

- task: PublishBuildArtifacts@1
  inputs:
    PathtoPublish: '$(Build.SourcesDirectory)/TestResults'
    ArtifactName: 'TestReports'
```

### GitHub Actions

```yaml
- name: Run Tests
  run: dotnet test --configuration Release

- name: Upload Test Reports
  uses: actions/upload-artifact@v3
  if: always()
  with:
    name: test-reports
    path: '**/TestResults/**/*.html'
```

---

## Framework Integration Points

### Using Framework Extension Methods with Assertions

The framework provides 149+ extension methods for `IApp`. Here's how to combine them with assertions:

#### Text Input with Verification
```csharp
[Test]
public void Test_TextInput()
{
    // Framework methods: EnterText, ClearText
    App.EnterText("email_field", "test@example.com");
    
    var emailElement = App.FindElement(AppiumQuery.ById("email_field"));
    var enteredText = emailElement.GetText();
    
    App.AssertAreEqual("test@example.com", enteredText, 
        "Email should be correctly entered");
}
```

#### Gestures with Verification
```csharp
[Test]
public void Test_SwipeGesture()
{
    // Framework methods: SwipeRightToLeft, SwipeLeftToRight
    App.SwipeRightToLeft(swipePercentage: 0.8);
    
    // Wait for next page
    App.WaitForElement("page_2");
    
    App.AssertIsTrue(App.DoesElementExist("page_2"), 
        "Should navigate to next page after swipe");
}
```

#### Scrolling with Verification
```csharp
[Test]
public void Test_ScrollingActions()
{
    // Framework methods: ScrollDown, ScrollUp, ScrollUntilVisible
    App.ScrollDown("scrollable_container");
    
    // Wait for element to appear
    App.WaitForElement("bottom_element", timeout: TimeSpan.FromSeconds(5));
    
    var bottomElement = App.FindElement(AppiumQuery.ById("bottom_element"));
    App.AssertIsNotNull(bottomElement, "Element should be visible after scrolling");
    App.AssertIsTrue(bottomElement.IsDisplayed(), "Element should be displayed");
}
```

#### Device Actions with Verification
```csharp
[Test]
public void Test_DeviceActions()
{
    // Framework methods: Back, PressEnter, DismissKeyboard
    App.EnterText("search_field", "test query");
    App.PressEnter();
    
    // Wait for search results
    App.WaitForElement("search_results");
    
    var resultsElement = App.FindElement(AppiumQuery.ById("search_results"));
    App.AssertIsNotNull(resultsElement, "Search results should be displayed");
}
```

### Query System Integration

```csharp
[Test]
public void Test_AdvancedQueries()
{
    // Using AppiumQuery for complex element location
    var buttonQuery = AppiumQuery.ByClass("button")
        .ById("submit_button")
        .ByAccessibilityId("Submit Form");
    
    App.WaitForElement("submit_button");
    
    var button = App.FindElement(buttonQuery);
    App.AssertIsNotNull(button, "Submit button should be found with complex query");
    
    // Use with multiple elements
    var listItemQuery = AppiumQuery.ByClass("list_item");
    var items = App.FindElements(listItemQuery);
    
    App.AssertGreaterThan(items.Count, 0, "List should contain items");
}
```

### Visual Testing Integration

```csharp
using Syncfusion.UITestHelpers.Screenshot;

[TestFixture(TestDevice.Android)]
public class VisualTests : ScreenshotHelperBase
{
    public VisualTests(TestDevice testDevice) : base(testDevice) { }
    
    public override IConfig GetTestConfig()
    {
        var config = new Config();
        config.AppPath = "path/to/app.apk";
        config.ServerUrl = "http://localhost:4723";
        return config;
    }

    [SetUp]
    public void TestSetup()
    {
        AssertLogger.StartTestCase(
            TestContext.CurrentContext.Test.MethodName,
            GetType().Name
        );
    }

    [TearDown]
    public void TestTeardown()
    {
        var result = TestContext.CurrentContext.Result;
        AssertLogger.EndTestCase(
            TestContext.CurrentContext.Test.MethodName,
            GetType().Name,
            result.Outcome.Status.ToString(),
            result.Message,
            result.Duration.TotalSeconds
        );
    }

    [Test]
    public void Test_VisualRegression()
    {
        // Navigate to page
        App.WaitForElement("home_page");
        
        // Framework screenshot method
        VerifyScreenshot("home_page_baseline");
        
        // Combine with assertions
        App.AssertIsTrue(App.DoesElementExist("home_page"), 
            "Home page should be displayed for screenshot comparison");
    }
    
    [OneTimeTearDown]
    public void Cleanup()
    {
        var reportFolder = Path.Combine(
            Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) ?? "",
            "TestResults"
        );
        
        Directory.CreateDirectory(reportFolder);
        
        var assertReportPath = Path.Combine(reportFolder, "AssertReport.html");
        AssertReportBridge.GenerateAssertReport(assertReportPath);
        
        Console.WriteLine($"✓ Assert Report: {assertReportPath}");
    }
}
```

---

## Additional Resources

- [AppiumAutomation.md](../doc/AppiumAutomation.md) - Complete framework documentation
- [AssertHelperExtensions.cs](./AssertHelperExtensions.cs) - Source code for assert methods
- [AssertLogger.cs](./AssertLogger.cs) - Logging implementation
- [AssertReportBridge.cs](./AssertReportBridge.cs) - Report generation
- [README.md](./README.md) - Complete library documentation
- [ExampleAssertTest.cs](./ExampleAssertTest.cs) - Usage examples

### Framework Extension Methods Reference

The framework provides 165+ extension methods:
- **149+ IApp methods**: Element interaction, gestures, scrolling, device controls, waits
- **15+ IUIElement methods**: Click, tap, text operations, attribute queries
- See [AppiumAutomation.md](../doc/AppiumAutomation.md) for complete API reference

---

## Support

For issues or questions:
1. Check the [README.md](./README.md) for common solutions
2. Review [AppiumAutomation.md](../doc/AppiumAutomation.md) for framework details
3. Review example tests in [ExampleAssertTest.cs](./ExampleAssertTest.cs)
4. Contact Syncfusion support

---

**Version**: 1.0.6  
**Last Updated**: December 2025  
**Copyright**: © Syncfusion Inc 2024
