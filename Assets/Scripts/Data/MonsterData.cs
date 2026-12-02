using Hunt.Combat;
using Hunt.Stats;
using UnityEngine;

namespace Hunt.Data
{
    public enum MonsterArchetype { Runner, Brute, Spitter, Boss }
    /// <summary>
    /// 괴물 "행동/수치" 데이터. 외형은 MonsterFactory가 담당 → 컨셉이 바뀌어도 이 데이터는 유지.
    /// </summary>
    [CreateAssetMenu(menuName = "Hunt/Monster", fileName = "Monster")]
    public class MonsterData : ScriptableObject
    {
        public string id;
        public string displayName;
        public MonsterArchetype archetype;

        public float maxHp = 100f;
        public float defense = 0f;
        public float moveSpeed = 4f;
        [Range(0, 1)] public float knockbackResist = 0f;

        public float attackDamage = 10f;
        public float attackRange = 1.6f;
        public float attackInterval = 1f;
        public float infectionPerHit = 8f;

        [Tooltip("물리/화염/냉기/전기/독 순서의 기본 내성")]
        public float[] resistances = new float[5];

        public float scale = 1f;
        [Tooltip("괴물 모델 묶음 (Resources/Monsters/<이름>). 비면 조선 망자 모델 + 갓·소복")]
        public string rigSet;
        public Color rigTint = Color.white;   // 괴물 모델 살빛 (1 넘으면 밝게)
        public string rigDress;               // 덧입힘: ghost(소복·긴 머리) · dokkaebi(뿔) · club(방망이) · gat(낡은 갓) · king

        public Color color = Color.gray;

        public int xp = 10;
        public int gold = 5;
        [Range(0, 1)] public float partDropChance = 0.05f;
    }
}
