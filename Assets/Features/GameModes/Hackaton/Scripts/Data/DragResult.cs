using Cysharp.Threading.Tasks;

namespace Features.GameModes.Hackaton
{
    public class DragResult
    {
        public UniTaskCompletionSource<bool> Result = new();
    }
}