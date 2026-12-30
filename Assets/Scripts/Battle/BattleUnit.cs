using UnityEngine;
using FourIntoOne.Core;

namespace FourIntoOne.Battle
{
    /// <summary>
    /// 전투 중인 유닛 1체의 런타임 상태(현재 HP/MP, 팀 소속 등)를 보관한다.
    /// </summary>
    public class BattleUnit : MonoBehaviour
    {
        [SerializeField] private UnitStats baseStats;

        public TeamType Team { get; private set; }

        public string UnitName => baseStats.unitName;
        public int MaxHp => baseStats.maxHp;
        public int MaxMp => baseStats.maxMp;
        public int Attack => baseStats.attack;
        public int Defense => baseStats.defense;
        public int Speed => baseStats.speed;

        public int CurrentHp { get; private set; }
        public int CurrentMp { get; private set; }
        public bool IsAlive => CurrentHp > 0;

        public void Initialize(UnitStats stats, TeamType team)
        {
            baseStats = stats;
            Team = team;
            CurrentHp = stats.maxHp;
            CurrentMp = stats.maxMp;
        }

        public int TakeDamage(int rawDamage)
        {
            // 방어력을 적용하되 최소 1의 피해는 보장한다.
            int finalDamage = Mathf.Max(1, rawDamage - Defense);
            CurrentHp = Mathf.Max(0, CurrentHp - finalDamage);
            return finalDamage;
        }

        public void Heal(int amount)
        {
            CurrentHp = Mathf.Min(MaxHp, CurrentHp + amount);
        }
    }
}
