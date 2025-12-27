using UnityEngine;

namespace NiriMagicClasses.Effects
{
    /// <summary>
    /// Simple data component attached to Player
    /// Indicates this player's attacks cause burn
    /// </summary>
    public class BurnAttackData : MonoBehaviour
    {
        public float duration = 3f;
        public bool isActive = true;
    }
}
