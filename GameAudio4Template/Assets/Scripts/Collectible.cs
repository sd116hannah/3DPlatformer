using UnityEngine;

public class Collectible : MonoBehaviour, ICollectible
{
    public AK.Wwise.Event CoinCollectible;

    public void Collect()
    {
        CoinCollectible.Post(gameObject);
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
