using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Keypad : MonoBehaviour
{
    public GameObject KeyPadObj;

    public Animator safeAni;

    public TMP_InputField CharHolder;
    GameObject Button1;
    GameObject Button2;
    GameObject Button3;
    GameObject Button4;
    GameObject Button5;
    GameObject Button6;
    GameObject Button7;
    GameObject Button8;
    GameObject Button9;
    GameObject Button0;
    GameObject Clearbutton;
    GameObject Enterbutton;

    GameObject Exitbutton;

    public string Num1;
    public string Num2;
    public string Num3;
    public string Num4;

    public bool hasHand = false;

    // Start is called before the first frame update
    void Awake()
    {
        Num1 = Random.Range(0,10).ToString();
        Num2 = Random.Range(0,10).ToString();
        Num3 = Random.Range(0,10).ToString();
        Num4 = Random.Range(0,10).ToString();
        Debug.Log(Num1+Num2+Num3+Num4);
    }

    public void B1()
    {
        if (CharHolder.text.Length <= 3)
        {
            CharHolder.text = CharHolder.text + "1";
        }
       
    }
    public void B2()
    {
        if (CharHolder.text.Length <= 3)
        {
            CharHolder.text = CharHolder.text + "2";

        }
        
    }
    public void B3()
    {
        if (CharHolder.text.Length <= 3)
        {
            CharHolder.text = CharHolder.text + "3";

        }
       
    }
    public void B4()
    {
        if (CharHolder.text.Length <= 3)
        {
            CharHolder.text = CharHolder.text + "4";

        }
        
    }
    public void B5()
    {
        if (CharHolder.text.Length <= 3)
        {
            CharHolder.text = CharHolder.text + "5";
        }
       
    }
    public void B6()
    {
        if (CharHolder.text.Length <= 3)
        {
            CharHolder.text = CharHolder.text + "6";
        }
       
    }
    public void B7()
    {
        if (CharHolder.text.Length <= 3)
        {
            CharHolder.text = CharHolder.text + "7";
        }
       
    }
    public void B8()
    {
        if (CharHolder.text.Length <= 3)
        {
            CharHolder.text = CharHolder.text + "8";
        }
      
    }
    public void B9()
    {
        if (CharHolder.text.Length <= 3)
        {
            CharHolder.text = CharHolder.text + "9";
        }
        
    }
    public void B0()
    {
        if (CharHolder.text.Length <= 3)
        {
            CharHolder.text = CharHolder.text + "0";
        }
        
    }

    public void clearEvent()
    {
        CharHolder.text = null;
    }
    public void enterEvent()
    {
        //if(CharHolder.text =="1234")
        //{
        //    Debug.Log("succes");
        //}
        //else 
        if (CharHolder.text == Num1 + Num2 + Num3 + Num4 && hasHand == true)
        {
            Debug.Log("succes");
            KeyPadObj.SetActive(false);
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
            safeAni.SetBool("Begin", true);
        }
        else
        {
            Debug.Log("failed");
            clearEvent();
        }
    }

    public void ExitButton()
    {
        Debug.Log("there is no exit");
        KeyPadObj.SetActive(false);
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

}
