namespace Core
{
    public interface ISceneService<out T>
    {
        T GameSceneComponentsProvider { get; }
    }
}