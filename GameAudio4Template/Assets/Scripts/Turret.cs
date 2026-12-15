using UnityEngine;

public class Turret : MonoBehaviour
{
    public EnemyShooter enemyShooter;
    public int damageToTurret = 50;

    private void OnCollisionEnter(Collision hit)
    {
        if (hit.gameObject.tag == "Paintball")
        {
            DealDamageToTurret(hit.collider);
        }
    }

    private void DealDamageToTurret(Collider paintballCollider)
    {
        Health turretHealth = GetComponent<Health>();
        if (turretHealth != null)
        {
            turretHealth.TakeDamage(damageToTurret);
        }
    }

    public void Kill()
    {
        Destroy(enemyShooter.gameObject);
        GetComponent<Renderer>().material.color = Color.red;
    }
}
