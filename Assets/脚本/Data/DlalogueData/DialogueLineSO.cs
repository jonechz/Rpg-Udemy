using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "RPG Setup/ Dialogue Data/New Line Data", fileName = " Line -")]
public class DialogueLineSO : ScriptableObject
{
    [Header("Dialogue info")]
    public string dialogueGroupNmae;
    public DialogueSpeakerSO speaker;

    [Header("Text options")]
    [TextArea] public string[] textLine;

    [Header("Dialogue Action")]
    [TextArea] public string actionLine;
    public DialogueActionType actionType;
    public DialogueLineSO[] choiceLines;

    public string GetFirstLine() => textLine[0];
    public string GetRandomLine()
    {
        return textLine[Random.Range(0, textLine.Length)];
    }
}
