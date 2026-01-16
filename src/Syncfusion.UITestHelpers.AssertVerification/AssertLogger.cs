using System;
using System.Collections.Generic;
using System.Linq;

namespace Syncfusion.UITestHelpers.AssertVerification
{
    /// <summary>
    /// Central logger for capturing and storing assert actions
    /// </summary>
    public static class AssertLogger
    {
        private static readonly object _lock = new object();
        
        /// <summary>
        /// Current test case being executed
        /// </summary>
        public static string CurrentTestName { get; set; } = string.Empty;

        /// <summary>
        /// Current test class name
        /// </summary>
        public static string CurrentClassName { get; set; } = string.Empty;

        /// <summary>
        /// All test cases with their assert data
        /// </summary>
        public static Dictionary<string, TestCaseAssertData> TestCases { get; private set; } = new Dictionary<string, TestCaseAssertData>();

        /// <summary>
        /// Initialize a new test case
        /// </summary>
        public static void StartTestCase(string testName, string className, string category = "Uncategorized")
        {
            lock (_lock)
            {
                CurrentTestName = testName;
                CurrentClassName = className;

                var key = $"{className}.{testName}";
                if (!TestCases.ContainsKey(key))
                {
                    TestCases[key] = new TestCaseAssertData
                    {
                        TestName = testName,
                        ClassName = className,
                        Category = category,
                        StartTime = DateTime.Now,
                        Status = "Running"
                    };
                }
            }
        }

        /// <summary>
        /// End the current test case
        /// </summary>
        public static void EndTestCase(string testName, string className, string status, string? exception = null, double duration = 0)
        {
            lock (_lock)
            {
                var key = $"{className}.{testName}";
                if (TestCases.ContainsKey(key))
                {
                    TestCases[key].EndTime = DateTime.Now;
                    TestCases[key].Status = status;
                    TestCases[key].Duration = duration;
                    TestCases[key].Exception = exception;
                }
            }
        }

        /// <summary>
        /// Log an assert action
        /// </summary>
        public static void LogAssert(AssertAction assertAction)
        {
            lock (_lock)
            {
                var key = $"{CurrentClassName}.{CurrentTestName}";
                
                // Ensure test case exists
                if (!TestCases.ContainsKey(key))
                {
                    TestCases[key] = new TestCaseAssertData
                    {
                        TestName = CurrentTestName,
                        ClassName = CurrentClassName,
                        StartTime = DateTime.Now,
                        Status = "Running"
                    };
                }

                TestCases[key].AssertActions.Add(assertAction);

                // Write to console for immediate visibility
                Console.WriteLine($"[{assertAction.Timestamp:HH:mm:ss.fff}] {assertAction.ConsoleOutput}");
            }
        }

        /// <summary>
        /// Get assert data for a specific test
        /// </summary>
        public static TestCaseAssertData? GetTestCaseData(string testName, string className)
        {
            var key = $"{className}.{testName}";
            return TestCases.ContainsKey(key) ? TestCases[key] : null;
        }

        /// <summary>
        /// Get all test cases
        /// </summary>
        public static List<TestCaseAssertData> GetAllTestCases()
        {
            lock (_lock)
            {
                return TestCases.Values.ToList();
            }
        }

        /// <summary>
        /// Clear all logged data
        /// </summary>
        public static void Clear()
        {
            lock (_lock)
            {
                TestCases.Clear();
                CurrentTestName = string.Empty;
                CurrentClassName = string.Empty;
            }
        }

        /// <summary>
        /// Get summary statistics
        /// </summary>
        public static AssertSummary GetSummary()
        {
            lock (_lock)
            {
                return new AssertSummary
                {
                    TotalTests = TestCases.Count,
                    TotalAsserts = TestCases.Values.Sum(tc => tc.TotalAsserts),
                    PassedAsserts = TestCases.Values.Sum(tc => tc.PassedAsserts),
                    FailedAsserts = TestCases.Values.Sum(tc => tc.FailedAsserts),
                    PassedTests = TestCases.Values.Count(tc => tc.Status == "Passed"),
                    FailedTests = TestCases.Values.Count(tc => tc.Status == "Failed"),
                    ErrorTests = TestCases.Values.Count(tc => tc.Status == "Error")
                };
            }
        }
    }

    /// <summary>
    /// Summary statistics for assert actions
    /// </summary>
    public class AssertSummary
    {
        public int TotalTests { get; set; }
        public int TotalAsserts { get; set; }
        public int PassedAsserts { get; set; }
        public int FailedAsserts { get; set; }
        public int PassedTests { get; set; }
        public int FailedTests { get; set; }
        public int ErrorTests { get; set; }
    }
}
