using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class It_Follows : MonoBehaviour
{
    public GameObject dummy;
    public Animator ani;
    public AudioSource sound;
    public AudioClip clip; 
    public float time = 1f;

    public bool activated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            StartCoroutine("DummyEvent");
            StartCoroutine(FadeAudioSource.StartFade(sound, 2f, 0f));
        }
    }

    IEnumerator DummyEvent()
    {
        this.gameObject.GetComponent<BoxCollider>().enabled = false;
        sound.clip = clip;
        sound.volume = 0.5f;
        ani.SetBool("Looked at", true);
        sound.Play();
        activated = true;
        yield return new WaitForSeconds(time);
        dummy.SetActive(false);
        yield return new WaitForSeconds(2.5f);
        this.gameObject.SetActive(false);
    }

}
