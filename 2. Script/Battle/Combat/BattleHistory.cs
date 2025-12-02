using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class BattleHistory
{
    private static string FilePath =>
        Path.Combine(Application.persistentDataPath, "battle_history.json");

    public static List<BattleRecord> history = new();

    [System.Serializable]
    private class Wrapper
    {
        public List<BattleRecord> list;
    }

    public static void Save(BattleRecord rec)
    {
        history.Add(rec);

        var wrapper = new Wrapper { list = history };
        string json = JsonUtility.ToJson(wrapper, true);
        File.WriteAllText(FilePath, json);
    }

    public static void Load()
    {
        if (!File.Exists(FilePath)) return;

        string json = File.ReadAllText(FilePath);
        var wrapper = JsonUtility.FromJson<Wrapper>(json);
        if (wrapper != null && wrapper.list != null)
            history = wrapper.list;
    }
}
