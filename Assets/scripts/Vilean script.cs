using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class Vileanscript : MonoBehaviour, IDamageable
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

    IEnumerator LoadEndsceneAfterDelay()
    {
        yield return new WaitForSeconds(5f);

        SceneManager.LoadScene(2); 
    }
    private void Die()
    {
    animator.SetTrigger("Die");
    GetComponent<Collider>().enabled = false;
    AudioManager.Instance.PlaySFX(Diing);

    StartCoroutine(LoadEndsceneAfterDelay());

        
    }
}
