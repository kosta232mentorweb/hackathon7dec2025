using System.Collections.Generic;

namespace Features.GameModes.Hackaton
{
    public class ActiveSequenceData
    {
        public int LevelIndex { get; set; }
        public List<string> LevelNames { get; set; }

        public bool TryToSetNextLevel()
        {
            if (LevelNames.Count <= LevelIndex + 1)
                return false;

            LevelIndex++;
            return true;
        }
    }
}