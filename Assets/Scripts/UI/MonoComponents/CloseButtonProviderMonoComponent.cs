using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Core.UI
{
    public class CloseButtonProviderMonoComponent : MonoBehaviour
    {
        [field: SerializeField] public List<Button> CloseButtons { get; set; }
    }
}