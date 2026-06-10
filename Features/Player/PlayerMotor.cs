using System.Collections;
using Project.Features.Platform;
using UnityEngine;

namespace Project.Features.Player
{
    /// <summary>
    /// Applies physics-based 2.5D movement to the player.
    /// Receives commands from <see cref="PlayerController"/> and never reads input directly.
    /// Rotates the <see cref="visuals"/> child instead of the root transform to keep
    /// physics and camera attachments stable.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerMotor : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed     = 6f;
        [SerializeField] private float rotationSpeed = 10f;

        [Header("Jump")]
        [SerializeField] private float jumpForce = 5f;

        [Header("Ground Check")]
        [SerializeField] private Transform groundCheck;
        [SerializeField] private float     groundDistance = 0.2f;
        [SerializeField] private LayerMask groundLayer;

        [Header("Camera Reference")]
        [SerializeField] private CameraController cameraController;
        
        [Header("Wall Detection")]
        [SerializeField] private float wallCheckDistance = 0.3f;
        [SerializeField] private LayerMask wallLayer;

        [Header("Visuals")]
        [Tooltip("Child transform that rotates to face movement direction. Auto-detected if left empty.")]
        [SerializeField] private Transform visuals;

        private Rigidbody _rigidbody;
        private bool _isWallSliding;


        /// <summary>Whether the player is currently touching the ground.</summary>
        public bool    IsGrounded          { get; private set; }

        /// <summary>Normalized horizontal direction the character is facing.</summary>
        public Vector3 FacingDirection     { get; private set; } = Vector3.forward;
        
        public float MovementSpeed =>
            _rigidbody.linearVelocity.x / moveSpeed;
        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            _rigidbody.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionZ;

            if (visuals == null)
                visuals = transform.Find("Visuals") ?? transform.Find("Visual")
                          ?? (transform.childCount > 0 ? transform.GetChild(0) : null);

            ApplyFrictionlessMaterial();
        }

        
        private void ApplyFrictionlessMaterial()
        {
            Collider col = GetComponent<Collider>();
            if (col == null) return;

            col.material = new PhysicsMaterial("PlayerNoFriction")
            {
                dynamicFriction = 0f,
                staticFriction  = 0f,
                bounciness      = 0f,
                frictionCombine = PhysicsMaterialCombine.Minimum,
                bounceCombine   = PhysicsMaterialCombine.Minimum
            };
        }
        
        private void ApplyWallSlide()
        {
            if (!_isWallSliding)
                return;

            if (_rigidbody.linearVelocity.y < -2f)
            {
                _rigidbody.linearVelocity = new Vector3(
                    _rigidbody.linearVelocity.x,
                    -2f,
                    0f);
            }
        }

        private void FixedUpdate()
        {
            IsGrounded = CheckGrounded();
            CheckWall();
            ApplyWallSlide();
        }

        /// <summary>Moves the character horizontally along the X axis.</summary>
        /// <param name="input">Raw 2D input from the input handler.</param>
        public void Move(Vector2 input)
        {
            float horizontal = input.x;

            _rigidbody.linearVelocity = new Vector3(horizontal * moveSpeed, _rigidbody.linearVelocity.y, 0f);

            if (Mathf.Abs(horizontal) > 0.01f)
            {
                FacingDirection = new Vector3(Mathf.Sign(horizontal), 0f, 0f);
            }
        }
        
        public void DropThroughPlatform()
        {
            if (!Physics.Raycast(
                    groundCheck.position,
                    Vector3.down,
                    out RaycastHit hit,
                    groundDistance,
                    groundLayer))
                return;

            if (!hit.collider.TryGetComponent<TwoWayPlatform>(
                    out _))
                return;

            StartCoroutine(
                DropRoutine(hit.collider));
        }
        
        private IEnumerator DropRoutine(Collider platformCollider)
        {
            Collider playerCollider =
                GetComponent<Collider>();

            Physics.IgnoreCollision(
                playerCollider,
                platformCollider,
                true);

            yield return new WaitForSeconds(0.35f);

            Physics.IgnoreCollision(
                playerCollider,
                platformCollider,
                false);
        }

        /// <summary>Applies an upward jump impulse when grounded.</summary>
        public void Jump()
        {
            if (IsGrounded)
            {
                _rigidbody.linearVelocity = new Vector3(
                    _rigidbody.linearVelocity.x,
                    jumpForce,
                    0f);

                return;
            }

            if (_isWallSliding)
            {
                Vector3 velocity = new Vector3(
                    -FacingDirection.x * moveSpeed,
                    jumpForce,
                    0f);

                _rigidbody.linearVelocity = velocity;
            }
        }

        private void RotateVisuals(Quaternion target)
        {
            Transform rotTarget = visuals ? visuals : transform;
            rotTarget.rotation = Quaternion.Slerp(rotTarget.rotation, target, rotationSpeed * Time.deltaTime);
        }

        private bool CheckGrounded()
        {
            bool hit = Physics.Raycast(
                groundCheck.position,
                Vector3.down,
                out RaycastHit info,
                groundDistance,
                groundLayer);
            return hit;
        }
        
        private void CheckWall()
        {
            _isWallSliding = false;

            if (IsGrounded)
                return;

            if (Physics.Raycast(
                    transform.position,
                    FacingDirection,
                    wallCheckDistance,
                    wallLayer))
            {
                _isWallSliding = true;
            }
        }
    }
}
