using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class Common
{
    // target을 parent에 꽉 채우도록 하는 SizeDelta값을 반환한다.
    // parent의 여백이 없이 채우는 것이 목적이기 때문에 target이 일부 잘릴 수 있다.
    // 해당 메소드를 실행 하기 전에 target의 Image.SetNativeSize()를 실행한다.
    public static Vector2 GetBestFitCropSize(RectTransform target, RectTransform parent)
    {
        float targetWidth = target.rect.width;
        float targetHeight = target.rect.height;
        float parentWidth = parent.rect.width;
        float parentHeight = parent.rect.height;

        float ratio = parentWidth / targetWidth;

        if (targetHeight * ratio < parentHeight)
        {
            ratio = parentHeight / targetHeight;
        }

        return new Vector2(targetWidth * ratio, targetHeight * ratio);
    }

    public static Vector2 GetBestFitCropSize(Vector2 target, Vector2 parent)
    {
        float targetWidth = target.x;
        float targetHeight = target.y;
        float parentWidth = parent.x;
        float parentHeight = parent.y;

        float ratio = parentWidth / targetWidth;

        if (targetHeight * ratio < parentHeight)
        {
            ratio = parentHeight / targetHeight;
        }

        return new Vector2(targetWidth * ratio, targetHeight * ratio);
    }

    // target을 parent에 채우도록 하는 SizeDelta 값을 반환한다.
    // target을 온전히 나오게 하는 것이 목적이기 때문에 parent에 여백이 생길 수 있다.
    // 해당 메소드를 실행 하기 전에 target의 Image.SetNativeSize()를 실행한다.
    public static Vector2 GetBestFitClampSize(RectTransform target, RectTransform parent)
    {
        float targetWidth = target.rect.width;
        float targetHeight = target.rect.height;
        float parentWidth = parent.rect.width;
        float parentHeight = parent.rect.height;

        float ratio;
        if (targetWidth > targetHeight)
        {
            ratio = parentWidth / targetWidth;

            float tempHeight = targetHeight * ratio;
            if (tempHeight > parentHeight)
            {
                ratio /= tempHeight / parentHeight;
            }
        }
        else
        {
            ratio = parentHeight / targetHeight;

            float tempWidth = targetWidth * ratio;
            if (tempWidth > parentWidth)
            {
                ratio /= tempWidth / parentWidth;
            }
        }

        return new Vector2(targetWidth * ratio, targetHeight * ratio);
    }

    public static Vector2 GetBestFitClampSize(Vector2 target, Vector2 parent)
    {
        float targetWidth = target.x;
        float targetHeight = target.y;
        float parentWidth = parent.x;
        float parentHeight = parent.y;

        float ratio;
        if (targetWidth > targetHeight)
        {
            ratio = parentWidth / targetWidth;

            float tempHeight = targetHeight * ratio;
            if (tempHeight > parentHeight)
            {
                ratio /= tempHeight / parentHeight;
            }
        }
        else
        {
            ratio = parentHeight / targetHeight;

            float tempWidth = targetWidth * ratio;
            if (tempWidth > parentWidth)
            {
                ratio /= tempWidth / parentWidth;
            }
        }

        return new Vector2(targetWidth * ratio, targetHeight * ratio);
    }
    public static bool TryGetSpriteByFilePath(string path, out Sprite sprite)
    {
        if (File.Exists(path))
        {
            byte[] bgBytes = File.ReadAllBytes(path);

            Texture2D texture = new Texture2D(0, 0);
            texture.LoadImage(bgBytes);

            sprite = Sprite.Create(
                texture: texture,
                rect: new Rect(0, 0, texture.width, texture.height),
                pivot: new Vector2(0.5f, 0.5f)
            );

            return true;
        }

        sprite = null;
        return false;
    }
}