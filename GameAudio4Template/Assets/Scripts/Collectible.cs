using UnityEngine;

public class Collectible : MonoBehaviour, ICollectible
{
    public void Collect()
    {
        GameManager.Instance.AddScore();
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.tag == "Player")
        {
            Collect();
        }
    }
}
