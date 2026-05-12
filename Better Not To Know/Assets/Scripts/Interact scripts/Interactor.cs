using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

interface IInteractable
{
    public void Interact();
}

public class Interactor : MonoBehaviour
{
    public Transform InteractorSource;
    public float InteractRange;
    
    public Image image;

    public bool interactable = false;
    public bool isLookingAt = false;
    public bool hasKey = false;
    public bool hasExitKey = false;

    private RaycastHit highlight;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        Ray R = new Ray(InteractorSource.position, InteractorSource.forward);
        if (Physics.Raycast(R, out RaycastHit hit, InteractRange))
        { 
            if (hit.collider.CompareTag("Story Item"))
            {
                highlight = hit;
                isLookingAt = true;
                if(hit.collider.gameObject.GetComponent<Outline>() != null)
                {
                    hit.collider.gameObject.GetComponent<Outline>().enabled = true;
                }
                else
                {
                    Outline outline = hit.collider.gameObject.AddComponent<Outline>();
                    outline.enabled = true;
                    hit.collider.GetComponent<Outline>().OutlineColor = Color.yellow;
                    hit.collider.GetComponent<Outline>().OutlineWidth = 10.0f;
                }
            }
            else if (isLookingAt == true && hit.collider == null)
            {
                highlight.collider.gameObject.GetComponent<Outline>().enabled = false;
                isLookingAt = false;
            }
            
            if (hit.collider.CompareTag("Interactable") || hit.collider.CompareTag("Story Item"))
            {
                highlight = hit;
                isLookingAt = true;
                image.gameObject.SetActive(true);
            }
            else
            {
                image.gameObject.SetActive(false);
                isLookingAt = false;
                //Debug.Log("STOP LOOKING AT ME!");
            }
        }

        if (Input.GetKeyDown(KeyCode.E) && !interactable)
        {
            Ray r = new Ray(InteractorSource.position, InteractorSource.forward);
            if (Physics.Raycast(r, out RaycastHit hitInfo, InteractRange))
            {
                if (hitInfo.collider.gameObject.TryGetComponent(out IInteractable interactObj))
                {
                    interactObj.Interact();
                }
            }
        }
    }
}
