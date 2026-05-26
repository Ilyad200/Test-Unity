using UnityEngine;

public interface IHealable
{
    void Heal(float amount);

    float MaxHP { get; }
    float CurrentHP { get; }
}
