using System;

namespace Syncfusion.UITestHelpers.NUnit;

public class DataBridge
{
        private static List<Tuple<string, double>> testDurations1 = new List<Tuple<string, double>>(); // Stores (TestName, Duration)
        public static List<Tuple<string, double>> testDurations = new List<Tuple<string, double>>(); // Stores (TestName, Duration)
        public static List<Tuple<string, double>> testStatuses = new List<Tuple<string, double>>(); // Stores test name + status
        public static List<Tuple<string, double>> testExecutionTimes = new List<Tuple<string, double>>(); // Test name + execution time
        //public static List<Tuple<string, string>> testException = new List<Tuple<string, string>>(); // Test name + execution time
        public static string testException;
        public static Dictionary<string,string> testStatusByName = new Dictionary<string,string>();
        public static string testDetailsTable;
        public static double executionTime;
        public static double totalExecutionTime;
        public static DateTime testStartTime;
        public static DateTime testEndTime;
        public static DateTime testExecutionTime;
        public static string report;
        public static string htmlhomepage;
        public static string htmldashbard;
        public static string updateStats;
        public static int totalTests;
        public static int passedTests;
        public static int failedTests;
        public static int errorTests;
        public static bool IsInitialized = false;
        public static string name;
        public static string Classname;
        public static string status;
        public static List<(string testName, string exception)> testCases = new List<(string, string)>();
        public static Dictionary<string, string> testCategories = new Dictionary<string, string>(); // Stores (TestName, Category)

        public static void InitializeReport()
        {
        }
}
