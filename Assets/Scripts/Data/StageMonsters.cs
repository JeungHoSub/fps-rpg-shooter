using System.Collections.Generic;
using UnityEngine;

namespace Hunt.Data
{
    /// <summary>
    /// 스테이지별 괴물 모습. 0 = 역병의 마을(조선 망자, 그대로), 1 = 괴이의 산(한국 요괴: 도깨비·원귀·장산범·역귀·백골).
    /// 행동·능력치(빠름/단단함/폭발 등)는 원래 망자 유형을 그대로 쓰고, 모델·이름·크기만 바꾼다.
    /// </summary>
    public static class StageMonsters
    {
        /// <summary>지금 판의 스테이지 (GameManager.StartGame 때 정해짐).</summary>
        public static int Stage;

        struct Look
        {
            public string set, name, dress; public float size; public Color tint;
            public Look(string s, string n, float z, string dr, Color t) { set = s; name = n; size = z; dress = dr; tint = t; }
        }
        static readonly Color Plain = Color.white;
        static readonly Color RedSkin = new Color(1.25f, 0.55f, 0.48f);
        static readonly Color BlueSkin = new Color(0.55f, 0.7f, 1.2f);
        static readonly Color StoneSkin = new Color(0.75f, 0.75f, 0.78f);
        static readonly Color GhostSkin = new Color(1.5f, 1.5f, 1.6f);
        static readonly Color WhiteFur = new Color(1.9f, 1.85f, 1.75f);
        static readonly Color PlagueSkin = new Color(0.85f, 0.75f, 0.6f);

        // 망자 유형 id → 괴이의 산 한국 요괴 (같은 행동, 다른 모습)
        static readonly Dictionary<string, Look> kinds = new Dictionary<string, Look>
        {
            { "basic",   new Look("Skeleton",   "백골 망령",   1.0f,  "gat",      Plain) },
            { "shriek",  new Look("Nightshade", "곡하는 원귀",  1.0f,  "ghost",    GhostSkin) },
            { "fast",    new Look("Nightshade", "원귀",        1.0f,  "ghost",    GhostSkin) },
            { "stalker", new Look("Warrok",     "장산범",      1.1f,  "",         WhiteFur) },
            { "frenzy",  new Look("Parasite",   "역귀",        1.0f,  "",         PlagueSkin) },
            { "gnaw",    new Look("Parasite",   "굶주린 역귀",  0.95f, "",         PlagueSkin) },
            { "bloat",   new Look("Parasite",   "부푼 역귀",    1.1f,  "",         new Color(0.8f, 0.9f, 0.55f)) },
            { "tank",    new Look("Mutant",     "푸른 도깨비",  1.3f,  "dokkaebi", BlueSkin) },
            { "wall",    new Look("Mutant",     "바위 도깨비",  1.4f,  "dokkaebi", StoneSkin) },
            { "butcher", new Look("Mutant",     "붉은 도깨비",  1.25f, "club",     RedSkin) },
        };
        static readonly Dictionary<MonsterArchetype, Look> arch = new Dictionary<MonsterArchetype, Look>
        {
            { MonsterArchetype.Brute,   new Look("Mutant",   "도깨비 장수",  1.45f, "club",  RedSkin) },
            { MonsterArchetype.Spitter, new Look("Parasite", "독 역귀",      1.05f, "",      new Color(0.7f, 0.95f, 0.6f)) },
            { MonsterArchetype.Boss,    new Look("Demon",    "도깨비 대왕",  1.0f,  "king",  RedSkin) },
            { MonsterArchetype.Runner,  new Look("Skeleton", "백골 망령",    1.0f,  "gat",   Plain) },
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
            c.rigDress = look.dress;
            c.rigTint = look.tint;
            cache[d] = c;
            return c;
        }

        /// <summary>보스 이름 (스테이지마다).</summary>
        public static string BossName(bool finalBoss) => Stage == 1 ? (finalBoss ? "도깨비 대왕" : "외눈 도깨비") : (finalBoss ? "역병 대감" : "대감의 그림자");
    }
}
