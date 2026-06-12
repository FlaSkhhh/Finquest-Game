using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TapGameScript : MonoBehaviour
{
    [SerializeField] GameManager gameManager;
    
    [SerializeField] Transform[] buttonPositions;
    [SerializeField] GameObject buttonPrefab;

    [SerializeField] TextMeshProUGUI questionText;

    int correctAnswers = 0;
    int incorrectAnswers = 0;
    int totalCorrectAnswers = 0;

    public void SetUpTapGame(QuestionDataSO questionData)
    {
        CleanUpButtons();   //destroy all old buttons

        correctAnswers = 0;
        incorrectAnswers = 0; totalCorrectAnswers = 0;
        totalCorrectAnswers = questionData.correctItems.Count;

        questionText.text = questionData.questionPrompt; 

        List<int> availableIndices = new List<int> { 0, 1, 2, 3, 4, 5 };    //6 fixed manual buttons rn
        ShuffleList(availableIndices);

        int spawnIdx = 0;

        //spwan correct buttons
        for (int i = 0; i < questionData.correctItems.Count; i++)
        {
            if (spawnIdx >= availableIndices.Count) break;  //for future if more buttons are to be added than positions
            SpawnTargetButton(availableIndices[spawnIdx], questionData.correctItems[i].itemImage, true, questionData.correctItems[i].itemText);
            spawnIdx++;
        }
        //spawn incorrect buttons
        for (int i = 0; i < questionData.incorrectItems.Count; i++)
        {
            if (spawnIdx >= availableIndices.Count) break;
            SpawnTargetButton(availableIndices[spawnIdx], questionData.incorrectItems[i].itemImage, false, questionData.incorrectItems[i].itemText);
            spawnIdx++;
        }
    }

    void SpawnTargetButton(int positionIndex, Sprite visualSprite, bool isCorrectItem, string optionText)
    {
        GameObject btnObj = Instantiate(buttonPrefab, buttonPositions[positionIndex]);
        btnObj.transform.localPosition = Vector3.zero; //reset local pos to align with pre selected positions

        if(btnObj.TryGetComponent<Image>(out Image btnImage)) 
        { 
            btnImage.sprite = visualSprite;
        }

        if (!string.IsNullOrWhiteSpace(optionText))
        {
            btnObj.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = optionText;
        }

        Button btn = btnObj.GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.AddListener(() => OnButtonTapped(btn, isCorrectItem));
        }
    }

    void OnButtonTapped(Button clickedButton, bool isCorrectItem)
    {
        clickedButton.interactable = false;

        if (isCorrectItem)
        {
            correctAnswers++;
            clickedButton.image.color = Color.green;    //play pop anim
        }
        else
        {
            incorrectAnswers++;
            clickedButton.image.color = Color.red;
        }

        EvaluateGameState();
    }

    void EvaluateGameState()
    {
        if (correctAnswers >= totalCorrectAnswers)
        {
            bool passed = (incorrectAnswers < 1);

            CleanUpButtons();

            gameManager.OnMiniGameComplete(passed);
        }
    }

    void ShuffleList(List<int> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int rnd = Random.Range(0, i + 1);
            int temp = list[i];
            list[i] = list[rnd];
            list[rnd] = temp;
        }
    }
    void CleanUpButtons()
    {
        foreach (Transform buttonPos in buttonPositions)
        {
            if (buttonPos.childCount > 0)
            {
                Destroy(buttonPos.GetChild(0).gameObject);
            }
        }
    }
}
