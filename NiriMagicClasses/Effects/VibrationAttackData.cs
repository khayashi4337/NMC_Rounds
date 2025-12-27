using UnityEngine;

namespace NiriMagicClasses.Effects
{
    /// <summary>
    /// Marker component indicating this player's attacks cause lightning strikes
    /// </summary>
    public class VibrationAttackData : MonoBehaviour
    {
        public bool isActive = true;
        public float lightningDamageMultiplier = 1.0f; // Lightning deals same damage as bullet
    }
}
