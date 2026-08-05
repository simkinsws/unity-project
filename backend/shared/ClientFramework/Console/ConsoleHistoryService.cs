using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using ProjectEclipse.ClientFramework.Save;

namespace ProjectEclipse.ClientFramework.Console
{
    public class ConsoleHistoryService
    {
        private readonly ISaveService _saveService;
        private readonly List<string> _history = new List<string>();
        private readonly int _capacity;

        public ConsoleHistoryService(ISaveService saveService, int capacity = 100)
        {
            _saveService = saveService ?? throw new ArgumentNullException(nameof(saveService));
            _capacity = capacity;
            Load();
        }

        public IEnumerable<string> GetHistory() => _history.AsReadOnly();

        public void Add(string command)
        {
            if (string.IsNullOrWhiteSpace(command)) return;
            _history.Remove(command);
            _history.Insert(0, command);
            while (_history.Count > _capacity) _history.RemoveAt(_history.Count - 1);
            Save();
        }

        private void Load()
        {
            try
            {
                var data = _saveService.Load(Save.SaveKeys.ConsoleHistory);
                if (data == null || data.Length == 0) return;
                var text = Encoding.UTF8.GetString(data);
                var lines = text.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
                _history.Clear();
                foreach (var l in lines.Reverse()) _history.Add(l);
            }
            catch
            {
                // ignore
            }
        }

        private void Save()
        {
            try
            {
                var text = string.Join("\n", _history.AsEnumerable().Reverse());
                var bytes = Encoding.UTF8.GetBytes(text);
                _saveService.Save(Save.SaveKeys.ConsoleHistory, bytes);
            }
            catch
            {
            }
        }
    }
}
