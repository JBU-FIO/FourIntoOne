using UnityEngine;

namespace FourIntoOne.Battle
{
    [CreateAssetMenu(fileName = "NewUnitStats", menuName = "FourIntoOne/Unit Stats")]
    public class UnitStats : ScriptableObject
    {
        public string unitName = "Unit";
        public int maxHp = 100;
        public int maxMp = 50;
        public int attack = 10;
        public int defense = 5;
        public int speed = 10;
    }
}
