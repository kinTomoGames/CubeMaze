using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// プレイヤー設定
/// </summary>
public class Player : MonoBehaviour
{
    // プレイヤーのRididbody
    [SerializeField]
    private Rigidbody rigidbody = default;

    void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
    }

    void Update()
    {
        Vector3 pos = transform.position;

        if (Input.GetKey(KeyCode.W))
        {
            pos.z = pos.z + 0.02f;
        }
        else if (Input.GetKey(KeyCode.S))
        {
            pos.z = pos.z - 0.02f;
        }

        transform.position = pos;
    }
}
