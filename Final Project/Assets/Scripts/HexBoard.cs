using UnityEngine;

// Stores the main tile used as the center of the battlefield.
public class HexBoard : MonoBehaviour
{
    [SerializeField] private HexTile battlefieldTile;

    public HexTile BattlefieldTile => battlefieldTile;

    private void Awake()
    {
        battlefieldTile = battlefieldTile != null ? battlefieldTile : FindBattlefieldTile();
    }

    // Returns a position slightly above the tile so units/camera can line up with the board.
    public Vector3 GetBattlefieldCenter(float extraHeight = 0f)
    {
        battlefieldTile = battlefieldTile != null ? battlefieldTile : FindBattlefieldTile();

        if (battlefieldTile != null)
        {
            return battlefieldTile.GetTopPosition(extraHeight);
        }

        return transform.position + Vector3.up * extraHeight;
    }

    // For this project, the tile named BattlefieldTile is treated as the main board tile.
    private HexTile FindBattlefieldTile()
    {
        GameObject tileObject = GameObject.Find("BattlefieldTile");
        if (tileObject != null)
        {
            return tileObject.GetComponent<HexTile>();
        }

        return Object.FindFirstObjectByType<HexTile>();
    }
}
