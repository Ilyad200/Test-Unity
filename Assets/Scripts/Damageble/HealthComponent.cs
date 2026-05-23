using System;
using System.Collections.Generic;
using UnityEngine;

public class HealthComponent : MonoBehaviour, IDamageable, IHealable, IHealthProvider
{
    [SerializeField] private float _maxHP = 50f;
    private float _currentHP;

    public float CurrentHP => _currentHP;
    public float MaxHP { 
        get => _maxHP;
        set {
            if (value <= 0) return;
            _maxHP = value;
            if (_currentHP > _maxHP) _currentHP = _maxHP;
            OnMaxHealthChanged?.Invoke(_currentHP, _maxHP);
        } }
    public bool IsAlive => _currentHP > 0;

    public event Action<DamageEventArgs> OnDamaged;
    public event Action<HealEventArgs> OnHealed;
    public event Action<float, float> OnMaxHealthChanged;
    public event Action<float, float> OnRevived;
    public event Action OnDied;

    private void Awake()
    {
        _currentHP = _maxHP;
    }

    public void TakeDamage(DamageContext context)
    {
        float previousHP = _currentHP;
        float takenDamage = context.BaseAmount;
        if (context.Target.TryGetComponent<IHaveStats>(out IHaveStats targetStats))
        {
            takenDamage = Mathf.Max(0, context.BaseAmount - targetStats.Stats[StatType.Defense]);
        }

        _currentHP = Mathf.Max(_currentHP - takenDamage, 0f);

        OnDamaged?.Invoke(new DamageEventArgs
        {
            PreviousHP = previousHP,
            CurrentHP = _currentHP,
            MaxHP = _maxHP,
            Context = context
        });

        if (_currentHP <= 0f)
        {
            Debug.Log($"[Health] Invoking OnDied on {name} (InstanceID: {GetInstanceID()}). Subscribers: {OnDied?.GetInvocationList().Length ?? 0}");
            OnDied?.Invoke();
            Debug.Log("[HealthComponent] Daed");
        }
        //Debug.Log($"[HealthComponent] current: {_currentHP}, max: {_maxHP}");
    }

    public void Heal(HealContext context)
    {
        if (!IsAlive) return;

        float previousHP = _currentHP;
        _currentHP = Mathf.Min(_currentHP + context.BaseAmount, _maxHP);
        OnHealed?.Invoke(new HealEventArgs
        {
            PreviousHP = previousHP,
            CurrentHP = _currentHP,
            MaxHP = _maxHP,
            Context = context
        });
    }

    public void Revival(HealContext context)
    {
        _currentHP = context.BaseAmount;
        OnRevived?.Invoke(_currentHP, _maxHP);
    }
}