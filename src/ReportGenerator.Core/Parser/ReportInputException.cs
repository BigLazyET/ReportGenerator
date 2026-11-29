using System;

namespace Palmmedia.ReportGenerator.Core.Parser
{
    /// <summary>
    /// Identifies an input that could not be used in a strict report run.
    /// </summary>
    public sealed class ReportInputException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReportInputException"/> class.
        /// </summary>
        /// <param name="filePath">The selected input path.</param>
        /// <param name="reason">The reason parsing could not complete.</param>
        /// <param name="innerException">The parser exception, when available.</param>
        internal ReportInputException(string filePath, string reason, Exception innerException = null)
            : base($"Report input '{filePath}' could not be parsed: {reason}", innerException)
        {
        }
    }
}
