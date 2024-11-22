using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 壁衝突を検知するコンポーネント
/// </summary>
public class CollisionWall : MonoBehaviour
{
    [SerializeField]
    private CameraFollow cameraFollow;

    private CollisionWallManager manager;

    // 壁にぶつかったかどうか
    private bool isCollisionWall = false;

    public bool GetIsCollisionWall()
    {
        return isCollisionWall;
    }

    void Start()
    {
        manager = new CollisionWallManager();
    }

    /// <summary>
    /// 当たった時に呼ばれる関数
    /// </summary>
    /// <param name="collision"></param>
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name.Contains("Ground"))
        {
            return;
        }
        if (collision.contacts.Length < 2)
        {
            return;
        }

        //Debug.Log(collision.contacts[0].point);
        //Debug.Log(collision.contacts[1].point);
        //Debug.Log(collision.contacts[2].point);
        //Debug.Log(collision.contacts[3].point);
        Debug.Log("当たった"); // ログを表示する

        // 現在の方向を取得
        var nowDirection = cameraFollow.GetNowDirection();

        // マネージャーに追加する
        manager.AddDirection(collision.gameObject.name, nowDirection);

        isCollisionWall = true;
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.name.Contains("Ground"))
        {
            return;
        }
        Debug.Log(collision.gameObject);
        Debug.Log("離れた"); // ログを表示する

        // マネージャーに追加する
        manager.RemoveDirection(collision.gameObject.name);

        isCollisionWall = false;
    }

    /// <summary>
    /// 衝突している方向かどうかのチェック
    /// </summary>
    /// <param name="checkDirection">チェックしたい方向</param>
    /// <returns>衝突している方向の場合、True</returns>
    public bool CheckDirectionOfCtDirection(Direction direction)
    {
        isCollisionWall = false;

        return manager.CheckDirectionOfCtDirection(direction);
    }
}
