using UnityEngine;


/// <summary>
/// プレイヤー設定
/// </summary>
public class Player : MonoBehaviour, ICamera, ILongButton
{
    [SerializeField]
    private CameraFollow cameraFollow = default;

    [SerializeField]
    private CollisionWall collisionWall = default;

    [SerializeField]
    private float playerSpeed = 0.02f;

    // 現在のプレイヤーポジション
    private Vector3 newPos = default;

    // 現在方向の初期化
    private Direction nowDirection = Direction.Forward;

    // プレイヤーが移動中かどうか
    private bool isForwardPlayer = false;

    // 壁にぶつかったかどうか
    private bool isCollisionWall = false;

    public bool GetisForwardPlayer()
    {
        return isForwardPlayer;
    }

    void Start()
    {
        Vector3 pos = transform.position;
        // 前進する移動処理のデフォルト
        newPos = new Vector3(pos.x, pos.y, pos.z + 0.02f);
    }

    void Update()
    {
        if (isForwardPlayer || Input.GetKey(KeyCode.L))
        {
            // 前進する
            Forword();
        }
    }

    /// <summary>
    /// プレイヤーを移動させる
    /// </summary>
    private void Forword()
    {
        if (isCollisionWall || collisionWall.GetIsCollisionWall())
        {
            // 壁に衝突している場合は進行しない
            return;
        }
        Vector3 pos = transform.position;

        switch (nowDirection)
        {
            case Direction.Forward:
                // 前
                newPos = new Vector3(pos.x, pos.y, pos.z + playerSpeed);
                break;
            case Direction.Back:
                // 後ろ
                newPos = new Vector3(pos.x, pos.y, pos.z - playerSpeed);
                break;
            case Direction.Left:
                // 右
                newPos = new Vector3(pos.x - playerSpeed, pos.y, pos.z);
                break;
            case Direction.Right:
                // 左
                newPos = new Vector3(pos.x + playerSpeed, pos.y, pos.z);
                break;
        }

        transform.position = newPos;
    }

    /// <summary>
    /// カメラ方向が変更された時にコールバック
    /// </summary>
    /// <param name="direction">カメラ方向</param>
    public void OnCameraDirection(Direction direction)
    {
        // プレイヤーを回転させる
        SetPlayerRotation(direction);
    }

    /// <summary>
    /// 前進ボタンのロングクリックハンドリングコールバック
    /// </summary>
    /// <param name="isClicking">ロングクリック時、true</param>
    public void OnLongClick(bool isClicking)
    {
        isForwardPlayer = isClicking;
    }

    /// <summary>
    /// プレイヤーを回転させる
    /// </summary>
    /// <param name="tmpNowDirection">現在の方向</param>
    private void SetPlayerRotation(Direction tmpNowDirection)
    {
        // プレイヤーを回転
        transform.rotation = cameraFollow.direction[tmpNowDirection];

        // 壁に衝突している方向かどうかのチェック
        isCollisionWall = collisionWall.CheckDirectionOfCtDirection(tmpNowDirection);

        nowDirection = tmpNowDirection;
    }
}
