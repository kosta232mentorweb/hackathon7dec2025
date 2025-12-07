
namespace Features.GameModes.Hackaton
{
    public interface IHackatonLevelsService
    {
        void Initialize(HackatonLevelsConfig config);
        void SetNextLevel();
        void SetupDebugLevel(string name);
        string GetActiveLevelName();
    }
}