using Player_Scripts;
using Unity.Cinemachine;
using Unity.VisualScripting;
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
        private bool _isLastArrowTimeTicking = false;
        private float _lastArrowEndTime = 0f;
        private bool _outcomeChecked = false;
        public float reloadTime = 1f;
        private float _nextShotTime = 0f;
        public S_GameController gameController;
        private Animator _anim;

        private void Start()
        {
            currentAmmo = maxAmmo;
            _playerDIe = GetComponent<PlayerDIe>();
            stateMachine = GetComponent<PlayerStateMachin>();
            _anim = GetComponentInChildren<Animator>();
        }
        
        
        private void Update()
        {
            if (gameController.currentState != S_GameController.GameState.Play)
                return;
            
            CheckLastArrow();
            if (stateMachine._playerState == PlayerStateMachin.PlayerState.Aiming)
            {
                if (Mouse.current == null) return;
                if (Mouse.current.leftButton.wasPressedThisFrame && (currentAmmo > 0) && Time.time > _nextShotTime)
                {
                    Instantiate(pfeil, firePoint.position, firePoint.rotation);
                    _anim.SetTrigger("Shooting");
                    currentAmmo--;
                    CustomEvent.Trigger(gameObject, "Shoot_Sound");
                    _nextShotTime = Time.time + reloadTime;
                    _anim.SetTrigger("Reload");
                }
            }
            
        } 
        void CheckLastArrow()
        {
            if (currentAmmo <= 0 && !_isLastArrowTimeTicking)
            {
                _isLastArrowTimeTicking = true;
                _lastArrowEndTime = Time.time + 1.6f;

                
            }
            if (_isLastArrowTimeTicking && !_outcomeChecked && Time.time > _lastArrowEndTime)
            {
                _outcomeChecked = true;
                
                if (GameObject.FindGameObjectsWithTag("Enemy").Length > 0) 
                { 
                    GetComponentInChildren<PlayerDIe>().Die();
                    gameController.currentState = S_GameController.GameState.Death;
                }
            }

            
        }
    }
}
