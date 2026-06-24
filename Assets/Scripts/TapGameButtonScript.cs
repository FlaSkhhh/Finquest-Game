using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class TapGameButtonScript : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public void OnPointerDown(PointerEventData eventData)
    {
        transform.DOKill(true);
        transform.DOScale(Vector3.one * 0.5f, 0.2f).SetUpdate(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        transform.DOKill(true);
        transform.DOScale(Vector3.one, 0.2f).SetUpdate(true);
       
    }
}
