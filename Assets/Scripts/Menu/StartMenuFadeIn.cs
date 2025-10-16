using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartMenuFadeIn : MonoBehaviour
{
    [SerializeField]private CanvasGroup _canvasGroup;
    [SerializeField] private float fadeDuration = 1f;
    void Start()
    {
        _canvasGroup.alpha = 0;
        _canvasGroup.DOFade(1, fadeDuration).SetEase(Ease.InOutQuad);
    }
}
