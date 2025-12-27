using UnityEngine;

namespace NiriMagicClasses.Effects
{
    /// <summary>
    /// Simple data component attached to Player
    /// Indicates this player's attacks cause wet
    /// </summary>
    public class WetAttackData : MonoBehaviour
    {
        public float duration = 3f;
        public bool isActive = true;
    }
}
