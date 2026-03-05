using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class playerHealt : MonoBehaviour,IDamageable
{
    [SerializeField] Animator animator;
    [SerializeField] int maxHealth = 200;

    [Header("Sound effects")]
    [SerializeField] private AudioClip TakeHitClip;
    private int currentHealth;
    bool defending;
    void Update()
    {
       HandleDefend();
    }

    void HandleDefend()
{
    defending = Input.GetMouseButton(1);
    animator.SetBool("defending", defending);
}

    private void Awake()
    {
        currentHealth = maxHealth;
    }

   
    public void TakeDamage(int damage)
    {
        if (defending)
        {
            Debug.Log("enemy attack blocked");
            return;
        }
        else
        {
            currentHealth -= damage;
            Debug.Log($"{gameObject.name} took {damage} damage. Remaining HP: {currentHealth}");
            AudioManager.Instance.PlaySFX(TakeHitClip);
        }

        

        if (currentHealth <= 0)
            Die();
    }

    IEnumerator LoadMenuAfterDelay()
    {
        yield return new WaitForSeconds(5f);

        SceneManager.LoadScene(0); 
    }
    private void Die()
    {
        animator.SetTrigger("Die");
        Debug.Log($"{gameObject.name} died!");

        GetComponent<Player>().enabled = false;
        GetComponent<Collider>().enabled = false;
        GetComponent<Rigidbody>().isKinematic = true;

        StartCoroutine(LoadMenuAfterDelay());
    }
   
}
