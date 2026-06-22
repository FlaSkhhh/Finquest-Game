using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class TapGameButtonScript : MonoBehaviour
{
    public void OnPointerDown(PointerEventData eventData)
    {
        transform.DOScale(Vector3.one * 0.85f, 0.2f);
    }
}
