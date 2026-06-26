using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FallingItemScript : MonoBehaviour
{
    [SerializeField] CatchGameScript catchGame;
    [SerializeField] Image itemImage;
    [SerializeField] TextMeshProUGUI itemText;
    [SerializeField] float fallingSpeed = 100f;    

    public float catchDistanceThreshold = 20f;    
    public bool isCorrect;
    int optionIndex;
    int lane;

    bool falling;

    public void SetFallingItem(Sprite sprite, string text, int optionIndex, bool isCorrect, int lane, float staggerTime)
    {
        itemImage.sprite = sprite;
        itemText.text = text;
        this.isCorrect = isCorrect;
        this.optionIndex = optionIndex;
        this.lane = lane;

        itemImage.color = Color.white;
        itemText.alpha = 1f;
        transform.localScale = Vector3.one;

        DOVirtual.DelayedCall(staggerTime, () =>
        {
            StartFall();
        });
    }


    Transform targetDespawn;
    Transform basket;
    void StartFall()
    {
        falling = true;
        transform.position = catchGame.SpawnPointsGetter()[lane].position;
        targetDespawn = catchGame.DespawnPointsGetter()[lane];
        basket = catchGame.BasketTransformGetter();
        gameObject.SetActive(true);
    }

    void Update()
    {
        if (falling)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetDespawn.position, fallingSpeed * Time.deltaTime);

            if (Mathf.Abs(transform.position.y - basket.position.y) < catchDistanceThreshold)
            {
                if (Mathf.Abs(transform.position.x - basket.position.x) < 10f)
                {
                    ItemCaught();
                    return;
                }
            }

            if (transform.position.y <= targetDespawn.position.y + 5f)
            {
                ItemDespawned();
            }
        }   
    }

    void ItemCaught()
    {
        //call from either collider or other method and then give sprite to catchGameScript to add in basket if correct while making this disapper
        catchGame.LockBasket();
        falling = false;
        transform.DOKill();

        transform.DOScale(Vector3.zero, 0.2f).SetEase(Ease.InBack);
        itemImage.DOFade(0, 0.2f);
        itemText.DOFade(0, 0.2f).OnComplete(() =>
        {
            //if(isCorrect) gameObject.SetActive(false);
            // Tell manager we caught it, pass our sprite so it can put a fake one in the basket
            catchGame.CatchItem(isCorrect, itemImage.sprite, optionIndex, this.gameObject);
        });
    }

    void ItemDespawned()
    {
        falling = false; 
        transform.DOKill();
        gameObject.SetActive(false);
        catchGame.ItemDespawn();
    }
}
