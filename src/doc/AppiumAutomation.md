# Appium Framework Documentation

## Overview

The **Appium Framework** is structured to provide a comprehensive solution for mobile application automation across multiple platforms (Android, iOS, Windows, and Mac) using Appium and NUnit. The framework is modular, allowing for easy integration and scalability.

### Framework Structure

The framework consists of four main library modules:

**Core Libraries**
- **Syncfusion.UITestHelpers.Core**: The foundational library containing core interfaces and utilities:
  - `IApp`, `IConfig`, `IUIElement` interfaces
  - `TestDevice` enumeration for platform identification
  - `ApplicationState` for app lifecycle management
  - Core configuration and command execution infrastructure

- **Syncfusion.UITestHelpers.Appium**: The main Appium integration library providing:
  - Platform-specific app implementations (`AppiumAndroidApp`, `AppiumIOSApp`, `AppiumWindowsApp`, `AppiumCatalystApp`)
  - Comprehensive helper extension methods (149+ methods for `IApp`, 15+ for `IUIElement`)
  - Action command groups for touch, mouse, text input, device controls, and more
  - Appium driver management and element interaction utilities

- **Syncfusion.UITestHelpers.NUnit**: NUnit integration providing:
  - `UITestBase` - Base class for test fixtures with setup/teardown automation
  - `UITestContextBase` - Context management for test execution
  - `UITestContextSetupFixture` - Framework initialization and configuration
  - `UITestExtendReport` - Advanced test reporting with HTML output and metrics
  - Automated test result aggregation and device diagnostic collection

- **Syncfusion.UITestHelpers.Screenshot**: Visual testing capabilities including:
  - `ScreenshotHelperBase` - Platform-specific screenshot capture
  - Visual regression testing with difference detection
  - Image comparison and validation utilities
  - Support for expected vs actual image workflows

### Test Project Structure
Test projects should follow this recommended structure:
- **Test Classes**: Inherit from `UITestBase` or `ScreenshotHelperBase`
- **Configuration**: Implement `UITestContextSetupFixture` for framework setup
- **Platform Support**: Use `TestDevice` enum for Android, iOS, Windows, and Mac platforms
- **Visual Testing**: Integrate screenshot helpers for UI validation
- **Reporting**: Leverage built-in HTML reporting with test metrics and device diagnostics

## Installation

You can install the Syncfusion UITest Helpers NuGet package using the following command:

```bash
Install-Package Syncfusion.UITestHelpers
```

## Element Query System

The framework provides a powerful query system through `AppiumQuery` and `AppiumQueryable` classes for flexible element selection. This system supports multiple locator strategies and query chaining.

### Query Types & Syntax

#### Basic Query Creation
```csharp
using Syncfusion.UITestHelpers.Appium;

// Static factory methods
var byIdQuery = AppiumQuery.ById("loginButton");
var byAccessibilityQuery = AppiumQuery.ByAccessibilityId("loginButton");
var byNameQuery = AppiumQuery.ByName("Login");
var byClassQuery = AppiumQuery.ByClass("button");
var byXPathQuery = AppiumQuery.ByXPath("//button[@text='Login']");

// Using elements with queries
App.Tap(byIdQuery);
App.FindElement(byAccessibilityQuery);
```

#### Supported Query Types

| Query Type | Method | Description | Example |
|------------|--------|-------------|---------|
| **ID** | `AppiumQuery.ById(string)` | Find by resource ID (Android) or accessibility identifier (iOS) | `AppiumQuery.ById("com.app:id/loginBtn")` |
| **Accessibility ID** | `AppiumQuery.ByAccessibilityId(string)` | Find by accessibility identifier | `AppiumQuery.ByAccessibilityId("loginButton")` |
| **Name** | `AppiumQuery.ByName(string)` | Find by element name or text | `AppiumQuery.ByName("Login")` |
| **Class** | `AppiumQuery.ByClass(string)` | Find by element class name | `AppiumQuery.ByClass("android.widget.Button")` |
| **XPath** | `AppiumQuery.ByXPath(string)` | Find using XPath expressions | `AppiumQuery.ByXPath("//button[contains(@text,'Login')]")` |

#### Query Chaining & Composition
```csharp
// Chain multiple query criteria with '&' separator
var complexQuery = AppiumQuery.ByClass("ListView")
    .ById("usersList")
    .ByAccessibilityId("activeUsers");

// Manual query string construction
var customQuery = new AppiumQuery("class=ListView&id=usersList");

// Find specific elements within parent containers
var listItem = AppiumQuery.ByClass("ListViewItem")
    .ByAccessibilityId("user_john_doe");
```

### AppiumQueryable Usage

The `AppiumQueryable` class provides collection-based element finding:

```csharp
// Access through App.Query property (if available) or create directly
var queryable = new AppiumQueryable(appiumApp);

// Find multiple elements
IReadOnlyCollection<IUIElement> buttons = queryable.ByClass("button");
IReadOnlyCollection<IUIElement> textFields = queryable.ByAccessibilityId("inputField");

// Iterate through collections
foreach (var button in buttons)
{
    if (button.IsEnabled())
    {
        button.Tap();
        break;
    }
}
```

### Platform-Specific Query Considerations

#### Android Query Examples
```csharp
// Resource ID (most reliable for Android)
var androidButton = AppiumQuery.ById("com.yourapp:id/submitButton");

// Class name with Android-specific classes
var androidEditText = AppiumQuery.ByClass("android.widget.EditText");

// XPath with Android attributes
var androidXPath = AppiumQuery.ByXPath("//android.widget.Button[@resource-id='loginBtn']");

// Content description (accessibility)
var androidAccessibility = AppiumQuery.ByAccessibilityId("Login Button");
```

