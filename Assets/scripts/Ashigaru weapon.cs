using UnityEngine;

public class Ashigaruweapon : MonoBehaviour
{
    [SerializeField] int damage = 20;
    public LayerMask enemyLayers;  // Layer filtering for enemies

    private bool canDealDamage = false;


    public void EnableDamage()
    {
        canDealDamage = true;
    }

    public void DisableDamage()
    {
        canDealDamage = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!canDealDamage) return;

        // Layer-based filtering: მხოლოდ enemy layer-ებს ვამუშავებთ
        if (((1 << other.gameObject.layer) & enemyLayers) == 0) return;

        // Damage application
        if (other.TryGetComponent<playerHealt>(out var player))
        {
            
            player.TakeDamage(damage);
        }
    }
}
