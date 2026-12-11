using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(UnitHealth))]
public class TankFactory : MonoBehaviour
{
    [Header("References")]
    public Tilemap hexTilemap;
    public GameObject lightTankPrefab;

    private UnitHealth health;
    private Vector3Int factoryCell;

    void Start()
    {
        health = GetComponent<UnitHealth>();

        // Snap factory to the nearest hex center
        factoryCell = hexTilemap.WorldToCell(transform.position);
        transform.position = hexTilemap.GetCellCenterWorld(factoryCell);
    }

    void Update()
    {
        // Only allow the player (team 0) to click and spawn tanks
        if (health.team != 0) return;

        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mouseScreenPos = Input.mousePosition;
            mouseScreenPos.z = -Camera.main.transform.position.z;

            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
            mouseWorldPos.z = 0;

            Vector3Int clickedCell = hexTilemap.WorldToCell(mouseWorldPos);

            if (clickedCell == factoryCell)
            {
                SpawnTank();
            }
        }
    }

    void SpawnTank()
    {
        // Check surrounding hexes for an open painted tile
        Vector3Int[] offsets = new Vector3Int[]
        {
            new Vector3Int(1, 0, 0),
            new Vector3Int(-1, 0, 0),
            new Vector3Int(0, 1, 0),
            new Vector3Int(0, -1, 0),
            new Vector3Int(1, 1, 0),
            new Vector3Int(-1, -1, 0)
        };

        foreach (Vector3Int offset in offsets)
        {
            Vector3Int spawnCell = factoryCell + offset;

            if (hexTilemap.HasTile(spawnCell) && !IsHexOccupied(spawnCell))
            {
                Vector3 spawnPos = hexTilemap.GetCellCenterWorld(spawnCell);
                GameObject newTank = Instantiate(lightTankPrefab, spawnPos, Quaternion.identity);

                // Automatically link the Tilemap and Team to the spawned tank
                LightTankController controller = newTank.GetComponent<LightTankController>();
                if (controller != null) controller.hexTilemap = hexTilemap;

                UnitHealth tankHealth = newTank.GetComponent<UnitHealth>();
                if (tankHealth != null) tankHealth.team = health.team;

                return;
            }
        }

        Debug.Log("No empty hexes around the factory to spawn a tank!");
    }

    bool IsHexOccupied(Vector3Int cell)
    {
        UnitHealth[] allUnits = FindObjectsByType<UnitHealth>();
        foreach (UnitHealth unit in allUnits)
        {
            if (hexTilemap.WorldToCell(unit.transform.position) == cell)
            {
                return true;
            }
        }
        return false;
    }
}