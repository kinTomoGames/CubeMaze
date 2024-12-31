using System.Collections;
using System.Collections.Generic;
using Data;
using UnityEngine;
using static Cinemachine.DocumentationSortingAttribute;

public class InternalData
{
    //データを保存する時のKEY
    private static readonly string KEY_CUSTOM_ID_SAVE = "KEY_CUSTOM_ID_SAVE";
    private static readonly string KEY_PLAYFAB_ID_SAVE = "KEY_PLAYFAB_ID_SAVE";
    private static readonly string KEY_PLAYER_NAME_SAVE = "KEY_PLAYER_NAME_SAVE";
    private static readonly string KEY_PLAYER_LEVEL_SAVE = "KEY_PLAYER_LEVEL_SAVE";
    private static readonly string KEY_PLAYER_EXP_SAVE = "KEY_PLAYER_EXP_SAVE";
    private static readonly string KEY_USE_CHARACTER_SAVE = "KEY_USE_CHARACTER_SAVE";
    private static readonly string KEY_CLEAR_LEVEL_SAVE = "KEY_{0}_CLEAR_LEVEL_SAVE";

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

    /// <summary>
    /// プレイヤー経験値を取得
    /// </summary>
    /// <returns></returns>
    public static int GetPlayerExp()
    {
        return PlayerPrefs.GetInt(KEY_PLAYER_EXP_SAVE);
    }

    /// <summary>
    /// プレイヤー経験値を保存
    /// </summary>
    /// <param name="level"></param>
    public static void SavePlayerExp(int level)
    {
        PlayerPrefs.SetInt(KEY_PLAYER_EXP_SAVE, level);
    }

    /// <summary>
    /// 使用キャラを取得
    /// </summary>
    /// <returns></returns>
    public static string GetUseCharacter()
    {
        return PlayerPrefs.GetString(KEY_USE_CHARACTER_SAVE, "Gray");
    }

    /// <summary>
    /// 使用キャラを保存
    /// </summary>
    /// <param name="level"></param>
    public static void SaveUseCharacter(string character)
    {
        PlayerPrefs.SetString(KEY_USE_CHARACTER_SAVE, character);
    }

    /// <summary>
    /// 迷路のクリアレベルを取得
    /// </summary>
    /// <param name="terrain"></param>
    /// <returns></returns>
    public static int GetMazeClearLevel(MazeTerrain terrain)
    {
        string key = string.Format(KEY_CLEAR_LEVEL_SAVE, terrain.ToString());
        return PlayerPrefs.GetInt(key);
    }

    /// <summary>
    /// 迷路のクリアレベルを保存
    /// </summary>
    /// <param name="terrain"></param>
    /// <param name="level"></param>
    public static void SaveMazeClearLevel(MazeTerrain terrain, int level)
    {
        string key = string.Format(KEY_CLEAR_LEVEL_SAVE, terrain.ToString());
        PlayerPrefs.SetInt(key, level);
    }
}
