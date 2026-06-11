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
    [SerializeField] Transform[] positions;

    [Header("CARD STUFF")]
    [SerializeField] SwipeCardUI swipeCard;
    [SerializeField] Image cardImage;
    [SerializeField] TextMeshProUGUI cardText;


    int correctAnswers = 0;
    int incorrectAnswers = 0;
    int totalCorrectAnswers = 2;

    public void OnCardSwiped(SwipeDirection dir)
    {

    }
}
