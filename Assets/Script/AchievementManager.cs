using System;
using UnityEngine;

public enum AchievementId
{
    SlimeCleaningRookie,
    SlimeConqueror
}

public static class AchievementManager
{
    private const string SavePrefix = "Achievement.";

    public static readonly AchievementId[] AllIds =
    {
        AchievementId.SlimeCleaningRookie,
        AchievementId.SlimeConqueror
    };

    public static event Action ProgressChanged;

    public static bool IsUnlocked(AchievementId id)
    {
        return PlayerPrefs.GetInt(SavePrefix + id, 0) == 1;
    }

    // Returns true only the first time this achievement is earned.
    public static bool Unlock(AchievementId id)
    {
        if (IsUnlocked(id)) return false;

        PlayerPrefs.SetInt(SavePrefix + id, 1);
        PlayerPrefs.Save();
        ProgressChanged?.Invoke();
        return true;
    }

    public static void ResetProgress()
    {
        foreach (AchievementId id in AllIds)
            PlayerPrefs.DeleteKey(SavePrefix + id);
        PlayerPrefs.Save();
        ProgressChanged?.Invoke();
    }

    public static string GetName(AchievementId id)
    {
        switch (id)
        {
            case AchievementId.SlimeCleaningRookie: return "黏液清潔新人";
            case AchievementId.SlimeConqueror: return "史萊姆征服者";
            default: return id.ToString();
        }
    }

    public static string GetRank(AchievementId id)
    {
        return id == AchievementId.SlimeConqueror ? "銀牌" : "銅牌";
    }

    public static string GetCondition(AchievementId id)
    {
        switch (id)
        {
            case AchievementId.SlimeCleaningRookie:
                return "第一章塔防戰鬥勝利。";
            case AchievementId.SlimeConqueror:
                return "第一章塔防戰鬥勝利，沒有漏怪，且剩餘生命等於開場生命。";
            default:
                return string.Empty;
        }
    }

    public static string GetLabel(AchievementId id)
    {
        return GetRank(id) + "：「" + GetName(id) + "」";
    }
}
