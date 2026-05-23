using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public abstract class BaseEnemy : MonoBehaviour, ICombatSource, IHaveStats
{
    protected NavMeshAgent _agent;
    [SerializeField] protected EnemyStats stats;
    protected Dictionary<StatType, float> _stats;
    public Dictionary<StatType, float> Stats { get => _stats; }
    protected bool _canAttack = true;

    protected IHealthProvider _healthProvider;

    protected Spawner _spawner;

    public GameObject Owner => gameObject;
    public Faction Faction => Faction.Enemy;
    public int Level => 1;

    protected virtual void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _healthProvider = GetComponent<IHealthProvider>();

        _stats = new Dictionary<StatType, float>() {
            { StatType.Attack, stats.Attack },
            { StatType.Defense, stats.Defense },
            { StatType.Speed, stats.Speed },
            { StatType.Health, stats.HP },
            { StatType.AttackRange, stats.AttackRange },
            { StatType.AttackSpeed, stats.AttackSpeed },
            { StatType.DetectionRange, stats.DetectionRange },
        };
    }
    public virtual void Revive(Spawner spawner)
    {
        _spawner = spawner;
        _agent.speed = Stats[StatType.Speed];
        _healthProvider.MaxHP = Stats[StatType.Health];
        _healthProvider.Revival(new HealContext(this, Stats[StatType.Health]));

        _canAttack = true;
    }

    public void SetStatType(StatType type, float amount)
    {
        _stats[type] = amount;
    }
}
