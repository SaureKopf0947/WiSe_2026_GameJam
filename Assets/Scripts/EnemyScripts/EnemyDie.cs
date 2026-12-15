using System.Collections;
using UnityEngine;

public class EnemyDie : MonoBehaviour
{
    private Animator _anim;
    private EnemyStateMachine  _stateMachine;
    void Start()
    {
        _anim = GetComponent<Animator>();
        _stateMachine = GetComponent<EnemyStateMachine>();
    }
    
    public void Die()
    {
        _stateMachine.enemyState = EnemyStateMachine.EnemyState.Death;
        _anim.SetTrigger("Death");
    }

    public void enemyDie(float despawnDelay)
    {
        StartCoroutine(DeathRoutine(despawnDelay));
    }

    IEnumerator DeathRoutine(float despawnDelay)
    {
        Die();
        yield return new WaitForSeconds(despawnDelay);
        gameObject.SetActive(false);
    }
}

