using System;
using System.Collections.Generic;

namespace Syncfusion.UITestHelpers.AssertVerification
{
    /// <summary>
    /// Represents test case data with associated assert actions
    /// </summary>
    public class TestCaseAssertData
    {
        /// <summary>
        /// Name of the test case
        /// </summary>
        public string TestName { get; set; } = string.Empty;

        /// <summary>
        /// Class name containing the test
        /// </summary>
        public string ClassName { get; set; } = string.Empty;

        /// <summary>
        /// Test category (for grouping tests)
        /// </summary>
        public string Category { get; set; } = "Uncategorized";

        /// <summary>
        /// Overall test status (Passed/Failed/Error)
        /// </summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>
        /// Test start time
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// Test end time
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// Test execution duration in seconds
        /// </summary>
        public double Duration { get; set; }

        /// <summary>
        /// List of assert actions performed in this test
        /// </summary>
        public List<AssertAction> AssertActions { get; set; } = new List<AssertAction>();

        /// <summary>
        /// Total number of assertions
        /// </summary>
        public int TotalAsserts => AssertActions.Count;

        /// <summary>
        /// Number of passed assertions
        /// </summary>
        public int PassedAsserts => AssertActions.FindAll(a => a.Status == "Passed").Count;

        /// <summary>
        /// Number of failed assertions
        /// </summary>
        public int FailedAsserts => AssertActions.FindAll(a => a.Status == "Failed").Count;

        /// <summary>
        /// Test exception if any
        /// </summary>
        public string? Exception { get; set; }
    }
}