#### iOS Query Examples
```csharp
// Accessibility identifier (primary for iOS)
var iosButton = AppiumQuery.ByAccessibilityId("loginButton");

// XPath with iOS attributes
var iosXPath = AppiumQuery.ByXPath("//UIAButton[@name='Login']");

// Class name with iOS-specific classes
var iosClass = AppiumQuery.ByClass("UIAButton");

// Name/label text
var iosName = AppiumQuery.ByName("Login");
```

#### Windows Query Examples
```csharp
// AutomationId (Windows equivalent of accessibility ID)
var winButton = AppiumQuery.ByAccessibilityId("LoginButton");

// Class name for Windows controls
var winClass = AppiumQuery.ByClass("Button");

// XPath for Windows elements
var winXPath = AppiumQuery.ByXPath("//Button[@AutomationId='LoginButton']");
```

### Advanced Query Patterns

#### Conditional Element Selection
```csharp
// Find all buttons and select the enabled one
var allButtons = queryable.ByClass("button");
var enabledButton = allButtons.FirstOrDefault(b => b.IsEnabled());
enabledButton?.Tap();

// Find elements with specific text content
var searchResults = queryable.ByClass("ListItem");
var specificResult = searchResults.FirstOrDefault(item => 
    item.GetText()?.Contains("Expected Result") == true);
```

#### Dynamic Query Construction
```csharp
public IUIElement FindButtonByText(string buttonText)
{
    // Try different strategies
    var strategies = new[]
    {
        AppiumQuery.ByAccessibilityId(buttonText),
        AppiumQuery.ByName(buttonText),
        AppiumQuery.ByXPath($"//button[contains(@text,'{buttonText}')]"),
        AppiumQuery.ByXPath($"//*[@content-desc='{buttonText}']")
    };

    foreach (var strategy in strategies)
    {
        var element = strategy.FindElement(appiumApp);
        if (element != null && element.IsDisplayed())
            return element;
    }

    throw new Exception($"Button with text '{buttonText}' not found");
}
```

#### Nested Element Queries
```csharp
// Find elements within specific containers
var parentContainer = AppiumQuery.ByAccessibilityId("userProfileContainer");
var parentElement = App.FindElement(parentContainer);

// Query within the parent element context
var nestedQuery = AppiumQuery.ByClass("button");
var nestedElements = nestedQuery.FindElements(parentElement, appiumApp);

// Alternative: Use XPath for precise nested selection
var nestedXPath = AppiumQuery.ByXPath(
    "//[@accessibilityId='userProfileContainer']//button[@text='Edit']");
```

### Query Performance Tips

1. **Prefer ID-based queries**: Most efficient for element location
2. **Avoid complex XPath**: Simple XPath expressions perform better
3. **Use accessibility identifiers**: Cross-platform and reliable
4. **Cache query objects**: Reuse query instances for repeated operations
5. **Limit query scope**: Use parent containers to narrow search scope

```csharp
// Efficient: Cache commonly used queries
private static readonly AppiumQuery LoginButton = AppiumQuery.ByAccessibilityId("loginButton");
private static readonly AppiumQuery UserNameField = AppiumQuery.ById("usernameInput");

[Test]
public void LoginTest()
{
    App.EnterText(UserNameField, "testuser");
    App.Tap(LoginButton);
}
```

## Usage

### Framework Setup Example

To create a test project, you need to set up the framework infrastructure:

#### 1. Setup Fixture (Required)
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
        config.SetProperty("AppId", "com.yourapp.package");
        config.SetProperty("AppPath", "/path/to/your/app");
        config.SetProperty("TestDevice", TestDevice.Android); // or iOS, Windows, Mac
        return config;
    }

    public override void Initialize()
    {
        // Custom initialization logic
    }
}
```

#### 2. Test Class Example
```csharp
using NUnit.Framework;
using Syncfusion.UITestHelpers.Appium;
using Syncfusion.UITestHelpers.Core;
using Syncfusion.UITestHelpers.NUnit;

[TestFixture(TestDevice.Android)]
[TestFixture(TestDevice.iOS)]
public class YourAppTests : UITestBase
{
    public YourAppTests(TestDevice testDevice) : base(testDevice)
    {
    }

    public override IConfig GetTestConfig()
    {
        var config = new Config();
        config.SetProperty("AppId", "com.yourapp.package");
        config.SetProperty("AppPath", "/path/to/your/app");
        config.SetProperty("TestDevice", Device);
        return config;
    }

    [Test]
    public void SampleTest()
    {
        // App is automatically initialized and available
        
        // Using string-based element finding (simple approach)
        App.Tap("loginButton");
        App.EnterText("usernameField", "testuser");
        
        // Using query-based element finding (more robust)
        var passwordQuery = AppiumQuery.ByAccessibilityId("passwordField");
        var submitQuery = AppiumQuery.ByAccessibilityId("submitButton");
        
        App.EnterText(passwordQuery, "password");
        App.Tap(submitQuery);
        
        // Verify login success with query
        var welcomeMessage = AppiumQuery.ByXPath("//*[contains(@text,'Welcome')]");
        App.WaitForElement(welcomeMessage);
    }
}



// Appium API helper extension methods
### Appium Helper Extension Methods

The framework provides 165+ extension methods for comprehensive mobile app automation. Methods are organized by functionality:

#### IApp Extension Methods (149+ methods)

