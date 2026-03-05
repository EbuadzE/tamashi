using UnityEngine;

public class WeaponDamage : MonoBehaviour
{
    [Header("Weapon Settings")]
    [SerializeField] int damage = 25;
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

    // Layer filter
    if (((1 << other.gameObject.layer) & enemyLayers) == 0)
        return;

    // საკუთარი თავის დაზიანების დაცვა
    if (other.transform.root == transform.root)
        return;

    // IDamageable check
    if (other.transform.root.TryGetComponent<IDamageable>(out var damageable))
    {
        Transform target = other.transform.root;

        // 🔹 Directional Damage / Backstab check
        Vector3 playerDirection =
            (transform.root.position - target.position).normalized;

        float angle = Vector3.Angle(target.forward, playerDirection);

        int finalDamage = damage;

        // 🔹 თუ მოთამაშე მტრის უკან არის
        if (angle > 120f)
        {
            finalDamage = 999;
            Debug.Log("Backstab!");
        }

        damageable.TakeDamage(finalDamage);
    }
}

     


    
}