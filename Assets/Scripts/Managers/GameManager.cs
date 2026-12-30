using System;
using System.Collections.Generic;
using FourIntoOne.Core;
using FourIntoOne.Battle;

namespace FourIntoOne.Managers
{
    /// <summary>
    /// 게임 전체 상태(메인메뉴/오버월드/전투/결과)를 관리하는 최상위 매니저.
    /// </summary>
    public class GameManager : Singleton<GameManager>
    {
        public GameState State { get; private set; } = GameState.Boot;

        public event Action<GameState> OnStateChanged;

        public void ChangeState(GameState newState)
        {
            State = newState;
            OnStateChanged?.Invoke(newState);
        }

        public void StartBattle(List<UnitStats> partyData, List<UnitStats> enemyData)
        {
            ChangeState(GameState.Battle);
            BattleManager.Instance.StartBattle(partyData, enemyData);
        }

        /// <summary>BattleManager가 승패 판정을 끝내면 호출한다.</summary>
        public void OnBattleFinished(bool victory)
        {
            ChangeState(victory ? GameState.Overworld : GameState.Result);
        }
    }
}
