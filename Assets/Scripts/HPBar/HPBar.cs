using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.ShaderGraph;
using UnityEngine;
using UnityEngine.UI;

public abstract class HPBar : MonoBehaviour
{
    [SerializeField] protected GameObject parent;


    protected IHealthProvider healthProvider;
    protected float maxWidth;
    public RectTransform fillRect;
    public RectTransform backFillRect;
    public Image image;
    public TextMeshProUGUI healthText;
    protected float visualHP;
    protected float lerpSpeed = 2f;

    protected Coroutine animationCoroutine;

    protected virtual void Awake()
    {
        if (parent == null) parent = transform.parent.gameObject;

        healthProvider = parent.GetComponentInParent<IHealthProvider>();

        maxWidth = fillRect.rect.width;
    }
    protected virtual void Start()
    {
        visualHP = healthProvider.MaxHP;
    }

    protected void OnEnable()
    {
        healthProvider.OnDamaged += Damaging;
        healthProvider.OnHealed += Healing;
        healthProvider.OnMaxHealthChanged += HealthChange;
        healthProvider.OnRevived += Revived;
    }
    protected void OnDisable()
    {
        healthProvider.OnDamaged += Damaging;
        healthProvider.OnHealed -= Healing;
        healthProvider.OnMaxHealthChanged -= HealthChange;
        healthProvider.OnRevived -= Revived;
    }

    protected void Revived(float current, float max)
    {
        if (animationCoroutine != null) StopCoroutine(animationCoroutine);
        visualHP = current;
        float percent = current / max;
        fillRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, maxWidth * percent);
        backFillRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, maxWidth * percent);

        healthText.text = $"{Mathf.CeilToInt(current)}/{max}";
    }

    protected void HealthChange(float current, float max)
    {
        float percent = current / max;
        if (current <= visualHP)
        {
            fillRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, maxWidth * percent);
        }
        else
        {
            backFillRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, maxWidth * percent);
        }

        healthText.text = $"{Mathf.CeilToInt(current)}/{max}";

        if (animationCoroutine != null) StopCoroutine(animationCoroutine);
        animationCoroutine = StartCoroutine(SmoothDepletion(current, max));
    }
    protected void Healing(HealEventArgs args)
    {
        //Debug.Log("[HPBar] Healing {" + args.CurrentHP + "}");
        image.color = new Color(0, 0.8f, 0);
        HealthChange(args.CurrentHP, args.MaxHP);
    }
    protected void Damaging(DamageEventArgs args)
    {
        //Debug.Log("[HPBar] Damaging {" + args.CurrentHP + "}");
        image.color = Color.darkRed;
        HealthChange(args.CurrentHP, args.MaxHP);
    }

    protected IEnumerator SmoothDepletion(float targetHP, float max)
    {
        bool isHealing = targetHP > visualHP;

        float startHP = visualHP;

        float t = 0f;
        while (t < 1f)
        {
            visualHP = Mathf.Lerp(startHP, targetHP, t);
            t += Time.deltaTime * lerpSpeed;
            UpdateView(isHealing, max);
            yield return null;
        }
        visualHP = targetHP;
        UpdateView(isHealing, max);
    }
    protected void UpdateView(bool isHealing, float max)
    {
        float percent = visualHP / max;

        if (isHealing)
        {
            fillRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, maxWidth * percent);
        }
        else
        {
            backFillRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, maxWidth * percent);
        }

        //backFillRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, maxWidth * percent);
        //if (fillRect != null && isHealing)
        //{
        //    fillRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, maxWidth * percent);
        //}
    }
}
