using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightSwitch : MonoBehaviour, IInteractable
{    
    public void Interact()
    {
        FindObjectOfType<AudioManager>().Play("Light Switch");
    }
}
