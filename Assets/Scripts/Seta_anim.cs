using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Seta_anim : MonoBehaviour
{
    public Image btn;
    public int switchBtn = 0;

    public Sprite sprite0;
    public Sprite sprite1;
    public Sprite sprite2;
    public Sprite sprite3;
    public Sprite sprite4;
    public Sprite sprite5;
    public Sprite sprite6;
    public Sprite sprite7;
    public Sprite sprite8;
    public Sprite sprite9;
    public Sprite sprite10;
    public Sprite sprite11;
    public Sprite sprite12;
    public Sprite sprite13;
    public void OnEnable()
    {
        btn.sprite = sprite0;
        switchBtn = 0;
        InvokeRepeating("spriteChange", 0, 0.099f);                                
    }
    public void OnDisable()
    {
        CancelInvoke();
    }

    public void spriteChange()
    {
       switch(switchBtn)
        {
            case 0: btn.sprite=sprite1;
                    switchBtn = 1;
                break;
            case 1: btn.sprite=sprite2;
                    switchBtn = 2;
                break;
            case 2:
                btn.sprite = sprite3;
                switchBtn = 3;
                break;
            case 3:
                btn.sprite = sprite4;
                switchBtn = 4;
                break;
            case 4:
                btn.sprite = sprite5;
                switchBtn = 5;
                break;
            case 5:
                btn.sprite = sprite6;
                switchBtn = 6;
                break;
            case 6:
                btn.sprite = sprite7;
                switchBtn = 7;
                break;
            case 7:
                btn.sprite = sprite8;
                switchBtn = 8;
                break;
            case 8:
                btn.sprite = sprite9;
                switchBtn = 9;
                break;
            case 9:
                btn.sprite = sprite10;
                switchBtn = 10;
                break;
            case 10:
                btn.sprite = sprite11;
                switchBtn = 11;
                break;
            case 11:
                btn.sprite = sprite12;
                switchBtn = 12;
                break;
            case 12:
                btn.sprite = sprite13;
                switchBtn = 1;
                break;
}
    }
}