**Element Interaction**
| Method Name | Parameters | Description |
|-------------|------------|-------------|
| Tap | (this IApp app, string element) | Tap an element by accessibility ID |
| Tap | (this IApp app, IQuery query) | Tap an element using query |
| Click | (this IApp app, string element) | Click an element (desktop/mouse) |
| Click | (this IApp app, IQuery query) | Click an element using query |
| RightClick | (this IApp app, string element) | Right-click an element |
| PressDown | (this IApp app, string element) | Press and hold an element |
| TapByText | (this IApp app, string text) | Tap element by visible text |
| TapCoordinates | (this IApp app, float x, float y) | Tap at specific coordinates |
| ClickCoordinates | (this IApp app, float x, float y) | Click at specific coordinates |

**Text Input & Keyboard**
| Method Name | Parameters | Description |
|-------------|------------|-------------|
| EnterText | (this IApp app, string element, string text) | Enter text into element |
| EnterTextiOS | (this IApp app, string element, string text) | iOS-specific text entry |
| EnterTextSyncfusion | (this IApp app, string element, string text) | Text entry by visible text |
| EnterTextIntoCustomField | (this IApp app, string accessibilityId, string value) | Enter text in custom fields |
| ClearText | (this IApp app, string element) | Clear text from element |
| ClearTextIntoCustomField | (this IApp app, string accessibilityId) | Clear custom field text |
| DismissKeyboard | (this IApp app) | Hide keyboard |
| SendKeys | (this IApp app, int keyCode, int metastate = 0) | Send key codes |

**Gestures & Touch Actions**
| Method Name | Parameters | Description |
|-------------|------------|-------------|
| DoubleTap | (this IApp app, string element) | Double tap element |
| DoubleTapCoordinates | (this IApp app, float x, float y) | Double tap coordinates |
| LongPress | (this IApp app, string element) | Long press element |
| TouchAndHold | (this IApp app, string element) | Touch and hold element |
| TouchAndHoldCoordinates | (this IApp app, float x, float y) | Touch and hold coordinates |
| DragAndDrop | (this IApp app, string dragSource, string dragTarget) | Drag from source to target |
| DragCoordinates | (this IApp app, float fromX, float fromY, float toX, float toY) | Drag between coordinates |
| Pan | (this IApp app, float fromX, float fromY, float toX, float toY) | Pan gesture |

**Scrolling & Swiping**
| Method Name | Parameters | Description |
|-------------|------------|-------------|
| SwipeLeftToRight | (this IApp app, double swipePercentage = 0.67, int swipeSpeed = 500, bool withInertia = true) | Swipe left to right |
| SwipeRightToLeft | (this IApp app, double swipePercentage = 0.67, int swipeSpeed = 500, bool withInertia = true) | Swipe right to left |
| ScrollDown | (this IApp app, string marked, ScrollStrategy strategy = ScrollStrategy.Auto, ...) | Scroll down in element |
| ScrollUp | (this IApp app, string marked, ScrollStrategy strategy = ScrollStrategy.Auto, ...) | Scroll up in element |
| ScrollLeft | (this IApp app, string marked, ScrollStrategy strategy = ScrollStrategy.Auto, ...) | Scroll left in element |
| ScrollRight | (this IApp app, string marked, ScrollStrategy strategy = ScrollStrategy.Auto, ...) | Scroll right in element |
| ScrollUntilVisible | (this IApp app, string elementToFind, string scrollingElement, ...) | Scroll until element visible |

**Pinch & Zoom**
| Method Name | Parameters | Description |
|-------------|------------|-------------|
| PinchToZoomIn | (this IApp app, string element, TimeSpan? duration = null) | Pinch to zoom in |
| PinchToZoomInCoordinates | (this IApp app, float x, float y, TimeSpan? duration = null) | Pinch zoom at coordinates |
| PinchToZoomOut | (this IApp app, string element, TimeSpan? duration = null) | Pinch to zoom out |
| PinchToZoomOutCoordinates | (this IApp app, float x, float y, TimeSpan? duration = null) | Pinch zoom out at coordinates |

**App Lifecycle**
| Method Name | Parameters | Description |
|-------------|------------|-------------|
| LaunchApp | (this IApp app) | Launch/start the app |
| BackgroundApp | (this IApp app) | Send app to background |
| ForegroundApp | (this IApp app) | Bring app to foreground |
| ResetApp | (this IApp app) | Reset app state |
| CloseApp | (this IApp app) | Close/terminate app |
| Back | (this IApp app) | Navigate back |
| Refresh | (this IApp app) | Refresh current view |

**Device Controls**
| Method Name | Parameters | Description |
|-------------|------------|-------------|
| PressVolumeUp | (this IApp app) | Press volume up button |
| PressVolumeDown | (this IApp app) | Press volume down button |
| PressEnter | (this IApp app) | Press enter key |
| Lock | (this IApp app) | Lock device |
| Unlock | (this IApp app, string unlockType = "", string unlockKey = "") | Unlock device |
| Shake | (this IApp app) | Shake device |

**Device Settings (Android)**
| Method Name | Parameters | Description |
|-------------|------------|-------------|
| ToggleAirplaneMode | (this IApp app) | Toggle airplane mode |
| ToggleWifi | (this IApp app) | Toggle WiFi |
| ToggleData | (this IApp app) | Toggle mobile data |
| ToggleSystemAnimations | (this IApp app, bool enableSystemAnimations) | Toggle system animations |

**Screen & Recording**
| Method Name | Parameters | Description |
|-------------|------------|-------------|
| StartRecordingScreen | (this IApp app) | Start screen recording |
| StopRecordingScreen | (this IApp app) | Stop screen recording |
| EnterFullScreen | (this IApp app) | Enter fullscreen mode |
| ExitFullScreen | (this IApp app) | Exit fullscreen mode |
| SetOrientationLandscape | (this IApp app) | Set landscape orientation |
| SetOrientationPortrait | (this IApp app) | Set portrait orientation |

