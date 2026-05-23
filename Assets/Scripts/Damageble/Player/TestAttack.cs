using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class TestAttack : MonoBehaviour, ICombatSource
{
    GameObject owner;
    public GameObject Owner => owner;
    Faction faction;
    public Faction Faction => faction;
    int level = 1;
    public int Level => level;
    public bool IsValid { get; } = true;

    private Dictionary<StatType, float> _stats;

    private PlayerInputs _input;
    private Collider[] _hitBuffer;   // Кэш для OverlapSphereNonAlloc

    [SerializeField] private Inventory _inventory;
    [SerializeField] private GameObject _damageArea;
    private SpriteRenderer _damageSprite;
    private float _showDamageAreaTime = 0.5f;

    private void Awake()
    {
        owner = gameObject;
        faction = Faction.Player;
        level = 1;

        _input = new PlayerInputs();
        _hitBuffer = new Collider[16];

        _damageSprite = _damageArea.GetComponent<SpriteRenderer>();
        _damageSprite.color = new Color(1, 0, 0, 0);

        GameManager.OnInventoryUpdate += GameStateChanged;
        GameManager.OnPlayerLiveStatusUpdate += GameStateChanged;
    }
    private void Start()
    {
        _stats = GetComponent<PlayerStats>().Stats;
        _damageArea.transform.localScale = Vector3.one * _stats[StatType.AttackRange] * 2;
    }
    private void OnEnable()
    {
        _input.Player.Attack.performed += OnAttackPressed;
        _input.Player.Enable();
    }
    private void OnDisable()
    {
        _input.Player.Attack.performed -= OnAttackPressed;
        _input.Player.Disable();
    }

    private void OnAttackPressed(InputAction.CallbackContext ctx)
    {
        StopAllCoroutines();
        StartCoroutine(ShowDamageArea());
        // 1. Находим все коллайдеры в радиусе (без выделения памяти)
        int hitCount = Physics.OverlapSphereNonAlloc(
            transform.position,
            _stats[StatType.AttackRange],
            _hitBuffer
        );

        // 2. Фильтруем и наносим урон
        for (int i = 0; i < hitCount; i++)
        {
            // Игнорируем самого игрока, если его коллайдер попал в сферу
            if (_hitBuffer[i].transform == transform) continue;

            // Проверяем наличие интерфейса
            if (_hitBuffer[i].TryGetComponent<IDamageable>(out var damageable))
            {
                float finalDamage = _stats[StatType.Attack];
                damageable.TakeDamage(new DamageContext(this, finalDamage, _hitBuffer[i].transform));
            }
        }
    }
    private IEnumerator ShowDamageArea()
    {
        float elapsed = 0f;
        while (elapsed < _showDamageAreaTime)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / _showDamageAreaTime);

            // Плавное изменение только альфа-канала
            _damageSprite.color = Color.Lerp(Color.red, new Color(1, 0, 0, 0), t);

            yield return null;
        }

        // Гарантируем точное значение 0 в конце
        _damageSprite.color = new Color(1, 0, 0, 0);
    }
    private void GameStateChanged(bool lockAttack)
    {
        if (lockAttack)
            _input.Player.Disable();
        else
            _input.Player.Enable();
    }

    // Визуализация радиуса в Scene View
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1, 0, 0, 0.8f);
        Gizmos.DrawWireSphere(transform.position, _stats[StatType.AttackRange]);
    }

    private void OnDestroy()
    {
        GameManager.OnInventoryUpdate -= GameStateChanged;
        GameManager.OnPlayerLiveStatusUpdate -= GameStateChanged;
    }

    public float GetFlatBonus(DamageType type) => 0f;
    public float GetMultiplier(DamageType type)=> 1f;
    public float GetArmorPenetration(DamageType type) => 0f;
}
