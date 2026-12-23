using UnityEngine;

public class WaterBody : MonoBehaviour, IStoneReactive
{
    [SerializeField] private StoneEventChannelSO stoneEventChannel;

    private bool aimOverlapping;
    private bool raised;

    private void OnEnable() {
        stoneEventChannel.stoneActivatedEvent += OnStoneActivated;
    }

    private void OnDisable() {
        stoneEventChannel.stoneActivatedEvent -= OnStoneActivated;
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.CompareTag("AimMarker")) {
            aimOverlapping = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision) {
        if (collision.CompareTag("AimMarker")) {
            aimOverlapping = false;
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
