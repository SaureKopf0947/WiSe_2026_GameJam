using System;
using UnityEngine;
using Player_Scripts;
using Unity.Cinemachine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using Unity.VisualScripting;

public class MimicAttack : MonoBehaviour
{
    [Header("Warning")]
    public float telegraphDuration = 0.8f;
    public bool isTelegraphing = false;
    public float telegraphEndTime = 0.5f; 
    public Color telegraphColor;
    
    [Header("Attacking")]
    public float attackRange = 1f;
    public bool hasAttacked = false;
    public Transform target;
    private PlayerDIe killPlayer;
    private bool _isLeaping = false;
    private float _endLeap = 0f;
    private float _leapTime = 0.8f;
    public float leapTempo = 3f;
    private Vector3 _leapDirection;
    public GameObject mimicSounds;
    
    [Header("EnemyState")]
    public afterAttack whatHappenes;
    private EnemyStateMachine _enemyState;
    public bool isVulnerable;
    public S_GameController gameController;
    private NavMeshAgent _navMeshAgent;
    
    [Header("Animation")]
    public Animator animator;

    //REINSTE PSYCHOSE DIESER SCHEISS CODE, ICH HASSE ALLES BITTE HILF MIR ICH KANN NICHT MEHR
    private void Start()
    {
        _enemyState = GetComponent<EnemyStateMachine>();
        animator = GetComponent<Animator>();
        _navMeshAgent = GetComponent<NavMeshAgent>();
        
    }

    private void Update()
    {
        if (_enemyState.enemyState == EnemyStateMachine.EnemyState.Death)
        {
            return;
        }
        target = GameObject.FindGameObjectWithTag("Player").transform;
        if ((_enemyState.enemyState == EnemyStateMachine.EnemyState.Attacking) && !isTelegraphing && !hasAttacked)
        {
            isTelegraphing = true; 
            
            telegraphEndTime = Time.time + telegraphDuration;
        }   

        if (isTelegraphing && (Time.time > telegraphEndTime))
        {
            isTelegraphing = false;
            isVulnerable = true;
            hasAttacked = true;
            Debug.Log("Telegraphing");
            if (target != null)
            {  
                CustomEvent.Trigger(mimicSounds, "Attack_Sound");
                animator.SetTrigger("Attack");
                _isLeaping = true;
                _endLeap = Time.time + _leapTime;
                _leapDirection = target.position - transform.position;
                _leapDirection.y = 0f;
                _leapDirection.Normalize();
                transform.rotation = Quaternion.LookRotation(_leapDirection);
            }
        } 
        if (_isLeaping && Time.time < _endLeap)
        {
            _navMeshAgent.isStopped = true; 
            _navMeshAgent.Move(_leapDirection * leapTempo * Time.deltaTime);
        }
        if (_isLeaping && Time.time >= _endLeap) 
        { 
            _isLeaping = false; 
            if (target != null) 
            { 
                if (Vector3.Distance(transform.position, target.position) <= attackRange) 
                { 
                    target.GetComponentInChildren<PlayerDIe>().Die(); 
                    gameController.currentState = S_GameController.GameState.Death;
                } 
                if (whatHappenes == afterAttack.Chase) 
                { 
                    _enemyState.enemyState = EnemyStateMachine.EnemyState.Chasing; 
                    animator.SetTrigger("Chase"); 
                    Debug.Log("Chasing"); 
                    hasAttacked = false;
                }
                else 
                { 
                    _enemyState.enemyState = EnemyStateMachine.EnemyState.Fleeing;
                }
            }
        } 
        
    }
    
    //CODE BIS JETZT ABER SEHR GEIL AUFGEBAUT MACHT DUMM SPAß UND ICH LERNE SAU VIEL DAUMEN HOCH
    public enum afterAttack
    {
        Chase,
        Flee,
    }
    
    
}