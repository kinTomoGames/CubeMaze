using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using static UnityEditor.PlayerSettings;

public interface ICamera
{
    void CameraDirection(Key direction);
}

/// <summary>
/// カメラ設定
/// </summary>
public class CameraFollow : MonoBehaviour
{
    // プレイヤーオブジェクト
    [SerializeField]
    private Player player;

    // カメラの追従スピード
    [SerializeField]
    private float followSpeed = 1f;

    // カメラの回転スピード
    [SerializeField]
    private float rotationSpeed = 1f;

    // 前進する時のカメラとプレイヤーの距離
    private Vector3 forwordDiff;

    // 後退する時のカメラとプレイヤーの距離
    private Vector3 backDiff;

    // 右折する時のカメラとプレイヤーの距離
    private Vector3 rightDiff;

    // 左折する時のカメラとプレイヤーの距離
    private Vector3 leftDiff;

    // カメラインターフェース
    private ICamera cameraInterface;

    // 現在方向の初期化
    private Key nowDirection = Key.Forward;

    // 方向を定義する
    public Dictionary<Key, Quaternion> direction = new Dictionary<Key, Quaternion>
        {
            { Key.Forward, new Quaternion(0.0f, 0.0f, 0.0f, 1.0f) },
            { Key.Back, new Quaternion(0.0f, 1f, 0.0f, 0.0f) },
            { Key.Right, new Quaternion(0.0f, 0.7071068f, 0.0f, 0.7071068f) },
            { Key.Left, new Quaternion(0.0f, -0.7071068f, 0.0f, 0.7071068f) }
        };

    // Start is called before the first frame update
    void Start()
    {
        cameraInterface = player.GetComponent<ICamera>();

        // 前進する時のカメラとプレイヤーの初期の距離を指定
        forwordDiff = player.transform.position - this.transform.position;
        // 後退する時のカメラとプレイヤーの初期の距離を指定
        backDiff = player.transform.position - this.transform.position - new Vector3(0.0f, 0.0f, 5.0f);

        // 右折する時のカメラとプレイヤーの初期の距離を指定
        rightDiff = player.transform.position - this.transform.position - new Vector3(-2.5f, 0.0f, 2.5f);

        // 左折する時のカメラとプレイヤーの初期の距離を指定
        leftDiff = player.transform.position - this.transform.position - new Vector3(2.5f, 0.0f, 2.5f);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            // 前進のキーは廃止なので何もしなくてよい
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            // 後方

            // 現在の方向を取得する
            Key tmpNowDirection = GetNowDirection();

            // 現在の方向から回転した後の方向を取得する
            switch (tmpNowDirection)
            {
                case Key.Forward:
                    tmpNowDirection = Key.Back;
                    break;
                case Key.Back:
                    tmpNowDirection = Key.Forward;
                    break;
                case Key.Right:
                    tmpNowDirection = Key.Left;
                    break;
                case Key.Left:
                    tmpNowDirection = Key.Right;
                    break;
            }

            // プレイヤーを中心にカメラを回転
            SetCameraRotation(tmpNowDirection);
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            // 右側

            // 現在の方向を取得する
            Key tmpNowDirection = GetNowDirection();

            // 現在の方向から回転した後の方向を取得する
            switch (tmpNowDirection)
            {
                case Key.Forward:
                    tmpNowDirection = Key.Right;
                    break;
                case Key.Back:
                    tmpNowDirection = Key.Left;
                    break;
                case Key.Right:
                    tmpNowDirection = Key.Back;
                    break;
                case Key.Left:
                    tmpNowDirection = Key.Forward;
                    break;
            }

            // プレイヤーを中心にカメラを回転
            SetCameraRotation(tmpNowDirection);
        }
        else if (Input.GetKeyDown(KeyCode.A))
        {
            //左側

            // 現在の方向を取得する
            Key tmpNowDirection = GetNowDirection();

            // 現在の方向から回転した後の方向を取得する
            switch (tmpNowDirection)
            {
                case Key.Forward:
                    tmpNowDirection = Key.Left;
                    break;
                case Key.Back:
                    tmpNowDirection = Key.Right;
                    break;
                case Key.Right:
                    tmpNowDirection = Key.Forward;
                    break;
                case Key.Left:
                    tmpNowDirection = Key.Back;
                    break;
            }

            // プレイヤーを中心にカメラを回転
            SetCameraRotation(tmpNowDirection);
        }
    }

    private void LateUpdate()
    {
        // 前進か後退かで距離間隔を設定
        Vector3 distance = default;

        switch (nowDirection)
        {
            case Key.Forward:
                distance = player.transform.position - forwordDiff;
                break;
            case Key.Back:
                distance = player.transform.position - backDiff;
                break;
            case Key.Right:
                distance = player.transform.position - rightDiff;
                break;
            case Key.Left:
                distance = player.transform.position - leftDiff;
                break;
        }

        // アニメーションのスピードを設定
        float animationSpeed = player.isForwardPlayer ? Time.deltaTime * followSpeed : Time.deltaTime * rotationSpeed;

        // 線形補間関数によるカメラの移動
        transform.position = Vector3.Lerp(this.transform.position, distance, animationSpeed);
    }

    private Key GetNowDirection()
    {
        Quaternion nowDirection = transform.rotation;

        if (AreQuaternionsEqual(nowDirection, direction[Key.Forward]))
        {
            // 前方向
            return Key.Forward;
        }
        else if (AreQuaternionsEqual(nowDirection, direction[Key.Back]))
        {
            // 後ろ方向
            return Key.Back;
        }
        else if (AreQuaternionsEqual(nowDirection, direction[Key.Right]))
        {
            // 右方向
            return Key.Right;
        }
        else if (AreQuaternionsEqual(nowDirection, direction[Key.Left]))
        {
            // 左方向
            return Key.Left;
        }
        else
        {
            return Key.Forward;
        }
    }

    private void SetCameraRotation(Key tmpNowdirection)
    {
        // プレイヤーを中心にカメラを回転
        transform.rotation = direction[tmpNowdirection];

        nowDirection = tmpNowdirection;

        // インターフェースでカメラの方向が変わったことを通知する
        cameraInterface.CameraDirection(nowDirection);
    }

    // クォータニオン比較: 小さな誤差を許容
    private bool AreQuaternionsEqual(Quaternion q1, Quaternion q2, float tolerance = 0.0001f)
    {
        return Mathf.Abs(q1.x - q2.x) < tolerance &&
               Mathf.Abs(q1.y - q2.y) < tolerance &&
               Mathf.Abs(q1.z - q2.z) < tolerance &&
               Mathf.Abs(q1.w - q2.w) < tolerance;
    }
}
