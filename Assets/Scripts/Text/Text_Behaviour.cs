using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Text_Behaviour : MonoBehaviour
{
    public GameObject TextBox;
    public Text text;
    public Queue<string> sentences;
    public Queue<float> sentenceSpeed;
    public Queue<float> timeBetweenSentence;
    public AudioSource keyboardtype;
    public GameObject skipbtn;
    public bool HasStarted = false;
    public float spaceTime;
    public float typeSpeed;
    public int characters;
    public int crtrmn;
    public bool textHasStarted = false;
    public bool canSkip = false;
    public bool hasEnded = false;
    void Start()
    {
        timeBetweenSentence = new Queue<float>();
        sentences = new Queue<string>();
        sentenceSpeed = new Queue<float>();
    }

    public void StartDialogue(Dialogue dialogue)
    {
        TextBox.SetActive(true);
        HasStarted = true;
        sentences.Clear();

        foreach (string sentence in dialogue.sentences)
        {
            sentences.Enqueue(sentence);
        }
        foreach (float flo in dialogue.sentenceSpeed)
        {
            sentenceSpeed.Enqueue(flo);
        }
        foreach (float flo in dialogue.timeBetweenSentence)
        {
            timeBetweenSentence.Enqueue(flo);
        }
        NextSentence();
    }
    public void NextSentence()
    {
        canSkip = false;

        if (sentences.Count == 0)
        {
            canSkip = true;
            StartCoroutine(StopDialogue());
            FindObjectOfType<movement>().enabled = true;
            return;
        }

        string sentence = sentences.Dequeue();
        text.text = sentence;
        typeSpeed = sentenceSpeed.Dequeue();
        spaceTime = timeBetweenSentence.Dequeue();
        StopAllCoroutines();
        StartCoroutine(Type(sentence));

    }

    IEnumerator StopDialogue()
    {
        if (HasStarted)
        {
            text.text = "";
            TextBox.SetActive(false);
            FindObjectOfType<movement>().enabled = true;
        }
        HasStarted = false;
        FindObjectOfType<Text_Trigger>().canStart = false;
        yield return new WaitForSeconds(1f);
        textHasStarted = false;
    }

    IEnumerator Type(string sentence)
    {
        text.text = "";

        foreach (char letter in sentence.ToCharArray())
        {
            if(letter != ' ')
            {
               keyboardtype.Play(letter);
            }
            text.text += letter;
            crtrmn = sentence.ToCharArray().Length;
            characters = text.text.Length;
            yield return new WaitForSeconds(typeSpeed);
            if (crtrmn == characters)
            {
                skipbtn.SetActive(true);
                canSkip = true;
            }
        }

    }
}
