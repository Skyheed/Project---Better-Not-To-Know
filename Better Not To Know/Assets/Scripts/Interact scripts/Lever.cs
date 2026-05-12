using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lever : MonoBehaviour, IInteractable
{
    public GameObject lever;

    public bool flipLev = false;

    public void Interact()
    {
        if (!flipLev)    
        {
            lever.transform.rotation = Quaternion.Euler(0.0f, -90.0f, 180.0f);
            FindObjectOfType<AudioManager>().Play("LeverDown");
            flipLev = true;
        }
        else if (flipLev)
        {
            lever.transform.rotation = Quaternion.Euler(0.0f, -90.0f, 0.0f);
            FindObjectOfType<AudioManager>().Play("LeverUp");
            flipLev = false;
        }
    }
}
