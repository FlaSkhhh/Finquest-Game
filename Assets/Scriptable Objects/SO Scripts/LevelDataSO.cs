using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct QuestionSlot
{
    public GameType gameType;        
    public ScriptableObject questionData; 
}

[CreateAssetMenu(fileName = "LevelData", menuName = "Scriptable Objects/LevelData")]
public class LevelDataSO : ScriptableObject
{
    public int levelIndex;

    [Header("This level's question lineup")]
    [Tooltip("Add question type and question SO here")]
    public List<QuestionSlot> levelQuestions;
}
