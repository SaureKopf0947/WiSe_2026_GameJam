using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class EnemyDie : MonoBehaviour
{
    private Animator _anim;
    private EnemyStateMachine  _stateMachine;
    private NavMeshAgent _navMeshAgent;
    public GameObject mimicSounds;
    void Start()
    {
        _anim = GetComponent<Animator>();
        _stateMachine = GetComponent<EnemyStateMachine>();
        _navMeshAgent = GetComponent<NavMeshAgent>();
    }
    
    public void Die()
    {
        _stateMachine.enemyState = EnemyStateMachine.EnemyState.Death;
        _navMeshAgent.isStopped = true;
        CustomEvent.Trigger(mimicSounds, "Hit_Sound");
        CustomEvent.Trigger(mimicSounds, "Death_Sound");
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

