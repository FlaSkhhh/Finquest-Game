using DG.Tweening;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] LevelDataSO[] levelsData;
    [SerializeField] Canvas mainUICanvas;

    [SerializeField] CanvasGroup tapGameCanvasGroup;
    [SerializeField] CanvasGroup swipeGameCanvasGroup;
    [SerializeField] CanvasGroup sortGameCanvasGroup;
    [SerializeField] CanvasGroup catchGameCanvasGroup;

    [SerializeField] TapGameScript tapGame;
    [SerializeField] SwipeGameScript swipeGame;
    [SerializeField] SortGameScript sortGame;
    [SerializeField] CatchGameScript catchGame;

    [SerializeField] CanvasGroup loadingScreen;

    int currentLevelIndex;
    int currentQuestionIndex;

    void Awake()
    {
        float currentRatio = (float)Screen.width / (float)Screen.height;
        //for wide screen tabs
        if (currentRatio > 0.6f)
        {
            mainUICanvas.GetComponent<CanvasScaler>().matchWidthOrHeight = 1;   //make it match width like with landscape for tabs or werid aspect ratio devices
        }
    }

    void Start()
    {
        //for testing 
        currentLevelIndex = 0;
        //SetLoadingScreen(true);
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
        //SetLoadingScreen(true);
        StartActiveLevel();
    }

    public void StartActiveLevel()
    {
        SetLoadingScreen(true);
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
                DOTween.Kill(loadingScreen.transform);
                loadingScreen.alpha = 1.0f;
                loadingScreen.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = $"GAME OVER!";
                //if all levels finish
            }
            return;
        }

        var currentQuestion = levelsData[currentLevelIndex].levelQuestions[currentQuestionIndex];
        var currentGameType = SelectGamemode(currentQuestion);
        switch (currentGameType)
        {
            case GameType.Tapper:
                ResetAllCanvases();
                ShowCanvasGroup(tapGameCanvasGroup, true);
                tapGame.SetUpTapGame((QuestionDataSO)currentQuestion.questionData);
                break;

            case GameType.Swiper:
                ResetAllCanvases();
                ShowCanvasGroup(swipeGameCanvasGroup, true);
                swipeGame.SetupSwipeGame((QuestionDataSO)currentQuestion.questionData);
                break;

            case GameType.Sorter:
                ResetAllCanvases();
                ShowCanvasGroup(sortGameCanvasGroup, true);
                sortGame.SetupSortGame((QuestionDataSO)currentQuestion.questionData);
                break;

            case GameType.Catcher:
                ResetAllCanvases();
                ShowCanvasGroup(catchGameCanvasGroup, true);
                catchGame.SetUpCatchGame((QuestionDataSO)currentQuestion.questionData);
                break;
        }
    }

    GameType SelectGamemode(QuestionSlot currentQuestion)
    {
        List<GameType> compatibleGameTypes = new();
        if (currentQuestion.gameType.HasFlag(GameType.Tapper)) compatibleGameTypes.Add(GameType.Tapper);
        if (currentQuestion.gameType.HasFlag(GameType.Swiper)) compatibleGameTypes.Add(GameType.Swiper);
        if (currentQuestion.gameType.HasFlag(GameType.Sorter)) compatibleGameTypes.Add(GameType.Sorter);
        if (currentQuestion.gameType.HasFlag(GameType.Catcher)) compatibleGameTypes.Add(GameType.Catcher);
        
        if(compatibleGameTypes.Count < 1)
        {
            Debug.LogError($"NO GAME MODES SELECTED FOR A QUESTION IN LEVEL {currentLevelIndex}");
            return GameType.Tapper;
        }
        GameType random = compatibleGameTypes[Random.Range(0, compatibleGameTypes.Count)];
        return random;
    }

    public void OnMiniGameComplete(bool passedChallenge)
    {
        SetLoadingScreen(false);
        if (passedChallenge)
        {
            Debug.Log("QUESTION PASSED");
            /*currentQuestionIndex++;
            PlayNextQuestion();*/
        }
        else
        {
            //ReportFinalResultToFlutter(false);
            //for testing
            Debug.Log("QUESTION FAILED");
            /*currentQuestionIndex++;
            PlayNextQuestion();*/
        }
    }

    void SetLoadingScreen(bool levelLoad)
    {
        loadingScreen.blocksRaycasts = true;

        Sequence transitionSeq = DOTween.Sequence();
        if (!levelLoad)
        {
            transitionSeq.Append(loadingScreen.DOFade(1f, 0.3f));
            transitionSeq.AppendInterval(1f);
            transitionSeq.AppendCallback(() =>
            {
                currentQuestionIndex++;
                PlayNextQuestion();

            });

            transitionSeq.AppendInterval(0.2f);
        }
        else
        {

            loadingScreen.alpha = 1.0f;
            loadingScreen.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = $"LEVEL {currentLevelIndex + 1}";
            transitionSeq.AppendInterval(0.5f);
        }
        transitionSeq.Append(loadingScreen.DOFade(0f, 0.3f));
        
        transitionSeq.OnComplete(LoadingScreenTransitionComplete);
    }

    void LoadingScreenTransitionComplete()
    {
        loadingScreen.blocksRaycasts = false;
        if (loadingScreen.transform.GetChild(0).gameObject.activeInHierarchy) loadingScreen.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "";
    }

    void ResetAllCanvases()
    {
        ShowCanvasGroup(tapGameCanvasGroup, false);
        ShowCanvasGroup(swipeGameCanvasGroup, false);
        ShowCanvasGroup(sortGameCanvasGroup, false);
        ShowCanvasGroup(catchGameCanvasGroup, false);
    }
    void ShowCanvasGroup(CanvasGroup group, bool show)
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

[System.Flags]
public enum GameType
{
    None = 0,   //for checkbox list of compatible gametypes for a ques
    Tapper = 1 << 0, // 1
    Swiper = 1 << 1, // 2
    Sorter = 1 << 2,  // 4
    Catcher = 1 << 3  // 4
}

public enum SwipeDirection { Left, Right }