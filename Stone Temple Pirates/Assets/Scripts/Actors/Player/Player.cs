using UnityEngine;
using STP.Input;

public class Player : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private InputReader inputReader;
    [SerializeField] private GameObject aimSprite;
    [SerializeField] private StoneSO currentStone;
    [SerializeField] private StoneEventChannelSO stoneEventChannel;
    [SerializeField] private Vector3 aimStartOffset;
    [SerializeField] private float aimDistance;
    [SerializeField] private AimController aimController;

    private float moveInput;
    private Vector2 aimInput;
    private bool aimActive;

    private Rigidbody rb;

    private void Awake() {
        rb = GetComponent<Rigidbody>();
    }

    private void Start() {
        inputReader.EnableTempleInput();
    }

    private void OnEnable() {
        inputReader.moveCharacterEvent += OnMove;
        inputReader.aimStonePowerEvent += OnAimStonePower;
        inputReader.moveAimReticleEvent += OnMoveAimReticle;
        inputReader.activateStonePowerEvent += OnActivateStonePower;
    }

    private void OnDisable() {
        inputReader.moveCharacterEvent -= OnMove;
        inputReader.activateStonePowerEvent -= OnActivateStonePower;
        inputReader.aimStonePowerEvent -= OnAimStonePower;
    }

    private void Update() {
        Aim();
    }

    private void FixedUpdate() {
        Move();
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

    private void Move() {
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
    }

    private void Aim() {
        float zPos = transform.position.z;
        aimSprite.transform.position = transform.position + aimStartOffset + new Vector3(aimInput.x * aimDistance, aimInput.y * aimDistance, zPos);
    }
}
