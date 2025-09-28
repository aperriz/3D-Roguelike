using System;
using UnityEditor;
using UnityEngine;

namespace Player
{
    [System.Serializable]
    public struct AnimatorTriggerSettings
    {
        [Header("Action Trigger Toggles")]
        public bool needsActionID;
        public bool needsWeaponID;
        public bool needsRightHand;
        public bool needsLeftHand;
        public bool needsSide;
        public bool needsTriggerID;

        [Header("Action Trigger Values")]
        public int actionID;
        public int weaponID;
        public int rightSide;
        public int leftSide;
        public int side;
        public int triggerID;
        public bool looping;

        public AnimationClip[] animationClips;

        public float GetAnimationLength()
        {
            float totalLength = 0;
            foreach (AnimationClip clip in animationClips)
            {
                totalLength += clip.length;
            }

            return totalLength;
        }

        internal float GetLoopingAnimationLength()
        {
            float totalLength = 0;
            foreach (AnimationClip clip in animationClips)
            {
                if (clip != animationClips[animationClips.Length - 1])
                {
                    totalLength += clip.length;
                }
                else
                {
                    //Debug.LogWarning("Last clip is not included in the length calculation.");
                }
            }

            Debug.Log($"Total length of looping animations: {totalLength}");
            return totalLength;
        }

        public static bool operator !=(AnimatorTriggerSettings a, AnimatorTriggerSettings b)
        {
            return a.needsActionID != b.needsActionID || a.needsWeaponID != b.needsWeaponID || a.needsRightHand != b.needsRightHand || a.needsLeftHand != b.needsLeftHand || a.needsSide != b.needsSide || a.needsTriggerID != b.needsTriggerID || a.actionID != b.actionID || a.weaponID != b.weaponID || a.rightSide != b.rightSide || a.leftSide != b.leftSide || a.side != b.side || a.triggerID != b.triggerID || a.looping != b.looping || a.animationClips != b.animationClips;
        }

        public static bool operator ==(AnimatorTriggerSettings a, AnimatorTriggerSettings b)
        {
            return a.needsActionID == b.needsActionID && a.needsWeaponID == b.needsWeaponID && a.needsRightHand == b.needsRightHand && a.needsLeftHand == b.needsLeftHand && a.needsSide == b.needsSide && a.needsTriggerID == b.needsTriggerID && a.actionID == b.actionID && a.weaponID == b.weaponID && a.rightSide == b.rightSide && a.leftSide == b.leftSide && a.side == b.side && a.triggerID == b.triggerID && a.looping == b.looping && a.animationClips == b.animationClips;
        }

        public override bool Equals(object obj)
        {
            if (obj is AnimatorTriggerSettings)
            {
                return this == (AnimatorTriggerSettings)obj;
            }
            return false;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + needsActionID.GetHashCode();
                hash = hash * 23 + needsWeaponID.GetHashCode();
                hash = hash * 23 + needsRightHand.GetHashCode();
                hash = hash * 23 + needsLeftHand.GetHashCode();
                hash = hash * 23 + needsSide.GetHashCode();
                hash = hash * 23 + needsTriggerID.GetHashCode();
                hash = hash * 23 + actionID.GetHashCode();
                hash = hash * 23 + weaponID.GetHashCode();
                hash = hash * 23 + rightSide.GetHashCode();
                hash = hash * 23 + leftSide.GetHashCode();
                hash = hash * 23 + side.GetHashCode();
                hash = hash * 23 + triggerID.GetHashCode();
                hash = hash * 23 + looping.GetHashCode();
                if (animationClips != null)
                {
                    foreach (var clip in animationClips)
                    {
                        hash = hash * 23 + (clip != null ? clip.GetHashCode() : 0);
                    }
                }
                return hash;
            }
        }

    }
}