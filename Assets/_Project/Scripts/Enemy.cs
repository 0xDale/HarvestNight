using UnityEngine;

// Простой враг: стоит, пока игрок далеко; подошёл близко — летит к нему.
// Касается игрока — бьёт. Умирает — оставляет облачко и душу.
[RequireComponent(typeof(Rigidbody2D), typeof(Health))]
public class Enemy : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float chaseRange = 5f;
    [SerializeField] private int damage = 1;
    [SerializeField] private GameObject deathEffect; // облачко "пуф"
    [SerializeField] private GameObject dropOnDeath; // что выпадает (душа)
    [SerializeField] private AudioClip deathSound;   // звук смерти
    [SerializeField] private int dropCount = 1;      // сколько душ выпадает

    private Rigidbody2D rb;
    private Transform player;
    private SpriteRenderer sprite;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        sprite = GetComponent<SpriteRenderer>();
        GetComponent<Health>().OnDied += Die;
    }

    // Спавнер настраивает призрака под номер ночи. elite — красный сильный призрак.
    public void Setup(int hp, float speed, int dmg, int drops, bool elite)
    {
        GetComponent<Health>().SetMax(hp);
        moveSpeed = speed;
        damage = dmg;
        dropCount = drops;
        chaseRange = 9f; // ночью они рыщут по всей округе

        if (elite)
        {
            transform.localScale = new Vector3(1.4f, 1.4f, 1f);
            sprite.color = new Color(1f, 0.45f, 0.45f);
            var glow = GetComponentInChildren<UnityEngine.Rendering.Universal.Light2D>();
            if (glow != null) { glow.color = new Color(1f, 0.3f, 0.3f); }
        }
    }

    private void Start()
    {
        // Находим игрока по тегу один раз.
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) { player = p.transform; }
    }

    private void FixedUpdate()
    {
        if (player == null) { rb.linearVelocity = Vector2.zero; return; }

        Vector2 toPlayer = player.position - transform.position;

        if (toPlayer.magnitude < chaseRange)
        {
            rb.linearVelocity = toPlayer.normalized * moveSpeed;
            // Поворачиваем спрайт лицом к игроку.
            if (sprite != null) { sprite.flipX = toPlayer.x < 0; }
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    // Пока касаемся игрока — пытаемся ударить (Health сам не даст бить слишком часто).
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) { return; }
        Health playerHealth = collision.gameObject.GetComponent<Health>();
        if (playerHealth != null) { playerHealth.TakeDamage(damage); }
    }

    private void Die()
    {
        if (deathEffect != null) { Instantiate(deathEffect, transform.position, Quaternion.identity); }
        if (dropOnDeath != null)
        {
            // Несколько душ разбрасываем чуть в стороны.
            for (int i = 0; i < dropCount; i++)
            {
                Vector3 offset = (Vector3)(Random.insideUnitCircle * 0.4f * i);
                Instantiate(dropOnDeath, transform.position + offset, Quaternion.identity);
            }
        }
        if (deathSound != null) { AudioSource.PlayClipAtPoint(deathSound, Camera.main.transform.position); }
        Destroy(gameObject);
    }
}
