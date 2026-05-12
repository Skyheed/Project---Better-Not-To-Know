using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class Blinkscreen : MonoBehaviour
{

    public Material ScreenON;
    public Material ScreenOFF;
    Renderer rend;
    public bool run;
    public GameObject spotlight;

    // Start is called before the first frame update
    void Start()
    {
        run = true;
        rend = GetComponent<Renderer>();
        rend.enabled = true;
        rend.sharedMaterial = ScreenON;
        spotlight.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        if (run)
        {
            run = false;
            StartCoroutine("ScreenBlink");
        }
    }


    IEnumerator ScreenBlink()
    {
        int Blinks = Random.Range(0, 11);
        
        for (int i = 0; i < Blinks; i++)
        {
            float randomduraction2 = Random.Range(0.0001f, 0.2f);
            yield return new WaitForSeconds(randomduraction2);

            rend.sharedMaterial = ScreenOFF;
            spotlight.SetActive(false);

            float randomduraction = Random.Range(0.0001f, 0.2f);
            yield return new WaitForSeconds(randomduraction);

            rend.sharedMaterial = ScreenON;
            spotlight.SetActive(true);

            float randomduraction1 = Random.Range(0.0001f, 0.2f);
            yield return new WaitForSeconds(randomduraction1);

            rend.sharedMaterial = ScreenOFF;
            spotlight.SetActive(false);

        }
        rend.sharedMaterial = ScreenON;
        spotlight.SetActive(true);
        //run = false;
        float randomduraction3 = Random.Range(5f, 60f);
        yield return new WaitForSeconds(randomduraction3);
        run = true;
    }

}
