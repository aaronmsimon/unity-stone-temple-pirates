using UnityEngine;

public class WaterBody : MonoBehaviour, IStoneReactive
{
    [SerializeField] private StoneEventChannelSO stoneEventChannel;
    [SerializeField] private AimHighlight highlight;

    private bool aimOverlapping;
    private bool raised;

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
        Debug.Log($"water {(raised ? "raised" : "lowered")}");
    }
}
