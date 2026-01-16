using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Syncfusion.UITestHelpers.NUnit;

namespace Syncfusion.UITestHelpers.AssertVerification
{
    /// <summary>
    /// Generates standalone assert verification reports
    /// </summary>
    /// 
    public static class AssertReportBridge
    {
        private readonly static string outputPath = Path.Combine("..", "..", "..", "AssertReports");
        private readonly static string htmlhomepage = Path.Combine(outputPath, "AssertResult.html");
        /// <summary>
        /// Generate complete Assert Report HTML file
        /// </summary>
        public static void GenerateAssertReport()
        {
            try
            {
                // Sync data from DataBridge
                SyncTestCaseData();

                // Get summary and test data
                var summary = AssertLogger.GetSummary();
                var testCases = AssertLogger.TestCases;

                // Get DataBridge data
                int totalTests = DataBridge.totalTests;
                int passedTests = DataBridge.passedTests;
                int failedTests = DataBridge.failedTests;
                int totalAsserts = summary.TotalAsserts;
                int passedAsserts = summary.PassedAsserts;
                int failedAsserts = summary.FailedAsserts;

                // Generate HTML
                var html = GenerateHtmlReport(totalTests, passedTests, failedTests, totalAsserts, passedAsserts, failedAsserts, testCases);

                // Write to file
            // Ensure directory exists before writing the file
                if (!Directory.Exists(outputPath))
                {
                    Directory.CreateDirectory(outputPath);
                }
                File.WriteAllText(htmlhomepage, html.ToString());
                Console.WriteLine($"✓ Assert Report generated: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error generating Assert Report: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }
        }

        private static void SyncTestCaseData()
        {
            try
            {
                var testCases = DataBridge.testCases;
                var testStatusByName = DataBridge.testStatusByName;
                var testDurations = DataBridge.testDurations;
                var testCategories = DataBridge.testCategories;

                // Create duration mapping
                var durationMap = new Dictionary<string, double>();
                foreach (var duration in testDurations)
                {
                    durationMap[duration.Item1] = duration.Item2;
                }

                // First, sync test cases from DataBridge
                foreach (var testCase in testCases)
                {
                    var fullTestName = testCase.testName;
                    var testName = fullTestName;
                    var className = "Tests";
                    
                    if (fullTestName.Contains("."))
                    {
                        var parts = fullTestName.Split('.');
                        if (parts.Length > 1)
                        {
                            className = string.Join(".", parts.Take(parts.Length - 1));
                            testName = parts[parts.Length - 1];
                        }
                    }

                    var status = testStatusByName.ContainsKey(fullTestName) 
                        ? testStatusByName[fullTestName] 
                        : "Unknown";
                    
                    var duration = durationMap.ContainsKey(fullTestName) 
                        ? durationMap[fullTestName] 
                        : 0;

                    var category = testCategories.ContainsKey(fullTestName)
                        ? testCategories[fullTestName]
                        : "Uncategorized";

                    // Try to find existing assert data with multiple key formats
                    var assertData = AssertLogger.GetTestCaseData(testName, className);
                    if (assertData == null)
                    {
                        // Try with full test name as key
                        assertData = AssertLogger.TestCases.ContainsKey(fullTestName) 
                            ? AssertLogger.TestCases[fullTestName] 
                            : null;
                    }

                    if (assertData != null)
                    {
                        assertData.Status = status;
                        assertData.Duration = duration;
                        assertData.Category = category;
                        assertData.Exception = string.IsNullOrWhiteSpace(testCase.exception) ? null : testCase.exception;
                    }
                    else
                    {
                        // Create new entry if it doesn't exist
                        var key = $"{className}.{testName}";
                        if (!AssertLogger.TestCases.ContainsKey(key))
                        {
                            AssertLogger.TestCases[key] = new TestCaseAssertData
                            {
                                TestName = testName,
                                ClassName = className,
                                Category = category,
                                Status = status,
                                Duration = duration,
                                Exception = string.IsNullOrWhiteSpace(testCase.exception) ? null : testCase.exception,
                                StartTime = DateTime.Now,
                                EndTime = DateTime.Now
                            };
                        }
                    }
                }

                // Second, update test cases from status dictionary that might be missing
                foreach (var statusEntry in testStatusByName)
                {
                    var fullTestName = statusEntry.Key;
                    var testName = fullTestName;
                    var className = "Tests";
                    
                    if (fullTestName.Contains("."))
                    {
                        var parts = fullTestName.Split('.');
                        if (parts.Length > 1)
                        {
                            className = string.Join(".", parts.Take(parts.Length - 1));
                            testName = parts[parts.Length - 1];
                        }
                    }

                    var key = $"{className}.{testName}";
                    
                    // Check if this test case exists in AssertLogger
                    var assertData = AssertLogger.TestCases.ContainsKey(key) 
                        ? AssertLogger.TestCases[key] 
                        : null;

                    if (assertData == null && !AssertLogger.TestCases.ContainsKey(fullTestName))
                    {
                        // Create new entry for tests that might not have been logged
                        var duration = durationMap.ContainsKey(fullTestName) ? durationMap[fullTestName] : 0;
                        var category = testCategories.ContainsKey(fullTestName) ? testCategories[fullTestName] : "Uncategorized";
                        
                        AssertLogger.TestCases[key] = new TestCaseAssertData
                        {
                            TestName = testName,
                            ClassName = className,
                            Category = category,
                            Status = statusEntry.Value,
                            Duration = duration,
                            StartTime = DateTime.Now,
                            EndTime = DateTime.Now
                        };
                    }
                    else if (assertData != null && string.IsNullOrEmpty(assertData.Status))
                    {
                        // Update status if it wasn't set
                        assertData.Status = statusEntry.Value;
                        
                        // Update category if it's not set
                        if (string.IsNullOrEmpty(assertData.Category) || assertData.Category == "Uncategorized")
                        {
                            var category = testCategories.ContainsKey(fullTestName) ? testCategories[fullTestName] : "Uncategorized";
                            assertData.Category = category;
                        }
                    }
                }

                Console.WriteLine($"✓ Synced {AssertLogger.TestCases.Count} test cases");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Error syncing test data: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }
        }

        private static string GenerateHtmlReport(int totalTests, int passedTests, int failedTests, 
            int totalAsserts, int passedAsserts, int failedAsserts, Dictionary<string, TestCaseAssertData> testCases)
        {

            StringBuilder html = new StringBuilder();
            
            html.AppendLine(@"<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Assert Verification Report</title>
    <style>
        * { margin: 0; padding: 0; box-sizing: border-box; }
        body { 
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Oxygen, Ubuntu, sans-serif; 
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); 
            min-height: 100vh; 
            padding: 20px; 
        }
        .container { max-width: 1400px; margin: 0 auto; }
        .header { 
            background: white; 
            border-radius: 12px; 
            padding: 30px; 
            margin-bottom: 20px; 
            box-shadow: 0 4px 6px rgba(0,0,0,0.1); 
        }
        .header h1 { color: #2d3748; margin-bottom: 20px; font-size: 32px; }
        .stats { 
            display: grid; 
            grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); 
            gap: 15px; 
        }
        .stat-card { 
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); 
            color: white; 
            padding: 20px; 
            border-radius: 8px; 
            text-align: center; 
        }
        .stat-card h3 { 
            font-size: 14px; 
            text-transform: uppercase; 
            letter-spacing: 1px; 
            margin-bottom: 10px; 
        }
        .stat-card .value { font-size: 36px; font-weight: bold; }
        
        .test-cases { display: grid; gap: 15px; }
        .category-section { 
            background: white; 
            border-radius: 12px; 
            overflow: hidden; 
            box-shadow: 0 4px 6px rgba(0,0,0,0.1); 
            margin-bottom: 20px;
        }
        .category-header { 
            padding: 20px; 
            cursor: pointer; 
            display: flex; 
            justify-content: space-between; 
            align-items: center; 
            background: linear-gradient(135deg, #f7fafc 0%, #edf2f7 100%);
            border-bottom: 2px solid #e2e8f0;
            transition: background 0.2s; 
        }
        .category-header:hover { background: #edf2f7; }
        .category-title { 
            display: flex; 
            align-items: center; 
            gap: 10px; 
        }
        .category-title h2 { 
            font-size: 20px; 
            font-weight: 700; 
            color: #2d3748; 
            margin: 0;
        }
        .category-icon { font-size: 24px; }
        .category-stats { 
            font-size: 14px; 
            color: #718096; 
            margin-left: 10px;
        }
        .category-tests { 
            padding: 15px; 
            display: none; 
        }
        .category-tests.expanded { display: block; }
        .category-chevron { 
            font-size: 20px; 
            color: #4a5568;
        }
        .test-case { 
            background: #f7fafc; 
            border-radius: 12px; 
            overflow: hidden; 
            box-shadow: 0 2px 4px rgba(0,0,0,0.05); 
            margin-bottom: 10px;
        }
        .test-case-header { 
            padding: 20px; 
            cursor: pointer; 
            display: flex; 
            justify-content: space-between; 
            align-items: center; 
            transition: background 0.2s; 
        }
        .test-case-header:hover { background: #f7fafc; }
        .test-case-header.passed { border-left: 5px solid #48bb78; }
        .test-case-header.failed { border-left: 5px solid #f56565; }
        .test-case-name { font-size: 18px; font-weight: 600; color: #2d3748; }
        .test-case-stats { 
            display: flex; 
            gap: 20px; 
            font-size: 14px; 
            color: #718096; 
        }
        .test-case-stats span { display: flex; align-items: center; gap: 5px; }
        .badge { 
            padding: 4px 12px; 
            border-radius: 12px; 
            font-size: 12px; 
            font-weight: 600; 
        }
        .badge.passed { background: #c6f6d5; color: #22543d; }
        .badge.failed { background: #fed7d7; color: #742a2a; }
        
        .assert-actions { padding: 0 20px 20px; display: none; }
        .assert-actions.expanded { display: block; }
        .assert-action { 
            background: #f7fafc; 
            border-radius: 8px; 
            padding: 15px; 
            margin-bottom: 10px; 
            border-left: 4px solid #cbd5e0; 
        }
        .assert-action.passed { border-left-color: #48bb78; }
        .assert-action.failed { border-left-color: #f56565; background: #fff5f5; }
        .assert-header { 
            display: flex; 
            justify-content: space-between; 
            align-items: center; 
            margin-bottom: 10px; 
        }
        .assert-name { font-weight: 600; color: #2d3748; }
        .assert-details { 
            font-size: 14px; 
            color: #718096; 
            display: flex; 
            gap: 15px; 
        }
        .assert-message { color: #4a5568; margin-bottom: 10px; font-size: 14px; }
        .console-toggle { 
            background: #667eea; 
            color: white; 
            border: none; 
            padding: 8px 16px; 
            border-radius: 6px; 
            cursor: pointer; 
            font-size: 13px; 
            transition: background 0.2s; 
        }
        .console-toggle:hover { background: #5a67d8; }
        .console-output { 
            background: #1a202c; 
            color: #68d391; 
            padding: 15px; 
            border-radius: 6px; 
            font-family: 'Courier New', monospace; 
            font-size: 13px; 
            line-height: 1.6;
            max-height: 300px; 
            overflow-y: auto; 
            display: none; 
            margin-top: 10px; 
            white-space: pre-wrap;
        }
        .console-output.visible { display: block; }
        .stack-trace { 
            background: #2d3748; 
            color: #fc8181; 
            padding: 15px; 
            border-radius: 6px;
            font-family: 'Courier New', monospace; 
            font-size: 12px; 
            margin-top: 10px; 
            max-height: 200px; 
            overflow-y: auto; 
            white-space: pre-wrap;
        }
        .chevron { 
            transition: transform 0.3s; 
            display: inline-block; 
        }
        .chevron.rotated { transform: rotate(90deg); }
        .no-asserts { 
            text-align: center; 
            padding: 40px; 
            color: #a0aec0; 
            font-style: italic; 
        }
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>🔍 Assert Verification Report</h1>
            <div class='stats'>
                <div class='stat-card'>
                    <h3>Total Tests</h3>
                    <div class='value'>" + totalTests + @"</div>
                </div>
                <div class='stat-card'>
                    <h3>Passed Tests</h3>
                    <div class='value'>" + passedTests + @"</div>
                </div>
                <div class='stat-card'>
                    <h3>Failed Tests</h3>
                    <div class='value'>" + failedTests + @"</div>
                </div>
                <div class='stat-card'>
                    <h3>Total Asserts</h3>
                    <div class='value'>" + totalAsserts + @"</div>
                </div>
                <div class='stat-card'>
                    <h3>Passed Asserts</h3>
                    <div class='value'>" + passedAsserts + @"</div>
                </div>
                <div class='stat-card'>
                    <h3>Failed Asserts</h3>
                    <div class='value'>" + failedAsserts + @"</div>
                </div>
            </div>
        </div>
        
        <div class='test-cases' id='testCases'>");

            if (testCases.Any())
            {
                // Group test cases by category
                var groupedByCategory = testCases
                    .GroupBy(tc => tc.Value.Category ?? "Uncategorized")
                    .OrderBy(g => g.Key);

                foreach (var categoryGroup in groupedByCategory)
                {
                    var category = categoryGroup.Key;
                    var categoryTests = categoryGroup.OrderBy(t => t.Key).ToList();
                    var categoryPassed = categoryTests.Count(t => t.Value.Status == "Passed");
                    var categoryFailed = categoryTests.Count(t => t.Value.Status == "Failed");
                    var categoryTotal = categoryTests.Count;

                    html.AppendLine($@"
            <div class='category-section'>
                <div class='category-header' onclick='toggleCategory(""{category}"")'>
                    <div class='category-title'>
                        <span class='category-icon'>📁</span>
                        <h2>{System.Security.SecurityElement.Escape(category)}</h2>
                        <span class='category-stats'>({categoryPassed} passed / {categoryFailed} failed / {categoryTotal} total)</span>
                    </div>
                    <span class='chevron category-chevron' id='category-chevron-{category}'>▼</span>
                </div>
                <div class='category-tests' id='category-{category}'>");

                foreach (var testCase in categoryTests)
                {
                    var tc = testCase.Value;
                    var statusClass = tc.Status == "Passed" ? "passed" : "failed";
                    
                    html.AppendLine($@"
            <div class='test-case'>
                <div class='test-case-header {statusClass}' onclick='toggleAsserts(""{testCase.Key}"")'>
                    <div>
                        <div class='test-case-name'>{System.Security.SecurityElement.Escape(testCase.Key)}</div>
                        <div class='test-case-stats'>
                            <span>⏱ {tc.Duration:F2}s</span>
                            <span>✓ {tc.PassedAsserts} passed</span>
                            <span>✗ {tc.FailedAsserts} failed</span>
                            <span>Total: {tc.TotalAsserts}</span>
                        </div>
                    </div>
                    <div>
                        <span class='badge {statusClass}'>{tc.Status}</span>
                        <span class='chevron' id='chevron-{testCase.Key}'>▶</span>
                    </div>
                </div>
                <div class='assert-actions' id='asserts-{testCase.Key}'>");
                    
                    if (tc.AssertActions.Any())
                    {
                        foreach (var action in tc.AssertActions)
                        {
                            var actionClass = action.Status == "Passed" ? "passed" : "failed";
                            var consoleId = $"console-{testCase.Key.Replace(".", "_")}-{action.Timestamp.Ticks}";
                            
                            html.AppendLine($@"
                    <div class='assert-action {actionClass}'>
                        <div class='assert-header'>
                            <span class='assert-name'>{System.Security.SecurityElement.Escape(action.ActionName)} ({action.AssertType})</span>
                            <div class='assert-details'>
                                <span>{action.Status}</span>
                                <span>{action.DurationMs}ms</span>
                                <span>{action.Timestamp:HH:mm:ss}</span>
                            </div>
                        </div>");
                            
                            if (!string.IsNullOrEmpty(action.Message))
                            {
                                html.AppendLine($@"
                        <div class='assert-message'>{System.Security.SecurityElement.Escape(action.Message)}</div>");
                            }
                            
                            if (!string.IsNullOrEmpty(action.ConsoleOutput))
                            {
                                html.AppendLine($@"
                        <button class='console-toggle' onclick='toggleConsole(""{consoleId}"")'>
                            View Console Output
                        </button>
                        <pre class='console-output' id='{consoleId}'>{System.Security.SecurityElement.Escape(action.ConsoleOutput)}</pre>");
                            }
                            
                            if (!string.IsNullOrEmpty(action.StackTrace))
                            {
                                html.AppendLine($@"
                        <pre class='stack-trace'>{System.Security.SecurityElement.Escape(action.StackTrace)}</pre>");
                            }
                            
                            html.AppendLine(@"
                    </div>");
                        }
                    }
                    else
                    {
                        html.AppendLine(@"
                    <div class='no-asserts'>No assert actions recorded for this test</div>");
                    }
                    
                    html.AppendLine(@"
                </div>
            </div>");
                }
                
                    html.AppendLine(@"
                </div>
            </div>");
                }
            }
            else
            {
                html.AppendLine(@"
            <div class='no-asserts'>No test cases found. Use AssertHelperExtensions in your tests to see assert data.</div>");
            }
            
            html.AppendLine(@"
        </div>
    </div>
    
    <script>
        function toggleCategory(categoryName) {
            const categoryDiv = document.getElementById('category-' + categoryName);
            const chevron = document.getElementById('category-chevron-' + categoryName);
            
            if (categoryDiv.classList.contains('expanded')) {
                categoryDiv.classList.remove('expanded');
                chevron.classList.remove('rotated');
                chevron.textContent = '▶';
            } else {
                categoryDiv.classList.add('expanded');
                chevron.classList.add('rotated');
                chevron.textContent = '▼';
            }
        }
        
        function toggleAsserts(testCaseId) {
            const assertsDiv = document.getElementById('asserts-' + testCaseId);
            const chevron = document.getElementById('chevron-' + testCaseId);
            
            if (assertsDiv.classList.contains('expanded')) {
                assertsDiv.classList.remove('expanded');
                chevron.classList.remove('rotated');
            } else {
                assertsDiv.classList.add('expanded');
                chevron.classList.add('rotated');
            }
        }
        
        function toggleConsole(consoleId) {
            const consoleDiv = document.getElementById(consoleId);
            consoleDiv.classList.toggle('visible');
        }
        
        // Auto-expand first category and first test case
        document.addEventListener('DOMContentLoaded', function() {
            const firstCategory = document.querySelector('.category-header');
            if (firstCategory) {
                firstCategory.click();
            }
            
            setTimeout(() => {
                const firstTestCase = document.querySelector('.test-case-header');
                if (firstTestCase) {
                    firstTestCase.click();
                }
            }, 100);
        });
    </script>
</body>
</html>");
            
            return html.ToString();
        }
    }
}
