using DG.Tweening;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Levels Input Field")]
    [SerializeField] LevelDataSO[] levelsData;
    [SerializeField] Canvas mainUICanvas;
    [SerializeField] Material bgMat;

    [Header("Imp Words Info")]
    [SerializeField] DictionaryPopup dictionaryPopup;

    [Header("Games Canvases")]
    [SerializeField] CanvasGroup tapGameCanvasGroup;
    [SerializeField] CanvasGroup swipeGameCanvasGroup;
    [SerializeField] CanvasGroup sortGameCanvasGroup;
    [SerializeField] CanvasGroup catchGameCanvasGroup;

    [Header("Games Scripts")]
    [SerializeField] TapGameScript tapGame;
    [SerializeField] SwipeGameScript swipeGame;
    [SerializeField] SortGameScript sortGame;
    [SerializeField] CatchGameScript catchGame;

    [Header("Loading Screen")]
    [SerializeField] CanvasGroup loadingScreen;
    public float loadingScreenFadeTime = 0.5f;
    Sequence loadingTransitionSeq;

    int currentLevelIndex;
    int currentQuestionIndex;

    void Awake()
    {
        Application.targetFrameRate = 60;
        float currentRatio = (float)Screen.width / (float)Screen.height;
        //for wide screen tabs
        if (currentRatio > 0.6f)
        {
            mainUICanvas.GetComponent<CanvasScaler>().matchWidthOrHeight = 1;   //make it match height like with landscape for tabs or werid aspect ratio devices
        }
    }

    void Start()
    {
        //for testing 
        currentLevelIndex = 0;
        //SetLoadingScreen(true);
        StartActiveLevel();
    }

    Vector2 offset;
    float offsetMag;
    void FixedUpdate()
    {
        //bg tiling math
        offsetMag = Mathf.Repeat(Time.time * 0.1f,1);
        //+ve x but -ve y so that bg goes to top left
        offset = new (offsetMag, -offsetMag);
        bgMat.mainTextureOffset = offset;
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
        //now the question is started after loading completion 
        //currentQuestionIndex = 0;
        //PlayNextQuestion();
    }

    void PlayNextQuestion()
    {
        dictionaryPopup.ForceCloseForNextLevel();
        ResetAllCanvases();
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
                if (loadingTransitionSeq != null) loadingTransitionSeq.Kill();
                loadingScreen.alpha = 1.0f;
                loadingScreen.blocksRaycasts = true;
                loadingScreen.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = $"GAME OVER!";
                //if all levels finish
            }
            return;
        }

        var currentQuestion = levelsData[currentLevelIndex].levelQuestions[currentQuestionIndex];
        var currentGameType = SelectGamemode(currentQuestion);
        QuestionDataSO currentQData = (QuestionDataSO)currentQuestion.questionData;
        dictionaryPopup.BuildDictionary(currentQData.impWords);
        switch (currentGameType)
        {
            case GameType.Tapper:
                //ResetAllCanvases();
                ShowCanvasGroup(tapGameCanvasGroup, true);
                tapGame.SetUpTapGame(currentQData);
                break;

            case GameType.Swiper:
                //ResetAllCanvases();
                ShowCanvasGroup(swipeGameCanvasGroup, true);
                swipeGame.SetupSwipeGame(currentQData);
                break;

            case GameType.Sorter:
                //ResetAllCanvases();
                ShowCanvasGroup(sortGameCanvasGroup, true);
                sortGame.SetupSortGame(currentQData);
                break;

            case GameType.Catcher:
                
                ShowCanvasGroup(catchGameCanvasGroup, true);
                catchGame.SetUpCatchGame(currentQData);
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

    void SetLoadingScreen(bool newLevelLoad)
    {
        if (loadingTransitionSeq != null && loadingTransitionSeq.IsActive()) loadingTransitionSeq.Kill(); 
        loadingScreen.blocksRaycasts = true;

        loadingTransitionSeq = DOTween.Sequence();
        if (!newLevelLoad)
        {
            loadingTransitionSeq.Append(loadingScreen.DOFade(1f, 0.3f));
            loadingTransitionSeq.AppendInterval(0.5f);
            loadingTransitionSeq.AppendCallback(() =>
            {
                currentQuestionIndex++;
                PlayNextQuestion();

            });
        }
        else
        {
            loadingScreen.alpha = 1.0f;
            loadingScreen.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = $"LEVEL {currentLevelIndex + 1}";
            loadingTransitionSeq.AppendInterval(1f);
            loadingTransitionSeq.AppendCallback(() =>
            {
                currentQuestionIndex = 0;
                PlayNextQuestion();
            });
        }
        loadingTransitionSeq.Append(loadingScreen.DOFade(0f, loadingScreenFadeTime)).SetEase(Ease.InExpo);

        loadingTransitionSeq.OnComplete(LoadingScreenTransitionComplete);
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

public enum SwipeDirection { Left, Right} 