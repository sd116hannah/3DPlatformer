using UnityEngine;

public class PlayerDamage : MonoBehaviour, IHittable
{
    public int paintballDamageToPlayer = 5;

    private void Start()
    {
        Health playerHealth = GetComponent<Health>();
        if (playerHealth != null)
        {
            playerHealth.onDeath.AddListener(Die);
        }
    }

    public void OnPaintballHit(Color paintColor, Vector3 hitPoint)
    {
        Health turretHealth = GetComponent<Health>();
        if (turretHealth != null)
        {
            turretHealth.TakeDamage(paintballDamageToPlayer);
        }

        // AudioManager.Instance.PlayOneShotSound("BulletHit", gameObject);
    }

    private void Die()
    {
        GameManager.Instance.OpenSceneLose();
    }
}
