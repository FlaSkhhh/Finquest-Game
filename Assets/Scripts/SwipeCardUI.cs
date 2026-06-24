using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

[RequireComponent(typeof(CanvasGroup))]
public class SwipeCardUI : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    [Header("Swipe Settings")]
    [SerializeField] float rotationMultiplier = 0.05f;
    [SerializeField] float snapBackTime = 0.25f;
    float swipeThreshold;
    
    [SerializeField] SwipeGameScript controller;

    Vector3 startingPosition;
    Quaternion startingRotation;
    CanvasGroup canvasGroup;

    void Awake()
    {
        swipeThreshold = Screen.width / 4f;

        startingPosition = transform.localPosition;
        startingRotation = transform.localRotation;
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        DOTween.Kill(transform);
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.localPosition += new Vector3(eventData.delta.x,0,0);

        float tiltAroundZ = transform.localPosition.x * -rotationMultiplier;
        transform.localRotation = Quaternion.Euler(0, 0, tiltAroundZ);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (transform.localPosition.x > swipeThreshold)
        {
            FlingCard(SwipeDirection.Right);
        }
        else if (transform.localPosition.x < -swipeThreshold)
        {
            FlingCard(SwipeDirection.Left);
        }
        else
        {
            transform.DOLocalMove(startingPosition, snapBackTime).SetEase(Ease.OutBack);
            transform.DOLocalRotate(startingRotation.eulerAngles, snapBackTime).SetEase(Ease.OutBack);
        }
    }

    private void FlingCard(SwipeDirection direction)
    {
        canvasGroup.blocksRaycasts = false;

        float targetX = (direction == SwipeDirection.Right) ? 1200f : -1200f;
        float tiltAngle = (direction == SwipeDirection.Right) ? -20f : 20f;

        Sequence flingSeq = DOTween.Sequence();

        //Pop out effect
        flingSeq.Append(transform.DOScale(new Vector3(1.1f, 1.1f, 1f), 0.15f));
        flingSeq.Join(transform.DORotate(new Vector3(0, 0, tiltAngle), 0.15f));

        //Distortion effect
        flingSeq.Append(transform.DOScale(new Vector3(0.8f, 1.2f, 1f), 0.15f));
        flingSeq.Join(transform.DOLocalMoveX(targetX, 0.3f).SetEase(Ease.InBack));

        flingSeq.OnComplete(() => {
            controller.OnCardSwiped(direction);
        });
    }

    public void ResetCardInstantly()
    {
        DOTween.Kill(transform);

        Vector3 spawnOffset = new Vector3(-18f, -24f, 0f);
        transform.localPosition = startingPosition + spawnOffset;

        transform.localRotation = Quaternion.Euler(0, 0, 7f);
        transform.localScale = Vector3.one;
        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;

        // 2. Animate it flying into the default center position
        Sequence dealSeq = DOTween.Sequence();

        // Slide to center
        dealSeq.Append(transform.DOLocalMove(startingPosition, 0.4f).SetEase(Ease.OutBack));

        // Spin back to 0 rotation
        dealSeq.Join(transform.DOLocalRotate(startingRotation.eulerAngles, 0.4f).SetEase(Ease.OutBack));

        // Fade in quickly during the flight
        dealSeq.Join(canvasGroup.DOFade(1f, 0.25f));

        // Unlock the card for the player ONLY after it perfectly lands
        dealSeq.OnComplete(() => {
            canvasGroup.blocksRaycasts = true;
        });

        /*transform.localPosition = startingPosition;
        transform.localRotation = startingRotation;
        transform.localScale = Vector3.one;*/

        canvasGroup.blocksRaycasts = true;
    }
}