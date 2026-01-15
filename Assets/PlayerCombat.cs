using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public Animator animator;
    public KeyCode attackKey = KeyCode.F;
    public Transform attackPoint;
    public float attackRange = 0.5f;
    public LayerMask enemyLayers;
    public int attackDamage = 20;
    public float knockbackForce = 10f;

    public float attackRate = 2f;
    private float nextAttackTime = 0f;

    public AudioSource audioSource;
    public AudioClip swingSound;
    public AudioClip hitSound;
    public GameObject hitEffectPrefab;

    // --- NEW: Reference to the Camera Shake script ---
    public CameraShake camShake;

    void Start()
    {
        animator = GetComponent<Animator>();
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Time.time >= nextAttackTime)
        {
            if (Input.GetKeyDown(attackKey))
            {
                Attack();
                nextAttackTime = Time.time + 1f / attackRate;
            }
        }
    }

    void Attack()
    {
        if (swingSound != null) audioSource.PlayOneShot(swingSound);
        animator.SetTrigger("Attack");

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

        foreach (Collider2D enemy in hitEnemies)
        {
            EnemyHealth healthScript = enemy.GetComponent<EnemyHealth>();
            if (healthScript != null)
            {
                healthScript.TakeDamage(attackDamage);

                if (hitSound != null) audioSource.PlayOneShot(hitSound);

                if (hitEffectPrefab != null)
                {
                    GameObject effect = Instantiate(hitEffectPrefab, enemy.transform.position, Quaternion.identity);
                    Destroy(effect, 1f);
                }

                // --- NEW: TRIGGER THE SHAKE ---
                if (camShake != null)
                {
                    camShake.TriggerShake();
                }

                PlayerMovement enemyMove = enemy.GetComponent<PlayerMovement>();
                if (enemyMove != null)
                {
                    Vector2 direction = (enemy.transform.position - transform.position).normalized;
                    Vector2 force = new Vector2(direction.x, 0.2f) * knockbackForce;
                    enemyMove.GetKnockedBack(force);
                }
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
