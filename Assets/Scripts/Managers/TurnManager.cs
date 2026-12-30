using System;
using System.Collections.Generic;
using System.Linq;
using FourIntoOne.Core;
using FourIntoOne.Battle;

namespace FourIntoOne.Managers
{
    /// <summary>
    /// 속도(Speed) 스탯 기준 내림차순으로 매 라운드 행동 순서를 정렬해 큐로 관리한다.
    /// </summary>
    public class TurnManager : Singleton<TurnManager>
    {
        private readonly Queue<BattleUnit> _turnQueue = new Queue<BattleUnit>();

        public int RoundNumber { get; private set; }
        public BattleUnit CurrentUnit { get; private set; }

        public event Action<int> OnRoundStart;
        public event Action<BattleUnit> OnTurnStart;

        public void ResetTurns()
        {
            RoundNumber = 0;
            CurrentUnit = null;
            _turnQueue.Clear();
        }

        private void BuildTurnOrder()
        {
            RoundNumber++;

            var orderedUnits = UnitManager.Instance.AllUnits
                .Where(u => u.IsAlive)
                .OrderByDescending(u => u.Speed);

            _turnQueue.Clear();
            foreach (var unit in orderedUnits) _turnQueue.Enqueue(unit);

            OnRoundStart?.Invoke(RoundNumber);
        }

        /// <summary>
        /// 다음 행동 유닛을 반환한다. 큐가 비어 있으면 새 라운드를 구성하고,
        /// 라운드 도중 사망한 유닛은 건너뛴다. 생존 유닛이 전혀 없으면 null을 반환한다.
        /// </summary>
        public BattleUnit AdvanceTurn()
        {
            if (_turnQueue.Count == 0) BuildTurnOrder();

            while (_turnQueue.Count > 0)
            {
                var next = _turnQueue.Dequeue();
                if (!next.IsAlive) continue;

                CurrentUnit = next;
                OnTurnStart?.Invoke(next);
                return next;
            }

            CurrentUnit = null;
            return null;
        }
    }
}
