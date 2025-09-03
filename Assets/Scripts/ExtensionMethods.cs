using UnityEngine;
using UnityEngine.UI;
using System;
using System.Text;
using System.Security.Cryptography;
using System.Globalization;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using DG.Tweening;
using System.IO;
using System.Collections;
using Cysharp.Threading.Tasks;

public static class ExtensionMethods
{
    public static void SetActiveDelayed(this GameObject target, bool newState, float delay)
    {
        IEnumerator SetActiveIE()
        {
            yield return new WaitForSeconds(delay);

            target.SetActive(newState);
        }

        CoroutineHandler.Instance.StartCoroutine(SetActiveIE());
    }

    public static void CopyDirectoryRecursive(string sourceDirectory, string targetDirectory)
    {
        DirectoryInfo diSource = new DirectoryInfo(sourceDirectory);
        DirectoryInfo diTarget = new DirectoryInfo(targetDirectory);

        CopyAll(diSource, diTarget);
    }

    static void CopyAll(DirectoryInfo source, DirectoryInfo target)
    {
        Directory.CreateDirectory(target.FullName);

        // Copy each file into the new directory.
        foreach (FileInfo fi in source.GetFiles())
        {
            Console.WriteLine(@"Copying {0}\{1}", target.FullName, fi.Name);
            fi.CopyTo(Path.Combine(target.FullName, fi.Name), true);
        }

        // Copy each subdirectory using recursion.
        foreach (DirectoryInfo diSourceSubDir in source.GetDirectories())
        {
            DirectoryInfo nextTargetSubDir =
                target.CreateSubdirectory(diSourceSubDir.Name);
            CopyAll(diSourceSubDir, nextTargetSubDir);
        }
    }

    public static Vector2Int GetPixelCoordinates(Texture2D targetTexture, Vector2 targetRectSize, Vector2 targetPosition)
    {
        int xPixel = (int)Map(targetPosition.x, 0, targetRectSize.x, 0, targetTexture.width);
        int yPixel = (int)Map(targetPosition.y, 0, targetRectSize.y, 0, targetTexture.height);
        return new Vector2Int(xPixel, yPixel);
    }

    /// <summary> Check if Vector3 is inside min max box in X Y. </summary>
    public static bool IsInsideBoxXY(this Vector3 target, Vector3 minCorner, Vector3 maxCorner)
    {
        if (target.x > minCorner.x && target.x < maxCorner.x &&
            target.y > minCorner.y && target.y < maxCorner.y)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    /// <summary> Check if Vector2 is inside min max box in X Y. </summary>
    public static bool IsInsideBoxXY(this Vector2 target, Vector2 minCorner, Vector2 maxCorner)
    {
        if (target.x > minCorner.x && target.x < maxCorner.x &&
            target.y > minCorner.y && target.y < maxCorner.y)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public static int ToInt(this bool value)
    {
        if (value == false)
            return 0;
        else
            return 1;
    }

    public static bool ToBool(this int value)
    {
        if (value != 1)
            return false;
        else
            return true;
    }

    public static void OverlayPngs(string firstImagePath, string secondImagePath, string outputPath)
    {
        System.Drawing.Bitmap resultImage = null;

        using (System.Drawing.Bitmap firstImage = new(firstImagePath))
        using (System.Drawing.Bitmap secondImage = new(secondImagePath))
        {
            // Scale the second image to the size of the first image
            System.Drawing.Bitmap scaledSecondImage = new(firstImage.Width, firstImage.Height);
            using (System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(scaledSecondImage))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(secondImage, 0, 0, firstImage.Width, firstImage.Height);
            }

            // Create a new bitmap to hold the result
            resultImage = new System.Drawing.Bitmap(firstImage.Width, firstImage.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);

            // Overlay the second image onto the first image
            using (System.Drawing.Graphics graphic = System.Drawing.Graphics.FromImage(resultImage))
            {
                graphic.DrawImage(firstImage, 0, 0);
                graphic.DrawImage(scaledSecondImage, 0, 0);
            }

            firstImage.Dispose();
            secondImage.Dispose();
            scaledSecondImage.Dispose();
        }

        // Save the result image
        resultImage.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);

        // Dispose the images
        resultImage.Dispose();
    }

