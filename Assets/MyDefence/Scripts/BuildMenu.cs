using UnityEngine;
using UnityEngine.UI;

public class BuildMenu : MonoBehaviour
{
    [SerializeField] private TowerBlueprint machineGunTower;
    [SerializeField] private TowerBlueprint rocketTower;

    private Button machineGunButton;
    private Button rocketTowerButton;

    private void Start()
    {
        if (machineGunTower == null || machineGunTower.prefab == null
            || rocketTower == null || rocketTower.prefab == null)
        {
            Debug.LogError("BuildMenu requires Machine Gun and Rocket Tower blueprints with prefabs.", this);
            enabled = false;
            return;
        }

        Button[] buttons = GetComponentsInChildren<Button>(true);
        if (buttons.Length < 2)
        {
            Debug.LogError("BuildMenu requires child buttons for Machine Gun and Rocket Tower.", this);
            enabled = false;
            return;
        }

        if (BuildManager.Instance == null)
        {
            Debug.LogError("BuildMenu requires a BuildManager in the scene.", this);
            enabled = false;
            return;
        }

        machineGunButton = buttons[0];
        rocketTowerButton = buttons[1];
        machineGunButton.transition = Selectable.Transition.None;
        rocketTowerButton.transition = Selectable.Transition.None;
        machineGunButton.onClick.AddListener(SelectMachineGunTower);
        rocketTowerButton.onClick.AddListener(SelectRocketTower);
    }

    private void OnDestroy()
    {
        if (machineGunButton != null)
        {
            machineGunButton.onClick.RemoveListener(SelectMachineGunTower);
        }

        if (rocketTowerButton != null)
        {
            rocketTowerButton.onClick.RemoveListener(SelectRocketTower);
        }
    }

    private void SelectMachineGunTower()
    {
        if (BuildManager.Instance != null)
        {
            BuildManager.Instance.SelectTower(machineGunTower);
        }
    }

    private void SelectRocketTower()
    {
        if (BuildManager.Instance != null)
        {
            BuildManager.Instance.SelectTower(rocketTower);
        }
    }
}
