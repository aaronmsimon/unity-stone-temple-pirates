using UnityEngine;

public class AimController : MonoBehaviour
{
    private SpriteRenderer sr;
    private SphereCollider sc;

    private void Awake() {
        sr = GetComponent<SpriteRenderer>();
        sc = GetComponent<SphereCollider>();
    }

    public void SetActive(bool active) {
        sr.enabled = active;
        sc.enabled = active;
    }
}