**Alerts & Dialogs**
| Method Name | Parameters | Description |
|-------------|------------|-------------|
| GetAlert | (this IApp app) | Get current alert |
| GetAlerts | (this IApp app) | Get all alerts |
| TapDisplayAlertButton | (this IApp app, string text, int buttonIndex = 0) | Tap alert button |

**Wait Operations**
| Method Name | Parameters | Description |
|-------------|------------|-------------|
| WaitForElement | (this IApp app, string marked, string timeoutMessage = "...", TimeSpan? timeout = null, ...) | Wait for element to appear |
| WaitForNoElement | (this IApp app, string marked, string timeoutMessage = "...", TimeSpan? timeout = null, ...) | Wait for element to disappear |
| WaitForTextToBePresentInElement | (this IApp app, string automationId, string text, TimeSpan? timeout = null) | Wait for text in element |

**Theme & Visual**
| Method Name | Parameters | Description |
|-------------|------------|-------------|
| SetLightTheme | (this IApp app) | Set light theme |
| SetDarkTheme | (this IApp app) | Set dark theme |

**Utility & Debug**
| Method Name | Parameters | Description |
|-------------|------------|-------------|
| PrintTree | (this IApp app) | Print UI element tree |
| GetNativePageSource | (this IApp app) | Get page source XML |
| DoesElementExist | (this IApp app, string automationId) | Check if element exists |

**Custom Coordinates**
| Method Name | Parameters | Description |
|-------------|------------|-------------|
| AddPoint | (this IApp app, string name, float x, float y) | Add named coordinate point |
| TapByPointer | (this IApp app, string pointerName) | Tap by named point |
| PrintAllPoints | (this IApp app) | Print all named points |

#### IUIElement Extension Methods (15+ methods)

| Method Name | Parameters | Description |
|-------------|------------|-------------|
| Click | (this IUIElement element) | Click the element |
| Tap | (this IUIElement element) | Tap the element |
| SendKeys | (this IUIElement element, string text) | Send text to element |
| Clear | (this IUIElement element) | Clear element content |
| TapWithDelay | (this IUIElement element, int delayInMilliseconds = 500) | Tap with delay |
| GetText | (this IUIElement element) | Get element text |
| ReadText | (this IUIElement element) | Read element text |
| GetAttribute<T> | (this IUIElement element, string attributeName) | Get element attribute |
| GetRect | (this IUIElement element) | Get element rectangle |
| IsSelected | (this IUIElement element) | Check if selected |
| IsDisplayed | (this IUIElement element) | Check if displayed |
| IsEnabled | (this IUIElement element) | Check if enabled |
| DismissAlert | (this IUIElement alertElement) | Dismiss alert |
| GetAlertButtons | (this IUIElement alertElement) | Get alert buttons |
| GetAlertText | (this IUIElement alertElement) | Get alert text |

#### IConfig Extension Methods (1 method)

| Method Name | Parameters | Description |
|-------------|------------|-------------|
| SetTestConfigurationArg | (this IConfig config, string key, string value) | Set test configuration argument |
```

### NUnit Test Examples

#### Basic Test Class Structure

```csharp
using NUnit.Framework;
using Syncfusion.UITestHelpers.Appium;
using Syncfusion.UITestHelpers.Core;
using Syncfusion.UITestHelpers.NUnit;

[TestFixture(TestDevice.Android)]
[TestFixture(TestDevice.iOS)]
public class AutoCompleteTests : UITestBase
{
    public AutoCompleteTests(TestDevice testDevice) : base(testDevice)
    {
    }

    public override IConfig GetTestConfig()
    {
        var config = new Config();
        config.SetProperty("AppId", "com.syncfusion.sampleapp");
        config.SetProperty("AppPath", "/path/to/your/app");
        config.SetProperty("TestDevice", Device);
        return config;
    }

    [Test]
    [Category("AutoComplete")]
    [Description("Verify SelectionChanging event is triggered before SelectionChanged")]
    public void MAUI_SfAutoComplete_SelectionEventOrder()
    {
        // Navigate to AutoComplete sample
        App.OpenSample("AutoComplete", "SfAutoComplete");
        
        // Define queries for better element reliability
        var autoCompleteQuery = AppiumQuery.ByAccessibilityId("autoCompleteField");
        var suggestionListQuery = AppiumQuery.ByAccessibilityId("suggestionList");
        
        // Enter text to trigger autocomplete
        App.EnterText(autoCompleteQuery, "S");
        
        // Platform-specific selection logic using queries
        if (Device == TestDevice.Android)
        {
            App.WaitForElement(suggestionListQuery);
            
            // Use XPath to find specific suggestion item
            var suggestionQuery = AppiumQuery.ByXPath("//android.widget.TextView[contains(@text,'Syncfusion')]");
            App.Tap(suggestionQuery);
        }
        else if (Device == TestDevice.iOS)
        {
            App.WaitForElement(suggestionListQuery);
            
            // iOS-specific suggestion selection
            var iosSuggestionQuery = AppiumQuery.ByAccessibilityId("Syncfusion_suggestion");
            App.Tap(iosSuggestionQuery);
        }
        
        // Verify selection completed using query
        App.WaitForTextToBePresentInElement("autoCompleteField", "Syncfusion");
        
        // Assert using query-based element checking
        var selectedItemQuery = AppiumQuery.ByAccessibilityId("selectedItem");
        var selectedElement = App.FindElement(selectedItemQuery);
        Assert.IsNotNull(selectedElement, "Selected item should be present");
        Assert.IsTrue(selectedElement.IsDisplayed(), "Selected item should be visible");
    }

