using UnityEngine;

namespace VoxelMilitaryRPG.Gameplay
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class FpsPlayerController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform cameraPivot;
        [Header("Movement")]
        [SerializeField] private float walkSpeed = 5.2f;
        [SerializeField] private float sprintSpeed = 8.2f;
        [SerializeField] private float jumpHeight = 1.15f;
        [SerializeField] private float gravity = -22f;
        [Header("Look")]
        [SerializeField] private float mouseSensitivity = 2.2f;
        [SerializeField] private float touchSensitivity = 0.12f;
        [SerializeField] private float pitchLimit = 78f;

        private CharacterController controller;
        private float verticalVelocity;
        private float pitch;
        private int moveFinger = -1;
        private int lookFinger = -1;
        private Vector2 moveOrigin;
        private Vector2 moveAxis;
        private bool sprintHeld;
        private bool jumpQueued;

        public void Initialize(Transform pivot) => cameraPivot = pivot;

        public Vector2 MoveAxis => moveAxis;
        public bool IsMoving => moveAxis.sqrMagnitude > 0.04f;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (cameraPivot == null && Camera.main != null) cameraPivot = Camera.main.transform;
            Cursor.lockState = Application.isMobilePlatform ? CursorLockMode.None : CursorLockMode.Locked;
        }

        private void Update()
        {
            ReadTouchInput();
            var keyboard = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (keyboard.sqrMagnitude > moveAxis.sqrMagnitude) moveAxis = Vector2.ClampMagnitude(keyboard, 1f);
            if (!Application.isMobilePlatform && Cursor.lockState == CursorLockMode.Locked)
                ApplyLook(new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * mouseSensitivity);
            if (Input.GetKeyDown(KeyCode.Space)) jumpQueued = true;
            sprintHeld |= Input.GetKey(KeyCode.LeftShift);

            var direction = transform.right * moveAxis.x + transform.forward * moveAxis.y;
            var speed = sprintHeld ? sprintSpeed : walkSpeed;
            if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            if (jumpQueued && controller.isGrounded) verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            verticalVelocity += gravity * Time.deltaTime;
            controller.Move((direction * speed + Vector3.up * verticalVelocity) * Time.deltaTime);
            jumpQueued = false;
            sprintHeld = false;
            if (moveFinger == -1 && Application.isMobilePlatform) moveAxis = Vector2.zero;
        }

        public void SetSprint(bool held) => sprintHeld = held;
        public void QueueJump() => jumpQueued = true;

        private void ReadTouchInput()
        {
            if (!Input.touchSupported) return;
            for (var i = 0; i < Input.touchCount; i++)
            {
                var touch = Input.GetTouch(i);
                if (touch.phase == TouchPhase.Began)
                {
                    if (touch.position.x < Screen.width * 0.48f && moveFinger == -1)
                    {
                        moveFinger = touch.fingerId;
                        moveOrigin = touch.position;
                    }
                    else if (touch.position.x >= Screen.width * 0.48f && lookFinger == -1 && !IsActionButtonArea(touch.position))
                    {
                        lookFinger = touch.fingerId;
                    }
                }
                if (touch.fingerId == moveFinger)
                {
                    if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
                        moveAxis = Vector2.ClampMagnitude((touch.position - moveOrigin) / 62f, 1f);
                    if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                    {
                        moveFinger = -1;
                        moveAxis = Vector2.zero;
                    }
                }
                if (touch.fingerId == lookFinger)
                {
                    if (touch.phase == TouchPhase.Moved) ApplyLook(touch.deltaPosition * touchSensitivity);
                    if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) lookFinger = -1;
                }
            }
        }

        private static bool IsActionButtonArea(Vector2 point)
        {
            return point.x >= Screen.width - 270f && point.y <= 210f;
        }

        private void ApplyLook(Vector2 delta)
        {
            transform.Rotate(Vector3.up, delta.x, Space.World);
            pitch = Mathf.Clamp(pitch - delta.y, -pitchLimit, pitchLimit);
            if (cameraPivot != null) cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
    }
}