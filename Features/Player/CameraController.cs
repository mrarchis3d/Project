using UnityEngine;

namespace Project.Features.Player
{
    /// <summary>
    /// Side-scrolling 2.5D camera that follows the player at a fixed offset and angle.
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform target;
        [SerializeField] private Vector3   followOffset = new Vector3(0f, 2f, -8f);

        [Header("Follow")]
        [SerializeField] private float smoothTime = 0.15f;

        [Header("Rotation")]
        [SerializeField] private float pitchAngle = 10f;
        [SerializeField] private float yawAngle   = 0f;

        private Vector3 _velocity;

        private void Awake() =>
            transform.rotation = Quaternion.Euler(pitchAngle, yawAngle, 0f);

        private void LateUpdate()
        {
            if (!target) return;

            transform.position = Vector3.SmoothDamp(
                transform.position, target.position + followOffset, ref _velocity, smoothTime);

            transform.rotation = Quaternion.Euler(pitchAngle, yawAngle, 0f);
        }

        public void SetRotateInput(Vector2 delta) { }
        public void SetZoomInput(float delta)     { }

        /// <summary>Returns the flat forward axis (always world Z+ in 2.5D).</summary>
        public Vector3 GetCameraForwardFlat() => Vector3.forward;

        /// <summary>Returns the flat right axis (always world X+ in 2.5D).</summary>
        public Vector3 GetCameraRightFlat()   => Vector3.right;

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (target == null) return;
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(target.position, 0.15f);
            Gizmos.DrawLine(target.position, target.position + followOffset);
        }
#endif
    }
}
