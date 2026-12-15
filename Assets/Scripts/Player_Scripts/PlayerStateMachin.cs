using System;
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerStateMachin : MonoBehaviour
{
    private Animator _anim;
    public PlayerState _playerState = PlayerState.Moving;

    private void Start()
    {
        _anim = GetComponentInChildren<Animator>();
    }

    public enum PlayerState
    {
        Moving, 
        Aiming,
    }

    private void Update()
    {
        if (Mouse.current != null)
        {
            if (Mouse.current.rightButton.isPressed)
            {
                _playerState = PlayerState.Aiming;
                _anim.SetBool("isAiming", true);
                _anim.SetTrigger("Aiming");
                Debug.Log("Aiming");
            }
            else
            {
                _playerState = PlayerState.Moving;
                _anim.SetBool("isAiming", false);
                Debug.Log("Moving");
            }
        }
        
    }
}