    public static void ScalePng(string imagePath, int newWidth, int newHeight)
    {
        System.Drawing.Bitmap scaledBitmap = new(newWidth, newHeight);

        using (System.Drawing.Bitmap bitmap = new(imagePath))
        {
            using (System.Drawing.Graphics graphic = System.Drawing.Graphics.FromImage(scaledBitmap))
            {
                graphic.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                graphic.DrawImage(bitmap, 0, 0, newWidth, newHeight);
            }

            bitmap.Dispose();
        }

        scaledBitmap.Save(imagePath, System.Drawing.Imaging.ImageFormat.Png);
        scaledBitmap.Dispose();
    }

    public static bool ApproxSameColor(Color color1, Color color2)
    {
        bool same = true;
        if (Math.Round((double)color1.r, 0) != Math.Round((double)color2.r, 0)) same = false;
        if (Math.Round((double)color1.g, 0) != Math.Round((double)color2.g, 0)) same = false;
        if (Math.Round((double)color1.b, 0) != Math.Round((double)color2.b, 0)) same = false;
        if (Math.Round((double)color1.a, 0) != Math.Round((double)color2.a, 0)) same = false;

        return same;
    }

    public static Texture2D RemoveColor(this Texture2D original, Color colorToRemove, bool approx)
    {
        Color[] origpix = original.GetPixels(0);

        for (int i = 0; i < origpix.Length; i++)
        {
            if (approx == false)
            {
                if (origpix[i] == colorToRemove)
                {
                    origpix[i] = Color.clear;
                }
            }
            else
            {
                if (ApproxSameColor(origpix[i], colorToRemove))
                {
                    origpix[i] = Color.clear;
                }
            }
        }

        Texture2D newtex = new Texture2D(original.width, original.height, original.format, false);
        newtex.SetPixels(origpix, 0);
        newtex.Apply();
        return newtex;
    }

    public static Texture2D FillColor(this Texture2D tex2D, Color fillColor)
    {
        Color[] fillColorArray = tex2D.GetPixels();

        for (var i = 0; i < fillColorArray.Length; ++i)
        {
            fillColorArray[i] = fillColor;
        }

        tex2D.SetPixels(fillColorArray);
        tex2D.Apply();
        return tex2D;
    }

    public static Texture2D AddOnTop(this Texture2D original, Texture2D addTexture)
    {
        Color[] origpix = original.GetPixels(0);
        Color[] addpix = addTexture.GetPixels(0);

        for (int i = 0; i < origpix.Length; i++)
        {
            if (i < addpix.Length)
            {
                if (addpix[i].a != 0f)
                {
                    origpix[i] = addpix[i];
                }
            }
        }

        Texture2D newtex = new Texture2D(original.width, original.height, original.format, false);
        newtex.SetPixels(origpix, 0);
        newtex.Apply();
        return newtex;
    }

    public static Texture2D BrightnessMultiply(this Texture2D original, float brightness)
    {
        Color[] origpix = original.GetPixels(0);

        for (int i = 0; i < origpix.Length; i++)
        {
            float oldAlpha = origpix[i].a;
            origpix[i] = origpix[i] * brightness;
            origpix[i].a = oldAlpha;
        }

        Texture2D newtex = new Texture2D(original.width, original.height, original.format, false);
        newtex.SetPixels(origpix, 0);
        newtex.Apply();
        return newtex;
    }

    public static Texture2D BrightnessMultiply(this WebCamTexture original, float brightness)
    {
        Color[] origpix = original.GetPixels();

        for (int i = 0; i < origpix.Length; i++)
        {
            origpix[i] = origpix[i] * brightness;
        }

        Texture2D newtex = new Texture2D(original.width, original.height, TextureFormat.ARGB32, false);
        newtex.SetPixels(origpix, 0);
        newtex.Apply();
        return newtex;
    }

    public static Texture2D MultiplyColors(this Texture2D original, Color myltiplyColor)
    {
        Color[] origpix = original.GetPixels(0);

        for (int i = 0; i < origpix.Length; i++)
        {
            origpix[i] = origpix[i] * myltiplyColor;
        }

        Texture2D newtex = new Texture2D(original.width, original.height, original.format, false);
        newtex.SetPixels(origpix, 0);
        newtex.Apply();
        return newtex;
    }

