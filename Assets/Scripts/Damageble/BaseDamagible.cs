using NUnit.Framework;
using System;
using UnityEngine;

public class BaseDamageble : MonoBehaviour//, IDamageable, IHealthProvider
{
    protected float maxHP = 50;
    protected float currentHP;

    public float CurrentHP => currentHP;
    public float MaxHP => maxHP;

    public event Action<float, float> OnDamaged;
    public event Action<float, float> OnHealed;

    private EntityDrops drops;

    private void Awake()
    {
        drops = GetComponent<EntityDrops>();
        currentHP = maxHP;
    }

    public void TakeDamage(float damage)
    {
        currentHP = Mathf.Max(currentHP - damage, 0);
        OnDamaged.Invoke(currentHP, maxHP);
        if (currentHP <= 0)
        {
            Die();
        }

        Debug.Log($"{name} take {damage} damage. Current HP = {currentHP}");
    }

    public void Heal(float heal)
    {
        currentHP = Mathf.Min(currentHP + heal, maxHP);

        OnHealed.Invoke(currentHP, maxHP);
    }

    private void Die()
    {
        Heal(maxHP);
        drops.DropItems();
    }
}
