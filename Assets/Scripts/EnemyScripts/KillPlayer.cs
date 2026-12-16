using System;
using UnityEngine;
using Player_Scripts;

public class KillPlayer : MonoBehaviour
{
    private MimicAttack _mimicAttack;

    private void Start()
    {
        _mimicAttack = GetComponentInParent<MimicAttack>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") && _mimicAttack._isLeaping)
        {
            other.GetComponentInChildren<PlayerDIe>().Die();
            _mimicAttack.gameController.currentState = S_GameController.GameState.Death;
            _mimicAttack._isLeaping = false;
        }
    }
}
