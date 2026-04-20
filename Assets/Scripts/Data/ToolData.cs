using UnityEngine;

namespace Data
{
    [CreateAssetMenu(menuName = "Tool")]
    public class ToolData : ScriptableObject
    {
        public string toolName;
        public Sprite sprite;
    }
}