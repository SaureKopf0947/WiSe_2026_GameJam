using Player_Scripts;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Shooting
{
    public class Shooting : MonoBehaviour
    {
        public GameObject pfeil;
        public Transform firePoint;
        public int maxAmmo = 5;
        public int currentAmmo = 0;
        private PlayerDIe _playerDIe;
        public PlayerStateMachin stateMachine;
        
        public S_GameController gameController;

        private void Start()
        {
            currentAmmo = maxAmmo;
            _playerDIe = GetComponent<PlayerDIe>();
            stateMachine = GetComponent<PlayerStateMachin>();
        }
        
        
        private void Update()
        {
            if (stateMachine._playerState == PlayerStateMachin.PlayerState.Aiming)
            {


                if (Mouse.current == null) return;
                if (Mouse.current.leftButton.wasPressedThisFrame && (currentAmmo > 0))
                {
                    Instantiate(pfeil, firePoint.position, firePoint.rotation);
                    currentAmmo--;

                }

                if (currentAmmo <= 0)
                {
                    gameController.currentState = S_GameController.GameState.Death;
                    _playerDIe.Die();
                }
            }
        }      
    }
}
