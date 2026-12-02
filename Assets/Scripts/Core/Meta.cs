using UnityEngine;

namespace Hunt.Core
{
    /// <summary>
    /// 판을 넘어 남는 성장 (건파이어 리본의 '재능'): 판이 끝나면 '혼'을 얻고, 시작 화면 '재능'에서 영구 강화를 찍는다.
    /// 효과는 작게 쌓인다 — 실력이 먼저, 재능은 거든다.
    /// </summary>
    public static class Meta
    {
        public struct Talent
        {
            public string id, name, glyph, fmt; public int max, baseCost; public float per;
            public Talent(string id, string name, string glyph, string fmt, int max, int baseCost, float per)
            { this.id = id; this.name = name; this.glyph = glyph; this.fmt = fmt; this.max = max; this.baseCost = baseCost; this.per = per; }
        }

        // fmt의 {0} = 지금까지 쌓인 효과
        public static readonly Talent[] Talents =
        {
            new Talent("hp",     "단단한 몸",   "몸", "최대 생명 +{0}%",          5, 20, 4f),
            new Talent("guard",  "질긴 살갗",   "살", "받는 피해 −{0}%",          5, 25, 3f),
            new Talent("gun",    "총잡이",      "총", "총 피해 +{0}%",            5, 25, 3f),
            new Talent("weak",   "급소 보기",   "눈", "약점 피해 +{0}%",          5, 20, 6f),
            new Talent("crit",   "매서운 눈",   "매", "치명 확률 +{0}%",          5, 20, 1f),
            new Talent("reload", "날랜 손",     "손", "재장전 +{0}%",             4, 15, 5f),
            new Talent("move",   "가벼운 발",   "발", "이동 속도 +{0}%",          4, 15, 2f),
            new Talent("gold",   "엽전 주머니", "전", "시작 엽전 +{0}",           5, 10, 40f),
            new Talent("luck",   "보급 운",     "운", "보급품 나올 확률 +{0}%",    4, 20, 8f),
            new Talent("kit",    "약상자",      "약", "시작 치료 키트 +{0}",       1, 60, 1f),
            new Talent("revive", "질긴 목숨",   "命", "판마다 한 번, 쓰러져도 생명 30%로 일어난다", 1, 220, 1f),
        };

        static int Get(string key, int def) { try { return PlayerPrefs.GetInt(key, def); } catch { return def; } }
        static void Set(string key, int v) { try { PlayerPrefs.SetInt(key, v); PlayerPrefs.Save(); } catch { } }

        /// <summary>쓰지 않은 혼.</summary>
        public static int Soul { get => Get("hunt.soul", 0); set => Set("hunt.soul", Mathf.Max(0, value)); }
        public static int Rank(string id) => Get("hunt.talent." + id, 0);
        static Talent Find(string id) { foreach (var t in Talents) if (t.id == id) return t; return default; }

        public static int Cost(Talent t, int rank) => Mathf.RoundToInt(t.baseCost * Mathf.Pow(rank + 1, 1.45f) / 5f) * 5;

        public static bool TryRaise(Talent t)
        {
            int r = Rank(t.id);
            if (r >= t.max) return false;
            int c = Cost(t, r);
            if (Soul < c) return false;
            Soul -= c;
            Set("hunt.talent." + t.id, r + 1);
            return true;
        }

        /// <summary>찍은 재능을 모두 되돌려 혼을 돌려받는다.</summary>
        public static void RefundAll()
        {
            int back = 0;
            foreach (var t in Talents)
            {
                int r = Rank(t.id);
                for (int i = 0; i < r; i++) back += Cost(t, i);
                Set("hunt.talent." + t.id, 0);
            }
            Soul += back;
        }

        public static int Spent()
        {
            int s = 0;
            foreach (var t in Talents) { int r = Rank(t.id); for (int i = 0; i < r; i++) s += Cost(t, i); }
            return s;
        }

        static float Amount(string id) => Rank(id) * Find(id).per;
        public static string Describe(Talent t, int rank) => string.Format(t.fmt, (rank * t.per).ToString("0"));

        // ---- 효과 (CharacterStats·PlayerCharacter·Pickup이 읽는다) ----
        public static float HpMult => 1f + Amount("hp") / 100f;
        public static float GuardMult => 1f - Amount("guard") / 100f;
        public static float GunMult => 1f + Amount("gun") / 100f;
        public static float WeakAdd => Amount("weak") / 100f;
        public static float CritAdd => Amount("crit") / 100f;
        public static float ReloadMult => 1f + Amount("reload") / 100f;
        public static float MoveMult => 1f + Amount("move") / 100f;
        public static int StartGold => Mathf.RoundToInt(Amount("gold"));
        public static float LuckMult => 1f + Amount("luck") / 100f;
        public static int StartKits => Rank("kit");
        public static int Revives => Rank("revive");

        /// <summary>판이 끝날 때 얻는 혼: 버틴 밤과 쓰러뜨린 수, 괴이의 산은 조금 더.</summary>
        public static int RunReward(int nights, int kills, int stage)
        {
            float r = nights * 12f + kills * 0.35f + Mathf.Max(0, nights - 4) * 10f;
            if (stage == 1) r *= 1.2f;
            return Mathf.Max(5, Mathf.RoundToInt(r));
        }
    }
}
