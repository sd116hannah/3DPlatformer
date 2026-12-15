using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int damageToPlayer = 2;
    private float timer = 0f;
    private Health playerHealth;

    private void Update()
    {
        if (playerHealth == null) return;

        timer += Time.deltaTime;
        // hit every one sec
        if (timer >= 1f)
        {
            playerHealth.TakeDamage(damageToPlayer);
            timer = 0f;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            playerHealth = collision.gameObject.GetComponent<Health>();
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            playerHealth = null;
        }
    }
}
