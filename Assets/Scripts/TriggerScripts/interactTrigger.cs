using System;
using Unity.VisualScripting;
using UnityEngine;

public class interactTrigger : MonoBehaviour
 {
     public Interact_Player playerInteract;
     public IInteractable interactable;
     public EnemyStateMachine  stateMachine;
 
     void Start()
     {
         stateMachine = GetComponentInParent<EnemyStateMachine>();
     }
     void OnTriggerEnter(Collider other)
     {
         interactable = other.GetComponent<IInteractable>();
         if (interactable != null)
         {
             stateMachine.enemyState = EnemyStateMachine.EnemyState.Attacking;
             playerInteract.SetCurrentInteractable(interactable);
             Debug.Log("Attacking");
         }
     }
     void OnTriggerExit(Collider other)
     {
         interactable = other.GetComponent<IInteractable>();
         if (interactable != null)
         {
             stateMachine.enemyState = EnemyStateMachine.EnemyState.Chasing;
             playerInteract.ClearCurrentInteractable(interactable);
             Debug.Log("Chasing");
         }
     }
 }
