using SUPERCharacter;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HideStage2 : MonoBehaviour, IInteractable
{
    public GameObject playerObject;
    public GameObject playerCam;
    public SUPERCharacterAIO controller;

    public GameObject target;
    public GameObject hide;

    public bool hidden = false;

    // Start is called before the first frame update
    void Start()
    {
        target = transform.GetChild(0).gameObject;
        hide = transform.GetChild(1).gameObject;
        
    }
    public void Interact()
    {
        if (!hidden)
        {
            playerObject.transform.position = hide.transform.position;
            playerObject.GetComponent<Rigidbody>().velocity = Vector3.zero;
            playerObject.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
            hidden = true;
            controller.hiding = true;
            playerObject.transform.LookAt(target.transform); 
            playerCam.transform.LookAt(target.transform);  
            controller.enabled = false;
        }
        else if (hidden)
        {
            playerObject.transform.position = target.transform.position;
            hidden = false;
            controller.hiding = false;
            controller.enabled = true;
        }
    }
}
