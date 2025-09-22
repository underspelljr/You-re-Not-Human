using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Text_Trigger : MonoBehaviour
{
    public bool canStart = false;
    public Dialogue dialogue;
    public float spaceTime;
    public Text text;
    public GameObject skipbtn;
    public bool textStart;
    public bool textHasStarted=false;
    private void Start()
    {
        spaceTime = FindObjectOfType<Text_Behaviour>().spaceTime;
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && canStart && FindObjectOfType<Text_Behaviour>().canSkip)
        {
            StartCoroutine(sheesh());
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            textStart = true;
        }
        if (Input.GetKeyUp(KeyCode.E))
        {
            textStart = false;
        }
        spaceTime = FindObjectOfType<Text_Behaviour>().spaceTime;
        textHasStarted = FindObjectOfType<Text_Behaviour>().textHasStarted;
    }
    void TriggerDialogue()
    {
        FindObjectOfType<Text_Behaviour>().StartDialogue(dialogue);
        canStart = true;
        FindObjectOfType<movement>().enabled = false;
    }
    IEnumerator sheesh()
    {
        text.text = "";
        FindObjectOfType<Text_Behaviour>().canSkip = false;
        skipbtn.SetActive(false);
        yield return new WaitForSeconds(spaceTime);
        FindObjectOfType<Text_Behaviour>().NextSentence();
        spaceTime = FindObjectOfType<Text_Behaviour>().spaceTime;
    }
    public void OnTriggerStay2D(Collider2D collider2D)
    {
        if (textStart && !textHasStarted)
        {
            TriggerDialogue();
            textHasStarted = true;
            FindObjectOfType<Text_Behaviour>().textHasStarted = true;
        }
    }
}
