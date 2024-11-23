using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiniMapCamera : MonoBehaviour
{
    [SerializeField]
    private Player player = default;

    void Start()
    {
        transform.position = new Vector3(
            player.transform.position.x,
            transform.position.y,
            player.transform.position.z);
    }

    void Update()
    {
        transform.position = new Vector3(
            player.transform.position.x,
            transform.position.y,
            player.transform.position.z);
    }
}
