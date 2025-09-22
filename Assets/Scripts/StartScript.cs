using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartScript : MonoBehaviour
{
    public float transitiontime=2f;
    public bool InTransition = false;
    public Animator transpanel;
    public void Sussy()
    {
        StartCoroutine(StartButton());
    }
    public IEnumerator StartButton()
    {
        if(!InTransition)
        {
            transpanel.SetBool("FadeIn", true);
            InTransition = true;
        }
        yield return new WaitForSeconds(transitiontime);
        InTransition = false;
        transpanel.SetBool("FadeIn", false);
        SceneManager.LoadScene(1);
    }
}
