using System;

namespace Syncfusion.UITestHelpers.AssertVerification
{
    /// <summary>
    /// Represents a single assert action performed during a test
    /// </summary>
    public class AssertAction
    {
        /// <summary>
        /// Name of the assert action
        /// </summary>
        public string ActionName { get; set; } = string.Empty;

        /// <summary>
        /// Type of assertion (AreEqual, IsTrue, IsNull, etc.)
        /// </summary>
        public string AssertType { get; set; } = string.Empty;

        /// <summary>
        /// Status of the assertion (Passed/Failed)
        /// </summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>
        /// Message associated with the assertion
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Console output captured during assertion
        /// </summary>
        public string ConsoleOutput { get; set; } = string.Empty;

        /// <summary>
        /// Stack trace if assertion failed
        /// </summary>
        public string? StackTrace { get; set; }

        /// <summary>
        /// Timestamp when assertion was executed
        /// </summary>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// Duration of assertion execution in milliseconds
        /// </summary>
        public double DurationMs { get; set; }
    }
}
