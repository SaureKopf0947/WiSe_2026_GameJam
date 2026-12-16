using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

public class Pfeil : MonoBehaviour
{
    public float arrowSpeed = 0f;
    public float lifeTime = 0f;
    private MimicAttack _mimicAttack;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }
    void Update()
    {
        transform.Translate(Vector3.forward * (arrowSpeed * Time.deltaTime)); 
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            _mimicAttack = other.GetComponent<MimicAttack>();
            EnemyDie enemyDie = other.GetComponent<EnemyDie>();
            if (_mimicAttack.isVulnerable)
            {
                enemyDie.enemyDie(2f);
            }
            Destroy(gameObject);
        }
    }
}
