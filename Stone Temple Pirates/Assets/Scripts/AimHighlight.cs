using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class AimHighlight : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] private float highlightAmount = 0.5f;

    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor"); // "_Color" for Built-in RP
    private Renderer rend;
    private MaterialPropertyBlock block;
    private Color originalColor;

    private void Awake() {
        rend = GetComponent<Renderer>();
        block = new MaterialPropertyBlock();
        originalColor = rend.sharedMaterial.GetColor(BaseColor);
    }

    public void SetHighlighted(bool on) {
        rend.GetPropertyBlock(block);
        Color target = on ? Color.Lerp(originalColor, Color.white, highlightAmount) : originalColor;
        block.SetColor(BaseColor, target);
        rend.SetPropertyBlock(block);
    }
}