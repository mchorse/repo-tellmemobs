using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace TellMeMobs;

public static class TellMeMobsUtils
{
    /* Data collection */
    
    public static List<MobEntry> CollectMobEntries()
    {
        EnemyParent[] allEnemies = Object.FindObjectsOfType<EnemyParent>();
        Dictionary<string, (int Total, int Kills)> map = new();

        foreach (EnemyParent enemy in allEnemies)
        {
            string key = enemy.enemyName;
            (int total, int kills) = map.GetValueOrDefault(key, (0, 0));
            
            total += 1;
            
            if (IsEnemyKilled(enemy))
            {
                kills += 1;
            }

            map[key] = (total, kills);
        }

        List<MobEntry> list = new List<MobEntry>(map.Count);

        foreach (var pair in map.OrderBy(static p => p.Key, System.StringComparer.Ordinal))
        {
            string upper = pair.Key.ToUpper();
            int total = pair.Value.Total;
            string plain = total == 1 ? upper : $"{upper}x{total}";
            
            list.Add(new MobEntry(plain, pair.Value.Kills, total));
        }

        return list;
    }
    
    private static bool IsEnemyKilled(EnemyParent enemy)
    {
        if (enemy.Enemy == null || !enemy.Enemy.HasHealth)
        {
            return false;
        }

        EnemyHealth health = enemy.Enemy.Health;

        return health.healthCurrent <= 0 || health.dead;
    }
    
    /* Formatting */
    
    public static string JoinMobPlain(IReadOnlyList<MobEntry> entries)
    {
        if (entries.Count == 0)
        {
            return "";
        }

        return string.Join(", ", entries.Select(static e => e.Label));
    }

    public static string JoinMobRich(IReadOnlyList<MobEntry> entries, int lineLength = 48)
    {
        if (entries.Count == 0)
        {
            return "";
        }

        StringBuilder sb = new StringBuilder();
        int running = 0;
        const string commaSpace = ", ";
        const string commaBreak = ",\n";

        for (int i = 0; i < entries.Count; i++)
        {
            MobEntry entry = entries[i];
            string rich = FormatMobEntryRich(entry);
            int labelLen = entry.Label.Length;
            
            if (i == 0)
            {
                sb.Append(rich);
                
                running = labelLen;
            }
            else if (running + commaSpace.Length + labelLen > lineLength)
            {
                sb.Append(commaBreak);
                sb.Append(rich);
                
                running = labelLen;
            }
            else
            {
                sb.Append(commaSpace);
                sb.Append(rich);
                
                running += commaSpace.Length + labelLen;
            }
        }

        return sb.ToString();
    }

    private static string FormatMobEntryRich(MobEntry entry)
    {
        float t = entry.Total > 0 ? (float) entry.Killed / entry.Total : 0f;
        Color c = Color.Lerp(Color.white, Color.red, t);
        string hex = ColorUtility.ToHtmlStringRGB(c);

        return $"<color=#{hex}>{entry.Label}</color>";
    }
}

public readonly struct MobEntry
{
    public string Label { get; }
    public int Killed { get; }
    public int Total { get; }

    public MobEntry(string label, int killed, int total)
    {
        Label = label;
        Killed = killed;
        Total = total;
    }
}