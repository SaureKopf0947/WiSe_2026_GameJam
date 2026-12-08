using System;
using Unity.VisualScripting;
using UnityEngine;

public class interactTrigger : MonoBehaviour
{
    public Interact_Player playerInteract;
    public IInteractable interactable;

    void OnTriggerEnter(Collider other)
    {
        interactable = other.GetComponent<IInteractable>();
        if (interactable != null)
        {
            playerInteract.SetCurrentInteractable(interactable);
            Debug.Log(other.gameObject.name);
        }
    }
    void OnTriggerExit(Collider other)
    {
        interactable = other.GetComponent<IInteractable>();
        if (interactable != null)
        {
            playerInteract.ClearCurrentInteractable(interactable);
            Debug.Log(other.gameObject.name);
        }
    }
}
