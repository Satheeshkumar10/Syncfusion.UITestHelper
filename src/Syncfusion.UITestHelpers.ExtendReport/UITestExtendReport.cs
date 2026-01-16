 
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using System.Text;
using NUnit.Framework.Internal;
using NUnit.Framework.Internal.Commands;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using System.Net;
using System.IO;
using Syncfusion.UITestHelpers.NUnit;
 
 
namespace Syncfusion.UITestHelpers.ExtendReport
{

    public static class UITestExtendReport
    {
        public static void UpdateTestResult(string name, string status, string testException)
        {
            // Update per-test status map
            DataBridge.testStatusByName[name] = status;
 
            // Ensure unique test cases and update with specific exception
            var existingIndex = DataBridge.testCases.FindIndex(tc => tc.testName == name);
            if (existingIndex != -1)
                DataBridge.testCases[existingIndex] = (name, testException);
            else
                DataBridge.testCases.Add((name, testException));
 
            // Build HTML content
            StringBuilder htmlcontent = new StringBuilder();
            htmlcontent.AppendLine(@"<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Home - Test Cases</title>
    <link href='https://fonts.googleapis.com/icon?family=Material+Icons' rel='stylesheet'>
    <link rel='stylesheet' href='https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0-beta3/css/all.min.css'>
    <style>
        body {
            font-family: 'Roboto', sans-serif;
            margin: 0;
            padding: 0;
            background-color: #f5f5f5;
            color: #333;
            display: flex;
            flex-direction: column;
            height: 100vh;
        }
        nav {
            background-color: #6200ea;
            color: white;
            padding: 16px;
            position: sticky;
            top: 0;
            z-index: 1000;
        }
        nav a {
            color: white;
            text-decoration: none;
            font-weight: bold;
            margin: 0 16px;
            transition: 0.3s;
            padding: 8px 16px;
            border-radius: 4px;
        }
        nav a:hover {
            background-color: rgba(255, 255, 255, 0.1);
        }
        .container {
            display: flex;
            flex: 1;
            padding: 20px;
            gap: 30px;
        }
        .test-cases {
            background-color: #ffffff;
            padding: 20px;
            border-radius: 8px;
            box-shadow: 0 2px 5px rgba(0, 0, 0, 0.1);
            width: 25%;
            overflow-y: auto;
        }
        .test-cases ul {
            list-style-type: none;
            padding: 0;
        }
        .test-cases li {
            padding: 8px 0;
            border-bottom: 1px solid #eee;
            margin-bottom: 8px;
            cursor: pointer;
        }
        .test-cases li:hover {
            background-color: #f1f1f1;
        }
        .test-cases li:focus {
            outline: 2px solid #6200ea;
            outline-offset: 2px;
            background-color: #eef3ff;
        }
.test-cases {
    background-color: #ffffff;
    padding: 20px;
    border-radius: 8px;
    box-shadow: 0 2px 5px rgba(0, 0, 0, 0.1);
    width: 25%;
    height: 80vh; /* Fixed height */
    overflow-y: auto; /* Scrollable */
}
 
/* Test Case Details (Should NOT Scroll) */
.test-case-table {
    background-color: #ffffff;
    padding: 20px;
    border-radius: 8px;
    box-shadow: 0 2px 5px rgba(0, 0, 0, 0.1);
    flex: 1;
    height: auto; /* Ensures it doesn't scroll */
    overflow-y: hidden; /* Prevents scrolling */
    position: sticky;
    top: 20px; /* Keeps it visible when scrolling */
    display: none;
}
.nav-logo {
    height: 40px; /* Adjust size as needed */
    margin-right: 16px;
    vertical-align: middle;
}
nav a img {
    display: inline-block;
}
 
        .test-case-table {
            background-color: #ffffff;
            padding: 20px;
            border-radius: 8px;
            box-shadow: 0 2px 5px rgba(0, 0, 0, 0.1);
            flex: 1;
            display: none;
            overflow-y: auto;
        }
        table {
            width: 100%;
            border-collapse: collapse;
            margin: 20px 0;
        }
        th, td {
            padding: 12px;
            text-align: left;
            border-bottom: 1px solid #ddd;
        }
        th {
            background-color: #6200ea;
            color: white;
        }
 
        .test-cases {
    background-color: #ffffff;
    padding: 20px;
    border-radius: 8px;
    box-shadow: 0 2px 5px rgba(0, 0, 0, 0.1);
    width: 25%;
    height: 80vh; /* Fixed height to enable scrolling */
    overflow-y: auto; /* Enable vertical scrolling */
}
        .stats {
            display: flex;
            justify-content: space-between;
            align-items: center;
            background: #ffffff;
            padding: 10px 16px;
            border-radius: 12px 12px 0 0;
            box-shadow: 0 -4px 10px rgba(0,0,0,.06);
            margin-top: 16px;
            position: sticky;
            bottom: 0;
            width: 98%;
            gap: 12px;
            flex-wrap: nowrap;
            backdrop-filter: blur(4px);
        }
        .stats div {
            display: flex;
            align-items: center;
            gap: 8px;
        }
        .stats div i {
            font-size: 24px;
            color: inherit; /* inherit chip-specific color so icons aren't purple */
        }
        .zoom-icon { cursor: pointer; margin-right: 6px; }
        .head-btn { background:#2fa4b3; color:#fff; border:none; padding:4px 8px; border-radius:4px; cursor:pointer; font-size:12px; margin-left:8px; }
        .head-btn:focus { outline: 2px solid #000; }
        .case-header { display: flex; align-items: center; justify-content: space-between; margin: 6px 0 0; }
        .error-badge { background: #ffe1e1; color: #b00020; border: 1px solid #f5b5b5; padding: 6px 10px; border-radius: 6px; font-size: 12px; max-width: 50%; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
 
        /* Enhanced footer stat cards */
        .stats { gap: 12px; }
        .stats .stat { display:flex; align-items:center; justify-content:center; gap:10px; padding:10px 14px; border-radius:12px; box-shadow: 0 2px 6px rgba(0,0,0,.08); border: 1px solid rgba(0,0,0,.06); flex:0 0 auto; max-width:none; min-height:40px; font-size:14px; }
        .stats .stat input[type='checkbox']{ width:18px; height:18px; }
        .stats .stat label{ display:flex; align-items:center; gap:10px; }
 
        @media (max-width: 900px){
            .stats { position: static; border-radius: 12px; justify-content:center; }
            .stats .stat { flex: 1 1 240px; }
        }
 
        .stat-all { background:#fff7cc; border-color:#fde68a; }
        .stat-all label { color:#92400e; font-weight:600; }
        .stat-all input{ accent-color:#eab308; }
 
        .stat-failed { background:#ffe4e4; border-color:#fecaca; }
        .stat-failed label { color:#b91c1c; font-weight:600; }
        .stat-failed input{ accent-color:#ef4444; }
 
        .stat-passed { background:#d1fae5; border-color:#bbf7d0; }
        .stat-passed label { color:#065f46; font-weight:600; }
        .stat-passed input{ accent-color:#10b981; }
 
        /* pass/fail circle icons */
        .icon-pass { color:#16a34a; } /* green */
        .icon-fail { color:#dc2626; } /* red */
        .icon-all  { color:#b45309; } /* amber */
 
        /* Additional colorized UI for list and details */
        .container { gap:24px; }
        .test-cases { background: linear-gradient(180deg,#f3f0ff 0%, #ffffff 60%); border:1px solid #e5e7eb; }
        .test-cases h3 { margin:0 0 10px; color:#4c1d95; }
        .test-cases li { border-radius:8px; padding:10px 12px; border:1px solid transparent; }
        .test-cases li:hover { background:#f1f5ff; border-color:#e5e7eb; }
        .test-cases li[data-status='Passed'] { color:#065f46; }
        .test-cases li[data-status='Failed'] { color:#b91c1c; }
 
        .test-case-table { background: linear-gradient(180deg,#ffffff 0%, #fbfbff 100%); border:1px solid #e5e7eb; border-left:4px solid #6200ea; }
        .test-case-table h3 { color:#4c1d95; }
        table thead th { background:#2fa4b3; color:#fff; }
        table tbody td { background:#ffffff; }
    </style>
    </style>
</head>
<body>
 
<nav>
    <a href='home.html'><img src='../Images/logo.png' alt='Logo' class='nav-logo'></a>
    <a href='home.html'>Home</a>
    <a href='dashboard.html'>Dashboard</a>
</nav>
 
<div class='container'>
    <div class='test-cases'>
        <h3>Test Cases List</h3>
        <ul id='testcaseslist'>");
 
            // Generate Test Cases List with per-test status
            foreach (var kv in DataBridge.testStatusByName)
            {
                var testCase = kv.Key;
                var st = kv.Value;
                string sanitizedTest = testCase.Replace(" ", "_").Replace("-", "_");
                htmlcontent.AppendLine($"<li class='tc-item' role='button' tabindex='0' data-target='{sanitizedTest}' data-status='{st}' onclick=\"showTestCaseDetails('{sanitizedTest}')\" onkeydown=\"if(event.key==='Enter'||event.key===' '){{event.preventDefault();showTestCaseDetails('{sanitizedTest}');}}\">{testCase}: {st}</li>");
            }
 
            htmlcontent.AppendLine(@"</ul>
    </div>");
 
            // Generate Test Case Result Sections with error details
            foreach (var (testCase, exception) in DataBridge.testCases)
            {
                string sanitizedTest = testCase.Replace(" ", "_").Replace("-", "_");
                var st = DataBridge.testStatusByName.TryGetValue(testCase, out var s) ? s : string.Empty;
                var exceptionEncoded = string.IsNullOrWhiteSpace(exception) ? string.Empty : WebUtility.HtmlEncode(exception);
                htmlcontent.AppendLine($@"
    <div id='{sanitizedTest}' class='test-case-table'>
        <div class='case-header'>
            <h3 style='margin:0'>{testCase} Results</h3>
            {(st == "Failed" || st == "Error" ? "<span class='error-badge'>" + st + "</span>" : string.Empty)}
        </div>
        <table>
            <thead>
                <tr>
                    <th style='background: #6200ea; color: #fff;'>Expected Image</th>
                    <th style='background: #6200ea; color: #fff;'>Output Image</th>
                    <th style='background: #6200ea; color: #fff;'>Differences Image</th>
                </tr>
            </thead>
            <tbody>
                <tr>
                    <td><img src='../Images/snapshots/{testCase}.png' width='300' tabindex='0' data-filename='{testCase}-expected.png'></td>
                    <td><img src='../Images/snapshots-output/{testCase}.png' width='300' tabindex='0' data-filename='{testCase}-output.png'></td>
                    <td><img src='../Images/snapshots-diff/{testCase}-diff.png' width='300' tabindex='0' data-filename='{testCase}-diff.png'></td>
                </tr>
            </tbody>
</table>");
                if (!string.IsNullOrEmpty(exceptionEncoded))
                {
                    htmlcontent.AppendLine(
                        $"<div style='margin-top:14px'><details><summary style='font-weight:bold;color:#b00020'>Error details</summary><pre style='font-size:13px;background:#f9eaea;padding:0.75em;border-radius:4px;max-width:650px;overflow-x:auto;'>{exceptionEncoded}</pre></details></div>");
                }
                htmlcontent.AppendLine("</div>");
                
            }
 
            htmlcontent.AppendLine(@"
</div>
 
<div class='stats'>
    <div class='stat stat-all'>
        <input type='checkbox' id='filterAll' checked>
        <label for='filterAll'><i class='fas fa-list icon-all'></i> Total Ran: <span id='totalTests' data-value='{totalTests}'>0</span></label>
    </div>
    <div class='stat stat-failed'>
        <input type='checkbox' id='filterFailed'>
        <label for='filterFailed'><i class='fa-solid fa-circle-xmark icon-fail'></i> Total Failed: <span id='failedTests' data-value='{failedTests}'>0</span></label>
    </div>
    <div class='stat stat-passed'>
        <input type='checkbox' id='filterPassed'>
        <label for='filterPassed'><i class='fa-solid fa-circle-check icon-pass'></i> Total Passed: <span id='passedTests' data-value='{passedTests}'>0</span></label>
    </div>
</div>
<script src='updateStats.js'></script>
<script>
// Simple exclusive filter for the Test Cases List
document.addEventListener('DOMContentLoaded', function(){
  const list = document.getElementById('testcaseslist');
  const getItems = () => Array.from(list ? list.querySelectorAll('li.tc-item') : []);
  const ids = ['filterAll','filterPassed','filterFailed'];
  function setExclusive(activeId){
    ids.forEach(id => { const el = document.getElementById(id); if(el) el.checked = (id === activeId); });
  }
  function applyFilter(kind){
    const items = getItems();
    items.forEach(li => {
      const st = (li.getAttribute('data-status')||'').toLowerCase();
      let show = true;
      if(kind==='passed') show = st==='passed';
      else if(kind==='failed') show = st==='failed';
      else show = true; // all
      li.style.display = show ? '' : 'none';
    });
    // Hide any open details that don't match the filter
    if(kind!=='all'){
      document.querySelectorAll('.test-case-table').forEach(div => {
        const li = getItems().find(x => x.getAttribute('data-target') === div.id);
        if(li && li.style.display==='none') div.style.display='none';
      });
    }
  }
  function wire(id, kind){
    const el = document.getElementById(id);
    if(!el) return;
    el.addEventListener('change', function(){
      if(!el.checked) el.checked = true; // keep one active
      setExclusive(id);
      applyFilter(kind);
    });
  }
  wire('filterAll','all');
  wire('filterPassed','passed');
  wire('filterFailed','failed');
  applyFilter('all');
});
</script>
 
</body>
</html>");
 
            // Ensure directory exists before writing the file
            if (!Directory.Exists(DataBridge.report))
                Directory.CreateDirectory(DataBridge.report);
            File.WriteAllText(DataBridge.htmlhomepage, htmlcontent.ToString());
        }
 
 
        public static void UpdateTestData(string name, double executionTime)
        {
            // Add or update execution time for this test case
            var idx = DataBridge.testExecutionTimes.FindIndex(t => t.Item1 == name);
            if (idx >= 0)
                DataBridge.testExecutionTimes[idx] = new Tuple<string, double>(name, executionTime);
            else
                DataBridge.testExecutionTimes.Add(new Tuple<string, double>(name, executionTime));
 
            // Recompute total runtime across all tests gathered so far
            DataBridge.totalExecutionTime = DataBridge.testExecutionTimes.Sum(t => t.Item2);
 
            // Generate HTML Report
            StringBuilder htmlcontent1 = new StringBuilder();
            htmlcontent1.AppendLine(@"<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Test Report</title>
    <style>
        body { font-family: 'Arial', sans-serif; background-color: #f5f5f5; color: #333; padding: 20px; }
 
        nav {
            background-color: #6200ea;
            color: white;
            padding: 16px;
            position: sticky;
            top: 0;
            z-index: 1000;
        }
        nav a {
            color: white;
            text-decoration: none;
            font-weight: bold;
            margin: 0 16px;
            transition: 0.3s;
            padding: 8px 16px;
            border-radius: 4px;
        }
        nav a:hover {
            background-color: rgba(255, 255, 255, 0.1);
        }
        table { width: 100%; border-collapse: collapse; margin: 20px 0; background: white; }
        th, td { padding: 12px; text-align: left; border-bottom: 1px solid #ddd; }
        th { background: #6200ea; color: white; }
        .container { display: flex; flex-wrap: wrap; gap: 20px; }
        .summary, .testcase-detail-table { background: white; padding: 20px; border-radius: 8px; box-shadow: 0 2px 5px rgba(0, 0, 0, 0.1); width: 45%; }
        h3 { margin-bottom: 10px; }
    </style>
</head>
<body>
<nav>
    <a href=""home.html"">
        <img src=""../Images/logo.png"" alt=""Logo"" class=""nav-logo"">
    </a>
    <a href='home.html'>Home</a>
    <a href='dashboard.html'>Dashboard</a>
</nav>
 
<h2>Automated Test Execution Report</h2>
 
<div class='container'>
 
    <!-- Summary Table -->
    <div class='summary'>
        <h3>Status Summary</h3>
        <table class='table-list'>
            <thead>
                <tr><th>Status</th><th>Count</th></tr>
            </thead>
            <tbody>
                <tr><td>Passed</td><td>" + DataBridge.passedTests + @"</td></tr>
                <tr><td>Failed</td><td>" + DataBridge.failedTests + @"</td></tr>
                <tr><td>Total</td><td>" + DataBridge.totalTests + @"</td></tr>
            </tbody>
        </table>
    </div>
 
    <!-- Test Case List with Execution Time -->
    <div class='testcase-detail-table'>
        <h3>Test Cases List with Execution Time</h3>
       <table border='1'>
            <tr>
                <th>Total Test Runtime</th>
            </tr>
            <tr>");
            string exce = $"<td>{FormatDurationWithUnit(DataBridge.totalExecutionTime)}</td>";
            htmlcontent1.AppendLine(exce);
            htmlcontent1.AppendLine(@"
            </tr>
        </table>
 
        <table border='1'>
            <tr>
                <th>Test Case Name</th>
                <th>Duration</th>
            </tr>
            ");
 
            // Build details rows from accumulated execution times
            var rowsSb = new StringBuilder();
            var ordered = DataBridge.testExecutionTimes
                .OrderByDescending(t => (DataBridge.testStatusByName.ContainsKey(t.Item1) && (DataBridge.testStatusByName[t.Item1] == "Failed" || DataBridge.testStatusByName[t.Item1] == "Error")) ? 1 : 0)
                .ThenByDescending(t => t.Item2);
            foreach (var (testCase, execTime) in ordered)
            {
            rowsSb.AppendLine($"<tr><td>{testCase}</td><td>{FormatDurationWithUnit(execTime)}</td></tr>");
            }
            DataBridge.testDetailsTable = rowsSb.ToString();
            htmlcontent1.AppendLine(DataBridge.testDetailsTable);
 
            htmlcontent1.AppendLine(@"
        </table>
</div>
 
</div>
 
</body>
</html>");
 
            // **Save HTML Report**
            if (!System.IO.Directory.Exists(DataBridge.report))
            {
                System.IO.Directory.CreateDirectory(DataBridge.report);
            }
            System.IO.File.WriteAllText(DataBridge.htmldashbard, htmlcontent1.ToString());
        }
 
        // Format duration with unit helper
        private static string FormatDurationWithUnit(double seconds)
        {
            if (seconds < 60)
                return $"{seconds:0}s";
            if (seconds < 3600)
                return $"{Math.Floor(seconds / 60)} min {seconds % 60:0}s";
            return $"{Math.Floor(seconds / 3600)} h {Math.Floor((seconds % 3600) / 60)} min";
        }
 
 
        public static void jsforreport()
        {
 
            // Generate updated stats script
            string script = $@"
document.addEventListener('DOMContentLoaded', function() {{
    // Update stats
    var el;
    if (el = document.getElementById('totalTests')) el.innerText = {DataBridge.totalTests};
    if (el = document.getElementById('failedTests')) el.innerText = {DataBridge.failedTests};
    if (el = document.getElementById('errorTests')) el.innerText = {DataBridge.errorTests};
    if (el = document.getElementById('passedTests')) el.innerText = {DataBridge.passedTests};
 
    // Keyboard navigation across the page (no initial click required)
    var list = document.getElementById('testcaseslist');
    var items = [];
    function refresh() {{
        items = list ? Array.from(list.querySelectorAll('li')) : [];
        items.forEach(function(li) {{ if (!li.hasAttribute('tabindex')) li.setAttribute('tabindex','0'); }});
    }}
    function indexOfActive() {{ return items.indexOf(document.activeElement); }}
    function focusAt(i) {{
        if (!items.length) return;
        if (i < 0) i = items.length - 1;
        if (i >= items.length) i = 0;
        items[i].focus();
        items[i].scrollIntoView({{ block: 'nearest' }});
    }}
    function showFromLi(li) {{
        if (!li) return;
        var id = li.getAttribute('data-target');
        if (!id) {{
            var txt = (li.textContent || '').trim();
            id = txt.replace(/\s+/g,'_').replace(/-/g,'_');
        }}
        if (id) showTestCaseDetails(id);
    }}
    function activateAt(i) {{
        if (!items.length) return;
        if (i < 0) i = items.length - 1;
        if (i >= items.length) i = 0;
        focusAt(i);
        showFromLi(items[i]);
    }}
 
    refresh();
 
    document.addEventListener('keydown', function(e) {{
        if (e.altKey || e.ctrlKey || e.metaKey) return;
        if (!items.length) return;
        // Down/Up to navigate and auto-open without extra key
        if (e.key === 'ArrowDown' || e.key === 'j') {{
            e.preventDefault();
            var idx = indexOfActive();
            if (idx === -1) activateAt(0); else activateAt(idx + 1);
        }} else if (e.key === 'ArrowUp' || e.key === 'k') {{
            e.preventDefault();
            var idx2 = indexOfActive();
            if (idx2 === -1) activateAt(items.length - 1); else activateAt(idx2 - 1);
        }} else if (e.key === 'Home') {{
            e.preventDefault();
            activateAt(0);
        }} else if (e.key === 'End') {{
            e.preventDefault();
            activateAt(items.length - 1);
        }} else if (e.key === 'Enter' || e.key === ' ') {{
            // Activate focused list item explicitly
            var ae = document.activeElement;
            if (items.indexOf(ae) !== -1) {{
                e.preventDefault();
                showFromLi(ae);
            }}
        }}
    }});
 
    // Right-click image to save; 's' to save focused; 'o' to open
    function downloadImage(url, filename) {{
        const a = document.createElement('a');
        a.href = url;
        a.download = filename || 'image.png';
        document.body.appendChild(a);
        a.click();
        a.remove();
    }}
 
    document.addEventListener('contextmenu', function(e){{
        const img = e.target && e.target.closest ? e.target.closest('img') : null;
        if(!img) return;
        e.preventDefault();
        const src = img.getAttribute('src');
        const name = img.getAttribute('data-filename') || (src.split('/') .pop()||'image.png');
        downloadImage(src, name);
    }});
 
    document.addEventListener('keydown', function(e){{
        if (e.altKey || e.ctrlKey || e.metaKey) return;
        const ae = document.activeElement;
        if (!ae || ae.tagName !== 'IMG') return;
        const src = ae.getAttribute('src');
        const name = ae.getAttribute('data-filename') || (src.split('/') .pop()||'image.png');
        if (e.key === 's' || e.key === 'S') {{ e.preventDefault(); downloadImage(src, name); }}
        else if (e.key === 'o' || e.key === 'O') {{ e.preventDefault(); window.open(src, '_blank'); }}
    }});
 
    // Click output image to save it as expected (picker first, then confirm inside save)
    document.addEventListener('click', function(e){{
        const img = e.target && e.target.closest ? e.target.closest('img') : null;
        if(!img) return;
        const src = img.getAttribute('src') || '';
        if (src.indexOf('snapshots-output/') !== -1 && src.endsWith('.png')) {{
            e.preventDefault();
            const file = src.substring(src.lastIndexOf('/')+1);
            const testName = file.replace(/\.png$/, '');
            saveOutputAsExpected(testName);
        }}
    }});
 
    // Persistent handle via IndexedDB so subsequent clicks don't prompt
    async function idbOpen() {{
        return await new Promise(function(resolve, reject) {{
            const req = indexedDB.open('uitest-report-db', 1);
            req.onupgradeneeded = function() {{
                const db = req.result;
                if (!db.objectStoreNames.contains('handles')) db.createObjectStore('handles');
            }};
            req.onsuccess = function() {{ resolve(req.result); }};
            req.onerror = function(e) {{ reject(e); }};
        }});
    }}
    async function idbGet(key) {{
        const db = await idbOpen();
        return await new Promise(function(resolve, reject) {{
            const tx = db.transaction('handles', 'readonly');
            const store = tx.objectStore('handles');
            const getReq = store.get(key);
            getReq.onsuccess = function() {{ resolve(getReq.result || null); }};
            getReq.onerror = function(e) {{ reject(e); }};
        }});
    }}
    async function idbSet(key, value) {{
        const db = await idbOpen();
        return await new Promise(function(resolve, reject) {{
            const tx = db.transaction('handles', 'readwrite');
            const store = tx.objectStore('handles');
            const putReq = store.put(value, key);
            putReq.onsuccess = function() {{ resolve(true); }};
            putReq.onerror = function(e) {{ reject(e); }};
        }});
    }}
 
    async function verifyWritePerm(handle) {{
        if (!handle) return false;
        try {{
            const q = await handle.queryPermission({{ mode: 'readwrite' }});
            if (q === 'granted') return true;
            const r = await handle.requestPermission({{ mode: 'readwrite' }});
            return r === 'granted';
        }} catch {{ return false; }}
    }}
 
    // File System Access API based save (copies output -> expected)
    async function ensureImagesRoot() {{
        // Always open the picker so the user can choose the folder each time
        const picked = await window.showDirectoryPicker();
        if (!(await verifyWritePerm(picked))) throw new Error('Write permission denied');
        return picked;
    }}
    // Ensure or create a child directory under root; if name is null/empty, return root
    async function getDir(root, name) {{
        if (!name) return root;
        try {{
            return await root.getDirectoryHandle(name, {{ create: true }});
        }} catch (e) {{
            console.warn('getDir failed for', name, e);
            throw e;
        }}
    }}
 
    // Resolve the correct Images root based on the folder the user picked
    async function getImagesRoot(rootPicked) {{
        try {{
            return await rootPicked.getDirectoryHandle('Images', {{ create: false }});
        }} catch (_) {{
            const name = (rootPicked.name || '').toLowerCase();
            if (name === 'images') return rootPicked;
            return null;
        }}
    }}
 
    async function saveOutputAsExpected(testCaseName) {{
        try {{
            const rootPicked = await ensureImagesRoot();
            const ok = confirm('Resave output image as expected for ' + testCaseName + '?');
            if (!ok) return;
 
            // Locate Images root
            const imagesRoot = await getImagesRoot(rootPicked);
            if (!imagesRoot) {{
                alert('Please select the folder that contains the Images directory (or select the Images folder itself).');
                return;
            }}
 
            // Ensure source and destination folders
            let outDir;
            try {{
                outDir = await imagesRoot.getDirectoryHandle('snapshots-output', {{ create: false }});
            }} catch (_) {{
                alert('Folder not found: Images/snapshots-output');
                return;
            }}
            const expDir = await imagesRoot.getDirectoryHandle('snapshots', {{ create: true }});
 
            // Read output image and write to expected
            let outFileHandle;
            try {{
                outFileHandle = await outDir.getFileHandle(testCaseName + '.png');
            }} catch (_) {{
                alert('File not found: Images/snapshots-output/' + testCaseName + '.png');
                return;
            }}
            const outFile = await outFileHandle.getFile();
            const buf = await outFile.arrayBuffer();
 
            const expFileHandle = await expDir.getFileHandle(testCaseName + '.png', {{ create: true }});
            const writable = await expFileHandle.createWritable();
            await writable.write(new Uint8Array(buf));
            await writable.close();
            alert('Saved ' + testCaseName + '.png to expected.');
        }} catch (err) {{
            console.error('Save failed', err);
            alert('Save failed: ' + (err && err.name ? err.name + ': ' : '') + (err && err.message ? err.message : err));
        }}
    }}
 
 
 
}});
function showTestCaseDetails(testCaseId) {{
    console.log('Clicked test case:', testCaseId);
    document.querySelectorAll('.test-case-table').forEach(function(result) {{ result.style.display = 'none'; }});
    var selectedTestCase = document.getElementById(testCaseId);
    if (selectedTestCase) {{
        selectedTestCase.style.display = 'block';
    }} else {{
        console.error('Test case details not found for:', testCaseId);
    }}
}}";
 
            // Ensure the script is written correctly
            if (!Directory.Exists(DataBridge.report))
                Directory.CreateDirectory(DataBridge.report);
            File.WriteAllText(DataBridge.updateStats, script);
        }
        // List to Store Test Information
        private static List<TestInfo> testInfos = new List<TestInfo>();
 
        // Log Test Result Method
        public static void LogTestResult(string testName, string status)
        {
            DataBridge.testEndTime = DateTime.Now;
            TimeSpan duration = DataBridge.testEndTime - DataBridge.testStartTime;
 
            // Using TestContext.CurrentContext.Test.Name is unnecessary here; removing unused assignment.
            double testDuration = duration.TotalSeconds;
            var testInfo = new TestInfo
            {
                Name = testName,
                Status = status,
                Duration = testDuration
            };
            testInfos.Add(testInfo);
        }
 
 
 
        public static void DurationEachTestCases()
        {
            DataBridge.testEndTime = DateTime.Now;
            TimeSpan duration = DataBridge.testEndTime - DataBridge.testStartTime;
 
            string testName = TestContext.CurrentContext.Test.Name;
            double testDuration = duration.TotalSeconds;
 
            DataBridge.testDurations.Add(new Tuple<string, double>(testName, testDuration)); // Store test name and duration
 
            // Log each test duration in Extent Report
            ///$"Test :  '{testName}' Duration: {testDuration} seconds";
        }
 
    }
 
    // Test Information Class
    public class TestInfo
    {
        public string Name { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public double Duration { get; set; } // Duration in seconds
    }
 
    [Serializable]
    public enum Status
    {
        Pass,
        Fail,
        Fatal,
        Error,
        Warning,
        Info,
        Skip,
        Debug
    }
 
}
 
 