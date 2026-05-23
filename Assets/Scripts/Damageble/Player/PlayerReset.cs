using System.Collections.Generic;
using UnityEngine;

public class PlayerReset : MonoBehaviour
{
    [SerializeField] private Stats stats;
    private IHealthProvider _healthProvider;
    private PlayerStats _playerStats;
    private Inventory _inventory;
    private Dictionary<StatType, float> _stats;

    private void Start()
    {
        _playerStats = GetComponent<PlayerStats>();
        _healthProvider = GetComponent<IHealthProvider>();
        _inventory = GetComponentInChildren<Inventory>();
    }
    public void ResetPlayer()
    {
        transform.position = new Vector3(0, 1, 0);

        _stats = new Dictionary<StatType, float>() {
            { StatType.Attack, stats.Attack },
            { StatType.Defense, stats.Defense },
            { StatType.Speed, stats.Speed },
            { StatType.Health, stats.HP },
            { StatType.AttackRange, stats.AttackRange },
            { StatType.AttackSpeed, stats.AttackSpeed },
            { StatType.Regeneration, stats.Regeneration },
        };

        foreach (var stat in _stats)
        {
            _playerStats.SetStatType(stat.Key, stat.Value);
        }

        _healthProvider.Revival(new HealContext(null, _stats[StatType.Health]));

        _inventory.ClearInventory();
    }
}
