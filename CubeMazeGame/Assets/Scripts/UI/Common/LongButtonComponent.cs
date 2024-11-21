using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public interface ILongButton
{
    void OnLongClick(bool isClicking);
}

/// <summary>
/// ロングクリック用ボタンコンポーネント
/// </summary>
public class LongButtonComponent : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    // インターフェースを返却するゲームオブジェクト
    [SerializeField]
    private GameObject gameObject = default;

    // ロングボタン用インターフェース
    private ILongButton longButtonInterface;

    void Start()
    {
        longButtonInterface = gameObject.GetComponent<ILongButton>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        longButtonInterface.OnLongClick(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        longButtonInterface.OnLongClick(false);
    }
}
