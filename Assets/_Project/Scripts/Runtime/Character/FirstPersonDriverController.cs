using UnityEngine;
using AmericanDiesel.Simulation;

namespace AmericanDiesel.Runtime.Character
{
    /// <summary>
    /// First-person on-foot trucker controller for walking around the Company HQ Fleet Yard,
    /// inspecting custom rigs up close, entering the Dispatch Office, and using Shop terminals.
    /// Supports both Steam PC (WASD + Mouse) and Android Tablet touch movement/look.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class FirstPersonDriverController : MonoBehaviour
    {
        [Header("Movement Tuning")]
        [SerializeField] private float walkSpeedMps = 4.2f;
        [SerializeField] private float sprintSpeedMps = 6.6f;
        [SerializeField] private float gravity = -18f;
        [SerializeField] private float eyeHeightMeters = 1.72f;
        [SerializeField] private float interactionRangeMeters = 4.2f;

        private CharacterController _cc;
        private Transform _cameraTransform;
        private float _yaw;
        private float _pitch;
        private float _verticalVel;

        private Vector3 _lastSafeSpawnPos;
        private Quaternion _lastSafeSpawnRot = Quaternion.identity;

        // Touch inputs fed from TabletHudController when on foot
        private Vector2 _touchMoveInput;
        private Vector2 _touchLookDelta;

        public HqInteractableTerminal FocusedTerminal { get; private set; }
        public bool IsActive { get; private set; }

        private void Awake()
        {
            _cc = GetComponent<CharacterController>();
            _cc.height = 1.82f;
            _cc.radius = 0.36f;
            _cc.center = new Vector3(0f, 0.91f, 0f);
        }

        public void ActivateAt(Vector3 worldPos, Quaternion facingRot, Camera mainCam)
        {
            if (_cc == null) _cc = GetComponent<CharacterController>();
            _cameraTransform = mainCam != null ? mainCam.transform : null;
            _lastSafeSpawnPos = worldPos;
            _lastSafeSpawnRot = facingRot;

            _cc.enabled = false;
            transform.position = worldPos;
            transform.rotation = Quaternion.Euler(0f, facingRot.eulerAngles.y, 0f);
            _yaw = facingRot.eulerAngles.y;
            _pitch = 0f;
            _verticalVel = 0f;
            _cc.enabled = true;

            IsActive = true;
            gameObject.SetActive(true);
        }

        public void Deactivate()
        {
            IsActive = false;
            FocusedTerminal = null;
            _touchMoveInput = Vector2.zero;
            _touchLookDelta = Vector2.zero;
            gameObject.SetActive(false);
        }

        public void SetTouchWalkControls(Vector2 move, Vector2 lookDelta)
        {
            _touchMoveInput = Vector2.ClampMagnitude(move, 1f);
            _touchLookDelta = lookDelta;
        }

        private void Update()
        {
            if (!IsActive || _cc == null) return;

            // Combine Steam PC keyboard/mouse with Android Tablet touch controls
            float moveX = _touchMoveInput.x + UnityEngine.Input.GetAxis("Horizontal");
            float moveZ = _touchMoveInput.y + UnityEngine.Input.GetAxis("Vertical");
            Vector3 moveInput = Vector3.ClampMagnitude(new Vector3(moveX, 0f, moveZ), 1f);

            float lookX = _touchLookDelta.x;
            float lookY = _touchLookDelta.y;
            if (UnityEngine.Input.GetMouseButton(1))
            {
                lookX += UnityEngine.Input.GetAxis("Mouse X") * 3.0f;
                lookY += UnityEngine.Input.GetAxis("Mouse Y") * 3.0f;
            }
            if (UnityEngine.Input.GetKey(KeyCode.Q)) lookX -= 90f * Time.deltaTime;
            if (UnityEngine.Input.GetKey(KeyCode.E)) lookX += 90f * Time.deltaTime;

            _yaw += lookX;
            _pitch = Mathf.Clamp(_pitch - lookY, -68f, 72f);

            transform.rotation = Quaternion.Euler(0f, _yaw, 0f);

            bool sprinting = UnityEngine.Input.GetKey(KeyCode.LeftShift);
            float speed = sprinting ? sprintSpeedMps : walkSpeedMps;
            Vector3 worldMove = (transform.right * moveInput.x + transform.forward * moveInput.z) * speed;

            if (_cc.isGrounded && _verticalVel < 0f) _verticalVel = -2f;
            _verticalVel += gravity * Time.deltaTime;
            worldMove.y = _verticalVel;

            _cc.Move(worldMove * Time.deltaTime);

            // Below-world safety net for on-foot driver
            if (WorldGroundSafety.ShouldTriggerBelowWorldRecovery(transform.position.y))
            {
                _cc.enabled = false;
                transform.position = _lastSafeSpawnPos + Vector3.up * 0.5f;
                transform.rotation = Quaternion.Euler(0f, _lastSafeSpawnRot.eulerAngles.y, 0f);
                _verticalVel = 0f;
                _cc.enabled = true;
            }

            if (_cameraTransform != null)
            {
                _cameraTransform.position = transform.position + new Vector3(0f, eyeHeightMeters, 0f);
                _cameraTransform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            }

            UpdateNearestInteractable();

            _touchMoveInput = Vector2.zero;
            _touchLookDelta = Vector2.zero;
        }

        private void UpdateNearestInteractable()
        {
            HqInteractableTerminal[] all = FindObjectsByType<HqInteractableTerminal>(FindObjectsSortMode.None);
            HqInteractableTerminal best = null;
            float bestDist = interactionRangeMeters;

            for (int i = 0; i < all.Length; i++)
            {
                HqInteractableTerminal term = all[i];
                if (term == null || !term.isActiveAndEnabled) continue;
                float d = Vector3.Distance(transform.position, term.transform.position);
                if (d <= bestDist)
                {
                    bestDist = d;
                    best = term;
                }
            }

            FocusedTerminal = best;
        }
    }
}