    [Test]
    [Category("AutoComplete")]
    [Description("Test autocomplete filtering functionality")]
    public void MAUI_SfAutoComplete_FilteringTest()
    {
        App.OpenSample("AutoComplete");
        
        // Test filtering
        App.EnterText("searchField", "Sy");
        App.WaitForElement("filteredResults");
        
        // Verify filtered results
        var results = App.FindElements("suggestionItem");
        Assert.Greater(results.Count, 0, "Filtered results should be available");
        
        // Clear and test again
        App.ClearText("searchField");
        App.EnterText("searchField", "XYZ");
        App.WaitForNoElement("suggestionItem");
    }
}
```

#### Visual Testing with Screenshots

```csharp
using NUnit.Framework;
using Syncfusion.UITestHelpers.Screenshot;
using Syncfusion.UITestHelpers.Core;

[TestFixture(TestDevice.Android)]
[TestFixture(TestDevice.iOS)]
public class VisualTests : ScreenshotHelperBase
{
    public VisualTests(TestDevice testDevice) : base(testDevice)
    {
    }

    [Test]
    [Category("Visual")]
    public void MAUI_Button_VisualState()
    {
        App.OpenSample("Button");
        
        // Take baseline screenshot
        TakeAndCompareScreenshot("Button_Default_State");
        
        // Test hover state
        App.TouchAndHold("primaryButton");
        TakeAndCompareScreenshot("Button_Pressed_State");
        
        // Test disabled state
        App.Tap("disableButton");
        TakeAndCompareScreenshot("Button_Disabled_State");
    }
}
```

#### Advanced Test Features

```csharp
[TestFixture(TestDevice.Android)]
public class AdvancedTests : UITestBase
{
    public AdvancedTests(TestDevice testDevice) : base(testDevice) { }

    public override IConfig GetTestConfig()
    {
        var config = new Config();
        config.SetProperty("AppId", "com.syncfusion.sampleapp");
        config.SetTestConfigurationArg("enableLogs", "true");
        config.SetTestConfigurationArg("screenshotOnFailure", "true");
        return config;
    }

    [Test]
    [Category("Performance")]
    [Timeout(30000)] // 30 second timeout
    public void Performance_AppLaunchTime()
    {
        var startTime = DateTime.Now;
        App.LaunchApp();
        App.WaitForElement("mainScreen");
        var endTime = DateTime.Now;
        
        var launchTime = (endTime - startTime).TotalSeconds;
        Assert.Less(launchTime, 5.0, "App should launch within 5 seconds");
    }

    [Test]
    [Category("Device")]
    public void Device_OrientationChange()
    {
        App.SetOrientationLandscape();
        App.WaitForElement("landscapeLayout");
        
        App.SetOrientationPortrait();
        App.WaitForElement("portraitLayout");
        
        Assert.AreEqual(OpenQA.Selenium.ScreenOrientation.Portrait, App.GetOrientation());
    }

    [Test]
    [Category("Gestures")]
    public void Gestures_PinchZoom()
    {
        App.OpenSample("ImageViewer");
        
        // Test pinch to zoom in
        App.PinchToZoomIn("imageView", TimeSpan.FromSeconds(2));
        
        // Verify zoom level changed
        var zoomLevel = App.FindElement("zoomIndicator").GetText();
        Assert.AreNotEqual("100%", zoomLevel);
        
        // Test pinch to zoom out
        App.PinchToZoomOut("imageView");
    }

