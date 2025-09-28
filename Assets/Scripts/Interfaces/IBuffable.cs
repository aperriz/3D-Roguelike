using System.Collections;
using UnityEngine;
using Mirror;

public interface IBuffable
{
    public void AddBuff(AbilityEffect buff);
    public void AddDebuff(AbilityEffect debuff);
    public void RemoveBuff(AbilityEffect debuff);
    public void RemoveDebuff(AbilityEffect debuff);
}
