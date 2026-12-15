using System.Collections.Generic;
using UnityEngine;

public class rotationbehaviour : MonoBehaviour
{
    [Header("SetupDirection")]                            //Move Variablen
    public bool doSetup = false;
    public List<string> rotationControl = new List<string>{"Up", "Down", "Left", "Right", "FollowPlayer"};
    
    [Header("CustomRotationDegree")]
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
