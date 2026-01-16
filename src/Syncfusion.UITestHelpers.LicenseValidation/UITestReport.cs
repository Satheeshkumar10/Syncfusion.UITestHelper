using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Syncfusion.UITestHelpers.NUnit;

namespace Syncfusion.UITestHelpers.LicenseValidation
{
    /// <summary>
    /// Generates HTML test reports showing output images only (simplified ExtentReport-style).
    /// </summary>
    public static class UITestReport
    {
        // Test case data: (testName, status, exception, imagePath, duration)
        private static List<TestCaseData> testCases = new List<TestCaseData>();
        private static Dictionary<string, string> testStatusByName = new Dictionary<string, string>();
        private static string reportFolder =  Path.Combine("..", "..", "..", "report");
   
        private static string htmlReportPath = string.Empty;

        /// <summary>
        /// Initialize the report with output folder path.
        /// Call this once at the start of your test suite.
        /// </summary>
        /// <param name="outputFolder">Folder for screenshots and output files</param>
        /// <param name="clearExisting">Set to true to clear previous test results</param>
        public static void Initialize(string outputFolder, bool clearExisting = false)
        {
            // Ensure report folder exists
            if (!Directory.Exists(reportFolder))
            {
                Directory.CreateDirectory(reportFolder);
            }
            
            // Ensure output folder exists if provided
            if (!string.IsNullOrEmpty(outputFolder) && !Directory.Exists(outputFolder))
            {
                Directory.CreateDirectory(outputFolder);
            }
            
            htmlReportPath = Path.Combine(reportFolder, "TestReport.html");
            
            // Only clear results if explicitly requested
            if (clearExisting)
            {
                testCases.Clear();
                testStatusByName.Clear();
            }
        }

        /// <summary>
        /// Reset all test results. Call this at the start of a new test run.
        /// </summary>
        public static void Reset()
        {
            testCases.Clear();
            testStatusByName.Clear();
        }

        /// <summary>
        /// Log a test result with output image.
        /// </summary>
        public static void LogTestResult(string testName, string status, string exception = "", 
            string outputImagePath = "", double durationSeconds = 0)
        {
            // Initialize if not already done
            if (string.IsNullOrEmpty(htmlReportPath))
            {
                Initialize(Path.Combine(Directory.GetCurrentDirectory(), "TestResults"));
            }

            // Update status tracking
            testStatusByName[testName] = status;

            // Create test case data
            var testCase = new TestCaseData
            {
                TestName = testName,
                Status = status,
                Exception = exception ?? string.Empty,
                OutputImagePath = outputImagePath ?? string.Empty,
                Duration = durationSeconds,
                Timestamp = DateTime.Now
            };

            // Update or add test case - ensure we don't lose previous results
            var existingIndex = testCases.FindIndex(tc => tc.TestName == testName);
            if (existingIndex >= 0)
            {
                // Only update if the new status is different or more recent
                testCases[existingIndex] = testCase;
            }
            else
            {
                testCases.Add(testCase);
            }

            // Generate report after logging (don't clear previous results)
            GenerateReport();
        }

        /// <summary>
        /// Generate the HTML report.
        /// </summary>
        public static void GenerateReport()
        {
            if (string.IsNullOrEmpty(htmlReportPath))
            {
                Initialize(Path.Combine(Directory.GetCurrentDirectory(), "TestResults"));
            }

            var html = new StringBuilder();

            // Calculate statistics
            int totalTests = testCases.Count;
            int passedTests = testCases.Count(tc => tc.Status == "Passed");
            int failedTests = testCases.Count(tc => tc.Status == "Failed" || tc.Status == "Error");
            double totalDuration = testCases.Sum(tc => tc.Duration);

            // Generate HTML
            html.AppendLine(GenerateHtmlHeader());
            html.AppendLine(GenerateNavigation());
            html.AppendLine(GenerateStatistics(totalTests, passedTests, failedTests, totalDuration));
            html.AppendLine(GenerateTestCasesList());
            html.AppendLine(GenerateTestCaseDetails());
            html.AppendLine(GenerateScripts());
            html.AppendLine(GenerateHtmlFooter());

            // Ensure directory exists before writing the file
            if (!Directory.Exists(reportFolder))
            {
                Directory.CreateDirectory(reportFolder);
            }
            
            File.WriteAllText(htmlReportPath, html.ToString());
        }

