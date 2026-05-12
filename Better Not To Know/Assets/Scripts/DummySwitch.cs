using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DummySwitch : MonoBehaviour
{
    public GameObject dummy1;
    public GameObject dummy2;

    private void OnTriggerEnter(Collider other)
    {
        if(dummy1.activeSelf == true)
        {
            dummy1.SetActive(false);
            dummy2.SetActive(true);
        }
        else if (dummy2.activeSelf == true)
        {
            dummy2.SetActive(false);
            dummy1.SetActive(true);
        }
    }
}
