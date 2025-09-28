using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System.Linq;


#if UNITY_EDITOR
using UnityEditor;
#endif


public class Helpers : MonoBehaviour
{
    public static GameObject FindNearestEnemy(Vector3 origin)
    {
        HashSet<GameObject> enemies = new();

        int range = 5;

        int maxRange = 50;

        while (enemies.Count == 0 && range < maxRange)
        {
            Collider[] hitColliders = Physics.OverlapSphere(origin, range, LayerMask.NameToLayer("Enemy"));
            foreach (var hitCollider in hitColliders)
            {
                enemies.Add(hitCollider.gameObject);
            }

            range += 5;
        }

        GameObject nearestEnemy = null;
        float minDistance = Mathf.Infinity;

        foreach (var enemy in enemies)
        {
            float distance = Vector3.Distance(origin, enemy.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearestEnemy = enemy;
            }
        }

        return nearestEnemy;

    }
}

// You can define these as [System.Serializable] types too
[Serializable]
public class Timers
{
    private Dictionary<AbilityEffect, float> dictionary = new();

    public Dictionary<AbilityEffect, float> ToDictionary() => dictionary;

    public UnityEvent<AbilityEffect> OnTimerComplete = new();

    public List<AbilityEffect> Keys => dictionary.Keys.ToList();

    public float this[AbilityEffect key]
    {
        get => dictionary[key];
        set
        {
            dictionary[key] = value;
            //Debug.Log($"Timer for {key} set to {value}");
            if (value <= 0)
            {
                OnTimerComplete?.Invoke(key);
                //Debug.Log($"Timer for {key} completed");
            }
        }
    }

    public void Add(AbilityEffect key, float value)
    {
        dictionary.Add(key, value);
    }

    public bool TryGetValue(AbilityEffect key, out float value)
    {
        return dictionary.TryGetValue(key, out value);
    }

    public bool ContainsKey(AbilityEffect key)
    {
        return dictionary.ContainsKey(key);
    }

    public bool Remove(AbilityEffect key)
    {
        return dictionary.Remove(key);
    }

    public void Clear()
    {
        dictionary.Clear();
    }

    public Dictionary<AbilityEffect, float>.Enumerator GetEnumerator()
    {
        return dictionary.GetEnumerator();
    }
}

/// <summary>
/// StatModifier is a wrapper for float values that adds an observable event.
/// </summary>

[Serializable]
public class StatModifier : IEquatable<StatModifier>
{
    [SerializeField]
    private float value;

    [SerializeField] public float Value
    {
        get => value;
        set
        {
            this.value = value;
            OnValueChanged?.Invoke(value);
        }
    }

    [NonSerialized] public Action<float> OnValueChanged;

    public StatModifier(StatModifier other)
    {
        value = other.value;
    }

    public StatModifier()
    {
        value = 1f;
    }

    public StatModifier(float value)
    {
        this.value = value;
    }

    public StatModifier(int value)
    {
        this.value = value;
    }

    protected void SetValue(float value)
    {
        this.value = value;
        OnValueChanged?.Invoke(value);
    }

    public bool Equals(StatModifier other)
    {
        return other != null && value == other.value;
    }

    public bool Equals(float other)
    {
        return value == other;
    }

    public static bool operator ==(StatModifier left, StatModifier right)
    {
        if (ReferenceEquals(left, right)) return true;
        if (left is null || right is null) return false;
        return left.value == right.value;
    }

    public static bool operator !=(StatModifier left, StatModifier right)
    {
        return !(left == right);
    }

    public override bool Equals(object obj)
    {
        return base.Equals(obj);
    }

    public override int GetHashCode()
    {
        return value.GetHashCode();
    }

    public static StatModifier operator +(StatModifier left, StatModifier right)
    {
        return new StatModifier(left.value + right.value);
    }

    public static StatModifier operator -(StatModifier left, StatModifier right)
    {
        return new StatModifier(left.value - right.value);
    }

    public static StatModifier operator *(StatModifier left, StatModifier right)
    {
        return new StatModifier(left.value * right.value);
    }

    public static StatModifier operator /(StatModifier left, StatModifier right)
    {
        return new StatModifier(left.value / right.value);
    }

    public static StatModifier operator %(StatModifier left, StatModifier right)
    {
        return new StatModifier(left.value % right.value);
    }

    public static implicit operator float(StatModifier statModifier)
    {
        return statModifier?.value ?? 0f;
    }

    public static implicit operator StatModifier(float value)
    {
        return new StatModifier(value);
    }

    public static implicit operator int(StatModifier statModifier)
    {
        return (int)statModifier.value;
    }

    public static implicit operator StatModifier(int value)
    {
        return new StatModifier(value);
    }

}
#if UNITY_EDITOR
[CustomPropertyDrawer(typeof(StatModifier))]
public class StatModifierDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        SerializedProperty valueProp = property.FindPropertyRelative("value");
        position = EditorGUI.PrefixLabel(position, label);

        if (valueProp != null)
        {
            EditorGUI.PropertyField(position, valueProp, GUIContent.none);
        }
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return EditorGUIUtility.singleLineHeight;
    }
}
#endif
