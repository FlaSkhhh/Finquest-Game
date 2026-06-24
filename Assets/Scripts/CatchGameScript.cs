using DG.Tweening;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CatchGameScript : MonoBehaviour
{
    [SerializeField] GameManager gameManager;

    [SerializeField] Transform basketTransform;
    [SerializeField] Transform[] basketItemsSpots;

    [Tooltip("Make sure buttons are listed as left, middle and right")]
    [SerializeField] Button[] laneButtons;

    [SerializeField] FallingItemScript[] fallingItemsPool;
    [SerializeField] Transform[] spawnPoints;
    [SerializeField] Transform[] despawnPoints;

    [SerializeField] TextMeshProUGUI questionText;

    QuestionDataSO currentData;
    int itemsResolvedThisWave = 0;

    int correctAnswers = 0;
    int incorrectAnswers = 0;
    int totalCorrectAnswers = 0;
    HashSet<int> correctAnswersCaughtIndex = new HashSet<int>();

    bool inputLocked = false;
    int currentLane;        //0 left 1 middle 2 right

    void Start()
    {
        int currentLane = 0;
        foreach(Button butt in laneButtons)
        {
            float targetX = butt.transform.position.x;
            int lane = currentLane;
            butt.onClick.AddListener(() => MoveToLane(targetX, lane));
            currentLane++;
        }
    }

    public void SetUpCatchGame(QuestionDataSO questionData) 
    {
        correctAnswersCaughtIndex.Clear();
        //check if y pos is causing any issues if so keep it fixed at start
        //basketTransform.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, laneButtons[0].transform.position.y + 300f);
        currentLane = 1;
        foreach(Transform child in basketItemsSpots)
        {
            child.GetComponent<Image>().color = new(1,1,1,0);
        }

        correctAnswers = totalCorrectAnswers = incorrectAnswers = 0;
        currentData = questionData;
        //only correct count because we spawn incorrect at same time but only correct matter
        totalCorrectAnswers = questionData.correctItems.Count;
        questionText.text = questionData.questionPrompt;
        questionText.text += "\nCatch only the correct items!";

        StartItemFall();
    }

    void MoveToLane(float targetX, int laneIndex)
    {   if (inputLocked) return;
        if (laneIndex == currentLane) return; //return if pressed same lane button
        currentLane = laneIndex;
        basketTransform.DOMoveX(targetX, 0.15f).SetEase(Ease.OutQuad);

        //bucket stop inertia animation
        float tiltAngle = (targetX > basketTransform.position.x) ? -15f : 15f;
        basketTransform.DORotate(new Vector3(0, 0, tiltAngle), 0.15f)
                       .OnComplete(() => basketTransform.DORotate(Vector3.zero, 0.15f));
    }

    public void MoveToLaneViaDrag(bool left)
    {
        if (left)
        {
            if (currentLane == 0) return;
            laneButtons[currentLane - 1].onClick.Invoke();
        }
        else
        {
            if (currentLane == 2) return;
            laneButtons[currentLane + 1].onClick.Invoke();
        }
    }

    void StartItemFall()
    {
        inputLocked = false;
        basketTransform.DOScale(Vector3.one, 0.2f).SetEase(Ease.OutBack);
        itemsResolvedThisWave = 0;

        int lane1 = Random.Range(0, 3);
        int lane2 = (lane1 + Random.Range(1, 3)) % 3;

        //trick em sometimes with double incorrect spawn
        bool doubleWrong = (Random.Range(0, 100) < 15) && currentData.incorrectItems.Count >= 2;

        QuestionItem itemAData;
        QuestionItem itemBData;
        int itemAIndex;
        int itemBIndex;
        bool isItemACorrect;

        if (doubleWrong)
        {
            itemAIndex = Random.Range(0, currentData.incorrectItems.Count);
            itemBIndex = (itemAIndex + Random.Range(1, currentData.incorrectItems.Count)) % currentData.incorrectItems.Count;
            itemAData = currentData.incorrectItems[itemAIndex];
            itemBData = currentData.incorrectItems[itemBIndex];
            isItemACorrect = false;
        }
        else
        {
            itemAIndex = Random.Range(0, currentData.correctItems.Count);
            while (correctAnswersCaughtIndex.Contains(itemAIndex)) { itemAIndex = (itemAIndex + 1) % currentData.correctItems.Count; }
            itemBIndex = Random.Range(0, currentData.incorrectItems.Count);
            itemAData = currentData.correctItems[itemAIndex];
            itemBData = currentData.incorrectItems[itemBIndex];
            isItemACorrect = true;
        }

        fallingItemsPool[0].SetFallingItem(itemAData.itemImage, itemAData.itemText, itemAIndex, isItemACorrect, lane1, Random.Range(0.8f, 1.6f));
        fallingItemsPool[1].SetFallingItem(itemBData.itemImage, itemBData.itemText, itemBIndex, false, lane2, Random.Range(0.8f, 1.6f));
    }

    public void LockBasket()
    {
        inputLocked = true;

        basketTransform.DOScale(new Vector3(1.05f, 0.9f, 1f), 0.1f);
    }

    public void CatchItem(bool isCorrect, Sprite caughtSprite, int caughtItemIndex, GameObject caughtGO)
    {
        if (isCorrect) correctAnswersCaughtIndex.Add(caughtItemIndex);
        caughtGO.transform.DOScale(Vector3.zero, 0.2f).SetEase(Ease.InBack).OnComplete(() => caughtGO.SetActive(false));

        basketTransform.DOScale(new Vector3(1.2f, 0.9f, 1f), 0.1f).SetLoops(2, LoopType.Yoyo);

        if (isCorrect)
        {
            correctAnswers++;

            AddItemToBasket(caughtSprite);
        }
        else
        {
            incorrectAnswers++;
            basketTransform.DOShakePosition(0.4f, new Vector3(30f, 0, 0), 30, 90);

            Image basketImage = basketTransform.GetComponent<Image>();
            basketImage.color = Color.red;
            basketImage.DOColor(Color.white, 0.4f).SetEase(Ease.InQuad);

        }

        ItemResolved();
    }


    public void ItemDespawn()
    {
        ItemResolved();
    }

    void ItemResolved()
    {
        itemsResolvedThisWave++;
        //for the 2 falling items completing their fall
        if (correctAnswers >= totalCorrectAnswers && itemsResolvedThisWave >= 2)
        {
            gameManager.OnMiniGameComplete(incorrectAnswers < 1);
            return;
        }
        if (itemsResolvedThisWave >= 2 && correctAnswers < totalCorrectAnswers)
        {
            StartItemFall();
        }
    }

    void AddItemToBasket(Sprite caughtSprite)
    {
        RectTransform spot = basketItemsSpots[correctAnswers - 1].GetComponent<RectTransform>();
        Image spotImage = spot.GetComponent<Image>();

        spot.DOKill();

        spotImage.sprite = caughtSprite;
        spotImage.color = Color.white;

        Vector3 targetRestingPosition = spot.localPosition;
        spot.localPosition = targetRestingPosition + new Vector3(0, fallingItemsPool[0].catchDistanceThreshold, 0);
        spot.localScale = Vector3.one * 1.4f;
        spot.localRotation = Quaternion.identity;

        spot.DOLocalMove(targetRestingPosition, 0.35f).SetEase(Ease.OutBack);
        spot.DOScale(Vector3.one, 0.35f).SetEase(Ease.OutBack); // Shrink to 40%
        spot.DORotate(new Vector3(0, 0, Random.Range(-25f, 25f)), 0.35f);
    }

    public Transform[] SpawnPointsGetter()
    {
        return spawnPoints;
    }

    public Transform[] DespawnPointsGetter()
    {
        return despawnPoints;
    }

    public Transform BasketTransformGetter()
    {
        return basketTransform;
    }
}
