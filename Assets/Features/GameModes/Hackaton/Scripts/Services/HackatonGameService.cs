using CustomPlugins.Package.Extensions;

namespace Features.GameModes.Hackaton
{
    public class HackatonGameService : IHackatonGameService
    {
        public int LevelNumber { get; private set; }

        private const string SaveKey = "HackatonLevel";

        public HackatonGameService()
        {
            LevelNumber = Data.Exist(SaveKey) ? Data.Get<int>(SaveKey) : 1;
        }

        public void IncrementLevelNumber()
        {
            LevelNumber++;
            Data.Save(LevelNumber, SaveKey);
        }
    }
}