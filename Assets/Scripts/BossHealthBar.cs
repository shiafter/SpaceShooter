using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossHealthBar : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform fillBarRect;
    [SerializeField] private RectTransform trailRect;
    [SerializeField] private Image healthbarFill;
    [SerializeField] private Image trailFill;
    [SerializeField] private TMP_Text bossName;

    [Header("Colors")]
    [SerializeField] private Color escalatedColor = new Color32(229, 97,80, 255);

    [Header("Motion")]
    [SerializeField] float fillSpeed = 1.5f;
    [SerializeField] float trailDelay = 0.4f;
    [SerializeField] float trailSpeed = 0.5f;
    [SerializeField] float fadeSpeed = 4f;
    [SerializeField] float hideDelay = 1f;

    private CanvasGroup group;
    private BossController boss;
    private float target, front, trail;
    private float trailTimer, hideTimer = -1f;
    private float targetAlpha;
    private Color targetColor;

    private void Awake()
    {
        group = GetComponent<CanvasGroup>();
        group.alpha = 0;
        group.interactable = false;
        group.blocksRaycasts = false;
        ApplyFill();
    }
    private void OnEnable()
    {
        BossController.OnBossSpawn += Bind;
    }
    private void OnDisable()
    {
        BossController.OnBossSpawn -= Bind;
        UnBind();
    }
    private void Bind(BossController boss)
    {
        UnBind();
        boss = boss;
        boss.OnHealthChanged += OnHealth;
        boss.OnEscalated += OnEscalated;
        boss.OnStateChanged += OnState;

        if(bossName != null && boss.Data != null) bossName.text = boss.Data.bossName;

        front = trail = 0f;
        target = boss.HealthNormalized;
        trailTimer = 0;
        hideTimer = -1f;
        targetColor = Color.white;
        if(healthbarFill != null)
        {
            healthbarFill.color = Color.white;
        }
        targetAlpha = 1f;
        ApplyFill();
    }
    private void UnBind()
    {
        if(boss == null) return;
        boss.OnHealthChanged -= OnHealth;
        boss.OnEscalated -= OnEscalated;
        boss.OnStateChanged -= OnState;
        boss = null;
    }
    private void OnHealth(float normalized)
    {
        target = normalized;
        trailTimer = trailDelay;
    }
    private void OnEscalated() => targetColor = escalatedColor;
    private void OnState(BossState state)
    {
        if (state == BossState.Dying) hideTimer = hideDelay;
    }
    private void Update()
    {
        float deltaTime = Time.deltaTime;

        front = Mathf.MoveTowards(front, target, fillSpeed * deltaTime);

        if(trail < front)
        {
            trail = front;
        }else if(trailTimer > 0f)
        {
            trailTimer -= deltaTime;
        }
        else
        {
            trail = Mathf.MoveTowards(trail, front, trailSpeed * deltaTime);
        }
        ApplyFill();

        if (healthbarFill != null) healthbarFill.color = Color.Lerp(healthbarFill.color, targetColor, deltaTime * 8f);

        if(hideTimer >-0f)
        {
            hideTimer -=  deltaTime;
            if(hideTimer < 0f)
            {
                targetAlpha = 0f;
                UnBind();
            }
        }
        group.alpha = Mathf.MoveTowards(group.alpha, targetAlpha, fadeSpeed * deltaTime);
    }
    private void ApplyFill()
    {
        //SetWidth(fillBarRect, front);
        //SetWidth(trailRect, trail);
        healthbarFill.fillAmount = front;
        trailFill.fillAmount = trail;
    }
    //private void SetWidth(RectTransform rect, float value)
    //{
    //    if (rect == null) return;
    //    rect.anchorMin = Vector2.zero;
    //    rect.anchorMax = new Vector2(Mathf.Clamp01(value), 0f);
    //    rect.offsetMin = Vector2.zero;
    //    rect.offsetMax = Vector2.zero;
    //}
}
