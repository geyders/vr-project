using UnityEngine;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private Transform playerCamera;
    [SerializeField] private float distance = 1.7f;
    [SerializeField] private GameObject[] locomotionToDisable;

    [Header("Main buttons")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button infoButton;
    [SerializeField] private Button exitButton;

    [Header("Project info panel")]
    [SerializeField] private GameObject projectInfoPanel;
    [SerializeField] private Button closeInfoButton;

    private void Start()
    {
        PlaceInFrontOfPlayer();
        SetLocomotion(false);
        projectInfoPanel.SetActive(false);

        startButton.onClick.AddListener(StartTour);
        infoButton.onClick.AddListener(OpenProjectInfo);
        closeInfoButton.onClick.AddListener(CloseProjectInfo);
        exitButton.onClick.AddListener(ExitApp);
    }

    private void PlaceInFrontOfPlayer()
    {
        Vector3 forward = playerCamera.forward;
        forward.y = 0f;

        if (forward.sqrMagnitude < 0.001f)
            forward = playerCamera.up;

        forward.Normalize();

        Vector3 position = playerCamera.position + forward * distance;
        position.y = playerCamera.position.y;

        transform.position = position;
        transform.rotation = Quaternion.LookRotation(forward);
    }

    private void StartTour()
    {
        SetLocomotion(true);
        gameObject.SetActive(false);
    }

    private void OpenProjectInfo() => projectInfoPanel.SetActive(true);

    private void CloseProjectInfo() => projectInfoPanel.SetActive(false);

    private void SetLocomotion(bool isEnabled)
    {
        foreach (GameObject provider in locomotionToDisable)
            provider.SetActive(isEnabled);
    }

    private void ExitApp()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}