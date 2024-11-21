using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.PlayerSettings;


/// <summary>
/// プレイヤー設定
/// </summary>
public class Player : MonoBehaviour, ICamera
{
    [SerializeField]
    private CameraFollow cameraFollow;

    // 現在のプレイヤーポジション
    private Vector3 newPos = default;

    // プレイヤーが移動中かどうか
    public bool isForwardPlayer = false;

    // 現在方向の初期化
    private Key nowDirection = Key.Forward;

    void Start()
    {
        Vector3 pos = transform.position;
        // 前進する移動処理のデフォルト
        newPos = new Vector3(pos.x, pos.y, pos.z + 0.02f);
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.L))
        {
            // 前進する
            isForwardPlayer = true;

            Forword();
        } else
        {
            isForwardPlayer = false;
        }
    }

    private void OnClick()
    {
        Forword();
    }

    /**
     * プレイヤーを移動させる
     */
    private void Forword()
    {
        Vector3 pos = transform.position;

        switch (nowDirection)
        {
            case Key.Forward:
                // 前
                newPos = new Vector3(pos.x, pos.y, pos.z + 0.02f);
                break;
            case Key.Back:
                // 後ろ
                newPos = new Vector3(pos.x, pos.y, pos.z - 0.02f);
                break;
            case Key.Left:
                // 右
                newPos = new Vector3(pos.x - 0.02f, pos.y, pos.z);
                break;
            case Key.Right:
                // 左
                newPos = new Vector3(pos.x + 0.02f, pos.y, pos.z);
                break;
        }

        transform.position = newPos;
    }

    /**
     * カメラ方向が変更された時にコールバック
     */
    public void CameraDirection(Key direction)
    {
        // プレイヤーを回転させる
        SetPlayerRotation(direction);
    }

    /**
     * プレイヤーを回転させる
     */
    private void SetPlayerRotation(Key tmpNowdirection)
    {
        // プレイヤーを回転
        transform.rotation = cameraFollow.direction[tmpNowdirection];

        nowDirection = tmpNowdirection;
    }
}