    public static Texture2D flippedHorizontally(this Texture2D original)
    {
        int textureWidth = original.width;
        int textureHeight = original.height;

        Color[] colorArray = original.GetPixels();

        for (int j = 0; j < textureHeight; j++)
        {
            int rowStart = 0;
            int rowEnd = textureWidth - 1;

            while (rowStart < rowEnd)
            {
                Color hold = colorArray[(j * textureWidth) + (rowStart)];
                colorArray[(j * textureWidth) + (rowStart)] = colorArray[(j * textureWidth) + (rowEnd)];
                colorArray[(j * textureWidth) + (rowEnd)] = hold;
                rowStart++;
                rowEnd--;
            }
        }

        Texture2D finalFlippedTexture = new Texture2D(original.width, original.height);
        finalFlippedTexture.SetPixels(colorArray);
        finalFlippedTexture.Apply();

        return finalFlippedTexture;
    }

    public static Texture2D flippedVertically(this Texture2D original)
    {
        int textureWidth = original.width;
        int textureHeight = original.height;
        Color[] colorArray = original.GetPixels();
        Color[] flippedColorArray = new Color[textureWidth * textureHeight];

        for (int i = 0; i < textureWidth; i++)
        {
            for (int j = 0; j < textureHeight; j++)
            {
                flippedColorArray[i + j * textureWidth] = colorArray[i + (textureHeight - j - 1) * textureWidth];
            }
        }

        Texture2D finalFlippedTexture = new Texture2D(textureWidth, textureHeight);
        finalFlippedTexture.SetPixels(flippedColorArray);
        finalFlippedTexture.Apply();

        return finalFlippedTexture;
    }

    public static Texture2D rotated90(this Texture2D orig)
    {
        Color32[] origpix = orig.GetPixels32(0);
        Color32[] newpix = new Color32[orig.width * orig.height];
        for (int c = 0; c < orig.height; c++)
        {
            for (int r = 0; r < orig.width; r++)
            {
                newpix[orig.width * orig.height - (orig.height * r + orig.height) + c] =
                  origpix[orig.width * orig.height - (orig.width * c + orig.width) + r];
            }
        }
        Texture2D newtex = new Texture2D(orig.height, orig.width, orig.format, false);
        newtex.SetPixels32(newpix, 0);
        newtex.Apply();
        return newtex;
    }

    public static Texture2D rotated180(this Texture2D orig)
    {
        Color32[] origpix = orig.GetPixels32(0);
        Color32[] newpix = new Color32[orig.width * orig.height];
        for (int i = 0; i < origpix.Length; i++)
        {
            newpix[origpix.Length - i - 1] = origpix[i];
        }
        Texture2D newtex = new Texture2D(orig.width, orig.height, orig.format, false);
        newtex.SetPixels32(newpix, 0);
        newtex.Apply();
        return newtex;
    }

    public static Texture2D rotated270(this Texture2D orig)
    {
        Color32[] origpix = orig.GetPixels32(0);
        Color32[] newpix = new Color32[orig.width * orig.height];
        int i = 0;
        for (int c = 0; c < orig.height; c++)
        {
            for (int r = 0; r < orig.width; r++)
            {
                newpix[orig.width * orig.height - (orig.height * r + orig.height) + c] = origpix[i];
                i++;
            }
        }
        Texture2D newtex = new Texture2D(orig.height, orig.width, orig.format, false);
        newtex.SetPixels32(newpix, 0);
        newtex.Apply();
        return newtex;
    }

    public static void SetAlpha(this Image image, float alpha)
    {
        Color color = image.color;
        color.a = alpha;
        image.color = color;
    }

    public static void SetAlpha(this RawImage image, float alpha)
    {
        Color color = image.color;
        color.a = alpha;
        image.color = color;
    }

    public static string SHA256_hash(string value)
    {
        StringBuilder Sb = new StringBuilder();

        using (SHA256 hash = SHA256Managed.Create())
        {
            Encoding enc = Encoding.UTF8;
            Byte[] result = hash.ComputeHash(enc.GetBytes(value));

            foreach (Byte b in result)
                Sb.Append(b.ToString("x2"));
        }

        return Sb.ToString();
    }

    public static void DestroyAllGameObjects<T>(this List<T> list) where T : MonoBehaviour
    {
        foreach (T item in list)
        {
            GameObject.Destroy(item.gameObject);
        }
    }

    public static Vector2 GetScreenCenter()
    {
        return new Vector2(Screen.width / 2f, Screen.height / 2f);
    }

