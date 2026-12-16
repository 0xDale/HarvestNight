using UnityEngine;

// Удар косой: по кнопке Attack бьём всех врагов в круге перед собой.
public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField] private float range = 0.8f;    // насколько далеко перед игроком центр удара
    [SerializeField] private float radius = 0.7f;   // размер зоны удара
    [SerializeField] private float cooldown = 0.4f; // пауза между ударами
    // След косы под каждое направление (кадры совпадают с анимацией удара)
    [SerializeField] private GameObject slashDown;
    [SerializeField] private GameObject slashUp;
    [SerializeField] private GameObject slashSide;
    [SerializeField] private AudioClip swingSound;   // звук взмаха
    [SerializeField] private AudioClip hitSound;     // звук попадания

    private InputSystem_Actions input;
    private PlayerController controller;
    private Animator animator;
    private float nextAttackTime;

    private void Awake()
    {
        controller = GetComponent<PlayerController>();
        animator = GetComponent<Animator>();
        input = new InputSystem_Actions();
    }

    private void OnEnable() { input.Player.Enable(); }
    private void OnDisable() { input.Player.Disable(); }
    private void OnDestroy() { input.Dispose(); }

    private void Update()
    {
        // WasPressedThisFrame — сработает один раз на нажатие (ЛКМ или Enter).
        if (input.Player.Attack.WasPressedThisFrame() && Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + cooldown;
            Attack();
        }
    }

    public int Damage => damage;

    // Улучшение "Wide Swing": удар достаёт дальше и шире.
    public void UpgradeRadius(float amount)
    {
        radius += amount;
        range += amount * 0.5f;
    }

    // Улучшение косы из магазина.
    public void UpgradeDamage(int amount)
    {
        damage += amount;
    }

    private void Attack()
    {
        // Точка удара — перед игроком, туда, куда он смотрит.
        Vector2 hitPoint = (Vector2)transform.position + controller.FacingDirection.normalized * range;

        // Запускаем анимацию взмаха у персонажа.
        animator.SetTrigger("Attack");
        PlaySound(swingSound);

        SpawnSlash();

        Collider2D[] hits = Physics2D.OverlapCircleAll(hitPoint, radius);
        foreach (Collider2D hit in hits)
        {
            if (hit.gameObject == gameObject) { continue; } // себя не бьём
            if (hit.GetComponent<Enemy>() == null) { continue; } // бьём только врагов
            hit.GetComponent<Health>().TakeDamage(damage);
            PlaySound(hitSound);
        }
    }

    // Проигрывает звук рядом с камерой (там стоит "уши" — AudioListener).
    // След косы рисуется прямо на персонаже и повторяет движение лезвия.
    private void SpawnSlash()
    {
        Vector2 dir = controller.FacingDirection;
        GameObject prefab;
        if (Mathf.Abs(dir.x) >= Mathf.Abs(dir.y)) { prefab = slashSide; }
        else if (dir.y > 0) { prefab = slashUp; }
        else { prefab = slashDown; }

        if (prefab == null) { return; }
        GameObject fx = Instantiate(prefab, transform.position, Quaternion.identity, transform);

        // Смотрим влево — зеркалим след, как и самого персонажа.
        if (prefab == slashSide && dir.x < 0)
        {
            fx.transform.localScale = new Vector3(-1f, 1f, 1f);
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null) { AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position); }
    }

    // Рисует зону удара в окне Scene, чтобы было видно (только в редакторе).
    private void OnDrawGizmosSelected()
    {
        if (controller == null) { return; }
        Gizmos.color = Color.red;
        Vector2 hitPoint = (Vector2)transform.position + controller.FacingDirection.normalized * range;
        Gizmos.DrawWireSphere(hitPoint, radius);
    }
}
