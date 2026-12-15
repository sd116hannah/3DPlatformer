using UnityEngine;

public class PlatformAudio : MonoBehaviour
{
    public AK.Wwise.Event musicEvent;
    public AK.Wwise.Event windEvent;

    private void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.tag == "Player")
        {
            musicEvent.Post(gameObject);
            windEvent.Post(gameObject);
        }
    }

    private void OnTriggerExit(Collider collider)
    {
        if (collider.gameObject.tag == "Player")
        {
            musicEvent.Stop(gameObject);
            windEvent.Stop(gameObject);
        }
    }
}
