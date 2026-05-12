using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Introduction : MonoBehaviour
{
    public GameObject startText;
    public GameObject skipText;
    public GameObject textOne;
    public GameObject textTwo;
    public GameObject textThree;
    public GameObject textFour;
    public GameObject textFive;

    public float time = 6.5f;
    public bool start = false;

    public AudioSource ambience;

    // Start is called before the first frame update
    void Start()
    {
        ambience.Play();
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (start == false)
            {
                start = true;
                StartCoroutine(Intro());
            }
            else if (start == true)
            {
                SceneManager.LoadScene("tutorialscene");
            }
        }
    }

    private IEnumerator Intro()
    {
        startText.SetActive(false);
        textOne.SetActive(true);
        skipText.SetActive(true);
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
        textFour.SetActive(true);
        yield return new WaitForSeconds(time);
        textFour.GetComponent<Animator>().SetBool("Change", true);
        yield return new WaitForSeconds(1);
        textFour.SetActive(false);
        textFive.SetActive(true);
        StartCoroutine(FadeAudioSource.StartFade(ambience, time + 1f, 0f));
        yield return new WaitForSeconds(time);
        textFive.GetComponent<Animator>().SetBool("Change", true);
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene("tutorialscene");
    } 
}
