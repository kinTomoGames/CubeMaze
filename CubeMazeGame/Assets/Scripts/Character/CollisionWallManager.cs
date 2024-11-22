using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 進行できない方向用の構造体
/// </summary>
public struct DirectionOfCtFoward
{
    public string blockName;  // ブロック名
    public Direction directionOfCtForward;  // 進行できない方向

    /// <summary>
    /// コンストラクタ
    /// </summary>
    /// <param name="blockName">ブロック名</param>
    /// <param name="ctForward">進行できない方向</param>
    public DirectionOfCtFoward(string blockName, Direction directionOfCtForward)
    {
        this.blockName = blockName;
        this.directionOfCtForward = directionOfCtForward;
    }
}

public class CollisionWallManager
{
    // 進行できない方向のリスト
    private List<DirectionOfCtFoward> directionOfCtFowardList = new List<DirectionOfCtFoward>();

    /// <summary>
    /// 衝突している方向を追加
    /// </summary>
    /// <param name="blockName">ブロック名</param>
    /// <param name="ctForward">進行できない方向</param>
    public void AddDirection(string blockName, Direction directionOfCtForward)
    {
        directionOfCtFowardList.Add(new DirectionOfCtFoward(blockName, directionOfCtForward));
    }

    /// <summary>
    /// 衝突している方向を削除
    /// </summary>
    /// <param name="blockName">ブロック名</param>
    public void RemoveDirection(string blockName)
    {
        // 名前に一致するブロックをリストから削除
        directionOfCtFowardList.RemoveAll(block => block.blockName == blockName);
    }

    /// <summary>
    /// 衝突している方向かどうかのチェック
    /// </summary>
    /// <param name="checkDirection">チェックしたい方向</param>
    /// <returns>衝突している方向の場合、True</returns>
    public bool CheckDirectionOfCtDirection(Direction checkDirection)
    {
        foreach (var directionOfCtFoward in directionOfCtFowardList)
        {
            if (directionOfCtFoward.directionOfCtForward == checkDirection)
            {
                // 衝突している方向の場合、True
                return true;
            }
        }
        return false;
    }
}
