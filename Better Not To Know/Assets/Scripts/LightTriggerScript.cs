using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightTriggerScript : MonoBehaviour
{
    public bool TriggerLight = false;

    public GameObject NormalDummies;
    public GameObject SpookyDummies;
    public GameObject lightSwitch;

    void Start()
    {
        NormalDummies.SetActive(true);
        SpookyDummies.SetActive(false);
        lightSwitch.SetActive(false);
    }

    void Update()
    {
        
    }
   
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            TriggerLight = true;
            NormalDummies.SetActive(false);
            SpookyDummies.SetActive(true);
            lightSwitch.SetActive(true);
            Destroy(gameObject);
        }
    }
}
