using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class SocketReact : MonoBehaviour
{
    public Renderer screen;
    public Color placedColor = Color.green;
    public Color emptyColor = Color.cyan;

    XRSocketInteractor socket;

    void Awake()
    {
        socket = GetComponent<XRSocketInteractor>();
        if (socket == null)
            Debug.LogError("SocketReact: на цьому об'єкті немає XR Socket Interactor: " + name);
        if (screen == null)
            Debug.LogError("SocketReact: поле Screen порожнє!");
    }

    void OnEnable()
    {
        if (socket == null) return;
        socket.selectEntered.AddListener(OnPlaced);
        socket.selectExited.AddListener(OnRemoved);
    }

    void OnDisable()
    {
        if (socket == null) return;
        socket.selectEntered.RemoveListener(OnPlaced);
        socket.selectExited.RemoveListener(OnRemoved);
    }

    void OnPlaced(SelectEnterEventArgs a)
    {
        Debug.Log("Socket: предмет вставлено");
        SetColor(placedColor);
    }

    void OnRemoved(SelectExitEventArgs a)
    {
        Debug.Log("Socket: предмет вийняли");
        SetColor(emptyColor);
    }

    void SetColor(Color c)
    {
        if (!screen) return;
        c.a = 1f;
        var m = screen.material;
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        if (m.HasProperty("_EmissionColor"))
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", c);
        }
    }
}