    /// <summary> Показать конкретный итем в левом краю скролл ректа с анимацией. </summary>
    public static void DoShowScrollItem(this ScrollRect _scrollRect, RectTransform target, float time)
    {
        _scrollRect.content.DOKill();
        _scrollRect.content.DOAnchorPos(
                (Vector2)_scrollRect.transform.InverseTransformPoint(_scrollRect.content.position)
                - (Vector2)_scrollRect.transform.InverseTransformPoint(target.position), time);
    }

    /// <summary> Показать конкретный итем в левом краю скролл ректа. </summary>
    public static void ShowScrollItem(this ScrollRect _scrollRect, RectTransform target)
    {
        _scrollRect.content.DOKill();
        _scrollRect.content.anchoredPosition =
            (Vector2)_scrollRect.transform.InverseTransformPoint(_scrollRect.content.position) - (Vector2)_scrollRect.transform.InverseTransformPoint(target.position);
    }

    /// <summary> Сделать так, чтобы итем стал видим (просто попал во вьюпорт целиком). </summary>
    public static void GetScrollItemVisible(this ScrollRect _scrollRect, RectTransform target)
    {
        RectTransform scrollRectRectTransform = _scrollRect.GetComponent<RectTransform>();
        float xDifference = 0;

        if (target.MinX() < scrollRectRectTransform.MinX())
        {
            xDifference = scrollRectRectTransform.MinX() - target.MinX();
        }
        else if (target.MaxX() > scrollRectRectTransform.MaxX())
        {
            xDifference = scrollRectRectTransform.MaxX() - target.MaxX();
        }
        else
        {
            return;
        }

        _scrollRect.content.SetPositionX(_scrollRect.content.position.x + xDifference);
    }

    /// <summary> Сделать так, чтобы итем стал видим (просто попал во вьюпорт целиком). </summary>
    public static void DoGetScrollItemVisible(this ScrollRect _scrollRect, RectTransform target, float time)
    {
        RectTransform scrollRectRectTransform = _scrollRect.GetComponent<RectTransform>();

        float xDifference;

        if (target.MinX() < scrollRectRectTransform.MinX())
        {
            xDifference = scrollRectRectTransform.MinX() - target.MinX();
        }
        else if (target.MaxX() > scrollRectRectTransform.MaxX())
        {
            xDifference = scrollRectRectTransform.MaxX() - target.MaxX();
        }
        else
        {
            return;
        }

        _scrollRect.content.DOKill();
        _scrollRect.content.DOMoveX(_scrollRect.content.position.x + xDifference, time);
    }

    public static bool IsValidEmail(this string email)
    {
        string pattern = @"^(?!\.)(""([^""\r\\]|\\[""\r\\])*""|" + @"([-a-z0-9!#$%&'*+/=?^_`{|}~]|(?<!\.)\.)*)(?<!\.)" + @"@[a-z0-9][\w\.-]*[a-z0-9]\.[a-z][a-z\.]*[a-z]$";
        var regex = new Regex(pattern, RegexOptions.IgnoreCase);
        return regex.IsMatch(email);
    }

    public static float SignWith0(this float targetFloat)
    {
        if (targetFloat == 0f)
        {
            return 0f;
        }
        else if (targetFloat > 0f)
        {
            return 1f;
        }
        else
        {
            return -1f;
        }
    }

