using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiniMapCamera : MonoBehaviour
{
    private Player player = null;

    public void SetPlayer(Player playerTmp)
    {
        player = playerTmp;

        transform.position = new Vector3(
            player.transform.position.x,
            transform.position.y,
            player.transform.position.z);
    }

    void Update()
    {
        if (player == null)
        {
            return;
        }
        transform.position = new Vector3(
            player.transform.position.x,
            transform.position.y,
            player.transform.position.z);
    }
}