    [TearDown]
    public void TestCleanup()
    {
        // Custom cleanup if test fails
        if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
        {
            // Capture additional diagnostic info
            var pageSource = App.GetNativePageSource();
            TestContext.WriteLine($"Page source at failure: {pageSource}");
        }
    }
}
```

### Advanced Query Scenarios

#### Complex List Interactions
```csharp
[Test]
public void ListView_ComplexSelection()
{
    // Find ListView container
    var listViewQuery = AppiumQuery.ByAccessibilityId("usersList");
    
    // Get all list items using queryable
    var queryable = new AppiumQueryable(App as AppiumApp);
    var listItems = queryable.ByClass("ListViewItem");
    
    // Find specific user by text content
    var targetUser = listItems.FirstOrDefault(item => 
        item.GetText()?.Contains("John Doe") == true);
    
    if (targetUser != null)
    {
        // Long press to show context menu
        targetUser.TouchAndHold();
        
        // Select delete option from context menu
        var deleteQuery = AppiumQuery.ByXPath("//MenuItem[@text='Delete']");
        App.Tap(deleteQuery);
        
        // Confirm deletion
        var confirmQuery = AppiumQuery.ByAccessibilityId("confirmDelete");
        App.Tap(confirmQuery);
    }
}
```

#### Dynamic Form Handling
```csharp
[Test]
public void DynamicForm_Filling()
{
    var formData = new Dictionary<string, string>
    {
        {"firstName", "John"},
        {"lastName", "Doe"},
        {"email", "john.doe@example.com"},
        {"phone", "+1234567890"}
    };
    
    foreach (var field in formData)
    {
        // Try multiple query strategies for each field
        var fieldQueries = new[]
        {
            AppiumQuery.ByAccessibilityId(field.Key),
            AppiumQuery.ById($"input_{field.Key}"),
            AppiumQuery.ByXPath($"//*[@placeholder='{field.Key}']"),
            AppiumQuery.ByXPath($"//input[contains(@name,'{field.Key}')]")
        };
        
        IUIElement foundField = null;
        foreach (var query in fieldQueries)
        {
            try
            {
                foundField = App.FindElement(query);
                if (foundField?.IsDisplayed() == true)
                    break;
            }
            catch
            {
                // Continue to next strategy
            }
        }
        
        if (foundField != null)
        {
            foundField.Clear();
            foundField.SendKeys(field.Value);
        }
        else
        {
            Assert.Fail($"Could not find field: {field.Key}");
        }
    }
}
```

#### Multi-Platform Element Detection
```csharp
private IUIElement FindPlatformElement(string elementId)
{
    var platformQueries = Device switch
    {
        TestDevice.Android => new[]
        {
            AppiumQuery.ById($"com.yourapp:id/{elementId}"),
            AppiumQuery.ByXPath($"//android.widget.*[@resource-id='{elementId}']"),
            AppiumQuery.ByAccessibilityId(elementId)
        },
        TestDevice.iOS => new[]
        {
            AppiumQuery.ByAccessibilityId(elementId),
            AppiumQuery.ByName(elementId),
            AppiumQuery.ByXPath($"//XCUIElementType*[@identifier='{elementId}']")
        },
        TestDevice.Windows => new[]
        {
            AppiumQuery.ByAccessibilityId(elementId),
            AppiumQuery.ByName(elementId),
            AppiumQuery.ByXPath($"//*[@AutomationId='{elementId}']")
        },
        _ => new[] { AppiumQuery.ByAccessibilityId(elementId) }
    };
    
    foreach (var query in platformQueries)
    {
        try
        {
            var element = App.FindElement(query);
            if (element?.IsDisplayed() == true)
                return element;
        }
        catch
        {
            // Continue to next query
        }
    }
    
    throw new Exception($"Element '{elementId}' not found on {Device}");
}
```

#### Table/Grid Navigation
```csharp
[Test]
public void DataGrid_Navigation()
{
    // Find data grid
    var gridQuery = AppiumQuery.ByAccessibilityId("dataGrid");
    var grid = App.FindElement(gridQuery);
    
    // Navigate to specific cell using XPath
    var cellQuery = AppiumQuery.ByXPath(
        "//DataGrid//Row[@index='2']//Cell[@column='Name']");
    
    var targetCell = App.FindElement(cellQuery);
    targetCell.Tap();
    
    // Edit cell content
    targetCell.Clear();
    targetCell.SendKeys("Updated Value");
    
    // Save changes
    var saveQuery = AppiumQuery.ByAccessibilityId("saveButton");
    App.Tap(saveQuery);
    
    // Verify update
    var updatedCell = App.FindElement(cellQuery);
    Assert.AreEqual("Updated Value", updatedCell.GetText());
}
```

#### Error Handling with Queries
```csharp
public bool TryFindAndTap(AppiumQuery query, TimeSpan timeout = default)
{
    if (timeout == default)
        timeout = TimeSpan.FromSeconds(10);
    
    var endTime = DateTime.Now.Add(timeout);
    
    while (DateTime.Now < endTime)
    {
        try
        {
            var element = App.FindElement(query);
            if (element?.IsDisplayed() == true && element.IsEnabled())
            {
                element.Tap();
                return true;
            }
        }
        catch (Exception ex)
        {
            TestContext.WriteLine($"Query attempt failed: {ex.Message}");
        }
        
        Thread.Sleep(500);
    }
    
    return false;
}

[Test]
public void RobustElementInteraction()
{
    var submitQuery = AppiumQuery.ByAccessibilityId("submitButton");
    
    if (!TryFindAndTap(submitQuery, TimeSpan.FromSeconds(15)))
    {
        // Fallback strategy
        var alternativeQuery = AppiumQuery.ByXPath("//button[contains(@text,'Submit')]");
        
        if (!TryFindAndTap(alternativeQuery))
        {
            Assert.Fail("Could not find submit button using any strategy");
        }
    }
}
```

## Visual Testing & Screenshots

The framework includes comprehensive visual testing capabilities through the `ScreenshotHelperBase` class:

### Screenshot Helper Setup

```csharp
using Syncfusion.UITestHelpers.Screenshot;

[TestFixture(TestDevice.Android)]
public class VisualRegressionTests : ScreenshotHelperBase
{
    public VisualRegressionTests(TestDevice testDevice) : base(testDevice) { }

    [Test]
    public void Component_VisualValidation()
    {
        App.OpenSample("ComponentName");
        
        // Capture and compare with baseline
        TakeAndCompareScreenshot("ComponentName_DefaultState");
        
        // Test state changes
        App.Tap("toggleButton");
        TakeAndCompareScreenshot("ComponentName_AlternateState");
    }
}
```

### Key Visual Testing Features
- **Automatic baseline management**: Expected images are stored and managed automatically
- **Difference detection**: Pixel-level comparison with highlighted differences
- **Platform-specific baselines**: Separate expected images for each platform
- **HTML reporting**: Visual diff reports with side-by-side comparisons
- **Configurable tolerance**: Adjustable sensitivity for image comparison

## Test Configuration & Best Practices

### Project Structure Recommendations

```
YourTestProject/
├── Tests/
│   ├── Functional/           # Feature-based functional tests
│   ├── Visual/              # Screenshot-based visual tests
│   ├── Performance/         # Performance and load tests
│   └── Integration/         # Cross-component integration tests
├── Setup/
│   ├── TestSetupFixture.cs  # Framework initialization
│   └── TestConfig.cs        # Configuration management
├── Helpers/
│   ├── CustomHelpers.cs     # Project-specific helper methods
│   └── TestData.cs          # Test data management
└── Images/                  # Visual testing baseline images
    ├── Android/
    ├── iOS/
    └── Windows/
