using System;

namespace ProjectEclipse.ClientFramework.Session
{
    public sealed class Session
    {
        public Guid SessionId { get; set; }
        public Guid PlayerId { get; set; }
        public DateTimeOffset StartTime { get; set; }
        public DateTimeOffset? EndTime { get; set; }
        public TimeSpan PlayTime { get; set; }
        public bool IsActive => EndTime == null;

        public Session()
        {
        }

        public static Session StartNew(Guid playerId, DateTimeOffset now)
        {
            return new Session
            {
                SessionId = Guid.NewGuid(),
                PlayerId = playerId,
                StartTime = now,
                EndTime = null,
                PlayTime = TimeSpan.Zero
            };
        }
    }
}
