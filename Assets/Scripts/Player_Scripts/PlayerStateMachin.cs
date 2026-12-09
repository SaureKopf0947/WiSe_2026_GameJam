using System;
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerStateMachin : MonoBehaviour
{
    public PlayerState _playerState = PlayerState.Moving;
    public enum PlayerState
    {
        Moving, 
        Aiming,
        Dead
    }

    private void Update()
    {
        if (Mouse.current != null)
        {
            if (Mouse.current.rightButton.isPressed)
            {
                _playerState = PlayerState.Aiming;
                Debug.Log("Aiming");
            }
            else
            {
                _playerState = PlayerState.Moving;
                Debug.Log("Moving");
            }
        }
        
    }
}
