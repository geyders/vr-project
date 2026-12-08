using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable), typeof(AudioSource))]
public class PaperSound : MonoBehaviour
{
    public AudioClip pickUpClip;
    public AudioClip putDownClip;

    XRGrabInteractable grab;
    AudioSource source;
    bool waitingForLanding;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        source = GetComponent<AudioSource>();
    }

    void OnEnable()
    {
        grab.selectEntered.AddListener(OnGrab);
        grab.selectExited.AddListener(OnRelease);
    }

    void OnDisable()
    {
        grab.selectEntered.RemoveListener(OnGrab);
        grab.selectExited.RemoveListener(OnRelease);
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        waitingForLanding = false;
        if (pickUpClip != null) source.PlayOneShot(pickUpClip);
    }

    void OnRelease(SelectExitEventArgs args)
    {
        waitingForLanding = true;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!waitingForLanding) return;
        waitingForLanding = false;
        if (putDownClip != null) source.PlayOneShot(putDownClip);
    }
}