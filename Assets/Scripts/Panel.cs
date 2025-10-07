using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Panel : MonoBehaviour
{
    [SerializeField] private Image originImage;
    [SerializeField] private CanvasGroup blackCG;
    public int id;

    public void OnClick()
    {
        AudioManager.Instance.PlaySFX(Sound.Key.Click);
        Ctrl.Instance.OpenPopup(id);
    }
    public void Init(int id, Sprite sprite)
    {
        this.id = id;

        originImage.sprite = sprite;
        originImage.SetNativeSize();

        RectTransform originRT = originImage.GetComponent<RectTransform>();
        originRT.sizeDelta = Common.GetBestFitCropSize(originRT, GetComponent<RectTransform>());
    }
    private Tween tween;
    public void Hide()
    {
        if(tween != null)
        {
            tween.Kill();
        }
        
        tween = blackCG.DOFade(1f, .5f).OnComplete(() => gameObject.SetActive(false));
    }
    public void Show()
    {
        if (tween != null)
        {
            tween.Kill();
        }
        tween = blackCG.DOFade(0f, .5f).OnStart(() => gameObject.SetActive(true));
    }
}
