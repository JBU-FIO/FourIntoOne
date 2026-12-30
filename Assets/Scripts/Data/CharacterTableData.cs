using UnityEngine;

namespace FourIntoOne.Data
{
    /// <summary>
    /// Character.csv로부터 생성되는 테이블 전용 데이터.
    /// 값은 CharacterTableImporter가 채우며, 다음 임포트 때 테이블 값으로 덮어써지므로
    /// Inspector에서 직접 고치지 않는다.
    /// </summary>
    public class CharacterTableData : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private string nameKey;
        [SerializeField] private int maxHp;
        [SerializeField] private int maxMp;
        [SerializeField] private int attack;
        [SerializeField] private int defense;
        [SerializeField] private int speed;

        public string Id => id;
        public string NameKey => nameKey;
        public int MaxHp => maxHp;
        public int MaxMp => maxMp;
        public int Attack => attack;
        public int Defense => defense;
        public int Speed => speed;

        public void ApplyRow(string id, string nameKey, int maxHp, int maxMp, int attack, int defense, int speed)
        {
            this.id = id;
            this.nameKey = nameKey;
            this.maxHp = maxHp;
            this.maxMp = maxMp;
            this.attack = attack;
            this.defense = defense;
            this.speed = speed;
        }
    }
}
