using UnityEngine;

public class PlayerWater : MonoBehaviour
{
    public int damageToPlayer = 9999;
    public bool destroyOnCollision = false;

    private void OnCollisionEnter(Collision hit)
    {
        if (hit.gameObject.tag == "Water")
        {
            DealDamageToPlayer(hit.collider);
        }

        if (destroyOnCollision) Destroy(gameObject);
    }

    private void DealDamageToPlayer(Collider playerCollider)
    {
        Health playerHealth = GetComponent<Health>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damageToPlayer);
        }
    }
}
