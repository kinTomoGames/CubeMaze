using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class Goal : MonoBehaviour
{
    [SerializeField]
    private GameObject goalGround = default;

    private bool isGoal = false;

    public bool GetIsGoal()
    {
        return isGoal;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name.Contains("Player"))
        {
            // クリアした場合、ゴールテキストを表示させる
            goalGround.SetActive(true);

            isGoal = true;
        }
    }
}
