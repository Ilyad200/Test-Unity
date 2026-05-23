using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour, IHaveStats
{
    [SerializeField] private Stats stats;
    private Dictionary<StatType, float> _stats;
    public Dictionary<StatType, float> Stats { get => _stats; }

    private IHealthProvider _healthProvider;
    private Regenerate _refenerate;

    private void Awake()
    {
        _healthProvider = GetComponent<IHealthProvider>();
        _refenerate = GetComponent<Regenerate>();

        _stats = new Dictionary<StatType, float>() { 
            { StatType.Attack, stats.Attack },
            { StatType.Defense, stats.Defense },
            { StatType.Speed, stats.Speed },
            { StatType.Health, stats.HP },
            { StatType.AttackRange, stats.AttackRange },
            { StatType.AttackSpeed, stats.AttackSpeed },
            { StatType.Regeneration, stats.Regeneration },
        };
    }
    void Start()
    {
        _healthProvider.MaxHP = Stats[StatType.Health];
        _healthProvider.Revival(new HealContext(null, Stats[StatType.Health]));
    }
    public void SetStatType(StatType type, float amount)
    {
        _stats[type] = amount;
        if (type == StatType.Health) _healthProvider.MaxHP = amount;
        if (type == StatType.Regeneration)
        {
            if (amount <= 0) _refenerate.StopRegen();
            else _refenerate.StartRegen();

            Debug.Log($"[PlayerStats] regenerate: {_stats[StatType.Regeneration]}");
        }

    }
}
