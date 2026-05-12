using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StopDummy : MonoBehaviour
{
     public float PrevSpeed;
     public  Animator ani;
     
     private Plane[] cameraFurstun;
     public Camera cam;
     public Bounds bounds;

    public bool test = false;

    public float DState;
    // Start is called before the first frame update
    void Start()
    {
        var ani = GetComponent<Animator>();
        PrevSpeed = ani.speed;
        ani.SetBool("Looked at", false);
    }

    // Update is called once per frame
    void Update()
    {
        //ani.SetBool("Looked at", test);












        cameraFurstun = GeometryUtility.CalculateFrustumPlanes(cam);
        if (GeometryUtility.TestPlanesAABB(cameraFurstun, bounds))
        {
            Debug.Log("ani stopping");
            //var animator = GetComponent<Animator>();
            //PrevSpeed = ani.speed;
            //this.ani.speed = 0;
            //DState = 0;
            ani.SetBool("Looked at", true);
        }
        else /*if (!GeometryUtility.TestPlanesAABB(cameraFurstun, bounds))*/
        {
            //var animator = GetComponent<Animator>();
            //this.ani.speed = PrevSpeed;
            Debug.Log("ani running");
            //DState = 1;
            ani.SetBool("Looked at", false);
        }

        //if (DState == 0)
        //{
        //    Debug.Log("ani stopping");
        //    //var animator = GetComponent<Animator>();
        //    //PrevSpeed = ani.speed;
        //    //ani.speed = 0;
        //    ani.SetBool("Looked at", true);
        //}
        //else if (DState == 1)
        //{ 
        //    Debug.Log("ani running");
        //    //var animator = GetComponent<Animator>();
        //    //ani.speed = PrevSpeed;
        //    ani.SetBool("Looked at", false);
        //}


        //if (Input.GetKeyDown(KeyCode.P))
        //{
        //    Debug.Log("ani stopping");
        //    //var animator = GetComponent<Animator>();
        //    PrevSpeed = ani.speed;
        //    ani.speed = 0;

        //}else if (Input.GetKeyUp(KeyCode.Q)) 
        //{
        //    //var animator = GetComponent<Animator>();
        //    ani.speed = PrevSpeed;
        //    Debug.Log("ani running");
        //}
    }
}
