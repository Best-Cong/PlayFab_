using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMain : MonoBehaviour
{
    public Rigidbody2D rig;
    private void Awake()
    {
        this.rig = GetComponent<Rigidbody2D>();
    }
    private void Update()
    {
        
    }
}
