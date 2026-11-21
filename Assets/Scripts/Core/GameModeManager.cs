
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;

public class GameModeManager : MonoBehaviour
{
    public enum GameMode
    {
        VR,
        Phone
    }

    [Header("Menu")]
    [SerializeField] private GameObject mainMenuPanel;

    [Header("Buttons")]
    [SerializeField] private Button vrModeButton;
    [SerializeField] private Button phoneModeButton;
    [SerializeField] private Button startButton;

    [Header("Selection Outlines")]
    [SerializeField] private Outline vrOutline;
    [SerializeField] private Outline phoneOutline;

    [SerializeField] private FarmModeController farmModeController;

    public GameMode SelectedMode { get; private set; } = GameMode.Phone;

    private void Start()
    {
        vrModeButton.onClick.AddListener(() => SelectMode(GameMode.VR));
        phoneModeButton.onClick.AddListener(() => SelectMode(GameMode.Phone));
        startButton.onClick.AddListener(StartGame);

        SelectMode(GameMode.Phone);
    }

    private void SelectMode(GameMode mode)
    {
        SelectedMode = mode;

        vrOutline.enabled = mode == GameMode.VR;
        phoneOutline.enabled = mode == GameMode.Phone;

        UnityEngine.Debug.Log("Selected mode: " + mode);
    }

private void StartGame()
{
    if (SelectedMode == GameMode.VR)
    {
        farmModeController.StartVRMode();
    }
    else
    {
        farmModeController.StartPhoneMode();
    }
}
}
