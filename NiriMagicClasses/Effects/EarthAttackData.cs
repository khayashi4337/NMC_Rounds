using UnityEngine;

namespace NiriMagicClasses.Effects
{
    /// <summary>
    /// Marker component indicating this player's attacks create stone obstacles
    /// </summary>
    public class EarthAttackData : MonoBehaviour
    {
        public bool isActive = true;
        public float obstacleDuration = 7f; // How long obstacles last
        public float obstacleRadius = 1f;   // Radius of obstacles (half player size)
    }
}
