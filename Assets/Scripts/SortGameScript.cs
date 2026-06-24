using DG.Tweening;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SortGameScript : MonoBehaviour
{
    [SerializeField] GameManager gameManager;

    [Header("UI Text")]
    [SerializeField] TextMeshProUGUI leftSideLabel;
    [SerializeField] TextMeshProUGUI rightSideLabel;
    [SerializeField] TextMeshProUGUI questionText;

    [Header("Drop Zones")]
    [SerializeField] RectTransform leftZoneRect;  
    [SerializeField] RectTransform rightZoneRect;
    [SerializeField] Transform leftZoneAnchor;    
    [SerializeField] Transform rightZoneAnchor;

    [Header("Qeuestion Option Items")]
    [SerializeField] Transform[] trayPositions; 
    [SerializeField] GameObject draggableItemPrefab;

    [Header("Submit Button")]
    [SerializeField] CanvasGroup submitButton;   

    private List<DraggableItem> activeItems = new List<DraggableItem>();

    public void SetupSortGame(QuestionDataSO questionData)
    {
        CleanUp();

        questionText.text = questionData.questionPrompt;
        questionText.text += "\nSort the items to the correct zones!";
        rightSideLabel.text = questionData.correctCategoryName;
        leftSideLabel.text = questionData.incorrectCategoryName;
       
        submitButton.alpha = 0;
        submitButton.interactable = false;
        submitButton.blocksRaycasts = false;
        submitButton.transform.localScale = Vector3.zero;
        submitButton.GetComponent<Button>().onClick.AddListener(OnSubmitButtonClicked);

        
        List<QuestionItem> pool = new List<QuestionItem>();
        int totalToSpawn = questionData.correctItems.Count + questionData.incorrectItems.Count;

        List<int> spawnIndices = new List<int>();
        for (int i = 0; i < trayPositions.Length; i++) spawnIndices.Add(i);
        ShuffleList(spawnIndices);

        int index = 0;

       
        foreach (var item in questionData.correctItems)
        {
            SpawnItem(item, true, spawnIndices[index]);
            index++;
        }

        
        foreach (var item in questionData.incorrectItems)
        {
            SpawnItem(item, false, spawnIndices[index]);
            index++;
        }
    }

    void SpawnItem(QuestionItem data, bool isCorrect, int trayIndex)
    {
        GameObject obj = Instantiate(draggableItemPrefab, trayPositions[trayIndex]);
        obj.transform.localPosition = Vector3.zero;

        DraggableItem dragScript = obj.GetComponent<DraggableItem>();
        dragScript.Setup(data.itemImage, isCorrect, this, data.itemText);
        activeItems.Add(dragScript);

        //spawn anim
        Sequence seq = DOTween.Sequence();
        obj.transform.localScale = Vector3.zero;
        float staggerDelay = gameManager.loadingScreenFadeTime + trayIndex * 0.1f;
        seq.Append(obj.transform.DOScale(Vector3.one, 0.6f).SetEase(Ease.OutBack).SetDelay(staggerDelay));

        float randomTilt = Random.Range(-30f, 30f);
        //obj.transform.localRotation = Quaternion.Euler(0, 0, randomTilt);
        obj.transform.DORotate(new(0, 0, randomTilt), 0.6f);

        seq.OnComplete(() => {
            dragScript.StartAnimation();
        });
        
    }

    public int GetDropZoneUnderPointer(Vector2 pointerPos)
    {
        if (RectTransformUtility.RectangleContainsScreenPoint(leftZoneRect, pointerPos)) return 0;
        if (RectTransformUtility.RectangleContainsScreenPoint(rightZoneRect, pointerPos)) return 1;
        return -1;
    }

    public Transform GetZoneAnchor(int zoneID)
    {
        return zoneID == 1 ? rightZoneAnchor : leftZoneAnchor;
    }

    public void CheckSubmitButtonStatus()
    {
        int sortedCount = 0;
        foreach (var item in activeItems)
        {
            if (item.currentZoneID != -1) sortedCount++;
        }

        bool allSorted = (sortedCount == activeItems.Count);

        if (allSorted && !submitButton.interactable)
        {
            submitButton.interactable = true;
            submitButton.blocksRaycasts = true;
            submitButton.DOFade(1f, 0.3f);
            submitButton.transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);
        }
        else if (!allSorted && submitButton.interactable)
        {
            submitButton.interactable = false;
            submitButton.blocksRaycasts = false;
            submitButton.DOFade(0f, 0.2f);
            submitButton.transform.DOScale(Vector3.zero, 0.2f);
        }
    }

    void OnSubmitButtonClicked()
    {
        submitButton.interactable = false;
        int mistakes = 0;

        foreach (var item in activeItems)
        {

            bool belongsInRightZone = item.isCorrectItem;
            bool isInRightZone = (item.currentZoneID == 1);

            if (belongsInRightZone != isInRightZone) mistakes++;
        }

        bool passed = (mistakes <= 1);
        gameManager.OnMiniGameComplete(passed);
    }

    private void CleanUp()
    {
        foreach (var item in activeItems)
        {
            if (item != null) Destroy(item.gameObject);
        }
        activeItems.Clear();
        submitButton.GetComponent<Button>().onClick.RemoveAllListeners();
    }

    private void ShuffleList(List<int> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int rnd = Random.Range(0, i + 1);
            int temp = list[i];
            list[i] = list[rnd];
            list[rnd] = temp;
        }
    }
}
