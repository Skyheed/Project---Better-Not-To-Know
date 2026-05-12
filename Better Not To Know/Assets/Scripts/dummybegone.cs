using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class dummybegone : MonoBehaviour
{
    public GameObject dummy;
    public DoorNew door;
    public Animator doorAnim;

    public GameObject dummyFollow;
    public GameObject dummyFollowCubicles;

    // Start is called before the first frame update
    void Start()
    {
        dummyFollow.SetActive(false);
        dummyFollowCubicles.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("enter1");


        if (other.gameObject.tag == "Player")
        {
            dummy.transform.localScale = new Vector3(0, 0, 0);
            StartCoroutine(PlayEvent());
            dummyFollow.SetActive(true);
            dummyFollowCubicles.SetActive(true);
        }
    }

    IEnumerator PlayEvent()
    {
        FindObjectOfType<AudioManager>().Play("Steps");
        yield return new WaitForSeconds(1.0f);
        doorAnim.SetBool("open", false);
        door.open = false;
        door.canOpen = true;
        FindObjectOfType<AudioManager>().Play("Close");
        yield return new WaitForSeconds (0.5f);
        this.gameObject.SetActive(false);
    }
}
