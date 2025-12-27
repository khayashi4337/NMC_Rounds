using UnityEngine;

namespace NiriMagicClasses.Effects
{
    /// <summary>
    /// Simple data component attached to Player
    /// Indicates this player's attacks cause freeze
    /// </summary>
    public class FreezeAttackData : MonoBehaviour
    {
        public float duration = 2f;
        public bool isActive = true;
    }
}
