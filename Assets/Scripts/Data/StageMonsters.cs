using System.Collections.Generic;
using UnityEngine;

namespace Hunt.Data
{
    /// <summary>
    /// 스테이지별 괴물 모습. 0 = 역병의 마을(조선 망자, 그대로), 1 = 괴이의 산(여러 괴물).
    /// 행동·능력치(빠름/단단함/폭발 등)는 원래 망자 유형을 그대로 쓰고, 모델·이름·크기만 바꾼다.
    /// </summary>
    public static class StageMonsters
    {
        /// <summary>지금 판의 스테이지 (GameManager.StartGame 때 정해짐).</summary>
        public static int Stage;

        struct Look { public string set, name; public float size; public Look(string s, string n, float z) { set = s; name = n; size = z; } }

        // 망자 유형 id → 괴이의 산 괴물
        static readonly Dictionary<string, Look> kinds = new Dictionary<string, Look>
        {
            { "basic",   new Look("Skeleton",   "백골",          1.0f) },
            { "shriek",  new Look("Skeleton",   "곡하는 백골",    1.0f) },
            { "fast",    new Look("Nightshade", "그림자 귀신",    1.05f) },
            { "stalker", new Look("Nightshade", "그림자 사냥꾼",  1.1f) },
            { "frenzy",  new Look("Parasite",   "기생체",         1.0f) },
            { "gnaw",    new Look("Parasite",   "굶주린 기생체",  0.95f) },
            { "bloat",   new Look("Parasite",   "부푼 기생체",    1.1f) },
            { "tank",    new Look("Mutant",     "두억시니",       1.3f) },
            { "wall",    new Look("Mutant",     "바위 두억시니",  1.4f) },
            { "butcher", new Look("Warrok",     "산짐승",         1.25f) },
        };
        static readonly Dictionary<MonsterArchetype, Look> arch = new Dictionary<MonsterArchetype, Look>
        {
            { MonsterArchetype.Brute,   new Look("Warrok",   "우두머리 산짐승", 1.35f) },
            { MonsterArchetype.Spitter, new Look("Parasite", "독 기생체",       1.05f) },
            { MonsterArchetype.Boss,    new Look("Demon",    "산군",           1.0f) },
            { MonsterArchetype.Runner,  new Look("Skeleton", "백골",           1.0f) },
        };

        static readonly Dictionary<MonsterData, MonsterData> cache = new Dictionary<MonsterData, MonsterData>();

        /// <summary>괴이의 산이면 같은 능력치에 괴물 모습을 입힌 복사본, 아니면 그대로.</summary>
        public static MonsterData Dress(MonsterData d)
        {
            if (Stage != 1 || d == null || !string.IsNullOrEmpty(d.rigSet)) return d;
            if (cache.TryGetValue(d, out var c) && c != null) return c;
            Look look;
            string kind = d.id != null && d.id.StartsWith("z_") ? d.id.Substring(2) : null;
            if (kind == null || !kinds.TryGetValue(kind, out look))
                if (!arch.TryGetValue(d.archetype, out look)) return d;
            c = Object.Instantiate(d);
            c.name = d.name;
            c.id = d.id;                 // 행동은 원래 유형 그대로
            c.displayName = look.name;
            c.rigSet = look.set;
            c.scale = d.scale * look.size;
            cache[d] = c;
            return c;
        }

        /// <summary>보스 이름 (스테이지마다).</summary>
        public static string BossName(bool finalBoss) => Stage == 1 ? (finalBoss ? "산군" : "산군의 새끼") : (finalBoss ? "역병 대감" : "대감의 그림자");
    }
}