        private static string GenerateHtmlHeader()
        {
            return @"<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Automation Test Report</title>
    <link href='https://fonts.googleapis.com/css2?family=Roboto:wght@300;400;500;700&display=swap' rel='stylesheet'>
    <link rel='stylesheet' href='https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0-beta3/css/all.min.css'>
    <style>
        * { margin: 0; padding: 0; box-sizing: border-box; }
        body {
            font-family: 'Roboto', sans-serif;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            min-height: 100vh;
            color: #333;
        }
        .nav-bar {
            background: rgba(255, 255, 255, 0.98);
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
            padding: 16px 32px;
            display: flex;
            align-items: center;
            justify-content: space-between;
            position: sticky;
            top: 0;
            z-index: 1000;
        }
        .nav-logo {
            font-size: 24px;
            font-weight: 700;
            color: #667eea;
            display: flex;
            align-items: center;
            gap: 10px;
        }
        .nav-logo i { font-size: 28px; }
        .nav-links a {
            margin: 0 12px;
            color: #555;
            text-decoration: none;
            font-weight: 500;
            transition: color 0.3s;
        }
        .nav-links a:hover { color: #667eea; }
        .container {
            max-width: 1400px;
            margin: 30px auto;
            padding: 0 20px;
        }
        .stats-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
            gap: 20px;
            margin-bottom: 30px;
        }
        .stat-card {
            background: white;
            border-radius: 12px;
            padding: 24px;
            box-shadow: 0 4px 15px rgba(0,0,0,0.1);
            display: flex;
            align-items: center;
            gap: 20px;
            transition: transform 0.3s, box-shadow 0.3s;
        }
        .stat-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 8px 25px rgba(0,0,0,0.15);
        }
        .stat-icon {
            width: 60px;
            height: 60px;
            border-radius: 12px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 28px;
            color: white;
        }
        .stat-total { background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); }
        .stat-passed { background: linear-gradient(135deg, #11998e 0%, #38ef7d 100%); }
        .stat-failed { background: linear-gradient(135deg, #eb3349 0%, #f45c43 100%); }
        .stat-duration { background: linear-gradient(135deg, #fa709a 0%, #fee140 100%); }
        .stat-info {
            flex: 1;
        }
        .stat-label {
            font-size: 14px;
            color: #888;
            text-transform: uppercase;
            letter-spacing: 0.5px;
        }
        .stat-value {
            font-size: 32px;
            font-weight: 700;
            color: #333;
            margin-top: 5px;
        }
        .content-grid {
            display: grid;
            grid-template-columns: 350px 1fr;
            gap: 20px;
            margin-bottom: 30px;
        }
        .test-list {
            background: white;
            border-radius: 12px;
            padding: 20px;
            box-shadow: 0 4px 15px rgba(0,0,0,0.1);
            max-height: calc(100vh - 300px);
            overflow-y: auto;
        }
        .test-list h3 {
            margin-bottom: 16px;
            color: #667eea;
            font-size: 18px;
            font-weight: 600;
        }
        .test-item {
            padding: 12px 16px;
            margin-bottom: 8px;
            border-radius: 8px;
            cursor: pointer;
            transition: all 0.3s;
            border-left: 4px solid transparent;
            display: flex;
            align-items: center;
            gap: 10px;
        }
        .test-item:hover {
            background: #f5f7ff;
            border-left-color: #667eea;
        }
        .test-item.active {
            background: #667eea;
            color: white;
            border-left-color: #764ba2;
        }
        .test-item i {
            font-size: 16px;
        }
        .test-item.passed i { color: #38ef7d; }
        .test-item.failed i { color: #f45c43; }
        .test-item.active i { color: white; }
        .test-details {
            background: white;
            border-radius: 12px;
            padding: 30px;
            box-shadow: 0 4px 15px rgba(0,0,0,0.1);
            display: none;
        }
        .test-details.active {
            display: block;
        }
        .test-header {
            display: flex;
            align-items: center;
            justify-content: space-between;
            margin-bottom: 24px;
            padding-bottom: 20px;
            border-bottom: 2px solid #f0f0f0;
        }
        .test-title {
            font-size: 24px;
            font-weight: 600;
            color: #333;
        }
        .status-badge {
            padding: 8px 20px;
            border-radius: 20px;
            font-weight: 600;
            font-size: 14px;
            text-transform: uppercase;
            letter-spacing: 0.5px;
        }
        .status-badge.passed {
            background: #d4edda;
            color: #155724;
        }
        .status-badge.failed {
            background: #f8d7da;
            color: #721c24;
        }
        .test-info-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
            gap: 16px;
            margin-bottom: 24px;
        }
        .info-item {
            padding: 12px 16px;
            background: #f8f9fa;
            border-radius: 8px;
            border-left: 3px solid #667eea;
        }
        .info-label {
            font-size: 12px;
            color: #888;
            text-transform: uppercase;
            letter-spacing: 0.5px;
            margin-bottom: 4px;
        }
        .info-value {
            font-size: 16px;
            font-weight: 500;
            color: #333;
        }
        .screenshot-section {
            margin-top: 24px;
        }
        .screenshot-section h4 {
            margin-bottom: 16px;
            color: #667eea;
            font-size: 18px;
            font-weight: 600;
        }
        .screenshot-container {
            position: relative;
            border-radius: 12px;
            overflow: hidden;
            box-shadow: 0 4px 15px rgba(0,0,0,0.1);
            max-width: 100%;
        }
        .screenshot-container img {
            width: 100%;
            height: auto;
            display: block;
            cursor: zoom-in;
        }
        .screenshot-toolbar {
            position: absolute;
            top: 16px;
            right: 16px;
            display: flex;
            gap: 8px;
        }
        .toolbar-btn {
            background: rgba(255, 255, 255, 0.9);
            border: none;
            width: 40px;
            height: 40px;
            border-radius: 50%;
            cursor: pointer;
            display: flex;
            align-items: center;
            justify-content: center;
            transition: all 0.3s;
            box-shadow: 0 2px 8px rgba(0,0,0,0.15);
        }
        .toolbar-btn:hover {
            background: white;
            transform: scale(1.1);
        }
        .toolbar-btn i {
            font-size: 16px;
            color: #667eea;
        }
        .exception-section {
            margin-top: 24px;
            padding: 20px;
            background: #fff3cd;
            border-left: 4px solid #ffc107;
            border-radius: 8px;
        }
        .exception-section h4 {
            margin-bottom: 12px;
            color: #856404;
            font-size: 16px;
            font-weight: 600;
        }
        .exception-text {
            font-family: 'Courier New', monospace;
            font-size: 13px;
            color: #856404;
            white-space: pre-wrap;
            word-break: break-word;
        }
        .no-screenshot {
            padding: 60px 20px;
            text-align: center;
            background: #f8f9fa;
            border-radius: 12px;
            color: #888;
        }
        .no-screenshot i {
            font-size: 48px;
            margin-bottom: 16px;
            opacity: 0.5;
        }
        /* Modal for fullscreen image */
        .modal {
            display: none;
            position: fixed;
            z-index: 2000;
            left: 0;
            top: 0;
            width: 100%;
            height: 100%;
            background: rgba(0, 0, 0, 0.95);
            align-items: center;
            justify-content: center;
        }
        .modal.active {
            display: flex;
        }
        .modal img {
            max-width: 90%;
            max-height: 90%;
            object-fit: contain;
        }
        .modal-close {
            position: absolute;
            top: 20px;
            right: 30px;
            color: white;
            font-size: 40px;
            font-weight: bold;
            cursor: pointer;
        }
        .filter-section {
            margin-bottom: 20px;
            display: flex;
            gap: 12px;
            align-items: center;
        }
        .filter-btn {
            padding: 8px 16px;
            border: 2px solid #ddd;
            background: white;
            border-radius: 20px;
            cursor: pointer;
            transition: all 0.3s;
            font-weight: 500;
            font-size: 14px;
        }
        .filter-btn:hover {
            border-color: #667eea;
            background: #f5f7ff;
        }
        .filter-btn.active {
            background: #667eea;
            color: white;
            border-color: #667eea;
        }
        /* Scrollbar styling */
        ::-webkit-scrollbar {
            width: 8px;
            height: 8px;
        }
        ::-webkit-scrollbar-track {
            background: #f1f1f1;
            border-radius: 10px;
        }
        ::-webkit-scrollbar-thumb {
            background: #667eea;
            border-radius: 10px;
        }
        ::-webkit-scrollbar-thumb:hover {
            background: #764ba2;
        }
        @media (max-width: 768px) {
            .content-grid {
                grid-template-columns: 1fr;
            }
            .stats-grid {
                grid-template-columns: 1fr;
            }
        }
    </style>
</head>
<body>";
        }

        private static string GenerateNavigation()
        {
            return $@"
    <div class='nav-bar'>
        <div class='nav-logo'>
            <i class='fas fa-vial'></i>
            <span>Test Automation Report</span>
        </div>
        <div class='nav-links'>
            <a href='#'><i class='fas fa-home'></i> Dashboard</a>
            <a href='#'><i class='fas fa-chart-bar'></i> Analytics</a>
        </div>
    </div>";
        }

        private static string GenerateStatistics(int total, int passed, int failed, double duration)
        {
            string formattedDuration = FormatDuration(duration);
            
            return $@"
    <div class='container'>
        <div class='stats-grid'>
            <div class='stat-card'>
                <div class='stat-icon stat-total'>
                    <i class='fas fa-list-check'></i>
                </div>
                <div class='stat-info'>
                    <div class='stat-label'>Total Tests</div>
                    <div class='stat-value'>{total}</div>
                </div>
            </div>
            <div class='stat-card'>
                <div class='stat-icon stat-passed'>
                    <i class='fas fa-circle-check'></i>
                </div>
                <div class='stat-info'>
                    <div class='stat-label'>Passed</div>
                    <div class='stat-value'>{passed}</div>
                </div>
            </div>
            <div class='stat-card'>
                <div class='stat-icon stat-failed'>
                    <i class='fas fa-circle-xmark'></i>
                </div>
                <div class='stat-info'>
                    <div class='stat-label'>Failed</div>
                    <div class='stat-value'>{failed}</div>
                </div>
            </div>
            <div class='stat-card'>
                <div class='stat-icon stat-duration'>
                    <i class='fas fa-clock'></i>
                </div>
                <div class='stat-info'>
                    <div class='stat-label'>Duration</div>
                    <div class='stat-value'>{formattedDuration}</div>
                </div>
            </div>
        </div>";
        }

        private static string GenerateTestCasesList()
        {
            var sb = new StringBuilder();
            sb.AppendLine(@"
        <div class='content-grid'>
            <div class='test-list'>
                <h3><i class='fas fa-clipboard-list'></i> Test Cases</h3>
                <div class='filter-section'>
                    <button class='filter-btn active' data-filter='all'>All</button>
                    <button class='filter-btn' data-filter='passed'>Passed</button>
                    <button class='filter-btn' data-filter='failed'>Failed</button>
                </div>
                <div class='test-items'>");

            foreach (var testCase in testCases)
            {
                string statusClass = testCase.Status.ToLower() == "passed" ? "passed" : "failed";
                string icon = testCase.Status.ToLower() == "passed" 
                    ? "fa-circle-check" 
                    : "fa-circle-xmark";
                string testId = SanitizeId(testCase.TestName);

                sb.AppendLine($@"
                    <div class='test-item {statusClass}' data-status='{statusClass}' data-target='test-{testId}'>
                        <i class='fas {icon}'></i>
                        <span>{EscapeHtml(testCase.TestName)}</span>
                    </div>");
            }

            sb.AppendLine(@"
                </div>
            </div>
            <div class='test-details-container'>");

            return sb.ToString();
        }

        private static string GenerateTestCaseDetails()
        {
            var sb = new StringBuilder();

            foreach (var testCase in testCases)
            {
                string testId = SanitizeId(testCase.TestName);
                string statusClass = testCase.Status.ToLower() == "passed" ? "passed" : "failed";
                string statusText = testCase.Status;
                string duration = FormatDuration(testCase.Duration);
                string timestamp = testCase.Timestamp.ToString("yyyy-MM-dd HH:mm:ss");

                sb.AppendLine($@"
                <div id='test-{testId}' class='test-details' data-status='{statusClass}'>
                    <div class='test-header'>
                        <div class='test-title'>{EscapeHtml(testCase.TestName)}</div>
                        <div class='status-badge {statusClass}'>{statusText}</div>
                    </div>
                    
                    <div class='test-info-grid'>
                        <div class='info-item'>
                            <div class='info-label'>Duration</div>
                            <div class='info-value'><i class='fas fa-stopwatch'></i> {duration}</div>
                        </div>
                        <div class='info-item'>
                            <div class='info-label'>Timestamp</div>
                            <div class='info-value'><i class='fas fa-calendar'></i> {timestamp}</div>
                        </div>
                        <div class='info-item'>
                            <div class='info-label'>Status</div>
                            <div class='info-value'><i class='fas fa-flag'></i> {statusText}</div>
                        </div>
                    </div>");

                // Screenshot section
                if (!string.IsNullOrEmpty(testCase.OutputImagePath) && File.Exists(testCase.OutputImagePath))
                {
                    string relativePath =  $@"../Images/snapshots/{testCase.TestName}.png"; //GetRelativePath(htmlReportPath, testCase.OutputImagePath);
                    sb.AppendLine($@"
                    <div class='screenshot-section'>
                        <h4><i class='fas fa-image'></i> Output Screenshot</h4>
                        <div class='screenshot-container'>
                            <img src='{relativePath}' alt='Test Output' class='screenshot' data-fullscreen='true'>
                            <div class='screenshot-toolbar'>
                                <button class='toolbar-btn' onclick='downloadImage(""{relativePath}"", ""{testCase.TestName}.png"")' title='Download'>
                                    <i class='fas fa-download'></i>
                                </button>
                                <button class='toolbar-btn' onclick='openFullscreen(this)' title='Fullscreen'>
                                    <i class='fas fa-expand'></i>
                                </button>
                            </div>
                        </div>
                    </div>");
                }
                else
                {
                    sb.AppendLine(@"
                    <div class='screenshot-section'>
                        <h4><i class='fas fa-image'></i> Output Screenshot</h4>
                        <div class='no-screenshot'>
                            <i class='fas fa-image-slash'></i>
                            <div>No screenshot available</div>
                        </div>
                    </div>");
                }

                // Exception section
                if (!string.IsNullOrEmpty(testCase.Exception))
                {
                    sb.AppendLine($@"
                    <div class='exception-section'>
                        <h4><i class='fas fa-exclamation-triangle'></i> Exception Details</h4>
                        <div class='exception-text'>{EscapeHtml(testCase.Exception)}</div>
                    </div>");
                }

                sb.AppendLine(@"
                </div>");
            }

            sb.AppendLine(@"
            </div>
        </div>
    </div>");

            return sb.ToString();
        }

        private static string GenerateScripts()
        {
            return @"
    <!-- Image Modal -->
    <div id='imageModal' class='modal'>
        <span class='modal-close' onclick='closeModal()'>&times;</span>
        <img id='modalImage' src='' alt='Full Screen'>
    </div>

    <script>
        // Test case selection
        document.querySelectorAll('.test-item').forEach(item => {
            item.addEventListener('click', function() {
                const targetId = this.getAttribute('data-target');
                
                // Update active states
                document.querySelectorAll('.test-item').forEach(i => i.classList.remove('active'));
                document.querySelectorAll('.test-details').forEach(d => d.classList.remove('active'));
                
                this.classList.add('active');
                document.getElementById(targetId).classList.add('active');
            });
        });

        // Click first test by default
        const firstTest = document.querySelector('.test-item');
        if (firstTest) firstTest.click();

        // Filter functionality
        document.querySelectorAll('.filter-btn').forEach(btn => {
            btn.addEventListener('click', function() {
                const filter = this.getAttribute('data-filter');
                
                // Update button states
                document.querySelectorAll('.filter-btn').forEach(b => b.classList.remove('active'));
                this.classList.add('active');
                
                // Filter test items
                document.querySelectorAll('.test-item').forEach(item => {
                    const status = item.getAttribute('data-status');
                    if (filter === 'all' || status === filter) {
                        item.style.display = 'flex';
                    } else {
                        item.style.display = 'none';
                    }
                });
            });
        });

        // Fullscreen modal
        function openFullscreen(btn) {
            const img = btn.closest('.screenshot-container').querySelector('img');
            const modal = document.getElementById('imageModal');
            const modalImg = document.getElementById('modalImage');
            modal.classList.add('active');
            modalImg.src = img.src;
        }

        function closeModal() {
            document.getElementById('imageModal').classList.remove('active');
        }

        // Click on image to open fullscreen
        document.querySelectorAll('.screenshot[data-fullscreen]').forEach(img => {
            img.addEventListener('click', function() {
                const modal = document.getElementById('imageModal');
                const modalImg = document.getElementById('modalImage');
                modal.classList.add('active');
                modalImg.src = this.src;
            });
        });

        // Close modal on click outside
        document.getElementById('imageModal').addEventListener('click', function(e) {
            if (e.target === this) closeModal();
        });

        // Escape key to close modal
        document.addEventListener('keydown', function(e) {
            if (e.key === 'Escape') closeModal();
        });

        // Download image function
        function downloadImage(src, filename) {
            const a = document.createElement('a');
            a.href = src;
            a.download = filename || 'screenshot.png';
            document.body.appendChild(a);
            a.click();
            document.body.removeChild(a);
        }

        // Keyboard navigation
        document.addEventListener('keydown', function(e) {
            if (e.target.tagName === 'INPUT') return;
            
            const items = Array.from(document.querySelectorAll('.test-item')).filter(i => i.style.display !== 'none');
            const activeItem = document.querySelector('.test-item.active');
            const currentIndex = items.indexOf(activeItem);
            
            if (e.key === 'ArrowDown' || e.key === 'j') {
                e.preventDefault();
                const nextIndex = (currentIndex + 1) % items.length;
                items[nextIndex].click();
                items[nextIndex].scrollIntoView({ block: 'nearest' });
            } else if (e.key === 'ArrowUp' || e.key === 'k') {
                e.preventDefault();
                const prevIndex = (currentIndex - 1 + items.length) % items.length;
                items[prevIndex].click();
                items[prevIndex].scrollIntoView({ block: 'nearest' });
            }
        });
    </script>";
        }

        private static string GenerateHtmlFooter()
        {
            return @"
</body>
</html>";
        }

        private static string FormatDuration(double seconds)
        {
            if (seconds < 1)
                return $"{(seconds * 1000):0}ms";
            if (seconds < 60)
                return $"{seconds:0.00}s";
            if (seconds < 3600)
            {
                int mins = (int)(seconds / 60);
                int secs = (int)(seconds % 60);
                return $"{mins}m {secs}s";
            }
            int hours = (int)(seconds / 3600);
            int minutes = (int)((seconds % 3600) / 60);
            return $"{hours}h {minutes}m";
        }

        private static string SanitizeId(string input)
        {
            return input.Replace(" ", "_")
                       .Replace("-", "_")
                       .Replace(".", "_")
                       .Replace("(", "")
                       .Replace(")", "");
        }

        private static string EscapeHtml(string text)
        {
            return text.Replace("&", "&amp;")
                      .Replace("<", "&lt;")
                      .Replace(">", "&gt;")
                      .Replace("\"", "&quot;")
                      .Replace("'", "&#39;");
        }

        private static string GetRelativePath(string fromPath, string toPath)
        {
            if (string.IsNullOrEmpty(fromPath) || string.IsNullOrEmpty(toPath))
                return toPath;

            Uri fromUri = new Uri(Path.GetDirectoryName(fromPath) + Path.DirectorySeparatorChar);
            Uri toUri = new Uri(toPath);
            Uri relativeUri = fromUri.MakeRelativeUri(toUri);
            return Uri.UnescapeDataString(relativeUri.ToString().Replace('/', Path.DirectorySeparatorChar));
        }

        /// <summary>
        /// Get the report file path.
        /// </summary>
        public static string GetReportPath() => htmlReportPath;

        /// <summary>
        /// Get test statistics.
        /// </summary>
        public static (int total, int passed, int failed) GetStatistics()
        {
            int total = testCases.Count;
            int passed = testCases.Count(tc => tc.Status == "Passed");
            int failed = testCases.Count(tc => tc.Status == "Failed" || tc.Status == "Error");
            return (total, passed, failed);
        }
    }

    /// <summary>
    /// Test case data model.
    /// </summary>
    internal class TestCaseData
    {
        public string TestName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Exception { get; set; } = string.Empty;
        public string OutputImagePath { get; set; } = string.Empty;
        public double Duration { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
