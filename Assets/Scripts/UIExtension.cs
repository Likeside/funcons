using UnityEngine;

/// <summary>
/// Extension methods for Rect Transform
/// </summary>
public static class UIExtension
{
    /// <summary> Index 0 is lower left, goes clockwise. </summary>
    public static Vector3[] GetCorners(this RectTransform rectTransform)
    {
        Vector3[] corners = new Vector3[4];
        rectTransform.GetWorldCorners(corners);
        return corners;
    }

    /// <summary> Index 0 is left, goes clockwise. </summary>
    public static Vector2 GetSideCenter(this RectTransform rectTransform, int side)
    {
        Vector3[] corners = rectTransform.GetCorners();

        Vector2 firstCorner = corners[side];
        Vector2 secondCorner = corners[side != 3 ? side + 1 : 0];

        return firstCorner + (secondCorner - firstCorner) / 2f;
    }

    /// <summary> Global y of upper corner. </summary>
    public static float MaxY(this RectTransform rectTransform)
    {
        return rectTransform.GetCorners()[1].y;
    }
    /// <summary> Global y of lower corner. </summary>
    public static float MinY(this RectTransform rectTransform)
    {
        return rectTransform.GetCorners()[0].y;
    }
    /// <summary> Global x of upper corner. </summary>
    public static float MaxX(this RectTransform rectTransform)
    {
        return rectTransform.GetCorners()[2].x;
    }
    /// <summary> Global x of lower corner. </summary>
    public static float MinX(this RectTransform rectTransform)
    {
        return rectTransform.GetCorners()[0].x;
    }

    public static float GlobalXCenter(this RectTransform rectTransform)
    {
        return rectTransform.MaxX() - ((rectTransform.MaxX() - rectTransform.MinX()) / 2f);
    }

    public static float GlobalWidth(this RectTransform rectTransform)
    {
        return rectTransform.MaxX() - rectTransform.MinX();
    }

    public static float GlobalHeight(this RectTransform rectTransform)
    {
        return rectTransform.MaxY() - rectTransform.MinY();
    }
    
    public static void AlignToLeftBorderStretch(this RectTransform rectTransform)
    {
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.up;
        rectTransform.pivot = Vector2.zero + Vector2.up * 0.5f;
        rectTransform.anchoredPosition = Vector2.zero;
    }

    public static void AlignToRightBorderStretch(this RectTransform rectTransform)
    {
        rectTransform.anchorMin = Vector2.right;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.pivot = Vector2.right + Vector2.up * 0.5f;
        rectTransform.anchoredPosition = Vector2.zero;
    }
}