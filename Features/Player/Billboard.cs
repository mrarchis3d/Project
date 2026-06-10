using UnityEngine;

namespace Project.Features.Player
{
    /// <summary>
    /// Keeps a 2D sprite facing the camera at all times (2.5D billboard effect).
    /// Also flips the sprite's local X scale to match the character's facing direction.
    /// Attach to the Visuals child of the Player or Enemy GameObject.
    /// </summary>
    public class Billboard : MonoBehaviour
    {
        private Camera _camera;
        private float  _baseScaleX;

        private void Awake()
        {
            _camera     = Camera.main;
            _baseScaleX = Mathf.Abs(transform.localScale.x);
        }

        private void LateUpdate()
        {
            if (_camera == null)
            {
                _camera = Camera.main;
                return;
            }

            transform.rotation = Quaternion.LookRotation(_camera.transform.forward);

            float facingX = ResolveFacingX();
            if (Mathf.Abs(facingX) > 0.1f)
            {
                Vector3 s = transform.localScale;
                transform.localScale = new Vector3(Mathf.Sign(facingX) * _baseScaleX, s.y, s.z);
            }
        }

        private float ResolveFacingX()
        {
            if (transform.parent != null)
            {
                float parentX = transform.parent.forward.x;
                if (Mathf.Abs(parentX) > 0.1f) return parentX;
            }

            PlayerMotor motor = GetComponentInParent<PlayerMotor>();
            return motor != null ? motor.FacingDirection.x : 0f;
        }
    }
}