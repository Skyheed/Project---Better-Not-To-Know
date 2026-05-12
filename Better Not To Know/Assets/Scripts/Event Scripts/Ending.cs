using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Ending : MonoBehaviour
{
    public GameObject textOne;
    public GameObject textTwo;
    public GameObject textThree;

    public float time = 6.5f;
    public bool start = false;

    public AudioSource ambience;

    // Start is called before the first frame update
    void Start()
    {
        ambience.Play();
        StartCoroutine(Intro());
    }

    private IEnumerator Intro()
    {
        textOne.SetActive(true);
        yield return new WaitForSeconds(time);
        textOne.GetComponent<Animator>().SetBool("Change", true);
        yield return new WaitForSeconds(1);
        textOne.SetActive(false);
        textTwo.SetActive(true);
        yield return new WaitForSeconds(time);
        textTwo.GetComponent<Animator>().SetBool("Change", true);
        yield return new WaitForSeconds(1);
        textTwo.SetActive(false);
        textThree.SetActive(true);
        yield return new WaitForSeconds(time);
        textThree.GetComponent<Animator>().SetBool("Change", true);
        yield return new WaitForSeconds(1);
        textThree.SetActive(false);
        yield return new WaitForSeconds(time);
        SceneManager.LoadScene("Intro Scene");
    } 
}
