using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class Statics
{
    public static int spriteNum { get; private set; }
    public static List<Sprite> sprites;

    public static void Init(int spriteNum, IEnumerable<Sprite> sprites)
    {
        Statics.spriteNum = spriteNum;
        Statics.sprites = new List<Sprite>(sprites);
    }
}
