using System;
using ProjectEclipse.ClientFramework.Time;

namespace ProjectEclipse.ClientFramework.Session
{
    public class SessionManager : ISessionManager
    {
        private readonly ISessionRepository _repository;
        private readonly IClock _clock;
        private DateTimeOffset? _lastResumeTime;

        public Session? CurrentSession { get; private set; }

        public SessionManager(ISessionRepository repository, IClock clock)
        {
            _repository = repository;
            _clock = clock;
            CurrentSession = _repository.LoadLastSession();
        }

        public void StartSession(Guid playerId)
        {
            var now = _clock.UtcNow;
            var s = Session.StartNew(playerId, now);
            CurrentSession = s;
            _lastResumeTime = now;
            _repository.Save(s);
        }

        public void EndSession()
        {
            if (CurrentSession == null) return;
            var now = _clock.UtcNow;
            if (_lastResumeTime != null)
            {
                CurrentSession.PlayTime += now - _lastResumeTime.Value;
                _lastResumeTime = null;
            }
            CurrentSession.EndTime = now;
            _repository.Save(CurrentSession);
            // Optionally keep current in memory for later inspection
        }

        public void Pause()
        {
            if (CurrentSession == null || _lastResumeTime == null) return;
            var now = _clock.UtcNow;
            CurrentSession.PlayTime += now - _lastResumeTime.Value;
            _lastResumeTime = null;
            _repository.Save(CurrentSession);
        }

        public void Resume()
        {
            if (CurrentSession == null) return;
            if (_lastResumeTime == null)
            {
                _lastResumeTime = _clock.UtcNow;
            }
        }

        public TimeSpan GetPlayTime()
        {
            if (CurrentSession == null) return TimeSpan.Zero;
            var play = CurrentSession.PlayTime;
            if (_lastResumeTime != null)
            {
                play += _clock.UtcNow - _lastResumeTime.Value;
            }
            return play;
        }
    }
}
