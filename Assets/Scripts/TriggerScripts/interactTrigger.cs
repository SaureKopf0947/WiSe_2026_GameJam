using System;
using Unity.VisualScripting;
using UnityEngine;

public class interactTrigger : MonoBehaviour
 {
     public Interact_Player playerInteract;
     public IInteractable interactable;
     public EnemyStateMachine  stateMachine;
     private MimicAttack _mimicAttack;
 
     void Start()
     {
         stateMachine = GetComponentInParent<EnemyStateMachine>();
         _mimicAttack = GetComponentInParent<MimicAttack>();
     }
     void OnTriggerEnter(Collider other)
     {
         interactable = other.GetComponent<IInteractable>();
         if (interactable != null)
         {
             if (stateMachine.enemyState != EnemyStateMachine.EnemyState.Fleeing && stateMachine.enemyState != EnemyStateMachine.EnemyState.Death)
             {
                 stateMachine.enemyState = EnemyStateMachine.EnemyState.Attacking;
             }
             playerInteract.SetCurrentInteractable(interactable);
             Debug.Log("Attacking");
         }
     }
     void OnTriggerExit(Collider other)
     {
         interactable = other.GetComponent<IInteractable>();
         if (interactable != null)
         {
             if (stateMachine.enemyState != EnemyStateMachine.EnemyState.Fleeing && stateMachine.enemyState != EnemyStateMachine.EnemyState.Death && _mimicAttack.whatHappenes == MimicAttack.afterAttack.Chase)
             stateMachine.enemyState = EnemyStateMachine.EnemyState.Chasing;
             playerInteract.ClearCurrentInteractable(interactable);
             Debug.Log("Chasing");
         }
     }
 }
