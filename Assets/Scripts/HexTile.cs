using UnityEngine;

public enum TileType
{
    Battlefield = 0,
    Stronghold = 1,
    Hazard = 2
}

public class HexTile : MonoBehaviour
{
    [SerializeField] private int q;
    [SerializeField] private int r;
    [SerializeField] private TileType tileType = TileType.Battlefield;

    public int Q => q;
    public int R => r;
    public TileType TileType => tileType;
    public Vector2Int AxialCoordinates => new Vector2Int(q, r);

    // Finds the top of the tile so units can be placed on it instead of inside it.
    public Vector3 GetTopPosition(float extraHeight = 0f)
    {
        Collider tileCollider = GetComponent<Collider>();
        if (tileCollider != null)
        {
            Vector3 topPosition = transform.position;
            topPosition.y = tileCollider.bounds.max.y + extraHeight;
            return topPosition;
        }

        Renderer tileRenderer = GetComponent<Renderer>();
        if (tileRenderer != null)
        {
            Vector3 topPosition = transform.position;
            topPosition.y = tileRenderer.bounds.max.y + extraHeight;
            return topPosition;
        }

        return transform.position + Vector3.up * extraHeight;
    }
}
