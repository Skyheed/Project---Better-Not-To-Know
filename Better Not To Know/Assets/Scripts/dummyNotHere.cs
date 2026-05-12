using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum Dummystate { IsGone, IsHere, IsResetting }
public class dummyNotHere : MonoBehaviour
{
    public float range;
    public float distance;
    public GameObject Player;
    public bool Gone;
   
    public GameObject Dummy;

    public bool LastState;

    public Dummystate State;

    // Start is called before the first frame update
    void Start()
    {
       Dummy.SetActive(true);
       Gone = true;
       State = Dummystate.IsHere;
    }

    // Update is called once per frame
    void Update()
    {
        float distance = Vector3.Distance(this.gameObject.transform.position, Player.transform.position);



        if (Gone)
        {
            Dummy.SetActive(false);
        }
        else
        {
            Dummy.SetActive(true);
        }

        if (State == Dummystate.IsHere)
        {
            if (distance > range)
            {
                Gone = false;
                LastState = true;
                State = Dummystate.IsResetting;
                
            }
        }

        if (State == Dummystate.IsGone)
        {
            if (distance > range)
            {
                Gone = true;
                LastState = false;
                State = Dummystate.IsResetting;
            }
        }

        if (State == Dummystate.IsResetting)
        {

            if (distance < 3 && LastState)
            {
                State = Dummystate.IsGone;
            }
            else 
            if (distance < 3 && !LastState)
            {
                State = Dummystate.IsHere;
            }

        }

















        //    if (distance > range && !Gone && CanAppear)
        //    {
        //        Gone = true;
        //    }
        //    else if
        //        (distance > range && Gone && !CanAppear)
        //    {
        //        Gone = false;
        //    }

        //    //if (distance < range && !Gone && CanAppear)
        //    //{
        //    //    CanAppear = false;
        //    //}
        //    //else if
        //    //    (distance < range && Gone && !CanAppear)
        //    //{
        //    //    CanAppear = true;
        //    //}

        //    //if (distance > range && CanAppear)
        //    //{
        //    //    Gone = !Gone;
        //    //}


        //    if (distance < range)
        //    {
        //        CanAppear = !CanAppear;
        //    }

    }
}
