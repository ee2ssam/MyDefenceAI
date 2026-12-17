using UnityEngine;

public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance { get; private set; }

    public TowerBlueprint SelectedTower { get; private set; }
    public GameObject SelectedTowerPrefab => SelectedTower != null ? SelectedTower.prefab : null;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public bool SelectTower(TowerBlueprint towerBlueprint)
    {
        if (!enabled || towerBlueprint == null || towerBlueprint.prefab == null)
        {
            Debug.LogError("Cannot select a tower because its blueprint or prefab is not assigned.", this);
            return false;
        }

        SelectedTower = towerBlueprint;
        return true;
    }

    public void BuildSelectedTower(Tile tile)
    {
        if (SelectedTower == null || SelectedTower.prefab == null)
        {
            Debug.Log("타워를 설치하지 못했습니다.!!");
            return;
        }

        if (!enabled || tile == null || tile.HasTower)
        {
            return;
        }

        if (!GameData.CheckMoney(SelectedTower.price))
        {
            Debug.Log("돈이 부족합니다");
            return;
        }

        Vector3 position = tile.transform.position
            + tile.transform.up * (tile.transform.lossyScale.y * 0.5f);
        GameObject tower = Instantiate(SelectedTower.prefab, position, tile.transform.rotation);
        if (tower == null)
        {
            Debug.LogError("Failed to instantiate the selected tower.", this);
            return;
        }

        if (!GameData.UseMoney(SelectedTower.price))
        {
            Destroy(tower);
            Debug.LogError("Failed to charge for the selected tower.", this);
            return;
        }

        tile.SetTower(tower);
        Debug.Log($"건설하고 남은돈 : {GameData.money}");
    }

}
