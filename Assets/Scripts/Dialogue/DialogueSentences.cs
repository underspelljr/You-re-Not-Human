using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class DialogueSentences : MonoBehaviour
{
    public Text text;
    public Queue<string> sentences;
    public Queue<float> sentenceSpeed;
    public Queue<float> timeBetweenSentence;
    public Animator Fade;
    public AudioSource keyboardtype;
    public GameObject skipbtn;
    public AudioSource bgmusic;
    public AudioSource Wind;
    public bool HasStarted = false;
    public float spaceTime = 3;
    public float typeSpeed;
    public int characters;
    public int crtrmn;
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
        HasStarted = true;
       sentences.Clear();

        foreach (string sentence in dialogue.sentences)
        {
            sentences.Enqueue(sentence);
        }
        foreach (float flo  in dialogue.sentenceSpeed)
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

        if (sentences.Count == 1)
        {
            bgmusic.loop = true;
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
            yield return new WaitForSeconds(2f);
            FindObjectOfType<movement>().enabled = true;
            bgmusic.Play();
            Fade.SetBool("FadeOut", true);
        }
        HasStarted = false;
    }
    
    IEnumerator Type (string sentence)
    {
        text.text = "";

        foreach (char letter in sentence.ToCharArray())
           {
              keyboardtype.Play(letter);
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