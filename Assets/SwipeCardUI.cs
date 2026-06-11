using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

// Make sure your Card UI object has a CanvasGroup attached!
[RequireComponent(typeof(CanvasGroup))]
public class SwipeCardUI : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    [Header("Swipe Settings")]
    public float swipeThreshold = 150f;
    public float rotationMultiplier = 0.05f;
    public float snapBackTime = 0.25f;

    private Vector3 startingPosition;
    private Quaternion startingRotation;
    private SwipeGameScript controller;
    private CanvasGroup canvasGroup;

    void Awake()
    {
        startingPosition = transform.localPosition;
        startingRotation = transform.localRotation;
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void Setup(SwipeGameScript mainController)
    {
        controller = mainController;
        ResetCardInstantly();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // Kill any active tweens on this object so it doesn't fight the player's finger
        DOTween.Kill(transform);
    }

    public void OnDrag(PointerEventData eventData)
    {
        // Move card with the pointer
        transform.localPosition += (Vector3)eventData.delta;

        // Apply physical tilt based on X position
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
        // 1. Lock interactions so they can't multi-tap or drag it while flying
        canvasGroup.blocksRaycasts = false;

        float targetX = (direction == SwipeDirection.Right) ? 1200f : -1200f;
        float tiltAngle = (direction == SwipeDirection.Right) ? -20f : 20f;

        // 2. Build the Animation Sequence
        Sequence flingSeq = DOTween.Sequence();

        // ANTICIPATION: Pop out slightly and tilt
        flingSeq.Append(transform.DOScale(new Vector3(1.1f, 1.1f, 1f), 0.15f));
        flingSeq.Join(transform.DORotate(new Vector3(0, 0, tiltAngle), 0.15f));

        // DISTORTION: Squash, stretch, and fire it off screen
        flingSeq.Append(transform.DOScale(new Vector3(0.8f, 1.2f, 1f), 0.15f));
        flingSeq.Join(transform.DOLocalMoveX(targetX, 0.3f).SetEase(Ease.InBack));

        // 3. When the animation completely finishes, tell the controller
        flingSeq.OnComplete(() => {
            controller.OnCardSwiped(direction);
        });
    }

    public void ResetCardInstantly()
    {
        // Wipe all physics and reset transform states for the next card
        DOTween.Kill(transform);
        transform.localPosition = startingPosition;
        transform.localRotation = startingRotation;
        transform.localScale = Vector3.one;

        canvasGroup.blocksRaycasts = true; // Unlock interactions
    }
}