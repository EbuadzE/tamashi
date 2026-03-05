using UnityEngine;



public class Enemy : MonoBehaviour, IDamageable
{
    [SerializeField] int maxHealth = 100;
    [SerializeField] Animator animator;
    [Header("Sound effects")]
    [SerializeField] private AudioClip TakeHitClip;
    [SerializeField] private AudioClip Diing;
    
   
    
    private int currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log($"{gameObject.name} took {damage} damage. Remaining HP: {currentHealth}");
        animator.SetTrigger("Takedamage");
        AudioManager.Instance.PlaySFX(TakeHitClip);
        if (currentHealth <= 0)
            Die();
    }

    private void Die()
    {
    animator.SetTrigger("Die");
    GetComponent<EnemyAI>().enabled = false;
    GetComponent<Collider>().enabled = false;
    GetComponent<UnityEngine.AI.NavMeshAgent>().enabled = false;
    AudioManager.Instance.PlaySFX(Diing);

    Destroy(gameObject, 5f);
        
    }

   
}