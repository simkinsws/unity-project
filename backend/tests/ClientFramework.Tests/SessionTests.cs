using System;
using System.IO;
using ProjectEclipse.ClientFramework.Session;
using ProjectEclipse.ClientFramework.Time;
using ProjectEclipse.ClientFramework.Save;
using Xunit;

namespace ProjectEclipse.ClientFramework.Tests
{
    public class TestClock : IClock
    {
        private DateTimeOffset _now;
        public TestClock(DateTimeOffset now) { _now = now; }
        public DateTimeOffset UtcNow => _now;
        public void Advance(TimeSpan ts) => _now = _now.Add(ts);
    }

    public class SessionManagerTests
    {
        [Fact]
        public void StartAndEndSession_RecordsPlayTime()
        {
            var temp = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(temp);
            var save = new LocalFileSaveService(temp);
            var repo = new LocalSessionRepository(save);
            var tc = new TestClock(DateTimeOffset.UtcNow);
            var mgr = new SessionManager(repo, tc);

            var playerId = Guid.NewGuid();
            mgr.StartSession(playerId);
            tc.Advance(TimeSpan.FromSeconds(5));
            mgr.Pause();
            var play1 = mgr.GetPlayTime();
            Assert.True(play1 >= TimeSpan.FromSeconds(5));

            mgr.Resume();
            tc.Advance(TimeSpan.FromSeconds(3));
            mgr.EndSession();
            var total = mgr.GetPlayTime();
            Assert.True(total >= TimeSpan.FromSeconds(8));

            // cleanup
            repo.Delete();
            Directory.Delete(temp, true);
        }

        [Fact]
        public void PauseWithoutSession_Noops()
        {
            var temp = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(temp);
            var save = new LocalFileSaveService(temp);
            var repo = new LocalSessionRepository(save);
            var tc = new TestClock(DateTimeOffset.UtcNow);
            var mgr = new SessionManager(repo, tc);

            mgr.Pause(); // should not throw
            mgr.Resume(); // should not throw

            // cleanup
            repo.Delete();
            Directory.Delete(temp, true);
        }
    }
}