    public static void SetLocalPositionX(this Transform transform, float newX)
    {
        transform.localPosition = new Vector3(newX, transform.localPosition.y, transform.localPosition.z);
    }
    public static void SetLocalPositionY(this Transform transform, float newY)
    {
        transform.localPosition = new Vector3(transform.localPosition.x, newY, transform.localPosition.z);
    }
    public static void SetLocalPositionZ(this Transform transform, float newZ)
    {
        transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, newZ);
    }

    public static void SetPositionX(this Transform transform, float newX)
    {
        transform.position = new Vector3(newX, transform.position.y, transform.position.z);
    }
    public static void SetPositionY(this Transform transform, float newY)
    {
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
    public static void SetPositionZ(this Transform transform, float newZ)
    {
        transform.position = new Vector3(transform.position.x, transform.position.y, newZ);
    }

    public static void SetAnchoredPositionX(this RectTransform rectTransform, float newX)
    {
        rectTransform.anchoredPosition = new Vector3(newX, rectTransform.position.y, rectTransform.position.z);
    }
    public static void SetAnchoredPositionY(this RectTransform rectTransform, float newY)
    {
        rectTransform.anchoredPosition = new Vector3(rectTransform.position.x, newY, rectTransform.position.z);
    }
    public static void SetAnchoredPositionZ(this RectTransform rectTransform, float newZ)
    {
        rectTransform.anchoredPosition = new Vector3(rectTransform.position.x, rectTransform.position.y, newZ);
    }

    public static void SetLocalEulerAnglesX(this Transform transform, float newX)
    {
        transform.localRotation = Quaternion.Euler(newX, transform.localEulerAngles.y, transform.localEulerAngles.z);
    }
    public static void SetLocalEulerAnglesY(this Transform transform, float newY)
    {
        transform.localRotation = Quaternion.Euler(transform.localEulerAngles.x, newY, transform.localEulerAngles.z);
    }
    public static void SetLocalEulerAnglesZ(this Transform transform, float newZ)
    {
        transform.localRotation = Quaternion.Euler(transform.localEulerAngles.x, transform.localEulerAngles.y, newZ);
    }

    public static void SetEulerAnglesX(this Transform transform, float newX)
    {
        transform.localRotation = Quaternion.Euler(newX, transform.eulerAngles.y, transform.eulerAngles.z);
    }
    public static void SetEulerAnglesY(this Transform transform, float newY)
    {
        transform.localRotation = Quaternion.Euler(transform.eulerAngles.x, newY, transform.eulerAngles.z);
    }
    public static void SetEulerAnglesZ(this Transform transform, float newZ)
    {
        transform.localRotation = Quaternion.Euler(transform.eulerAngles.x, transform.eulerAngles.y, newZ);
    }

    public static void SetLocalScaleX(this Transform transform, float newX)
    {
        transform.localScale = new Vector3(newX, transform.localScale.y, transform.localScale.z);
    }
    public static void SetLocalScaleY(this Transform transform, float newY)
    {
        transform.localScale = new Vector3(transform.localScale.x, newY, transform.localScale.z);
    }
    public static void SetLocalScaleZ(this Transform transform, float newZ)
    {
        transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y, newZ);
    }

    public static void SetSamePositionRotation(this Transform transform, Transform target, bool alsoSetTargetAsParent = false)
    {
        transform.position = target.position;
        transform.rotation = target.rotation;
        if (alsoSetTargetAsParent) transform.SetParent(target);
    }

    public static Vector3 FlipX(this Vector3 vector3)
    {
        return new Vector3(-vector3.x, vector3.y, vector3.z);
    }
    public static Vector3 FlipY(this Vector3 vector3)
    {
        return new Vector3(vector3.x, -vector3.y, vector3.z);
    }
    public static Vector3 FlipZ(this Vector3 vector3)
    {
        return new Vector3(vector3.x, vector3.y, -vector3.z);
    }

    public static void SetX(this Vector2 target, float value)
    {
        target.Set(value, target.y);
    }
    public static void SetY(this Vector2 target, float value)
    {
        target.Set(target.x, value);
    }

    public static void SetX(this Vector3 target, float value)
    {
        target.Set(value, target.y, target.z);
    }
    public static void SetY(this Vector3 target, float value)
    {
        target.Set(target.x, value, target.z);
    }
    public static void SetZ(this Vector3 target, float value)
    {
        target.Set(target.x, target.y, value);
    }

    /// <summary> Parse string "Vector3(x,y,z)" to Vector3 </summary>
    public static Vector3 ParseToVector3(this string newString)
    {
        CultureInfo ci = (CultureInfo)CultureInfo.CurrentCulture.Clone();
        ci.NumberFormat.CurrencyDecimalSeparator = ".";

        if (!newString.StartsWith("Vector3(")) { Debug.LogWarning("Bad Vector3 parsing format."); return Vector3.zero; }

        string sub = newString.Substring(8, newString.Length - 9);
        string[] split = sub.Split(",".ToCharArray());
        return new Vector3(float.Parse(split[0], NumberStyles.Any, ci), float.Parse(split[1], NumberStyles.Any, ci), float.Parse(split[2], NumberStyles.Any, ci));
    }

    /// <summary> Parse string "x,y" to Vector2?. </summary>
    public static Vector2? ParseToVector2(this string newString)
    {
        if (string.IsNullOrEmpty(newString))
            return null;

        CultureInfo ci = (CultureInfo)CultureInfo.CurrentCulture.Clone();
        ci.NumberFormat.CurrencyDecimalSeparator = ".";

        // if (!newString.StartsWith("Vector3(")) { Debug.Log("Parsing not a vec3"); return Vector3.zero; }

        string[] split = newString.Split(",".ToCharArray());
        if (split.Length != 2) return null;
        if (split[0] == null || split[1] == null) return null;

        return new Vector2(float.Parse(split[0], NumberStyles.Any, ci), float.Parse(split[1], NumberStyles.Any, ci));
    }

    public static string ReplaceIfEmptyString(this string oldString, string replaceWith)
    {
        if (string.IsNullOrEmpty(oldString))
            return replaceWith;
        else
            return oldString;
    }

    /// <summary> Clamp both X and Y to same limits. </summary>
    public static void Clamp(this Vector2 vector2, float min, float max)
    {
        Vector2 newVector2 = vector2;
        vector2.x = Mathf.Clamp(vector2.x, min, max);
        vector2.y = Mathf.Clamp(vector2.y, min, max);
        vector2 = newVector2;
    }

    /// <summary> Clamp X and Y of Vector2 to separate limits. </summary>
    public static Vector2 Clamp(this Vector2 vector2, float minX, float maxX, float minY, float maxY)
    {
        Vector2 newVector2 = vector2;
        newVector2.x = Mathf.Clamp(vector2.x, minX, maxX);
        newVector2.y = Mathf.Clamp(vector2.y, minY, maxY);
        return newVector2;
    }

    /// <summary> Swap X Y in verctor and change original value. </summary>
    public static void SwapXY(this Vector2 vector2)
    {
        Vector2 oldVector = vector2;
        vector2.x = oldVector.y;
        vector2.y = oldVector.x;
    }

    /// <summary> Return swapped Vector2 and dont change original value. </summary>
    public static Vector2 SwappedXY(this Vector2 vector2)
    {
        return new Vector2(vector2.y, vector2.x);
    }

    /// <summary> Return Vector2? with swapped XY </summary>
    public static Vector2? SwappedXY(this Vector2? vector2)
    {
        return new Vector2?(new Vector2(vector2.y(), vector2.x()));
    }

    /// <summary> Get x of nullable Vector2 </summary>
    public static float x(this Vector2? vector2)
    {
        if (vector2 == null)
        {
            return 0f;
        }
        else
        {
            return ((Vector2)vector2).x;
        }
    }
    /// <summary> Get y of nullable Vector2 </summary>
    public static float y(this Vector2? vector2)
    {
        if (vector2 == null)
        {
            return 0f;
        }
        else
        {
            return ((Vector2)vector2).y;
        }
    }

    public static void SetRandomBool(this bool _bool)
    {
        _bool = UnityEngine.Random.Range(0, 2) == 1;
    }

    public static void ShowUI(GameObject active, GameObject deactive)
    {
        active.SetActive(true);
        deactive.SetActive(false);
    }



    /// <summary> Get index of an element in the 2D array. </summary>
    public static Vector2Int CoordinatesOf<T>(this T[,] matrix, T value)
    {
        int w = matrix.GetLength(0); // width
        int h = matrix.GetLength(1); // height

        for (int x = 0; x < w; ++x)
        {
            for (int y = 0; y < h; ++y)
            {
                if (matrix[x, y].Equals(value))
                    return new Vector2Int(x, y);
            }
        }

        return new Vector2Int(-1, -1);
    }

    public static float Map(float from, float fromMin, float fromMax, float toMin, float toMax)
    {
        var fromAbs = from - fromMin;
        var fromMaxAbs = fromMax - fromMin;

        var normal = fromAbs / fromMaxAbs;

        var toMaxAbs = toMax - toMin;
        var toAbs = toMaxAbs * normal;

        var to = toAbs + toMin;

        return to;
    }

    /// <summary> Destroy all children of transform. </summary>
    public static void DestroyChildren(this Transform _transform)
    {
        foreach (Transform child in _transform)
        {
            GameObject.Destroy(child.gameObject);
        }
    }

    public static List<GameObject> GetChildrenGOs(this GameObject target)
    {
        List<GameObject> list = new List<GameObject>();
        for (int i = 0; i < target.transform.childCount; i++)
        {
            list.Add(target.transform.GetChild(i).gameObject);
        }
        return list;
    }

    public static List<Transform> GetChildrenTransforms(this Transform target)
    {
        List<Transform> list = new List<Transform>();
        for (int i = 0; i < target.transform.childCount; i++)
        {
            list.Add(target.transform.GetChild(i));
        }
        return list;
    }

    /*
    public static Vector3[] GetCorners(this RectTransform rectTransform)
    {
        Vector3[] corners = new Vector3[4];
        rectTransform.GetWorldCorners(corners);
        return corners;
    }
    public static float MaxY(this RectTransform rectTransform)
    {
        return rectTransform.GetCorners()[1].y;
    }

    public static float MinY(this RectTransform rectTransform)
    {
        return rectTransform.GetCorners()[0].y;
    }

    public static float MaxX(this RectTransform rectTransform)
    {
        return rectTransform.GetCorners()[2].x;
    }

    public static float MinX(this RectTransform rectTransform)
    {
        return rectTransform.GetCorners()[0].x;
    }
    */

    public static Vector2 SizeToParent(this RawImage image, float padding = 0)
    {
        float w = 0, h = 0;
        var parent = image.GetComponentInParent<RectTransform>();
        var imageTransform = image.GetComponent<RectTransform>();

        // check if there is something to do
        if (image.texture != null)
        {
            if (!parent) { return imageTransform.sizeDelta; } //if we don't have a parent, just return our current width;
            padding = 1 - padding;
            float ratio = image.texture.width / (float)image.texture.height;
            var bounds = new Rect(0, 0, parent.rect.width, parent.rect.height);
            if (Mathf.RoundToInt(imageTransform.eulerAngles.z) % 180 == 90)
            {
                //Invert the bounds if the image is rotated
                bounds.size = new Vector2(bounds.height, bounds.width);
            }
            //Size by height first
            h = bounds.height * padding;
            w = h * ratio;
            if (w > bounds.width * padding)
            { //If it doesn't fit, fallback to width;
                w = bounds.width * padding;
                h = w / ratio;
            }
        }
        imageTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, w);
        imageTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, h);
        return imageTransform.sizeDelta;
    }

    public static Sprite ToSprite(this Texture2D texture2D, float pivotX = 0.5f, float pivotY = 0.5f, float pixelsPerUnit = 100f)
    {
        return Sprite.Create(texture2D, new Rect(0, 0, texture2D.width, texture2D.height), new Vector2(pivotX, pivotY), pixelsPerUnit);
    }

    public static string GetUniqueFilename(string originalPath)
    {
        int cloneCount = 0;
        string extension = Path.GetExtension(originalPath);
        string pathWithoutExtension = originalPath.Substring(0, originalPath.Length - extension.Length);

        if (File.Exists(originalPath))
        {
            cloneCount = 1;

            while (File.Exists(pathWithoutExtension + cloneCount.ToString() + extension))
            {
                cloneCount++;
            }
        }

        return pathWithoutExtension + cloneCount.ToString() + extension;
    }

    public static void ClearOutRenderTexture(this RenderTexture renderTexture)
    {
        RenderTexture rt = RenderTexture.active;
        RenderTexture.active = renderTexture;
        GL.Clear(true, true, Color.clear);
        RenderTexture.active = rt;
    }

    public static async UniTask SetActiveFade(this GameObject gameObject, bool active, float fadeDuration)
    {
        bool enableAnimations = true;
        if (GameManager.Instance != null) enableAnimations = GameManager.Instance.gameSettings.data.EnableAnimations;

        if (enableAnimations == false)
        {
            gameObject.SetActive(active);
        }
        else
        {
            if (gameObject == null) return;
            Debug.Log($"Obj was active: {gameObject.activeSelf}, now SetActiveFade({gameObject.name}, {active}, {fadeDuration})");

            CanvasGroup canvasGroup = gameObject.GetComponent<CanvasGroup>();

            if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
            canvasGroup.DOKill();

            if (active == true)
            {
                if (gameObject.activeSelf == false)
                {
                    canvasGroup.alpha = 0f;
                    gameObject.SetActive(true);
                }
                await canvasGroup.DOFade(1f, fadeDuration).AsyncWaitForCompletion();
            }
            else
            {
                if (gameObject.activeSelf == true)
                {
                    canvasGroup.alpha = 1f;
                }
                await canvasGroup.DOFade(0f, fadeDuration).OnComplete(() => gameObject.SetActive(false)).AsyncWaitForCompletion();
            }
        }
    }
}
