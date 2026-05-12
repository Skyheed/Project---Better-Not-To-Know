using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonPress : MonoBehaviour, IInteractable
{
    public GameObject lever1;
    public GameObject lever2;
    public GameObject lever3;
    public GameObject lever4;

    public void Interact()
    {
        lever1.GetComponent<Lever>().flipLev = true;
        lever2.GetComponent<Lever>().flipLev = true;
        lever3.GetComponent<Lever>().flipLev = true;
        lever4.GetComponent<Lever>().flipLev = true;
        lever1.GetComponent<Lever>().Interact();
        lever2.GetComponent<Lever>().Interact();
        lever3.GetComponent<Lever>().Interact();
        lever4.GetComponent<Lever>().Interact();
    }
}
