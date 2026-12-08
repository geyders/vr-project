using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;

public class SnapAngleSwitcher : MonoBehaviour
{
    public SnapTurnProvider snapTurn;
    public float[] angles = { 30f, 45f, 90f };
    public int startIndex = 1;

    int index;

    void Start()
    {
        SetIndex(startIndex);
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;
        if (kb.digit1Key.wasPressedThisFrame) SetIndex(0);
        if (kb.digit2Key.wasPressedThisFrame) SetIndex(1);
        if (kb.digit3Key.wasPressedThisFrame) SetIndex(2);
    }

    // можна викликати з UI-кнопки: On Click -> SetIndex(0/1/2)
    public void SetIndex(int i)
    {
        index = Mathf.Clamp(i, 0, angles.Length - 1);
        snapTurn.turnAmount = angles[index];
        Debug.Log("Snap Turn angle: " + angles[index]);
    }

    public void Next()
    {
        SetIndex((index + 1) % angles.Length);
    }
}