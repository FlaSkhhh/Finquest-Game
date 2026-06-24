using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using System.Collections.Generic;

public class DictionaryPopup : MonoBehaviour
{
    [SerializeField] CanvasGroup popupCanvasGroup;
    [SerializeField] Transform dictionaryGO;
    [SerializeField] TextMeshProUGUI dictionaryContentText;
    [SerializeField] ScrollRect dictionaryScrollRect;
    [SerializeField] GameObject infoButton;

    bool isAnimating;
    bool popupOpen;

    void Awake()
    {
        popupCanvasGroup.alpha = 0;
        popupCanvasGroup.gameObject.SetActive(false);
        popupCanvasGroup.blocksRaycasts = false;
        infoButton.GetComponent<Button>().onClick.AddListener(Popup);
    }

    public void BuildDictionary(List<ImpTerms> terms)
    {
        if (terms == null || terms.Count == 0)
        {
            infoButton.SetActive(false);
            return;
        }

        infoButton.SetActive(true);
        dictionaryContentText.text = "";

        foreach (ImpTerms term in terms)
        {
            dictionaryContentText.text += $"<color=#FFD700><b>{term.word.ToUpper()} : </b></color>\n{term.definition}\n\n";
        }
    }

    void Popup()
    {
        if (isAnimating) return;

        if (!popupOpen) OpenPopup(); 
        else ClosePopup();
    }

    void OpenPopup()
    {
        popupOpen = true;
        isAnimating = true;

        popupCanvasGroup.gameObject.SetActive(true);
        popupCanvasGroup.blocksRaycasts = true;

        popupCanvasGroup.alpha = 0f;
        dictionaryGO.localScale = Vector3.zero;
        Time.timeScale = 0f; //stop game monobehaviour 

        //.Setupdates excludes dotween from za warudo
        Sequence open = DOTween.Sequence().SetUpdate(true);
        open.Append(popupCanvasGroup.DOFade(1f, 0.15f));
        open.Append(dictionaryGO.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack));
        open.OnComplete(() => isAnimating = false); 
        dictionaryScrollRect.DOVerticalNormalizedPos(1f, 1f).SetEase(Ease.InOutQuad);
    }

    public void ClosePopup()
    {
        popupOpen = false;
        isAnimating = true;
        popupCanvasGroup.blocksRaycasts = false;

        Sequence close = DOTween.Sequence().SetUpdate(true);

        close.Append(dictionaryGO.DOScale(Vector3.zero, 0.3f).SetEase(Ease.InBack));
        close.Append(popupCanvasGroup.DOFade(0f, 0.15f));
        close.OnComplete(() =>
        {
            popupCanvasGroup.gameObject.SetActive(false);
            Time.timeScale = 1f;
            isAnimating = false;
        });
    }

    public void ForceCloseForNextLevel()
    {
        DOTween.Kill(popupCanvasGroup);
        DOTween.Kill(popupCanvasGroup.transform);

        isAnimating = false;
        infoButton.SetActive(false);
        popupCanvasGroup.gameObject.SetActive(false);
        popupCanvasGroup.alpha = 0;
        popupCanvasGroup.blocksRaycasts = false;

        Time.timeScale = 1f;
    }
}