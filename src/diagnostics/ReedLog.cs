using System;
using System.Threading;

namespace Reed.Diagnostics
{
    /// <summary>
    /// Ambient access point for <see cref="IReedLogger"/>. Defaults to
    /// <see cref="TraceLogger"/>. Replace at startup via <see cref="Set"/>.
    /// </summary>
    public static class ReedLog
    {
        private static IReedLogger _current = new TraceLogger();

        public static IReedLogger Current => _current;

        /// <summary>
        /// Replaces the active logger. Passing <c>null</c> restores the default
        /// <see cref="TraceLogger"/>. Atomic via <see cref="Interlocked.Exchange{T}"/>.
        /// </summary>
        public static void Set(IReedLogger logger)
        {
            Interlocked.Exchange(ref _current, logger ?? new TraceLogger());
        }
    }
}
