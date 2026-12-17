using System;
using System.Collections.Generic;
using Reed.Diagnostics;
using Xunit;

namespace Reed.Tests
{
    public class ReedLogTests
    {
        private sealed class CapturingLogger : IReedLogger
        {
            public List<(string Level, string Format, Exception Ex, object[] Args)> Calls { get; } = new List<(string, string, Exception, object[])>();

            public void Info(string format, params object[] args) => Calls.Add(("info", format, null, args));
            public void Warn(string format, params object[] args) => Calls.Add(("warn", format, null, args));
            public void Error(string format, Exception ex, params object[] args) => Calls.Add(("error", format, ex, args));
        }

        [Fact]
        public void Current_returns_default_TraceLogger_when_unset()
        {
            ReedLog.Set(null);
            Assert.IsType<TraceLogger>(ReedLog.Current);
        }

        [Fact]
        public void Set_replaces_active_logger()
        {
            var capturing = new CapturingLogger();
            try
            {
                ReedLog.Set(capturing);

                ReedLog.Current.Info("hello {0}", "world");
                ReedLog.Current.Error("bad", new InvalidOperationException("boom"));

                Assert.Equal(2, capturing.Calls.Count);
                Assert.Equal("info", capturing.Calls[0].Level);
                Assert.Equal("error", capturing.Calls[1].Level);
                Assert.IsType<InvalidOperationException>(capturing.Calls[1].Ex);
            }
            finally
            {
                ReedLog.Set(null);
            }
        }

        [Fact]
        public void Set_null_restores_default_TraceLogger()
        {
            ReedLog.Set(new CapturingLogger());
            ReedLog.Set(null);

            Assert.IsType<TraceLogger>(ReedLog.Current);
        }
    }
}
