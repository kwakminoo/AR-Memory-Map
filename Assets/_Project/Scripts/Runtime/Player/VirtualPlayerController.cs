using UnityEngine;
using UnityEngine.InputSystem;

namespace Euljiro.MemoryLine
{
    /// <summary>
    /// OSM 테스트용 1인칭 이동. Input System 폴링만 사용한다 (레거시 Input API 금지).
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(VirtualPlayerPoseProvider))]
    public sealed class VirtualPlayerController : MonoBehaviour
    {
        [SerializeField] float walkSpeed = 4f;
        [SerializeField] float runSpeed = 6f;
        [SerializeField] float jumpHeight = 1.2f;
        [SerializeField] float gravity = -20f;
        [SerializeField] float mouseSensitivity = 0.15f;
        [SerializeField] float lookPitchMin = -80f;
        [SerializeField] float lookPitchMax = 80f;
        [SerializeField] float fallResetY = -20f;
        [SerializeField] Transform cameraPivot;
        [SerializeField] Transform spawnPoint;

        CharacterController _controller;
        float _verticalVelocity;
        float _pitch;
        bool _cursorLocked = true;

        public string NearbyPoiDisplayName { get; private set; } = "-";

        void Awake()
        {
            _controller = GetComponent<CharacterController>();
            if (cameraPivot == null)
            {
                var pivot = transform.Find("CameraPivot");
                if (pivot != null) cameraPivot = pivot;
            }
        }

        void Start()
        {
            SetCursorLock(true);
            if (spawnPoint != null)
                TeleportToSpawn();
        }

        void Update()
        {
            HandleCursor();
            HandleLook();
            HandleMove();
            if (transform.position.y < fallResetY)
                TeleportToSpawn();
        }

        public void SetSpawnPoint(Transform point) => spawnPoint = point;

        public void SetCameraPivot(Transform pivot) => cameraPivot = pivot;

        public void NotifyNearbyPoi(string displayName)
        {
            NearbyPoiDisplayName = string.IsNullOrEmpty(displayName) ? "-" : displayName;
        }

        void TeleportToSpawn()
        {
            Vector3 pos = spawnPoint != null ? spawnPoint.position : new Vector3(0f, 0.1f, 0f);
            _controller.enabled = false;
            transform.position = pos;
            _verticalVelocity = 0f;
            _controller.enabled = true;
        }

        void HandleCursor()
        {
            var kb = Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame)
                SetCursorLock(false);

            var mouse = Mouse.current;
            if (!_cursorLocked && mouse != null && mouse.leftButton.wasPressedThisFrame)
                SetCursorLock(true);
        }

        void SetCursorLock(bool locked)
        {
            _cursorLocked = locked;
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        void HandleLook()
        {
            if (!_cursorLocked || cameraPivot == null) return;
            var mouse = Mouse.current;
            if (mouse == null) return;

            Vector2 delta = mouse.delta.ReadValue() * mouseSensitivity;
            transform.Rotate(0f, delta.x, 0f);
            _pitch = Mathf.Clamp(_pitch - delta.y, lookPitchMin, lookPitchMax);
            cameraPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }

        void HandleMove()
        {
            var kb = Keyboard.current;
            Vector2 input = Vector2.zero;
            if (kb != null)
            {
                if (kb.wKey.isPressed) input.y += 1f;
                if (kb.sKey.isPressed) input.y -= 1f;
                if (kb.dKey.isPressed) input.x += 1f;
                if (kb.aKey.isPressed) input.x -= 1f;
            }

            bool grounded = _controller.isGrounded;
            if (grounded && _verticalVelocity < 0f)
                _verticalVelocity = -2f;

            if (kb != null && kb.spaceKey.wasPressedThisFrame && grounded)
                _verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

            _verticalVelocity += gravity * Time.deltaTime;

            bool running = kb != null && kb.leftShiftKey.isPressed;
            float speed = running ? runSpeed : walkSpeed;
            Vector3 move = (transform.right * input.x + transform.forward * input.y).normalized * speed;
            move.y = _verticalVelocity;
            _controller.Move(move * Time.deltaTime);
        }

        void OnTriggerEnter(Collider other)
        {
            var poi = other.GetComponentInParent<TestPOIMarker>();
            if (poi != null)
                NotifyNearbyPoi(poi.DisplayName);
        }

        void OnTriggerExit(Collider other)
        {
            var poi = other.GetComponentInParent<TestPOIMarker>();
            if (poi != null && NearbyPoiDisplayName == poi.DisplayName)
                NotifyNearbyPoi("-");
        }
    }
}
