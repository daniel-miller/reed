using System;
using Loom.Diagnostics;
using Xunit;

namespace Loom.Tests
{
    public class TraceLoggerTests
    {
        // These tests assert that TraceLogger does not throw on the documented
        // call shapes. They do not assert what Trace listeners actually receive
        // (Trace output is global and brittle to capture under xunit).

        [Fact]
        public void Info_accepts_null_args()
        {
            var logger = new TraceLogger();
            logger.Info("plain message");
            logger.Info(null);
        }

        [Fact]
        public void Warn_formats_arguments()
        {
            var logger = new TraceLogger();
            logger.Warn("warn {0} and {1}", "one", "two");
        }

        [Fact]
        public void Error_accepts_null_exception()
        {
            var logger = new TraceLogger();
            logger.Error("only message", null);
        }

        [Fact]
        public void Error_includes_exception_when_supplied()
        {
            var logger = new TraceLogger();
            logger.Error("bad request {0}", new InvalidOperationException("oops"), 42);
        }
    }
}
