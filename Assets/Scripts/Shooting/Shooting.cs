using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Shooting : MonoBehaviour
{
    public GameObject pfeil;
    public Transform firePoint;
    public int maxAmmo = 5;
    private int currentAmmo = 0;

    private void Start()
    {
        currentAmmo = maxAmmo;
        
    }

    private void Update()
    {
        if (Mouse.current == null) return;
        if (Mouse.current.leftButton.wasPressedThisFrame && (currentAmmo > 0))
        {
            Instantiate(pfeil, firePoint.position, firePoint.rotation);
            currentAmmo--;
        }
    }
}
