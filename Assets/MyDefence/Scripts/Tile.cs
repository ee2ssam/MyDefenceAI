using UnityEngine;
using UnityEngine.EventSystems;

public class Tile : MonoBehaviour
{
    private static readonly int BaseColorProperty = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorProperty = Shader.PropertyToID("_Color");

    [SerializeField] private Color hoverColor = new Color(0.5f, 1f, 0.3f);

    private Renderer tileRenderer;
    private MaterialPropertyBlock originalPropertyBlock;
    private MaterialPropertyBlock hoverPropertyBlock;
    private int colorProperty;

    public bool HasTower { get; private set; }

    public void SetTower(GameObject tower)
    {
        HasTower = tower != null;
    }

    private void Awake()
    {
        tileRenderer = GetComponent<Renderer>();
        if (tileRenderer == null)
        {
            Debug.LogError("Tile requires a Renderer component.", this);
            enabled = false;
            return;
        }

        Material material = tileRenderer.sharedMaterial;
        if (material == null)
        {
            Debug.LogError("Tile Renderer requires a material.", this);
            enabled = false;
            return;
        }

        if (material.HasProperty(BaseColorProperty))
        {
            colorProperty = BaseColorProperty;
        }
        else if (material.HasProperty(ColorProperty))
        {
            colorProperty = ColorProperty;
        }
        else
        {
            Debug.LogError("Tile material does not have a supported color property.", this);
            enabled = false;
            return;
        }

        originalPropertyBlock = new MaterialPropertyBlock();
        tileRenderer.GetPropertyBlock(originalPropertyBlock);
        hoverPropertyBlock = new MaterialPropertyBlock();
        tileRenderer.GetPropertyBlock(hoverPropertyBlock);
        hoverPropertyBlock.SetColor(colorProperty, hoverColor);
    }

    private void OnMouseEnter()
    {
        UpdateHoverState();
    }

    private void OnMouseOver()
    {
        UpdateHoverState();
    }

    private void OnMouseExit()
    {
        if (tileRenderer != null)
        {
            tileRenderer.SetPropertyBlock(originalPropertyBlock);
        }
    }

    private void OnMouseDown()
    {
        if (IsPointerOverUI())
        {
            return;
        }

        if (BuildManager.Instance != null)
        {
            BuildManager.Instance.BuildSelectedTower(this);
        }
    }

    private void UpdateHoverState()
    {
        bool canHighlight = !IsPointerOverUI()
            && BuildManager.Instance != null
            && BuildManager.Instance.SelectedTowerPrefab != null;

        if (tileRenderer != null)
        {
            tileRenderer.SetPropertyBlock(canHighlight ? hoverPropertyBlock : originalPropertyBlock);
        }
    }

    private static bool IsPointerOverUI()
    {
        EventSystem eventSystem = EventSystem.current;
        return eventSystem != null && eventSystem.IsPointerOverGameObject();
    }
}
