using UnityEngine;

public static class UIRectUtils
{
    public static bool IsOverlap(RectTransform a, RectTransform b)
    {
        if (a == null || b == null) return false;

        Vector3[] cornersA = new Vector3[4];
        Vector3[] cornersB = new Vector3[4];
        a.GetWorldCorners(cornersA);
        b.GetWorldCorners(cornersB);
        Rect rectA = Rect.MinMaxRect(cornersA[0].x, cornersA[0].y, cornersA[2].x, cornersA[2].y);
        Rect rectB = Rect.MinMaxRect(cornersB[0].x, cornersB[0].y, cornersB[2].x, cornersB[2].y);
        return rectA.Overlaps(rectB);
    }
}