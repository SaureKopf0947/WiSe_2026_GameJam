using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.UI;
using System.Collections;
using Player_Scripts;
using Unity.Cinemachine;

public class Player_Controller : MonoBehaviour
{
    [Header("Movement")]                            //Move Variablen
    public float moveSpeed = 5f;
    public float gravityForce = -10f;
    public PlayerInput playerInput;
    public float rotateSpeed = 0f;
    
    [Header("Controller/Machine")]
    public CharacterController characterController;
    public PlayerStateMachin stateMachine;
    public S_GameController gameController;
    
    [Header("Dash")]                    // Dash Variablen 
    private Vector3 dashDirection;
    public float dashCooldown = 0.8f;
    public float dashForce = 20f;
    public bool canDash = true;
    public bool isDashing = false;
    public float dashTime = 0.2f;
    
    [Header("Animation")]
    private Animator _anim;
    
    
    
    void Start()
    {
        characterController = GetComponent<CharacterController>();  
        playerInput = GetComponent<PlayerInput>();
        stateMachine = GetComponent<PlayerStateMachin>();
        _anim = GetComponentInChildren<Animator>();
    }

    void Update() //Frägt alles ab type shiiii
    {
        Dash();
        Move();

    }
    
    void Move()     //Move logik 
    {
        if (stateMachine._playerState == PlayerStateMachin.PlayerState.Moving)
        {
            if (isDashing == true)
            {
                characterController.Move(dashDirection * (dashForce * Time.deltaTime));
                return;
            }


            Vector2 moveInput = playerInput.actions.FindAction("Move").ReadValue<Vector2>();
            Vector3 moveDirection = Vector3.ClampMagnitude(new(moveInput.x, 0f, moveInput.y), 1f);
            _anim.SetFloat("Speed", moveInput.magnitude);

            if (characterController.isGrounded) // Ground check      true = grounded
            {
                characterController.Move(moveDirection * (Time.deltaTime *  moveSpeed));
            }
            else
            {
                characterController.Move(new Vector3(0, gravityForce * Time.deltaTime, 0) + moveDirection * (Time.deltaTime *  moveSpeed));
                //                                  Gravity
            }

            if (characterController.enabled && (moveInput.x != 0 || moveInput.y != 0))
            {
                Quaternion lookRotation = Quaternion.LookRotation(moveDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, rotateSpeed * Time.deltaTime);
            }
        }
    }
    
    

    IEnumerator DashRoutine()                   //Coroutine für dash timers
    {
        isDashing = true;
        _anim.SetBool("isDashing", true);
        canDash = false;
        
        yield return new WaitForSeconds(dashTime);
        isDashing = false;
        _anim.SetBool("isDashing", false);
        
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }
    void Dash()                     //Dash logik
    {
        if (stateMachine._playerState == PlayerStateMachin.PlayerState.Moving)
        {

            if (canDash && !isDashing && playerInput.actions["Dash"].triggered)
            {
                Vector2 moveInput = playerInput.actions["Move"].ReadValue<Vector2>();
                Vector3 inputDirection = Vector3.ClampMagnitude(new (moveInput.x, 0f, moveInput.y), 1f);
                
                dashDirection = inputDirection.sqrMagnitude > 0.01f ? inputDirection.normalized : transform.forward;
            
                Debug.Log(dashDirection);
            
                StartCoroutine(DashRoutine());
                CustomEvent.Trigger(gameObject, "Dash_Sound");
            }
        
        }  
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        EnemyStateMachine _enemyStateMachine = hit.gameObject.GetComponent<EnemyStateMachine>();
        
        if (hit.gameObject.CompareTag("Enemy") && _enemyStateMachine != null && _enemyStateMachine.enemyState != EnemyStateMachine.EnemyState.Death)
        {
            GetComponentInChildren<PlayerDIe>().Die();
            gameController.currentState = S_GameController.GameState.Death;
        }
    }
}
    
    

