using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class Ctrl_Init : MonoBehaviour
{
    [SerializeField] private int spriteNumberMax;
    [SerializeField] private Image guage;
    private void Start()
    {
        StartCoroutine(Cor());

        AudioManager.Instance.Load(() =>
        {
            AudioManager.Instance.Init(volumeBGM: 1f, volumeSFX: 1f);
        });

        Debug.Log(TouchManager.Instance.Canvas == null);

        IEnumerator Cor()
        {
            List<Sprite> sprites = new List<Sprite>();

            string[] pathes = Directory.GetFiles(Application.streamingAssetsPath + "/Images", "*.jpg");
            int spriteNum = Mathf.Min(pathes.Length, spriteNumberMax);

            for (int i = 0; i < spriteNum; i++)
            {
                string path = pathes[i];
                if (Common.TryGetSpriteByFilePath(path, out Sprite sprite))
                {
                    sprites.Add(sprite);
                }

                guage.fillAmount = (float)i / spriteNum;

                yield return null;
            }

            Statics.Init(
                spriteNum: spriteNum,
                sprites: sprites
            );

            UnityEngine.SceneManagement.SceneManager.LoadScene("01_Main");
        }
    }
}