```

### Configuration Best Practices

```csharp
public override IConfig GetTestConfig()
{
    var config = new Config();
    
    // Required settings
    config.SetProperty("AppId", GetAppId());
    config.SetProperty("AppPath", GetAppPath());
    config.SetProperty("TestDevice", Device);
    
    // Optional Appium capabilities
    config.SetProperty("PlatformVersion", GetPlatformVersion());
    config.SetProperty("DeviceName", GetDeviceName());
    config.SetProperty("AutomationName", "UiAutomator2"); // Android
    
    // Test-specific settings
    config.SetTestConfigurationArg("implicitWait", "10");
    config.SetTestConfigurationArg("screenshotOnFailure", "true");
    config.SetTestConfigurationArg("enablePerformanceLogs", "true");
    
    return config;
}
```

### Query System Best Practices

#### 1. Query Strategy Hierarchy
```csharp
// Recommended order of query strategies (most to least reliable):
public static class QueryStrategies
{
    public static AppiumQuery[] GetFallbackQueries(string elementId, TestDevice device)
    {
        return device switch
        {
            TestDevice.Android => new[]
            {
                AppiumQuery.ByAccessibilityId(elementId),           // Most reliable
                AppiumQuery.ById($"com.yourapp:id/{elementId}"),    // Resource ID
                AppiumQuery.ByXPath($"//*[@content-desc='{elementId}']"), // Content description
                AppiumQuery.ByName(elementId),                      // Text/Name
                AppiumQuery.ByXPath($"//*[contains(@text,'{elementId}')]") // Partial text
            },
            TestDevice.iOS => new[]
            {
                AppiumQuery.ByAccessibilityId(elementId),           // Primary iOS strategy
                AppiumQuery.ByName(elementId),                      // Label/Name
                AppiumQuery.ByXPath($"//XCUIElementType*[@identifier='{elementId}']"),
                AppiumQuery.ByXPath($"//*[@label='{elementId}']"),  // Label attribute
            },
            _ => new[] { AppiumQuery.ByAccessibilityId(elementId) }
        };
    }
}
```

#### 2. Query Optimization Patterns
```csharp
public class OptimizedQueryHelper
{
    // Cache frequently used queries
    private static readonly Dictionary<string, AppiumQuery> QueryCache = new();
    
    public static AppiumQuery GetCachedQuery(string key, Func<AppiumQuery> queryFactory)
    {
        if (!QueryCache.ContainsKey(key))
        {
            QueryCache[key] = queryFactory();
        }
        return QueryCache[key];
    }
    
    // Scoped queries for better performance
    public static IUIElement FindWithinContainer(IApp app, AppiumQuery containerQuery, AppiumQuery childQuery)
    {
        var container = app.FindElement(containerQuery);
        if (container == null) return null;
        
        // Search within container scope to improve performance
        return childQuery.FindElement(container as AppiumElement, app as AppiumApp);
    }
    
