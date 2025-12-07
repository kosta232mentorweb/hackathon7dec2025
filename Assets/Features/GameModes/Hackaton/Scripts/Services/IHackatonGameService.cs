namespace Features.GameModes.Hackaton
{
    public interface IHackatonGameService
    {
        int LevelNumber { get; }
        void IncrementLevelNumber();
    }
}