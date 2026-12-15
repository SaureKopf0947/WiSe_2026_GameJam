using UnityEngine;

public class EnemyStateMachine : MonoBehaviour
{
    public EnemyState enemyState = EnemyState.Hidden;
    public enum EnemyState
    {
        Attacking,
        Fleeing,
        Hidden,
        Chasing,
        Death
    }
}
