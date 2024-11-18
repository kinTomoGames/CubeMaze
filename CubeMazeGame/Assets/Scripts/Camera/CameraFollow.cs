using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.PlayerSettings;

/// <summary>
/// カメラ設定
/// </summary>
public class CameraFollow : MonoBehaviour
{
    // プレイヤーオブジェクト
    [SerializeField]
    private GameObject player;

    // カメラスピード
    [SerializeField]
    private float followSpeed = 1f;


    // 前進する時のカメラとプレイヤーの距離
    private Vector3 forwordDiff;

    // 後退する時のカメラとプレイヤーの距離
    private Vector3 backDiff;

    private bool isForword = true;

    // Start is called before the first frame update
    void Start()
    {
        // 前進する時のカメラとプレイヤーの初期の距離を指定
        forwordDiff = player.transform.position - this.transform.position;
        // 後退する時のカメラとプレイヤーの初期の距離を指定
        backDiff = player.transform.position - this.transform.position - new Vector3(0.0f, 0.0f, 5.0f);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            // プレイヤーを中心にカメラを回転
            transform.rotation = new Quaternion(0.0f, 0.0f, 0.0f, 0.0f);

            isForword = true;
        }else if (Input.GetKeyDown(KeyCode.S))
        {
            // プレイヤーを中心にカメラを回転
            transform.rotation = new Quaternion(0.0f, 180f, 0.0f, 0.0f);

            isForword = false;
        }
    }

    private void LateUpdate()
    {
        // 前進か後退かで距離間隔を設定
        Vector3 distance = isForword ? player.transform.position - forwordDiff : player.transform.position - backDiff;

        // 線形補間関数によるカメラの移動
        transform.position = Vector3.Lerp(this.transform.position, distance, Time.deltaTime * followSpeed);
    }
}
