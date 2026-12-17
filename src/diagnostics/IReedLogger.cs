using System;

namespace Reed.Diagnostics
{
    /// <summary>
    /// Minimal logging surface used by Reed internals. The default implementation
    /// writes to <see cref="System.Diagnostics.Trace"/>. Production deployments
    /// replace it with a Serilog/NLog adapter via <see cref="ReedLog.Set"/>.
    /// </summary>
    public interface IReedLogger
    {
        void Info(string format, params object[] args);
        void Warn(string format, params object[] args);
        void Error(string format, Exception exception, params object[] args);
    }
}
