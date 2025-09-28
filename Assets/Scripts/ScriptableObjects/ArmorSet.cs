using System;
using UnityEngine;

namespace Player
{
    [Serializable]
    [CreateAssetMenu(fileName = "ArmorSet", menuName = "Scriptable Objects/ArmorSet", order = 1)]
    public class ArmorSet : ScriptableObject
    {
        [Header("General")]
        public string headCoveringName;
        public string hairName;
        public string headAttatchmentName;
        public string chestAttatchmentName;
        public string backAttatchmentName;
        public string sholderAttatchementRightName;
        public string sholderAttatchementLeftName;
        public string elbowAttachmentRightName;
        public string elbowAttachmentLeftName;
        public string hipsAttatchmentName;
        public string kneeAttachmentRightName;
        public string kneeAttachmentLeftName;
        public string extraAttachmentName;

        [Header("Gender Specific")]
         public string headAllElementsName;
         public string headNoElementsName;
         public string eyebrowName;
         public string facialHairName;
         public string torsoName;
         public string arm_Upper_RightName;
         public string arm_Upper_LeftName;
         public string arm_Lower_RightName;
         public string arm_Lower_LeftName;
         public string hand_RightName;
         public string hand_LeftName;
         public string hipsName;
         public string leg_RightName;
         public string leg_LeftName;
    }
}