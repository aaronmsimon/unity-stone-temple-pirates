using System.Collections;
using UnityEngine;

public class WaterBody : MonoBehaviour, IStoneReactive
{
    [SerializeField] private StoneEventChannelSO stoneEventChannel;
    [SerializeField] private AimHighlight highlight;
    [SerializeField] private float heightChange;
    [SerializeField] private bool startingRaised;
    [SerializeField] private float animationTime;

    private bool aimOverlapping;
    private Vector3 loweredPos;
    private Vector3 raisedPos;
    private bool raised;
    private Coroutine moveCoroutine;

    private void Awake() {
        raised = startingRaised;
        loweredPos = transform.position + (startingRaised ? Vector3.up * -heightChange : Vector3.zero);
        raisedPos = transform.position + (startingRaised ? Vector3.zero : Vector3.up * heightChange);
    }

    private void OnEnable() {
        stoneEventChannel.stoneActivatedEvent += OnStoneActivated;
    }

    private void OnDisable() {
        stoneEventChannel.stoneActivatedEvent -= OnStoneActivated;
    }

    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("AimMarker")) {
            aimOverlapping = true;
            highlight.SetHighlighted(true);
        }
    }

    private void OnTriggerExit(Collider other) {
        if (other.CompareTag("AimMarker")) {
            aimOverlapping = false;
            highlight.SetHighlighted(false);
        }
    }

    private void OnStoneActivated(StoneSO stone) {
        if (!aimOverlapping || !CanReactTo(stone.Type)) return;

        ReactTo(stone.Type);
    }

    public bool CanReactTo(StoneType type) => type == StoneType.Water;

    public void ReactTo(StoneType type) {
        raised = !raised;
        Vector3 targetPos = raised ? raisedPos : loweredPos;
        
        if (moveCoroutine != null) StopCoroutine(moveCoroutine);
        moveCoroutine = StartCoroutine(MoveTo(targetPos));
    }

    private IEnumerator MoveTo(Vector3 targetPos) {
        Vector3 startPos = transform.position;
        float totalDistance = Vector3.Distance(loweredPos, raisedPos);
        float remainingDistance = Vector3.Distance(startPos, targetPos);
        float legDuration = totalDistance > 0f ? animationTime * (remainingDistance / totalDistance) : 0f;

        float t = 0f;
        while (t < legDuration) {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(startPos, targetPos, t / legDuration);
            yield return null;
        }

        transform.position = targetPos;
    }
}
