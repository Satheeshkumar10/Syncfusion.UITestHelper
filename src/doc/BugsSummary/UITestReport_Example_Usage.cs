using System;
using System.IO;
using System.Threading;
using Syncfusion.UITestHelpers.LicenseValidation;

namespace UITestReportExample
{
    /// <summary>
    /// Example demonstrating the UITestReport fix for test result persistence
    /// </summary>
    public class UITestReportExample
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("=== UITestReport Fix Demonstration ===\n");

            // Initialize the report (don't clear existing results)
            string outputFolder = Path.Combine(Directory.GetCurrentDirectory(), "TestScreenshots");
            UITestReport.Initialize(outputFolder, clearExisting: true);
            
            Console.WriteLine("Test Run Started...\n");

            // Simulate Test 1: Passing
            Console.WriteLine("Running Test 1: LoginTest (Pass)");
            UITestReport.LogTestResult(
                testName: "LoginTest",
                status: "Passed",
                exception: "",
                outputImagePath: Path.Combine(outputFolder, "LoginTest.png"),
                durationSeconds: 2.5
            );
            Console.WriteLine("✓ Test 1 completed and logged\n");
            Thread.Sleep(500);

            // Simulate Test 2: Passing
            Console.WriteLine("Running Test 2: NavigationTest (Pass)");
            UITestReport.LogTestResult(
                testName: "NavigationTest",
                status: "Passed",
                exception: "",
                outputImagePath: Path.Combine(outputFolder, "NavigationTest.png"),
                durationSeconds: 1.8
            );
            Console.WriteLine("✓ Test 2 completed and logged\n");
            Thread.Sleep(500);

            // Simulate Test 3: Failed (This is where the bug would occur)
            Console.WriteLine("Running Test 3: CheckoutTest (FAIL)");
            UITestReport.LogTestResult(
                testName: "CheckoutTest",
                status: "Failed",
                exception: "Expected button 'Submit' but found 'Cancel'",
                outputImagePath: Path.Combine(outputFolder, "CheckoutTest.png"),
                durationSeconds: 3.2
            );
            Console.WriteLine("✗ Test 3 completed and logged (FAILED)\n");
            Thread.Sleep(500);

            // Simulate Test 4: Passing (After the failed test)
            Console.WriteLine("Running Test 4: ProfileTest (Pass)");
            UITestReport.LogTestResult(
                testName: "ProfileTest",
                status: "Passed",
                exception: "",
                outputImagePath: Path.Combine(outputFolder, "ProfileTest.png"),
                durationSeconds: 1.5
            );
            Console.WriteLine("✓ Test 4 completed and logged\n");
            Thread.Sleep(500);

            // Simulate Test 5: Passing (One more passing test)
            Console.WriteLine("Running Test 5: LogoutTest (Pass)");
            UITestReport.LogTestResult(
                testName: "LogoutTest",
                status: "Passed",
                exception: "",
                outputImagePath: Path.Combine(outputFolder, "LogoutTest.png"),
                durationSeconds: 1.2
            );
            Console.WriteLine("✓ Test 5 completed and logged\n");

            // Get final statistics
            var (total, passed, failed) = UITestReport.GetStatistics();
            
            Console.WriteLine("=== Test Run Complete ===");
            Console.WriteLine($"Total Tests: {total}");
            Console.WriteLine($"Passed: {passed}");
            Console.WriteLine($"Failed: {failed}");
            Console.WriteLine($"\nReport generated at: {UITestReport.GetReportPath()}");
            
            // Verify all tests are present
            Console.WriteLine("\n=== Verification ===");
            if (total == 5)
            {
                Console.WriteLine("✓ SUCCESS: All 5 tests are present in the report!");
                Console.WriteLine("✓ FIX VERIFIED: Previously failed test did NOT cause data loss.");
            }
            else
            {
                Console.WriteLine($"✗ ERROR: Expected 5 tests but found {total}");
                Console.WriteLine("✗ The bug is still present!");
            }

            Console.WriteLine("\nOpen the HTML report to verify all tests are visible.");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}

/* 
 * EXPECTED OUTPUT (After Fix):
 * ==============================
 * === UITestReport Fix Demonstration ===
 * 
 * Test Run Started...
 * 
 * Running Test 1: LoginTest (Pass)
 * ✓ Test 1 completed and logged
 * 
 * Running Test 2: NavigationTest (Pass)
 * ✓ Test 2 completed and logged
 * 
 * Running Test 3: CheckoutTest (FAIL)
 * ✗ Test 3 completed and logged (FAILED)
 * 
 * Running Test 4: ProfileTest (Pass)
 * ✓ Test 4 completed and logged
 * 
 * Running Test 5: LogoutTest (Pass)
 * ✓ Test 5 completed and logged
 * 
 * === Test Run Complete ===
 * Total Tests: 5
 * Passed: 4
 * Failed: 1
 * 
 * Report generated at: ../../../report/TestReport.html
 * 
 * === Verification ===
 * ✓ SUCCESS: All 5 tests are present in the report!
 * ✓ FIX VERIFIED: Previously failed test did NOT cause data loss.
 * 
 * Open the HTML report to verify all tests are visible.
 * Press any key to exit...
 * 
 * 
 * BEFORE FIX (Buggy Behavior):
 * =============================
 * After Test 3 failed, Tests 1 and 2 would disappear from the report.
 * Total Tests would show incorrect count (e.g., 3 instead of 5).
 * The HTML report would only show tests logged after the failure.
 */
