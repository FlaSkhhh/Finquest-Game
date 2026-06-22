using UnityEngine;
using UnityEngine.EventSystems;

public class BasketSwipeHandler : MonoBehaviour, IBeginDragHandler, IDragHandler
{
    //keep the basket GO over the buttons in heirarchy to avoid raycast blocking
    [SerializeField] CatchGameScript catchGameScript;
    [SerializeField] float swipeThreshold = 250f;

    private Vector2 startDragPos;

    public void OnBeginDrag(PointerEventData eventData)
    {
        startDragPos = eventData.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        float dragDistance = eventData.position.x - startDragPos.x;

        if (Mathf.Abs(dragDistance) > swipeThreshold)
        {
            if (dragDistance > 0)
            {
                catchGameScript.MoveToLaneViaDrag(false); 
            }
            else
            {
                catchGameScript.MoveToLaneViaDrag(true); 
            }
            //make new start pos as current pos to continue evaluating input
            startDragPos = eventData.position;
        }
    }
}