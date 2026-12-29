using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class DESTROY : MonoBehaviour
{
    [SerializeField] float execiutionTime = 2; 
    void Start()
    {
        Destroy(gameObject, execiutionTime);
    }
}
