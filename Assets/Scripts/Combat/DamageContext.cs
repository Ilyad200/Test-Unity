using UnityEngine;

public class DamageContext
{
    public GameObject Source { get; private set; }
    public float BaseAmount { get; private set; }
    public Transform Target { get; private set; }

    public DamageContext(GameObject source, float amount, Transform target)
    {
        Source = source;
        BaseAmount = amount;
        Target = target;
    }
}
