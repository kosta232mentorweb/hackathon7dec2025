using System;
using UnityEngine;

namespace Features.GameModes.Hackaton
{
    public interface IHackatonDragSystemObserver
    {
        event Action<GameObject> OnEndDrag;
        void Start();
        void Stop();
    }
}