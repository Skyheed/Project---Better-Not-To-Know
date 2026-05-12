using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dummy_distance_test : MonoBehaviour
{

    public float range;
    public float distance;
    public GameObject Player;
    public Animator ani;

    public int aniRange;


    private Plane[] cameraFurstun;
    public Camera cam;
    public Bounds bounds;

    // Start is called before the first frame update
    void Start()
    {
        Camera cam = Camera.main;
        bounds = GetComponent<Collider>().bounds;


        aniRange = aniRange + 1;

        int Startnr = Random.Range(0, aniRange);
        ani.SetInteger("startnr", Startnr);

        
    }

    // Update is called once per frame
    void Update()
    {

        cameraFurstun = GeometryUtility.CalculateFrustumPlanes(cam);
        bounds = GetComponent<Collider>().bounds;
        float distance = Vector3.Distance(this.gameObject.transform.position, Player.transform.position);

        if (distance <= range)
        {
            ani.SetBool("Looked at", true);
            ani.StartPlayback();
        }
        else if (distance >= range)
        {
            ani.SetBool("Looked at", false);
            ani.StopPlayback();
        }

        if (GeometryUtility.TestPlanesAABB(cameraFurstun, bounds))
        {
           
            Debug.Log("not inbound");
            this.ani.SetBool("Looked at", true);
            this.ani.StartPlayback();
        }
        else if (!GeometryUtility.TestPlanesAABB(cameraFurstun, bounds))
        {

            Debug.Log("inbound");
            this.ani.SetBool("Looked at", false);
            this.ani.StopPlayback();
        }
    }
}
