
using UnityEngine;

public class LampSwitch : MonoBehaviour
{
    [Header("Lamp Light")]
    [SerializeField] private Light lampLight;

    [Header("Switch Sounds")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip switchOnSound;
    [SerializeField] private AudioClip switchOffSound;

    private void Start()
    {
        if (lampLight != null)
        {
            lampLight.enabled = false;
        }
    }

    public void ToggleLight()
    {
        Debug.Log("SWITCH PRESSED!");
        if (lampLight == null)
        {
            Debug.LogError("Lamp Light is not assigned!");
            return;
        }

        lampLight.enabled = !lampLight.enabled;

        AudioClip sound = lampLight.enabled
            ? switchOnSound
            : switchOffSound;

        if (audioSource != null && sound != null)
        {
            audioSource.PlayOneShot(sound);
        }

        Debug.Log("Lamp is " + (lampLight.enabled ? "ON" : "OFF"));
    }
}
