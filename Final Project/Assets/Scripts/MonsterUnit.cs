using UnityEngine;

[DisallowMultipleComponent]
// Builds a simple placeholder Monster shape so the project works without a prefab.
public class MonsterUnit : MonoBehaviour
{
    [SerializeField] private Color bodyColor = new Color(0.2f, 0.62f, 0.33f);
    [SerializeField] private Vector3 bodyScale = new Vector3(0.45f, 0.45f, 0.45f);

    private void Awake()
    {
        EnsureVisual();
    }

    private void EnsureVisual()
    {
        // Skip creation if the object already has a visible child model.
        if (GetComponentInChildren<Renderer>() != null)
        {
            return;
        }

        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
        visual.name = "Visual";
        visual.transform.SetParent(transform, false);
        visual.transform.localPosition = new Vector3(0f, bodyScale.y * 0.5f, 0f);
        visual.transform.localRotation = Quaternion.identity;
        visual.transform.localScale = bodyScale;

        Collider visualCollider = visual.GetComponent<Collider>();
        if (visualCollider != null)
        {
            Destroy(visualCollider);
        }

        Renderer visualRenderer = visual.GetComponent<Renderer>();
        if (visualRenderer != null)
        {
            visualRenderer.material.color = bodyColor;
        }
    }
}
