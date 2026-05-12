using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Flashlight : MonoBehaviour
{
    [SerializeField] GameObject MobilFlashLight;
    private bool FlashlightActive = false;
    private bool keyAble = true;

    private bool Faulty = false;
    //private bool BlinksRunning = false;
    // Start is called before the first frame update
    void Start()
    {
        MobilFlashLight.gameObject.SetActive(false);
        keyAble = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F) && keyAble == true)
        {
            int randomNumber = Random.Range(0,11);

            
                if (FlashlightActive == false)
                {
                    MobilFlashLight.gameObject.SetActive(true);
                    FlashlightActive = true;

                  

                }
                else
                {
                    MobilFlashLight.gameObject.SetActive(false);
                    FlashlightActive = false;

                }
            
           
                //Debug.Log("flash light is blinking");
                //StartCoroutine("FlashBlink");
            
        }

        if (Faulty == false && FlashlightActive == true)
        {
            Faulty = true;
            StartCoroutine("FaultyBlinks");
        }


        //if (FlashlightActive == true && BlinksRunning == false)
        //{

        //    int randomNumberOff = Random.Range(0, 200);
        //    if (randomNumberOff <= 1)
        //    {
        //        BlinksRunning = true;
        //        keyAble = false;
        //        StartCoroutine("Flashout");
        //    }

        //}
    }

    private IEnumerator FlashBlink()
    {
        if (FlashlightActive == false)
        {
           
           int Blinks =  Random.Range(0,6); 
           Debug.Log("on" + Blinks);
            for (int i = 0; i < Blinks; i++)
            {

                MobilFlashLight.gameObject.SetActive(true);
                FlashlightActive = true;

                float randomduraction = Random.Range(0.0001f, 0.5f);

                yield return new WaitForSeconds(randomduraction);
                MobilFlashLight.gameObject.SetActive(false);
                FlashlightActive = false;

                float randomduraction1 = Random.Range(0.0001f, 0.5f);
                yield return new WaitForSeconds(randomduraction1);
            }
            MobilFlashLight.gameObject.SetActive(true);
            FlashlightActive = true;


        }
        else
        {
            int Blinks = Random.Range(0, 6);
            Debug.Log("off " + Blinks );
            for (int i = 0; i < Blinks; i++)
            {

                MobilFlashLight.gameObject.SetActive(false);
                FlashlightActive = false;

                float randomduraction = Random.Range(0.0001f, 0.5f);

                yield return new WaitForSeconds(randomduraction);
                MobilFlashLight.gameObject.SetActive(true);
                FlashlightActive = true;

                float randomduraction1 = Random.Range(0.0001f, 0.5f);
                yield return new WaitForSeconds(randomduraction1);
            }
            MobilFlashLight.gameObject.SetActive(false);
            FlashlightActive = false;
       
        }
        yield return null;
    }

    private IEnumerator Flashout()
    {
        int Blinks = Random.Range(0, 6);
        Debug.Log("off " + Blinks);
        for (int i = 0; i < Blinks; i++)
        {

            MobilFlashLight.gameObject.SetActive(false);
            FlashlightActive = false;

            float randomduraction = Random.Range(0.0001f, 0.5f);

            yield return new WaitForSeconds(randomduraction);
            MobilFlashLight.gameObject.SetActive(true);
            FlashlightActive = true;

            float randomduraction1 = Random.Range(0.0001f, 0.5f);
            yield return new WaitForSeconds(randomduraction1);
        }
        MobilFlashLight.gameObject.SetActive(false);
        FlashlightActive = false;

        int WaitTime = Random.Range(0, 10);
        yield return new WaitForSeconds(WaitTime);
        //BlinksRunning = false;
        keyAble = true; 
        yield return null;
    }

    IEnumerator FaultyBlinks() {

        int Fault = Random.Range(30, 60);
        yield return new WaitForSeconds(Fault);

        if (FlashlightActive == true)
        {
            int Blinks = Random.Range(0, 6);
            for (int i = 0; i < Blinks; i++)
            {

                MobilFlashLight.gameObject.SetActive(true);
                FlashlightActive = true;

                float randomduraction = Random.Range(0.0001f, 0.3f);

                yield return new WaitForSeconds(randomduraction);
                MobilFlashLight.gameObject.SetActive(false);
                FlashlightActive = false;

                float randomduraction1 = Random.Range(0.0001f, 0.3f);
                yield return new WaitForSeconds(randomduraction1);
            }
            MobilFlashLight.gameObject.SetActive(true);
            FlashlightActive = true;
            Faulty = false;
        }
        else if (FlashlightActive == false)
        {
            MobilFlashLight.gameObject.SetActive(false);
            FlashlightActive = false;
            Faulty = false;
        }

        yield return null;
    }
}
