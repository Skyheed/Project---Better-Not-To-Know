using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DummyScript : MonoBehaviour
{
    private Plane[] cameraFurstun;
    public Camera cam;
    public Bounds bounds;

    public float DState;
    public bool IsGone = false;
    public float IsGoneCountdown = 0;
    // Start is called before the first frame update
    void Start()
    {
        Camera cam = Camera.main;
     //  bounds = GetComponent<Bounds>();
       

        DState = 0;
    }

    // Update is called once per frame
    void Update()
    { 
        cameraFurstun  = GeometryUtility.CalculateFrustumPlanes(cam);
        if (GeometryUtility.TestPlanesAABB(cameraFurstun, bounds) && DState == 0)
        {
            // make a delay here to change state.

            DState = 1;
            //StartCoroutine(Waiting());
        } 
        else if (!GeometryUtility.TestPlanesAABB(cameraFurstun, bounds) && DState == 1)
        {
            IsGoneCountdown++;
            if(IsGoneCountdown >= 10)
            {
                //DState = 2;
                //gameObject.transform.localScale = new Vector3(0, 0, 0);
                IsGone = true;
                StartCoroutine(Waiting());
            }
            // make a delay here to change state.
            //StartCoroutine(Waiting());
            DState = 0;
        }
        //else
        //{
        //    DState = 0;
        //}


        //if (!GeometryUtility.TestPlanesAABB(cameraFurstun, bounds) && DState == 1 && IsGone == true)
        //{
            
        //    gameObject.transform.localScale = new Vector3(0, 0, 0);
        //}
        ////else 
        ////{
        ////    gameObject.transform.localScale = new Vector3(1, 1, 1);
        ////}
    }

    IEnumerator Waiting()
    {
        Debug.Log("waiting");
        yield return new WaitForSeconds(3);
        Debug.Log("not waiting");
        if ( DState == 0 && IsGone == true)
        {
            Debug.Log("dummy here");
            gameObject.transform.localScale = new Vector3(0, 0, 0);
            Debug.Log("dummy not here");
        }
        //else 
        //{
        //    gameObject.transform.localScale = new Vector3(1, 1, 1);
        //}
    }
}
