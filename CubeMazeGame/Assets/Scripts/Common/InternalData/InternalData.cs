using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InternalData
{
    //データを保存する時のKEY
    private static readonly string KEY_CUSTOM_ID_SAVE = "KEY_CUSTOM_ID_SAVE";
    private static readonly string KEY_PLAYFAB_ID_SAVE = "KEY_PLAYFAB_ID_SAVE";
    private static readonly string KEY_PLAYER_NAME_SAVE = "KEY_PLAYER_NAME_SAVE";
    private static readonly string KEY_PLAYER_LEVEL_SAVE = "KEY_PLAYER_LEVEL_SAVE";

    /// <summary>
    /// カスタムIDを取得
    /// </summary>
    /// <returns></returns>
    public static string GetCustomId()
    {
        return PlayerPrefs.GetString(KEY_CUSTOM_ID_SAVE);
    }

    /// <summary>
    /// カスタムIDを保存
    /// </summary>
    public static void SaveCustomID(string customId, string playFabId)
    {
        PlayerPrefs.SetString(KEY_CUSTOM_ID_SAVE, customId);
        PlayerPrefs.SetString(KEY_PLAYFAB_ID_SAVE, playFabId);
    }

    /// <summary>
    /// プレイヤー名を取得
    /// </summary>
    /// <returns></returns>
    public static string GetPlayerName()
    {
        return PlayerPrefs.GetString(KEY_PLAYER_NAME_SAVE);
    }

    /// <summary>
    /// プレイヤー名を保存
    /// </summary>
    public static void SavePlayerName(string name)
    {
        PlayerPrefs.SetString(KEY_PLAYER_NAME_SAVE, name);
    }

    /// <summary>
    /// プレイヤーレベルを取得
    /// </summary>
    /// <returns></returns>
    public static int GetPlayerLevel()
    {
        return PlayerPrefs.GetInt(KEY_PLAYER_LEVEL_SAVE);
    }

    /// <summary>
    /// プレイヤーレベルを保存
    /// </summary>
    /// <param name="level"></param>
    public static void SavePlayerLevel(int level)
    {
        PlayerPrefs.SetInt(KEY_PLAYER_LEVEL_SAVE, level);
    }
}
