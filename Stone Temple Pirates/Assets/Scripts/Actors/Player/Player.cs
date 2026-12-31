using UnityEngine;
using STP.Input;

public class Player : MonoBehaviour
{
    [Header("Player Settings")]
    [SerializeField] private float speed;

    [Header("Jump Settings")]
    [SerializeField] private float jumpHeight;
    [SerializeField] private float timeToApex;
    [SerializeField] private float fallGravityMultiplier;
    [SerializeField] private float jumpCutMultiplier;
    [SerializeField] private float coyoteTime;
    [SerializeField] private float jumpBufferTime;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius;
    [SerializeField] private LayerMask groundLayer;

    [Header("Stones")]
    [SerializeField] private StoneSO currentStone;
    [SerializeField] private StoneEventChannelSO stoneEventChannel;

    [Header("Aim")]
    [SerializeField] private Vector3 aimStartOffset;
    [SerializeField] private float aimDistance;
    [SerializeField] private GameObject aimSprite;
    [SerializeField] private AimController aimController;

    [Header("Input")]
    [SerializeField] private InputReader inputReader;

    private float moveInput;
    private Vector2 aimInput;
    private bool aimActive;
    private float gravity;
    private float jumpVelocity;
    private float lastGroundedTime;
    private float lastJumpPressedTime;

    private Rigidbody rb;

    private void Awake() {
        rb = GetComponent<Rigidbody>();
        CalculateJumpPhysics();
    }

    private void Start() {
        inputReader.EnableTempleInput();
        
        lastJumpPressedTime = float.NegativeInfinity;
        lastGroundedTime = float.NegativeInfinity;
    }

    private void OnEnable() {
        inputReader.moveCharacterEvent += OnMove;
        inputReader.aimStonePowerEvent += OnAimStonePower;
        inputReader.moveAimReticleEvent += OnMoveAimReticle;
        inputReader.activateStonePowerEvent += OnActivateStonePower;
        inputReader.jumpEvent += OnJump;
        inputReader.jumpCancelledEvent += OnJumpCancelled;
    }

    private void OnDisable() {
        inputReader.moveCharacterEvent -= OnMove;
        inputReader.aimStonePowerEvent -= OnAimStonePower;
        inputReader.moveAimReticleEvent -= OnMoveAimReticle;
        inputReader.activateStonePowerEvent -= OnActivateStonePower;
        inputReader.jumpEvent -= OnJump;
        inputReader.jumpCancelledEvent -= OnJumpCancelled;
    }

    private void OnValidate() {
        CalculateJumpPhysics();
    }

    private void Update() {
        Aim();
    }

    private void FixedUpdate() {
        CheckGround();
        Move();
        HandleJump();
        ApplyGravity();
    }

    private void OnMove(float moveInput) {
        this.moveInput = moveInput;
    }

    private void OnAimStonePower(bool active) {
        aimController.SetActive(active);
        aimActive = active;
    }

    private void OnMoveAimReticle(Vector2 aimInput) {
        this.aimInput = aimInput;
    }

    private void OnActivateStonePower() {
        if (aimActive) {
            // Stone's own effect
            currentStone.Activate(this);
            // World broadcast
            stoneEventChannel.RaiseActivated(currentStone);
        }
    }

    private void OnJump() {
        lastJumpPressedTime = Time.time;
    }

    private void OnJumpCancelled() {
        if (rb.linearVelocity.y > 0f) {
            Vector3 v = rb.linearVelocity;
            v.y *= jumpCutMultiplier;
            rb.linearVelocity = v;
        }
    }

    private void Aim() {
        aimSprite.transform.position = transform.position + aimStartOffset + new Vector3(aimInput.x * aimDistance, aimInput.y * aimDistance);
    }

    private void CheckGround() {
        bool grounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayer, QueryTriggerInteraction.Ignore);

        if (grounded && rb.linearVelocity.y <= 0.01f) {
            lastGroundedTime = Time.time;
        }
    }

    private void Move() {
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
    }

    private void HandleJump() {
        bool buffered = Time.time - lastJumpPressedTime <= jumpBufferTime;
        bool canJump = Time.time - lastGroundedTime <= coyoteTime;

        if (buffered && canJump) {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpVelocity, rb.linearVelocity.z);

            lastJumpPressedTime = float.NegativeInfinity;
            lastGroundedTime = float.NegativeInfinity;
        }
    }

    private void CalculateJumpPhysics() {
        // Constant-acceleration kinematics: h = ½·g·t² → g = 2h / t²
        gravity = 2f * jumpHeight / (timeToApex * timeToApex);
        jumpVelocity = gravity * timeToApex;
    }

    private void ApplyGravity() {
        float multiplier = rb.linearVelocity.y < 0f ? fallGravityMultiplier : 1f;
        Vector3 v = rb.linearVelocity;
        v.y -= gravity * multiplier * Time.fixedDeltaTime;
        rb.linearVelocity = v;
    }

    private void OnDrawGizmosSelected() {
        if (groundCheck == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
