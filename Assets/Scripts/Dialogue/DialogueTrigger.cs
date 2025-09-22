using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DialogueTrigger : MonoBehaviour
{
    public bool canStart = false;
    public Dialogue dialogue;
    public float spaceTime;
    public Text text;
    public GameObject skipbtn;
    private void Start()
    {
        spaceTime = FindObjectOfType<DialogueSentences>().spaceTime;
        FindObjectOfType<movement>().enabled = false;
        StartCoroutine(TriggerDialogue());
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && canStart && FindObjectOfType<DialogueSentences>().canSkip)
        {
            StartCoroutine(sheesh());
        }
    }
    IEnumerator TriggerDialogue()
    {
        yield return new WaitForSeconds(2f);
        FindObjectOfType<DialogueSentences>().StartDialogue(dialogue);
        canStart = true;
    }
    IEnumerator sheesh()
    {
        text.text = "";
        FindObjectOfType<DialogueSentences>().canSkip = false;
        skipbtn.SetActive(false);
        yield return new WaitForSeconds(spaceTime);
        FindObjectOfType<DialogueSentences>().NextSentence();
        spaceTime = FindObjectOfType<DialogueSentences>().spaceTime;
    }
}
