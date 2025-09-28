using UnityEngine;
namespace Player
{
    public class PlayerEnums
    {
        public enum PlayerClassEnum : byte
        {
            MAGE,
            WARRIOR,
            ROGUE,
            CLERIC,
            PALADIN
        }

        public enum PlayerSexEnum : byte
        {
            MALE,
            FEMALE
        }

        public enum PlayerStyleEnum : byte
        {
            STYLE_1,
            STYLE_2,
            STYLE_3,
            STYLE_4
        }
    }
}