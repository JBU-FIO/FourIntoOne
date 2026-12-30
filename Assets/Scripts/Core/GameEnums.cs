namespace FourIntoOne.Core
{
    public enum GameState
    {
        Boot,
        MainMenu,
        Overworld,
        Battle,
        Result
    }

    public enum BattleState
    {
        Preparing,
        TurnInProgress,
        Victory,
        Defeat
    }

    public enum TeamType
    {
        Party,
        Enemy
    }

    public enum ActionType
    {
        Attack,
        Skill,
        Item,
        Defend,
        Flee
    }
}
