using System;
using UnityEngine;
using Player_Scripts;
using UnityEngine.Rendering;

public class MimicAttack : MonoBehaviour
{
    public float telegraphDuration = 0.8f;
    public bool isTelegraphing = false;
    public MeshRenderer warningMesh;
    public float attackRange = 4f;
    public Transform target;
    public afterAttack whatHappenes;
    private EnemyStateMachine _enemyState;
    public bool hasAttacked = false;
    public float telegraphEndTime = 0.5f;
    public Color telegraphColor;
    private Color _originalColor;
    private PlayerDIe killPlayer;
    public S_GameController gameController;
    public bool isVulnerable;

    //REINSTE PSYCHOSE DIESER SCHEISS CODE, ICH HASSE ALLES BITTE HILF MIR ICH KANN NICHT MEHR
    private void Start()
    {
        warningMesh = GetComponentInChildren<MeshRenderer>();
        _originalColor = GetComponentInChildren<MeshRenderer>().material.color;
        _enemyState = GetComponent<EnemyStateMachine>();
        
    }

    private void Update()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;
        if ((_enemyState.enemyState == EnemyStateMachine.EnemyState.Attacking) && !isTelegraphing && !hasAttacked)
        {
            isTelegraphing = true; 
            telegraphEndTime = Time.time + telegraphDuration;
            warningMesh.material.color = telegraphColor;
        }

        if (isTelegraphing && (Time.time > telegraphEndTime))
        {
            isTelegraphing = false;
            warningMesh.material.color = _originalColor;
            isVulnerable = true;
            hasAttacked = true;
            Debug.Log("Telegraphing");
            if (target != null)
            {
                if (Vector3.Distance(transform.position, target.position) <= attackRange)
                {
                    target.GetComponentInChildren<PlayerDIe>().Die();
                    gameController.currentState = S_GameController.GameState.Death;
                }   
            }
            
            
            if (whatHappenes == afterAttack.Chase)
            { 
                _enemyState.enemyState = EnemyStateMachine.EnemyState.Chasing; 
                Debug.Log("Chasing"); 
                hasAttacked = false;
            }
            else
            {
                _enemyState.enemyState = EnemyStateMachine.EnemyState.Fleeing;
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