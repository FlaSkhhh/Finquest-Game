using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] LevelDataSO[] levelsData; 
    [SerializeField] CanvasGroup tapGameCanvasGroup;
    [SerializeField] CanvasGroup swipeGameCanvasGroup;
    [SerializeField] CanvasGroup sortGameCanvasGroup;

    [SerializeField] TapGameScript tapGame;

    int currentLevelIndex;
    int currentQuestionIndex;
    
    void Start()
    {
        //for testing 
        currentLevelIndex = 0;
        StartActiveLevel();
    }

    //getting level index from flutter app
    public void ReceiveLevelSelectionFromApp(int selectedLevel)
    {
        currentLevelIndex = selectedLevel - 1;

        if (currentLevelIndex < 0 || currentLevelIndex >= levelsData.Length)
        {
            currentLevelIndex = 0;      //def to level 0 if any issue
        }

        StartActiveLevel();
    }

    public void StartActiveLevel()
    {
        currentQuestionIndex = 0;
        PlayNextQuestion();
    }

    void PlayNextQuestion()
    {
        if (currentQuestionIndex >= levelsData[currentLevelIndex].levelQuestions.Count)
        {
            //ReportFinalResultToFlutter(true);
            Debug.Log("LEVEL COMPLETE");
            //for testing
            if (currentLevelIndex < levelsData.Length - 1)
            {
                currentLevelIndex++;
                StartActiveLevel();
            }
            else
            {
                Debug.Log("GAME OVER");
                //if all levels finish
            }
            return;
        }

        var currentQuestion = levelsData[currentLevelIndex].levelQuestions[currentQuestionIndex];

        switch (currentQuestion.gameType)
        {
            case GameType.Tapper:
                ResetAllCanvases();
                ShowCanvasGroup(tapGameCanvasGroup, true);
                tapGame.SetUpTapGame((QuestionDataSO)currentQuestion.questionData);
                break;

            case GameType.Swiper:
                ResetAllCanvases();
                ShowCanvasGroup(swipeGameCanvasGroup, true);
                // swiperController.InitializeSwiperLevel((SwiperQuestionSO)currentQuestion);
                break;

            case GameType.Sorter:
                ResetAllCanvases();
                ShowCanvasGroup(sortGameCanvasGroup, true);
                // sorterController.InitializeSorterLevel((SorterQuestionSO)currentQuestion);
                break;
        }
    }

    public void OnMiniGameComplete(bool passedChallenge)
    {
        if (passedChallenge)
        {
            Debug.Log("QUESTION PASSED");
            currentQuestionIndex++;
            PlayNextQuestion();
        }
        else
        {
            //ReportFinalResultToFlutter(false);
            //for testing
            Debug.Log("QUESTION FAILED");
            currentQuestionIndex++;
            PlayNextQuestion();
        }
    }


    void ResetAllCanvases()
    {
        ShowCanvasGroup(tapGameCanvasGroup, false);
        ShowCanvasGroup(swipeGameCanvasGroup, false);
        ShowCanvasGroup(sortGameCanvasGroup, false);
    }
    private void ShowCanvasGroup(CanvasGroup group, bool show)
    {
        group.alpha = show ? 1f : 0f;
        group.interactable = show;
        group.blocksRaycasts = show;
    }

    void ReportFinalResultToFlutter(bool totalPassed)
    {
        Debug.Log($"Reporting Level {levelsData[currentLevelIndex].levelIndex} complete. Result: {totalPassed}");
#if UNITY_WEBGL && !UNITY_EDITOR
            // Call your JSLib Bridge code here to notify Flutter
#endif
    }
}


public enum GameType
{
    Tapper,
    Swiper,
    Sorter
}

public enum SwipeDirection { Left, Right }