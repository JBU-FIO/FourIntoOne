using System;
using System.Collections.Generic;
using UnityEngine;
using FourIntoOne.Core;
using FourIntoOne.Battle;

namespace FourIntoOne.Managers
{
    /// <summary>
    /// 전투 흐름(시작 - 턴 진행 - 승패 판정 - 종료)을 총괄한다.
    /// 플레이어 턴은 외부(UI/입력)에서 ExecuteAttack 호출을 기다리고,
    /// 적 턴은 즉시 간단한 랜덤 타겟팅 AI로 처리한다.
    /// </summary>
    public class BattleManager : Singleton<BattleManager>
    {
        [SerializeField] private List<Transform> partySpawnPoints;
        [SerializeField] private List<Transform> enemySpawnPoints;

        public BattleState State { get; private set; } = BattleState.Preparing;
        public BattleUnit ActiveUnit { get; private set; }

        /// <summary>현재 턴의 행동 주체가 정해졌을 때 발행. 플레이어 유닛이면 입력 대기 신호로 쓴다.</summary>
        public event Action<BattleUnit> OnActorTurnReady;
        public event Action<bool> OnBattleEnded;

        public void StartBattle(List<UnitStats> partyData, List<UnitStats> enemyData)
        {
            UnitManager.Instance.ClearBattle();
            TurnManager.Instance.ResetTurns();
            State = BattleState.Preparing;

            for (int i = 0; i < partyData.Count; i++)
                UnitManager.Instance.SpawnUnit(partyData[i], TeamType.Party, partySpawnPoints[i]);

            for (int i = 0; i < enemyData.Count; i++)
                UnitManager.Instance.SpawnUnit(enemyData[i], TeamType.Enemy, enemySpawnPoints[i]);

            UIManager.Instance.ShowMessage("전투 시작!");
            NextTurn();
        }

        private void NextTurn()
        {
            if (CheckBattleEnd()) return;

            ActiveUnit = TurnManager.Instance.AdvanceTurn();
            if (ActiveUnit == null) return;

            State = BattleState.TurnInProgress;
            OnActorTurnReady?.Invoke(ActiveUnit);

            if (ActiveUnit.Team == TeamType.Enemy) RunEnemyTurn(ActiveUnit);
        }

        private void RunEnemyTurn(BattleUnit enemy)
        {
            var targets = UnitManager.Instance.GetAliveUnits(TeamType.Party);
            if (targets.Count == 0) return;

            var target = targets[UnityEngine.Random.Range(0, targets.Count)];
            ExecuteAttack(enemy, target);
        }

        /// <summary>플레이어가 타겟을 고른 뒤 UI/입력 쪽에서 호출한다.</summary>
        public void ExecuteAttack(BattleUnit actor, BattleUnit target)
        {
            int damage = target.TakeDamage(actor.Attack);
            UIManager.Instance.ShowMessage($"{actor.UnitName}의 공격! {target.UnitName}에게 {damage}의 피해.");
            UIManager.Instance.RefreshUnitStats(target);

            EndCurrentTurn();
        }

        private void EndCurrentTurn()
        {
            ActiveUnit = null;

            if (!CheckBattleEnd()) NextTurn();
        }

        private bool CheckBattleEnd()
        {
            if (UnitManager.Instance.IsTeamWiped(TeamType.Enemy))
            {
                EndBattle(true);
                return true;
            }

            if (UnitManager.Instance.IsTeamWiped(TeamType.Party))
            {
                EndBattle(false);
                return true;
            }

            return false;
        }

        private void EndBattle(bool victory)
        {
            State = victory ? BattleState.Victory : BattleState.Defeat;
            UIManager.Instance.ShowBattleResult(victory);
            OnBattleEnded?.Invoke(victory);
            GameManager.Instance.OnBattleFinished(victory);
        }
    }
}