    // Smart waiting with query validation
    public static IUIElement WaitForElementWithValidation(IApp app, AppiumQuery query, 
        TimeSpan timeout, Func<IUIElement, bool> validation = null)
    {
        var endTime = DateTime.Now.Add(timeout);
        
        while (DateTime.Now < endTime)
        {
            try
            {
                var element = app.FindElement(query);
                if (element?.IsDisplayed() == true && 
                    (validation?.Invoke(element) ?? true))
                {
                    return element;
                }
            }
            catch { /* Continue trying */ }
            
            Thread.Sleep(500);
        }
        
        return null;
    }
}
```

#### 3. Query Troubleshooting Guide

**Common Query Issues & Solutions:**

```csharp
public static class QueryTroubleshooting
{
    // Debug helper to analyze element properties
    public static void AnalyzeElement(IApp app, string searchTerm)
    {
        TestContext.WriteLine($"=== Analyzing elements for: {searchTerm} ===");
        
        try
        {
            // Try different query strategies and log results
            var strategies = new (string name, Func<AppiumQuery> query)[]
            {
                ("ByAccessibilityId", () => AppiumQuery.ByAccessibilityId(searchTerm)),
                ("ById", () => AppiumQuery.ById(searchTerm)),
                ("ByName", () => AppiumQuery.ByName(searchTerm)),
                ("ByClass", () => AppiumQuery.ByClass(searchTerm)),
                ("ByXPath-Text", () => AppiumQuery.ByXPath($"//*[contains(@text,'{searchTerm}')]"))
            };
            
            foreach (var (name, queryFunc) in strategies)
            {
                try
                {
                    var elements = queryFunc().FindElements(app as AppiumApp);
                    TestContext.WriteLine($"{name}: Found {elements.Count} elements");
                    
                    foreach (var element in elements.Take(3)) // Limit output
                    {
                        TestContext.WriteLine($"  - Text: '{element.GetText()}'");
                        TestContext.WriteLine($"  - Displayed: {element.IsDisplayed()}");
                        TestContext.WriteLine($"  - Enabled: {element.IsEnabled()}");
                        TestContext.WriteLine($"  - Bounds: {element.GetRect()}");
                    }
                }
                catch (Exception ex)
                {
                    TestContext.WriteLine($"{name}: Failed - {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            TestContext.WriteLine($"Analysis failed: {ex.Message}");
        }
        
        // Also dump page source for manual inspection
        TestContext.WriteLine("=== Page Source (truncated) ===");
        var pageSource = app.GetNativePageSource();
        TestContext.WriteLine(pageSource?.Substring(0, Math.Min(1000, pageSource.Length ?? 0)));
    }
    
    // Validate query reliability across test runs
    public static bool ValidateQueryReliability(IApp app, AppiumQuery query, int attempts = 5)
    {
        int successCount = 0;
        
        for (int i = 0; i < attempts; i++)
        {
            try
            {
                var element = app.FindElement(query);
                if (element?.IsDisplayed() == true)
                    successCount++;
            }
            catch { /* Count as failure */ }
            
            if (i < attempts - 1)
                Thread.Sleep(1000); // Wait between attempts
        }
        
        var reliability = (double)successCount / attempts;
        TestContext.WriteLine($"Query reliability: {reliability:P0} ({successCount}/{attempts})");
        
        return reliability >= 0.8; // 80% success rate threshold
    }
}
```

#### 4. Cross-Platform Query Utilities
```csharp
public static class CrossPlatformQueries
{
    public static AppiumQuery Button(string identifier) => TestDevice switch
    {
        TestDevice.Android => AppiumQuery.ByXPath($"//android.widget.Button[@resource-id='{identifier}' or @content-desc='{identifier}' or @text='{identifier}']"),
        TestDevice.iOS => AppiumQuery.ByXPath($"//XCUIElementTypeButton[@identifier='{identifier}' or @label='{identifier}']"),
        TestDevice.Windows => AppiumQuery.ByXPath($"//Button[@AutomationId='{identifier}' or @Name='{identifier}']"),
        _ => AppiumQuery.ByAccessibilityId(identifier)
    };
    
    public static AppiumQuery TextInput(string identifier) => TestDevice switch
    {
        TestDevice.Android => AppiumQuery.ByXPath($"//android.widget.EditText[@resource-id='{identifier}' or @content-desc='{identifier}']"),
        TestDevice.iOS => AppiumQuery.ByXPath($"//XCUIElementTypeTextField[@identifier='{identifier}'] | //XCUIElementTypeTextView[@identifier='{identifier}']"),
        TestDevice.Windows => AppiumQuery.ByXPath($"//Edit[@AutomationId='{identifier}'] | //Document[@AutomationId='{identifier}']"),
        _ => AppiumQuery.ByAccessibilityId(identifier)
    };
    
    public static AppiumQuery List(string identifier) => TestDevice switch
    {
        TestDevice.Android => AppiumQuery.ByXPath($"//android.widget.ListView[@resource-id='{identifier}'] | //androidx.recyclerview.widget.RecyclerView[@resource-id='{identifier}']"),
        TestDevice.iOS => AppiumQuery.ByXPath($"//XCUIElementTypeTable[@identifier='{identifier}'] | //XCUIElementTypeCollectionView[@identifier='{identifier}']"),
        TestDevice.Windows => AppiumQuery.ByXPath($"//List[@AutomationId='{identifier}'] | //DataGrid[@AutomationId='{identifier}']"),
        _ => AppiumQuery.ByAccessibilityId(identifier)
    };
}
```

### Error Handling & Debugging

```csharp
[Test]
public void RobustTestExample()
{
    try
    {
        // Test implementation
        App.WaitForElement("targetElement", timeout: TimeSpan.FromSeconds(15));
        App.Tap("targetElement");
    }
    catch (Exception ex)
    {
        // Enhanced error information
        TestContext.WriteLine($"Test failed at step: Element interaction");
        TestContext.WriteLine($"Current page source: {App.GetNativePageSource()}");
        
        // Capture diagnostic screenshot
        if (App.AppState == ApplicationState.Running)
        {
            // Framework automatically captures failure screenshots
        }
        
        throw; // Re-throw to maintain test failure
    }
}
```

## Platform-Specific Considerations

### Android-Specific Features
- **Device controls**: Airplane mode, WiFi, data toggles
- **System animations**: Can be disabled for faster test execution
- **Permissions**: Handle runtime permission dialogs
- **Back button**: Hardware back button support

### iOS-Specific Features
- **Simulator vs Device**: Different capabilities and performance
- **iOS-specific gestures**: Native scroll and swipe behaviors
- **Alert handling**: iOS-specific alert dialog management
- **Permissions**: iOS permission model integration

### Windows-Specific Features
- **Desktop application support**: Win32 and UWP applications
- **Mouse interactions**: Right-click, hover, drag-and-drop
- **Keyboard shortcuts**: Windows-specific key combinations
- **Window management**: Minimize, maximize, fullscreen modes

### macOS (Catalyst) Features
- **Mac-optimized interactions**: Trackpad gestures and behaviors
- **Menu bar integration**: Native macOS menu interactions
- **Window controls**: Mac-specific window management

## Advanced Features

### Custom Point Management
```csharp
// Define named coordinate points
App.AddPoint("LoginButton", 200, 300);
App.AddPoint("MenuIcon", 50, 100);

// Use named points in tests
App.TapByPointer("LoginButton");
App.TapByPointer("MenuIcon");

// Debug coordinate points
App.PrintAllPoints();
```

### Performance Monitoring
```csharp
[Test]
public void Performance_MemoryUsage()
{
    var performanceData = App.GetPerformanceData("memoryinfo");
    
    // Analyze memory usage
    foreach (var dataPoint in performanceData)
    {
        TestContext.WriteLine($"Memory data: {dataPoint}");
    }
}
```

### Test Reporting & Analytics
The framework automatically generates comprehensive HTML reports including:
- **Test execution summary**: Pass/fail counts, execution times
- **Device diagnostics**: Logs, system information, performance data
- **Visual test results**: Screenshot comparisons with diff highlighting
- **Error details**: Stack traces, page sources, diagnostic screenshots
- **Trend analysis**: Historical test performance tracking

## Conclusion

This Appium framework provides a comprehensive, production-ready solution for automated testing of mobile and desktop applications across multiple platforms. Key benefits include:

- **Multi-platform support**: Android, iOS, Windows, and macOS
- **Rich automation API**: 165+ helper methods for all interaction types
- **Visual testing**: Built-in screenshot comparison and regression testing
- **Robust reporting**: Detailed HTML reports with diagnostics and metrics
- **NUnit integration**: Seamless integration with existing test infrastructure
- **Enterprise-ready**: Scalable architecture for large test suites

The framework is designed for both individual developers and enterprise teams, providing the flexibility to create maintainable, reliable automated tests for modern applications. For advanced usage patterns, custom extensions, and troubleshooting guidance, refer to the source code examples and inline documentation within each library module.

```