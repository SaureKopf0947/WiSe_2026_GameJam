using System;
using NUnit.Framework;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

public class MimicFlee : MonoBehaviour
{
    public List<Transform> fleeWayPoints =  new List<Transform>();
    private int wayPointIndex = 0;
    public NavMeshAgent enemyAgent;
    private EnemyStateMachine  _enemyStateMachine;
    private Vector3 _startPosition;
    private MimicAttack mimicAttack;
    void Start()
    {
        enemyAgent = GetComponent<NavMeshAgent>();
        _enemyStateMachine = GetComponent<EnemyStateMachine>();
        _startPosition = transform.position;
        mimicAttack = GetComponent<MimicAttack>();
    }
    void checkWayPoints()
    {
        if (fleeWayPoints.Count > 0f  && fleeWayPoints[wayPointIndex] != null  )
        {
            enemyAgent.SetDestination(fleeWayPoints[wayPointIndex].position);
            if (!enemyAgent.pathPending && enemyAgent.remainingDistance <= enemyAgent.stoppingDistance + 0.1f)
            {
                wayPointIndex++;
                if (wayPointIndex == fleeWayPoints.Count)
                {
                    wayPointIndex = 0;
                    _enemyStateMachine.enemyState = EnemyStateMachine.EnemyState.Hidden;
                }
            }
        }
    }

    void Update()
    {
        if (_enemyStateMachine.enemyState == EnemyStateMachine.EnemyState.Fleeing)
        {
            enemyAgent.isStopped = false;
            checkWayPoints();
        }

        if (_enemyStateMachine.enemyState == EnemyStateMachine.EnemyState.Hidden)
        {
            enemyAgent.SetDestination(_startPosition);
            enemyAgent.isStopped = false;
        }
        
    }
}
