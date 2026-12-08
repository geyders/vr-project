using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRBaseInteractable))]
public class RayReact : MonoBehaviour
{
    [Header("Що перефарбовувати (якщо пусто - сам об'єкт)")]
    public Renderer[] targets;
    public Color offColor = Color.red;
    public Color onColor = Color.green;
    public Color hoverColor = Color.yellow;

    [Header("Необов'язково")]
    public Light linkedLight;
    public AudioSource sound;

    bool isOn;
    Renderer selfRenderer;
    XRBaseInteractable interactable;

    void Awake()
    {
        interactable = GetComponent<XRBaseInteractable>();
        selfRenderer = GetComponent<Renderer>();
        if (targets == null || targets.Length == 0)
            targets = new[] { selfRenderer };
        Apply();
    }

    void OnEnable()
    {
        interactable.hoverEntered.AddListener(OnHoverEnter);
        interactable.hoverExited.AddListener(OnHoverExit);
        interactable.selectEntered.AddListener(OnSelect);
    }

    void OnDisable()
    {
        interactable.hoverEntered.RemoveListener(OnHoverEnter);
        interactable.hoverExited.RemoveListener(OnHoverExit);
        interactable.selectEntered.RemoveListener(OnSelect);
    }

    void OnHoverEnter(HoverEnterEventArgs a)
    {
        if (selfRenderer) selfRenderer.material.color = hoverColor;
    }

    void OnHoverExit(HoverExitEventArgs a)
    {
        Apply();
    }

    void OnSelect(SelectEnterEventArgs a)
    {
        isOn = !isOn;
        Apply();
        if (linkedLight) linkedLight.enabled = isOn;
        if (sound) sound.Play();
    }

    void Apply()
    {
        foreach (var r in targets)
            if (r) r.material.color = isOn ? onColor : offColor;
        if (selfRenderer && System.Array.IndexOf(targets, selfRenderer) < 0)
            selfRenderer.material.color = isOn ? onColor : offColor;
    }
}