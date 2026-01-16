using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using Syncfusion.UITestHelpers.Core;
using Syncfusion.UITestHelpers.NUnit;

namespace Syncfusion.UITestHelpers.ExtendReport
{
    /// <summary>
    /// Abstract base class for UI test data with extended reporting capabilities.
    /// </summary>
    public  abstract class UITestData : UITestBase
    {
        
    /// <summary>
    /// Abstract base class for UI test data with extended reporting capabilities.
    /// </summary>
        public UITestData(TestDevice testDevice) : base(testDevice)
        {
        }
        [TearDown]
        public void UITestDataTearDown()
        {
            if (App.AppState == ApplicationState.NotRunning)
            {
                Assert.Fail("The app was expected to be running still, investigate as possible crash");
            }

            // Get test status
            string status = TestContext.CurrentContext.Result.Outcome.Status.ToString();

            // Update counts before generating report
            DataBridge.totalTests++;

            if (status == "Passed")
            {
                DataBridge.passedTests++;
            }
            else if (status == "Failed")
            {
                DataBridge.failedTests++;
            }
            else if (status == "Error")
            {
                DataBridge.errorTests++;
            }

            // Capture execution time
            DataBridge.testEndTime = DateTime.Now;
            TimeSpan executionTime = DataBridge.testEndTime - DataBridge.testStartTime;
            
            // Determine test status
             status = TestContext.CurrentContext.Result.Outcome.Status.ToString();


            string testName = TestContext.CurrentContext.Test.Name;
            DataBridge.executionTime = executionTime.TotalSeconds;


            DataBridge.testDurations.Add(new Tuple<string, double>(testName, DataBridge.executionTime));

            DataBridge.totalExecutionTime = DataBridge.testDurations.Sum(td => td.Item2);
            DataBridge.name = name;
            UITestExtendReport.UpdateTestData(DataBridge.name , DataBridge.executionTime);
            
            // Capture error details (message + stack) for reporting
            var msg = TestContext.CurrentContext.Result.Message;
            var st = TestContext.CurrentContext.Result.StackTrace;
            DataBridge.testException = (status == "Passed" || string.IsNullOrWhiteSpace(msg)) ? string.Empty : ($"{msg}\n\n{st}");
            DataBridge.status = status;
            UITestExtendReport.UpdateTestResult(DataBridge.name, DataBridge.status, DataBridge.testException);
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            UITestExtendReport.jsforreport();
        }
    }


}
