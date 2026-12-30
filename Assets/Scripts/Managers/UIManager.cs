using System;
using System.Collections.Generic;
using FourIntoOne.Core;
using FourIntoOne.Battle;

namespace FourIntoOne.Managers
{
    /// <summary>
    /// 실제 UI(Canvas/Text 등)는 아직 없으므로, 전투 흐름이 발행하는 이벤트를 중계하는
    /// 퍼사드 역할만 담당한다. 추후 UI 뷰 스크립트가 이 이벤트들을 구독해 화면을 갱신한다.
    /// </summary>
    public class UIManager : Singleton<UIManager>
    {
        public event Action<string> OnMessage;
        public event Action<BattleUnit> OnUnitStatsChanged;
        public event Action<List<BattleUnit>> OnTurnOrderChanged;
        public event Action<bool> OnActionMenuToggled;
        public event Action<bool> OnBattleResultShown;

        public void ShowMessage(string message) => OnMessage?.Invoke(message);

        public void RefreshUnitStats(BattleUnit unit) => OnUnitStatsChanged?.Invoke(unit);

        public void RefreshTurnOrder(List<BattleUnit> order) => OnTurnOrderChanged?.Invoke(order);

        public void ToggleActionMenu(bool show) => OnActionMenuToggled?.Invoke(show);

        public void ShowBattleResult(bool victory) => OnBattleResultShown?.Invoke(victory);
    }
}
