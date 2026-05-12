using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeverCombination : MonoBehaviour
{
    public GameObject lever1;
    public GameObject lever2;
    public GameObject lever3;
    public GameObject lever4;

    public GameObject doorCube;

    public Material buttonMaterial;

    public bool state1;
    public bool state2;
    public bool state3;
    public bool state4;
    public bool hasSolved = false;


    public void Start()
    {
        buttonMaterial.color = Color.red;
    }

    // Update is called once per frame
    void Update()
    {
        state1 = lever1.GetComponent<Lever>().flipLev;
        state2 = lever2.GetComponent<Lever>().flipLev;
        state3 = lever3.GetComponent<Lever>().flipLev;
        state4 = lever4.GetComponent<Lever>().flipLev;

        if (state1 == false && state2 == true && state3 == true && state4 == false && hasSolved == false)
        {
            StartCoroutine(RitualAccess());
            hasSolved = true;
        }
    }

    public IEnumerator RitualAccess()
    {
        buttonMaterial.color = Color.green;
        doorCube.GetComponent<AudioSource>().Play();
        doorCube.GetComponent<BoxCollider>().enabled = false;
        doorCube.GetComponent<MeshRenderer>().enabled = false;
        yield return new WaitForSeconds(3);
        Destroy(doorCube);
    }
}
