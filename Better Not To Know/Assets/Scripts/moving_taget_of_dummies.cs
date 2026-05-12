using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class moving_taget_of_dummies : MonoBehaviour
{
    public GameObject armtaget;
    public GameObject armtaget1;
    public GameObject Player;


    public float range;
    public float distance;

    public bool moved;
    // Start is called before the first frame update
    void Start()
    {
        armtaget.transform.position = armtaget1.transform.position;
        moved = false;
    }

    // Update is called once per frame
    void Update()
    {
        float distance = Vector3.Distance(this.gameObject.transform.position, Player.transform.position);
        if (distance <= range && moved == false)
        {
            StartCoroutine("armmoved");
        }
        else if (distance >= range && !moved)
        {
            armtaget.transform.position = armtaget1.transform.position;
        }
      
    }

    IEnumerator armmoved()
    {
        armtaget.transform.position = Vector3.Lerp(armtaget.transform.position, Player.transform.position, Time.deltaTime * 10f);
        yield return new WaitForSeconds(1);

        moved = true;


        yield return null;
    }
}
