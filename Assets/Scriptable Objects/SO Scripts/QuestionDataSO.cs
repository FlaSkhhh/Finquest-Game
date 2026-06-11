using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct QuestionItem
{
    public Sprite itemImage;
    public string itemText;
}

[CreateAssetMenu(fileName = "QuestionData", menuName = "Scriptable Objects/QuestionData")]
public class QuestionDataSO : ScriptableObject
{
    [TextArea(2, 3)]
    public string questionPrompt;

    [Header("Category Labels (For Swiper,Sorter)")]
    public string correctCategoryName;      //needed for swipe and sort
    public string incorrectCategoryName;

    [Header("Options Pool")]
    public List<QuestionItem> correctItems;
    public List<QuestionItem> incorrectItems;
}   
