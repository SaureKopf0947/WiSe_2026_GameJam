using UnityEngine;
using UnityEngine.AI;

public class MimicChase : MonoBehaviour
{
    public NavMeshAgent enemyAgent;
    private EnemyStateMachine _enemyState;
    public Transform target;
    public S_GameController gameController;
    

    void Start()
    {
        enemyAgent  = GetComponent<NavMeshAgent>();
        _enemyState = GetComponent<EnemyStateMachine>();
        
    }
    

    void Update()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;
        if (_enemyState.enemyState == EnemyStateMachine.EnemyState.Chasing && target != null)
        {
            
            enemyAgent.isStopped = false;
            enemyAgent.SetDestination(target.position);
        }
        else
        {
            enemyAgent.isStopped = true;
        }
    }
}
