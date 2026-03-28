using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace TellMeMobs;

public static class TellMeMobsUtils
{
    private static readonly Dictionary<string, (int Total, int Kills)> _map = new();
    private static readonly List<MobEntry> _entries = new();

    public static List<MobEntry> CollectMobEntries()
    {
        _map.Clear();
        _entries.Clear();

        EnemyDirector director = EnemyDirector.instance;

        if (director == null)
        {
            return _entries;
        }

        List<EnemyParent> spawned = director.enemiesSpawned;

        for (int i = 0; i < spawned.Count; i++)
        {
            EnemyParent enemy = spawned[i];

            if (enemy == null)
            {
                continue;
            }

            string key = enemy.enemyName;
            (int total, int kills) = _map.GetValueOrDefault(key, (0, 0));

            total += 1;

            if (IsEnemyKilled(enemy))
            {
                kills += 1;
            }

            _map[key] = (total, kills);
        }

        foreach (var pair in _map)
        {
            string upper = pair.Key.ToUpper();
            int total = pair.Value.Total;
            string plain = total == 1 ? upper : $"{upper}x{total}";

            _entries.Add(new MobEntry(plain, pair.Value.Kills, total));
        }

        _entries.Sort(static (a, b) => string.Compare(a.Label, b.Label, StringComparison.Ordinal));

        return _entries;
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

        StringBuilder sb = new StringBuilder();

        for (int i = 0; i < entries.Count; i++)
        {
            if (i > 0) 
            {
                sb.Append(", ");
            }
            
            sb.Append(entries[i].Label);
        }

        return sb.ToString();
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