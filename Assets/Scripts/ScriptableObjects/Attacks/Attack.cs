using UnityEngine;
using Weapons;

namespace Weapons
{
    public enum DamageType
    {
        Physical,
        Magical,
        True
    }

    public enum AttackType
    {
        Melee,
        Ranged
    }

    public enum ElementalType
    {
        Slashing,
        Piercing,
        Bludgeoning,
        Fire,
        Ice,
        Lightning,
        Earth,
        Wind,
        Water,
        Light,
        Dark
    }
}

[CreateAssetMenu(fileName = "Attack", menuName = "Scriptable Objects/Attacks/Primary Attack")]
public class Attack : ScriptableObject
{

    // Serialized for custom editor
    [SerializeField] private string _attackName;
    [SerializeField] private float _attackCooldown;
    [SerializeField] private int _damage;
    [SerializeField] private DamageType _damageType = DamageType.Physical;
    [SerializeField] private AttackType _attackType = AttackType.Melee;
    [SerializeField] private ElementalType _elementalType = ElementalType.Slashing;

    [SerializeField] private float _meleeRange;
    [SerializeField] private float _meleeKnockback;

    [SerializeField] private float _projectileSpeed;
    //[SerializeField] private bool _homingProjectile;
    [SerializeField] private float _projectileLifetime;
    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField] private Vector3 _projectileSpawnPoint;

    [SerializeField] private string _description;

    [SerializeField] private PassiveAbility _onHit;

    // Properties to access private fields
    public string attackName { get => _attackName; set => _attackName = value; }
    public float attackCooldown { get => _attackCooldown; set => _attackCooldown = value; }
    public DamageType damageType { get => _damageType; set => _damageType = value; }
    public AttackType attackType { get => _attackType; set => _attackType = value; }
    public ElementalType elementalType { get => _elementalType; set => _elementalType = value; }
    public float meleeRange { get => _meleeRange; set => _meleeRange = value; }
    public float meleeKnockback { get => _meleeKnockback; set => _meleeKnockback = value; }
    public int damage { get => _damage; set => _damage = value; }
    public float projectileSpeed { get => _projectileSpeed; set => _projectileSpeed = value; }
    //public bool homingProjectile { get => _homingProjectile; set => _homingProjectile = value; }
    public float projectileLifetime { get => _projectileLifetime; set => _projectileLifetime = value; }
    public GameObject projectilePrefab { get => _projectilePrefab; set => _projectilePrefab = value; }
    public Vector3 projectileSpawnPoint { get => _projectileSpawnPoint; set => _projectileSpawnPoint = value; }
    public string description { get => _description; set => _description = value; }
    public PassiveAbility onHit { get => _onHit; set => _onHit = value; }
}
