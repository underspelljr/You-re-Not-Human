using UnityEngine;

[System.Serializable]
public class Dialogue
{
    public string interactable;
    [TextArea(2,10)]
    public string[] sentences;
    public float[] sentenceSpeed;
    public float[] timeBetweenSentence;
}
