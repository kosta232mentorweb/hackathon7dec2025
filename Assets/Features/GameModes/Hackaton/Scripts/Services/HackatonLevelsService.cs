using System.Collections.Generic;
using System.Linq;
using CustomPlugins.Package.Extensions;
using UnityEngine;

namespace Features.GameModes.Hackaton
{
    public class HackatonLevelsService : IHackatonLevelsService
    {
        private List<string> _levels;
        private int _levelIndex;

        private const string MainSaveKey = "MainLevelsSequence";

        private LevelsSequence _activeSequence;

        public class LevelsSequence
        {
            public List<LevelsData> Data;
            public string SaveKey;
        }

        public class LevelsData
        {
            public string LevelName;
            public bool IsCompleted;
        }

        public void Initialize(HackatonLevelsConfig config)
        {
            _levels = config.Levels.Select(x=>x.Name).ToList();
            _activeSequence = LoadData(MainSaveKey);
            if (_activeSequence == null || _activeSequence.Data.All(x=>x.IsCompleted))
            {
                Debug.Log("Initialize as new player");
                _activeSequence = InitializeAsNewPlayer();
            }
            
            _levelIndex = GetUncompletedIndex();
        }

        private int GetUncompletedIndex() =>
            _activeSequence.Data.FindIndex(x => x.IsCompleted == false);

        private LevelsSequence InitializeAsNewPlayer()
        {
            var levelSequence = CreateLevelSequence(_levels, MainSaveKey);
            SaveData(levelSequence);

            _levelIndex = 0;
            return levelSequence;
        }

        private LevelsSequence CreateLevelSequence(List<string> levels, string saveKey)
        {
            var levelSequence = new LevelsSequence { Data = new List<LevelsData>(), SaveKey = saveKey };
            foreach (var level in levels)
            {
                levelSequence.Data.Add(new LevelsData { LevelName = level, IsCompleted = false });
            }

            return levelSequence;
        }

        public void SetNextLevel()
        {
            GetCurrentLevel().IsCompleted = true;
            SaveData(_activeSequence);

            _levelIndex = GetUncompletedIndex();
            if (_levelIndex == -1)
            {
                foreach (var data in _activeSequence.Data)
                {
                    data.IsCompleted = false;
                }
                Debug.Log("Sequence is completed");
                _levelIndex = GetUncompletedIndex();
                SaveData(_activeSequence);
            }
        }

        public void SetupDebugLevel(string name)
        {
            var index = _activeSequence.Data.FindIndex(x => x.LevelName == name);
            if (index != -1)
            {
                _levelIndex = index;
            }
            else
            {
                _activeSequence.Data.Add(new LevelsData { LevelName = name, IsCompleted = false });
                _levelIndex = _activeSequence.Data.FindIndex(x => x.LevelName == name);
            }
        }

        public string GetActiveLevelName() =>
            GetCurrentLevel().LevelName;

        private static LevelsSequence LoadData(string key) =>
            Data.Exist(key) ? Data.Get<LevelsSequence>(key) : null;

        private static void SaveData(LevelsSequence sequence) =>
            Data.Save(sequence, sequence.SaveKey);

        private LevelsData GetCurrentLevel() =>
            _activeSequence.Data[_levelIndex];
    }
}