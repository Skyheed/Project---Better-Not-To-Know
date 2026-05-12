using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterStahp : MonoBehaviour
{
    public GameObject field;

    private bool monsterEntered = false;
    // Start is called before the first frame update
    void Start()
    {
        field = this.gameObject;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Monster" && monsterEntered == false)
        {
            other.gameObject.GetComponent<AIMove>().targetFound = false;
            other.gameObject.GetComponent<AIMove>().target = field;
            StartCoroutine(other.gameObject.GetComponent<AIMove>().Stahp());
            monsterEntered = true;
        }
    }
}
