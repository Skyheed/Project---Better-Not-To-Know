using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightOut : MonoBehaviour
{
    public GameObject TubeON;
    public GameObject TubeOff;
    public GameObject LightTrigger;
    private bool LightsOn = true;
    public bool BlackOut = false;
    LightTriggerScript LTrigger;

    // Start is called before the first frame update
    void Start()
    {
        LightsOn = true;
        TubeON.SetActive(true);
        TubeOff.SetActive(false);
        GameObject LightTrigger = GameObject.FindGameObjectWithTag("LTTag");
        LTrigger = LightTrigger.GetComponent<LightTriggerScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if ( LTrigger.TriggerLight == true )
        {
            if(LightsOn == true)
            {
                StartCoroutine(Blinks());
                //TubeON.SetActive(false);
                //TubeOff.SetActive(true);
                //LightsOn = false;
            }
            //else
            //{
            //    TubeON.SetActive(true);
            //    TubeOff.SetActive(false);
            //    LightsOn = true;
            //}
        }
    }

    private IEnumerator Blinks()
    {
        yield return new WaitForSeconds(0.1f);
        TubeON.SetActive(false);
        TubeOff.SetActive(true);

        yield return new WaitForSeconds(0.1f);
        TubeON.SetActive(true);
        TubeOff.SetActive(false);

        yield return new WaitForSeconds(0.1f);
        TubeON.SetActive(false);
        TubeOff.SetActive(true);

        LightsOn = false;



        yield return null;
    }
}
