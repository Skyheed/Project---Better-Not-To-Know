using SUPERCharacter;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hide : MonoBehaviour, IInteractable
{
    public GameObject door1;
    public GameObject door2;
    public GameObject handles;
    public GameObject doors;
    public GameObject playerObject;
    public GameObject playerCam;
    public SUPERCharacterAIO controller;

    public Transform hidePoint;
    public Transform prevPoint;

    public bool hidden = false;

    public GameObject[] doorParts;

    // Start is called before the first frame update
    void Start()
    {
        door1.SetActive(false);
        door2.SetActive(false);
    }
    public void Interact()
    {
        if (!hidden)
        {
            playerObject.transform.position = hidePoint.position;
            playerObject.GetComponent<Rigidbody>().velocity = Vector3.zero;
            playerObject.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
            door1.SetActive(true);
            door2.SetActive(true);
            doors.SetActive(false);
            handles.SetActive(false);
            hidden = true;
            playerObject.transform.rotation = hidePoint.rotation;
            playerCam.transform.rotation = hidePoint.rotation;
            controller.enabled = false;
            for (int i = 0; i < doorParts.Length; i++)
            {
                doorParts[i].SetActive(false);
            }
        }
        else if (hidden)
        {
            playerObject.transform.position = prevPoint.position;
            door1.SetActive(false);
            door2.SetActive(false);
            doors.SetActive(true);
            handles.SetActive(true);
            hidden = false;
            controller.enabled = true;
        }
    }
}
