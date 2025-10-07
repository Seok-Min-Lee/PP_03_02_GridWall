using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Popup : MonoBehaviour
{
    [SerializeField] private RectTransform areaRT;
    [SerializeField] private RectTransform frameRT;
    [SerializeField] private Image contentImage;
    public void Init(Sprite sprite)
    {
        contentImage.sprite = sprite;
        contentImage.SetNativeSize();

        RectTransform originRT = contentImage.GetComponent<RectTransform>();
        Vector2 size = Common.GetBestFitClampSize(originRT, areaRT);

        originRT.sizeDelta = size;
        frameRT.sizeDelta = size + new Vector2(10, 10);
    }
    public void Open()
    {
        gameObject.SetActive(true);
    }
    public void OnClickClose()
    {
        AudioManager.Instance.PlaySFX(Sound.Key.Click);

        gameObject.SetActive(false);
        Ctrl.Instance.CreateGridView();
    }
}
