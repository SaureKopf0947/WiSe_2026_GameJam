using UnityEngine;
using Shooting;
using UnityEngine.Assemblies;

namespace Player_Scripts
{
    public class PlayerDIe : MonoBehaviour
    {
        public void Die()
        {
            gameObject.SetActive(false);
        }
    }
}
