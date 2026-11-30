using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
[RequireComponent(typeof(GridLayoutGroup))]
public class GridAutoFit : MonoBehaviour
{
    [SerializeField] private int columns = 2;
    [SerializeField] private int rows = 3;

    private void OnEnable()
    {
        Fit();
    }

    private void OnRectTransformDimensionsChange()
    {
        Fit();
    }

    private void Fit()
    {
        GridLayoutGroup grid = GetComponent<GridLayoutGroup>();
        RectTransform rt = (RectTransform)transform;

        float width = rt.rect.width - grid.padding.left - grid.padding.right - grid.spacing.x * (columns - 1);
        float height = rt.rect.height - grid.padding.top - grid.padding.bottom - grid.spacing.y * (rows - 1);

        grid.cellSize = new Vector2(Mathf.Max(0f, width / columns), Mathf.Max(0f, height / rows));
    }
}