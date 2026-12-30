using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using FourIntoOne.Core;
using FourIntoOne.Battle;

namespace FourIntoOne.Managers
{
    /// <summary>
    /// 현재 전투에 참가 중인 파티/적 유닛 목록을 관리한다.
    /// </summary>
    public class UnitManager : Singleton<UnitManager>
    {
        [SerializeField] private BattleUnit unitPrefab;

        private readonly List<BattleUnit> _partyUnits = new List<BattleUnit>();
        private readonly List<BattleUnit> _enemyUnits = new List<BattleUnit>();

        public IReadOnlyList<BattleUnit> PartyUnits => _partyUnits;
        public IReadOnlyList<BattleUnit> EnemyUnits => _enemyUnits;
        public IEnumerable<BattleUnit> AllUnits => _partyUnits.Concat(_enemyUnits);

        public BattleUnit SpawnUnit(UnitStats stats, TeamType team, Transform spawnPoint)
        {
            BattleUnit unit = Instantiate(unitPrefab, spawnPoint.position, spawnPoint.rotation);
            unit.Initialize(stats, team);

            (team == TeamType.Party ? _partyUnits : _enemyUnits).Add(unit);

            return unit;
        }

        public List<BattleUnit> GetAliveUnits(TeamType team)
        {
            var source = team == TeamType.Party ? _partyUnits : _enemyUnits;
            return source.Where(u => u.IsAlive).ToList();
        }

        public bool IsTeamWiped(TeamType team) => GetAliveUnits(team).Count == 0;

        public void ClearBattle()
        {
            foreach (var unit in _partyUnits) Destroy(unit.gameObject);
            foreach (var unit in _enemyUnits) Destroy(unit.gameObject);

            _partyUnits.Clear();
            _enemyUnits.Clear();
        }
    }
}
