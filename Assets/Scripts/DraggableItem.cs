using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(CanvasGroup))]
public class DraggableItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    Vector3 startingPosition;
    Transform startingParent;
    CanvasGroup canvasGroup;
    SortGameScript controller;

    public TextMeshProUGUI descText;

    public bool isCorrectItem;
    public int currentZoneID = -1; 

    public void Setup(Sprite img, bool isCorrect, SortGameScript script, string desc)
    {
        controller = script;
        isCorrectItem = isCorrect;

        if (img != null) GetComponent<Image>().sprite = img;
        descText.text = desc;

        startingPosition = transform.localPosition;
        startingParent = transform.parent;
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        DOTween.Kill(transform);

        transform.SetAsLastSibling();
        canvasGroup.blocksRaycasts = false;
        if (currentZoneID != -1)
        {
            currentZoneID = -1;
            controller.CheckSubmitButtonStatus();
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;

        int dropZone = controller.GetDropZoneUnderPointer(eventData.position);
        Transform targetAnchor = controller.GetZoneAnchor(dropZone);

        //if drop is in a actual zone and zone has less than 4 items in it (current space limit based on zone size)
        if (dropZone != -1 && targetAnchor.childCount < 4)
        {
            currentZoneID = dropZone;

            transform.SetParent(targetAnchor, true);
            //because this was causing issue with layoutgroup
            //transform.DOLocalMove(Vector3.zero, 0.2f).SetEase(Ease.OutBack);    
            //LayoutRebuilder.ForceRebuildLayoutImmediate(targetAnchor.GetComponent<RectTransform>());
        }
        else
        {
            transform.SetParent(startingParent, true);
            transform.DOLocalMove(startingPosition, 0.3f).SetEase(Ease.OutBack);
        }

        controller.CheckSubmitButtonStatus();
    }
}