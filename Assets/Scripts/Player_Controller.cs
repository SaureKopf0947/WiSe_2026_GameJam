using UnityEngine;
using UnityEngine.InputSystem;

public class Player_Controller : MonoBehaviour
{
    [Header("Movement")]                            // Variablen deklariereung 
    public float moveSpeed = 0f;
    public float dashForce = 0f;
    
    public CharacterController characterController;
    public PlayerInput playerInput;
    
    void Start()
    {
        characterController = GetComponent<CharacterController>();  
        playerInput = GetComponent<PlayerInput>();
    }

    void Update() // Frägt immer Move ab
    {
        Move();
    }

    void Move()     //Definiert Move
    {
        Vector2 moveInput = playerInput.actions.FindAction("Move").ReadValue<Vector2>();
        Vector3 moveDirection = new Vector3(moveInput.x, 0f, moveInput.y);
        //                                            x  y  z
        
        characterController.Move(moveDirection * (moveSpeed * Time.deltaTime));
            
    }
    
    
}
