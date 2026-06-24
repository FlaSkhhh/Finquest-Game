using DG.Tweening;
using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SwipeGameScript : MonoBehaviour
{
    [SerializeField] GameManager gameManager;

    [Header("UI TEXTS")]
    [SerializeField] TextMeshProUGUI leftSideLabel;
    [SerializeField] TextMeshProUGUI rightSideLabel;
    [SerializeField] TextMeshProUGUI questionText;

    [Header("CARD BG")]
    [SerializeField] Image cardStackBG;
    [SerializeField] Sprite thinkStackSprite;
    [SerializeField] Sprite thiccStackSprite;

    [Header("FEEDBACK ICONS")]
    [SerializeField] CanvasGroup correctTick;
    [SerializeField] CanvasGroup incorrectCross;
    [SerializeField] Transform[] feedbackPositions;

    [Header("CARD STUFF")]
    [SerializeField] SwipeCardUI swipeCard;
    [SerializeField] Image cardImage;
    [SerializeField] TextMeshProUGUI cardText;

    struct CardData
    {
        public QuestionItem itemData;
        public SwipeDirection requiredSwipe;
    }

    List<CardData> activeDeck = new List<CardData>();
    int currentCardIndex;

    int incorrectAnswers = 0;

    public void SetupSwipeGame(QuestionDataSO questionData)
    {
        incorrectAnswers = currentCardIndex = 0;
        activeDeck.Clear();

        questionText.text = questionData.questionPrompt;
        questionText.text += "\nSwipe the card in the correct direction!";
        rightSideLabel.text = questionData.correctCategoryName;
        leftSideLabel.text = questionData.incorrectCategoryName;

        foreach(var question in questionData.correctItems)
        {
            activeDeck.Add(new CardData { itemData = question, requiredSwipe = SwipeDirection.Right });
        }
        foreach(var question in questionData.incorrectItems)
        {
            activeDeck.Add(new CardData { itemData = question, requiredSwipe = SwipeDirection.Left });
        }

        ShuffleList(activeDeck);

        correctTick.alpha = 0;
        incorrectCross.alpha = 0;

        swipeCard.ResetCardInstantly();
        LoadNextCard();
    }

    void LoadNextCard()
    {
        UpdateStackVisuals();

        if (currentCardIndex >= activeDeck.Count)
        {
            EvaluateFinalScore();
            return;
        }

        CardData currentCard = activeDeck[currentCardIndex];

        if (currentCard.itemData.itemImage != null)
        {
            cardImage.color = Color.white;
            cardImage.sprite = currentCard.itemData.itemImage;
        }
        else cardImage.color = Color.clear;

        cardText.text = currentCard.itemData.itemText;
        swipeCard.ResetCardInstantly();
    }

    public void OnCardSwiped(SwipeDirection dir)
    {
        CardData currentCard = activeDeck[currentCardIndex];
        bool isCorrect = (dir == currentCard.requiredSwipe);

        if (!isCorrect) incorrectAnswers++;

        CanvasGroup iconToAnimate = isCorrect ? correctTick : incorrectCross;
        if(dir == SwipeDirection.Right)
        {
            if (isCorrect) { correctTick.transform.SetParent(feedbackPositions[1], false); correctTick.transform.localPosition = Vector3.zero; }
            else { incorrectCross.transform.SetParent(feedbackPositions[1], false); incorrectCross.transform.localPosition = Vector3.zero; }
        }
        else
        {
            if (isCorrect) { correctTick.transform.SetParent(feedbackPositions[0], false); correctTick.transform.localPosition = Vector3.zero; }
            else { incorrectCross.transform.SetParent(feedbackPositions[0], false); incorrectCross.transform.localPosition = Vector3.zero; }
        }
        PlayFeedbackAnimation(iconToAnimate);

        currentCardIndex++;
        LoadNextCard();
    }

    void PlayFeedbackAnimation(CanvasGroup iconGroup)
    {
        iconGroup.alpha = 1f;
        iconGroup.transform.localScale = Vector3.one * 0.5f;

        Sequence iconSeq = DOTween.Sequence();
        iconSeq.Append(iconGroup.transform.DOScale(Vector3.one, 0.2f).SetEase(Ease.OutBack));
        iconSeq.AppendInterval(0.3f);
        iconSeq.Append(iconGroup.DOFade(0f, 0.2f));
    }

    void UpdateStackVisuals()
    {
        int cardsRemaining = activeDeck.Count - currentCardIndex;

        if (cardsRemaining > 3)
        {
            cardStackBG.gameObject.SetActive(true);
            cardStackBG.color = Color.white;
            cardStackBG.sprite = thiccStackSprite;
        }
        else if (cardsRemaining >= 2)
        {
            cardStackBG.gameObject.SetActive(true);
            cardStackBG.color = Color.white;
            cardStackBG.sprite = thinkStackSprite;
        }
        else
        {
            cardStackBG.color = Color.clear;
            cardStackBG.gameObject.SetActive(false);
        }
    }

    void EvaluateFinalScore()
    {
        bool passed = incorrectAnswers < 1;
        gameManager.OnMiniGameComplete(passed);
    }

    void ShuffleList(List<CardData> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int rnd = Random.Range(0, i + 1);
            var temp = list[i];
            list[i] = list[rnd];
            list[rnd] = temp;
        }
    }
}
