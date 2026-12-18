using UnityEngine;

public class PlatformAudio : MonoBehaviour
{
    public AK.Wwise.Switch musicSwitch;
    public AK.Wwise.State windState;
    public AK.Wwise.Event musicEvent;
    public AK.Wwise.Event windEvent;

    public float WindSpeed;
    public AK.Wwise.RTPC Wind_Intensity;

    private static bool _started = false;

    private void Awake()
    {
        _started = false;
    }

    private void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.tag == "Player")
        {
            musicSwitch.SetValue(collider.gameObject);

            windState.SetValue();
            Wind_Intensity.SetGlobalValue(WindSpeed);

            if (!_started)
            {
                _started = true;
                musicEvent.Post(collider.gameObject);
                windEvent.Post(collider.gameObject);
            }
        }
    }  
}
