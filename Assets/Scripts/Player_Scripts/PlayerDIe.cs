using UnityEngine;
using Shooting;
using UnityEngine.Assemblies;

namespace Player_Scripts
{
    public class PlayerDIe : MonoBehaviour
    {
        private Animator _anim;

        void Start()
        {
            _anim = GetComponentInParent<Animator>();
        }
        public void Die()
        {
            _anim.SetTrigger("Death");
        }
    }
}
