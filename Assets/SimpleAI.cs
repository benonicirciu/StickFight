using UnityEngine;
using System.Collections;

public class SimpleAI : MonoBehaviour
{
    [Header("Settings")]
    public Transform targetPlayer;
    public float speed = 3f;
    public float attackRange = 1.5f;
    public float attackCooldown = 1f;
    
    [Header("Difficulty Balance")]
    public float reactionDelay = 0.35f;

    [Header("Combat")]
    public Transform attackPoint;
    public float attackRadius = 0.5f;
    public LayerMask enemyLayers;
    public int damage = 20;

    [Header("Audio")]
    public AudioClip attackSound; // NEW: Drag your "Swing" sound here
    private AudioSource audioSource;

    // State Variables
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRend;
    private float nextAttackTime = 0f;
    private bool isAttacking = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRend = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>(); // Get the Audio Source from the player
        
        if (targetPlayer == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) targetPlayer = player.transform;
        }
    }

    void Update()
    {
        if (isAttacking) return;
        if (targetPlayer == null) return;

        float distToPlayer = Vector2.Distance(transform.position, targetPlayer.position);

        if (distToPlayer > attackRange)
        {
            ChasePlayer();
        }
        else
        {
            StopAndAttack();
        }
    }

    void ChasePlayer()
    {
        if (transform.position.x < targetPlayer.position.x)
        {
            rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);
        }
        else
        {
            rb.linearVelocity = new Vector2(-speed, rb.linearVelocity.y);
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);
        }
        anim.SetFloat("Speed", 1f);
    }

    void StopAndAttack()
    {
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        anim.SetFloat("Speed", 0f);

        if (Time.time >= nextAttackTime)
        {
            StartCoroutine(AttackWithDelay());
        }
    }

    IEnumerator AttackWithDelay()
    {
        isAttacking = true;
        
        // Warn the player (Red Flash)
        if(spriteRend != null) spriteRend.color = Color.red;

        // Wait for reaction time
        yield return new WaitForSeconds(reactionDelay);

        // ATTACK!
        PerformAttack();
        
        // Reset Color
        if(spriteRend != null) spriteRend.color = Color.white;

        nextAttackTime = Time.time + attackCooldown;
        yield return new WaitForSeconds(0.3f); 
        isAttacking = false;
    }

    void PerformAttack()
    {
        anim.SetTrigger("Attack");
        
        // Play Sound (NEW CODE)
        if (audioSource != null && attackSound != null)
        {
            audioSource.PlayOneShot(attackSound);
        }

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, enemyLayers);

        foreach(Collider2D enemy in hitEnemies)
        {
            if(enemy.GetComponent<EnemyHealth>() != null)
            {
                enemy.GetComponent<EnemyHealth>().TakeDamage(damage);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }
}