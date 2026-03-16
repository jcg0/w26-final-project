using UnityEngine;
using UnityEngine.UI;

// Controls the small demo loop: place the Overlord at start and spawn one Monster from the UI button.
public class GameController : MonoBehaviour
{
    [SerializeField] private HexTile overlordTile;
    [SerializeField] private HexTile monsterTile;
    [SerializeField] private Button spawnMonsterButton;
    [SerializeField] private Transform unitParent;
    [SerializeField] private float unitHeightOffset = 0.02f;

    private OverlordUnit overlord;
    private MonsterUnit monster;

    private void Start()
    {
        // These scene objects can be assigned in the Inspector. If they are left empty,
        // the script uses the expected tile names from the scene.
        unitParent = unitParent != null ? unitParent : transform;
        overlordTile = overlordTile != null ? overlordTile : FindTile("BattlefieldTile");
        monsterTile = monsterTile != null ? monsterTile : FindTile("MonsterTile");

        if (monsterTile == null)
        {
            monsterTile = overlordTile;
        }

        if (overlordTile == null)
        {
            Debug.LogWarning("GameController needs a BattlefieldTile in the scene.");
            return;
        }

        SpawnOverlord();

        if (spawnMonsterButton == null)
        {
            Debug.LogWarning("Assign Spawn Monster Button to GameController in the Inspector.");
            return;
        }

        spawnMonsterButton.onClick.RemoveListener(SpawnMonster);
        spawnMonsterButton.onClick.AddListener(SpawnMonster);
        spawnMonsterButton.interactable = true;
    }

    // Spawn the player's main unit one time on its assigned tile.
    private void SpawnOverlord()
    {
        if (overlord != null)
        {
            return;
        }

        overlord = CreateUnit<OverlordUnit>("Overlord");
        overlord.transform.position = overlordTile.GetTopPosition(unitHeightOffset);
    }

    // The demo only allows one Monster, so later clicks do nothing.
    public void SpawnMonster()
    {
        if (monster != null || monsterTile == null)
        {
            return;
        }

        monster = CreateUnit<MonsterUnit>("Monster");
        monster.transform.position = monsterTile.GetTopPosition(unitHeightOffset);
        spawnMonsterButton.interactable = false;
    }

    // Create a simple scene object and attach the unit script to it.
    private T CreateUnit<T>(string unitName) where T : Component
    {
        GameObject unitObject = new GameObject(unitName);
        unitObject.transform.SetParent(unitParent, false);
        return unitObject.AddComponent<T>();
    }

    private HexTile FindTile(string tileName)
    {
        GameObject tileObject = GameObject.Find(tileName);
        if (tileObject != null)
        {
            return tileObject.GetComponent<HexTile>();
        }

        return null;
    }
}
