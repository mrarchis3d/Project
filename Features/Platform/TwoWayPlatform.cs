using UnityEngine;

namespace Project.Features.Platform
{
    /// <summary>
    /// Makes a platform passable from below and from the sides — only blocks when
    /// the colliding body lands on top of it.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class TwoWayPlatform : MonoBehaviour
    {
    }
}
