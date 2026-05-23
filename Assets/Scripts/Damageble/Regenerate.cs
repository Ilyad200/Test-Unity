using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Regenerate : MonoBehaviour
{
    private IHealable _healable;
    private IHealthProvider _healthProvider;
    private PlayerStats _stats;
    private bool _isRegenerating = false;

    private void Awake()
    {
        _healable = GetComponent<IHealable>();
        _healthProvider = GetComponent<IHealthProvider>();
        _stats = GetComponent<PlayerStats>();
    }
    void OnEnable()
    {
        StartRegen();
    }
    private void OnDisable()
    {
        StopRegen();
    }
    private IEnumerator Regeneration()
    {
        while(_healthProvider.IsAlive)
        {
            yield return new WaitForSeconds(5f);
            _healable.Heal(new HealContext(null, _stats.Stats[StatType.Regeneration]));
            Debug.Log($"[Regen] regeneration: {StatType.Regeneration}");
        }
    }
    public void StartRegen()
    {
        Debug.Log($"[Regen] is regeneration: {_isRegenerating}");
        if (!_isRegenerating)
        {
            Debug.Log($"[Regen] regeneration is start");
            StartCoroutine(Regeneration());
            _isRegenerating = true;
        }
    }
    public void StopRegen()
    {
        StopCoroutine(Regeneration());
        _isRegenerating = false;
    }
}
