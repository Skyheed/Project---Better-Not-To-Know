using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EventScriptExtra: MonoBehaviour
{
    public AudioSource sound;
    public AudioClip clip;
    public GameObject dummy;
    public GameObject dummy2;
    public GameObject dummy3;

    public float time = 5;
    public float time2 = 0.5f;

    private bool hasEntered = false;

    // Start is called before the first frame update
    void Start()
    {
        sound.clip = clip;
        hasEntered = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player" && hasEntered == false)
        {
            hasEntered = true;
            StartCoroutine(Event());
            if(dummy2.GetComponent<It_Follows>().activated == true || dummy3.GetComponent<It_Follows>().activated == true)
            {
                dummy.SetActive(true);
            }
        }
    }

    IEnumerator Event()
    {
        yield return new WaitForSeconds(time2);
        sound.Play();
        yield return new WaitForSeconds(time);
        sound.Stop();
        yield return new WaitForSeconds(0.5f);
        Destroy(this.gameObject);
    }

}
