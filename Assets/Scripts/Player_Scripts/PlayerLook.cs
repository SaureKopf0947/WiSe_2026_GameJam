using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class PlayerLook : MonoBehaviour
{
    public Camera playerCamera;
    public float rotateSpeed;
    public PlayerStateMachin stateMachine;
    public S_GameController gameController;

    void Start()
    {
        stateMachine = GetComponent<PlayerStateMachin>();
    }
    private void Update()
    {
        if (gameController.currentState != S_GameController.GameState.Play)
            return;
        
        if (stateMachine._playerState == PlayerStateMachin.PlayerState.Aiming)
        {
            if (Mouse.current == null) return;
            Ray screenRay = playerCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
            Plane plane = new Plane(Vector3.up, transform.position);
            if (plane.Raycast(screenRay, out float hitDistance))
            {
                Vector3 hitPoint = screenRay.GetPoint(hitDistance);
                Vector3 lookDir = hitPoint - transform.position;
                lookDir.y = 0;
                if (lookDir != Vector3.zero)
                    transform.rotation = Quaternion.LookRotation(lookDir);
            }
        }
    }
    
     
}
