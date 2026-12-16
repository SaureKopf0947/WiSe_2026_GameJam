using System;
using NUnit.Framework;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;
using Unity.VisualScripting;

public class MimicFlee : MonoBehaviour
{
    public List<Transform> fleeWayPoints = new List<Transform>();
    private int wayPointIndex = 0;
    public NavMeshAgent enemyAgent;
    private EnemyStateMachine _enemyStateMachine;
    private Vector3 _startPosition;
    private MimicAttack mimicAttack;
    private bool _isAtFleeEnd;
    private EnemyStateMachine.EnemyState? _lastState;
    private Animator _animator;
    void Start()
    {
        enemyAgent = GetComponent<NavMeshAgent>();
        _enemyStateMachine = GetComponent<EnemyStateMachine>();
        _startPosition = transform.position;
        mimicAttack = GetComponent<MimicAttack>();
        _animator = GetComponent<Animator>();
    }

    void Update()
    {
        var state = _enemyStateMachine.enemyState;
        bool stateChanged = state != _lastState;
        _lastState = state;
        // In Hidden bleibt er einfach stehen und wartet 
        if (state != EnemyStateMachine.EnemyState.Fleeing) return;
        // Flucht beginnt und die Richtung wird gewählt 
        if (stateChanged)
        {
            if (_isAtFleeEnd)
            {
                MoveTo(_startPosition);
            }
            else
            {
                wayPointIndex = 0;
                MoveTo(fleeWayPoints[wayPointIndex].position);
            }
            return;
        }

        if (!HasArrived()) return;
        if (!_isAtFleeEnd && wayPointIndex < fleeWayPoints.Count - 1)
        {
            wayPointIndex++;
            MoveTo(fleeWayPoints[wayPointIndex].position);
        }
        else
        {
            _isAtFleeEnd = !_isAtFleeEnd;
            enemyAgent.isStopped = true;
            mimicAttack.hasAttacked = false;
            _enemyStateMachine.enemyState = EnemyStateMachine.EnemyState.Hidden;
            _animator.SetBool("isMoving", false);
        }
    }

    void MoveTo(Vector3 targetPosition)
    {
        _animator.SetBool("isMoving", true);
        enemyAgent.isStopped = false;
        enemyAgent.SetDestination(targetPosition);
    }

    bool HasArrived()
    {
        return !enemyAgent.pathPending && enemyAgent.remainingDistance <= enemyAgent.stoppingDistance + 0.1f;
    }
}
