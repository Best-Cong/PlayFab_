using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FishNet.Object;

public class PlayerMove : NetworkBehaviour
{
    private PlayerMain playerMain;
    private void Awake()
    {
        this.playerMain = GetComponent<PlayerMain>();
    }
    private void Update()
    {
        if (!IsOwner) return;
        Move();
    }
    private void Move()
    {
        transform.Translate(new Vector3(Input.GetAxisRaw("Horizontal") * Time.deltaTime * 5f, 0));
    }
}
