using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Cinemachine; // Required for Cinemachine functionality

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Player Settings")]
    public GameObject player;  // Assign Player object in Inspector

    [Header("UI Elements")]
    public GameObject pauseMenu;
    public GameObject pauseButton;
    public GameObject GameOverPanel;
    public GameObject fruitsDisplay;
    public GameObject boxesDisplay;
    public GameObject heartContainer;
    public GameObject WinnerPanel;
    public GameObject CreditsPanel;

    [Header("Cinemachine Settings")]
    public CinemachineConfiner2D cinemachineConfiner;
    public CinemachineVirtualCamera cinemachineVirtualCamera;
    public GameObject CinemachineColliderLevel1;
    public GameObject CinemachineColliderLevel2;
    public GameObject CinemachineColliderLevel3;

    [SerializeField] float OrthoSize = 10f;

    private Vector3 spawnPosition;

    private void Awake()
    {
        // Singleton Pattern
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Persist across scenes
            SceneManager.sceneLoaded += OnSceneLoaded; // Ensure settings update when a new level loads
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        SetLevelSettings();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SetLevelSettings();
        ResetCollectibles();
        ResetPlayerHealth();
        UpdateCinemachineConfiner();
        AdjustCameraSize();
    }

    private void SetLevelSettings()
    {
        int currentLevel = SceneManager.GetActiveScene().buildIndex;

        // Disable PauseMenu and PauseButton in Main Menu (Assuming Main Menu is Scene 0)
        if (currentLevel == 0)
        {
            if (pauseMenu != null) pauseMenu.SetActive(false);
            if (pauseButton != null) pauseButton.SetActive(false);
            if (GameOverPanel != null) GameOverPanel.SetActive(false);
            if (fruitsDisplay != null) fruitsDisplay.SetActive(false);
            if (heartContainer != null) heartContainer.SetActive(false);
            if (WinnerPanel != null) WinnerPanel.SetActive(false);
            if (player != null) player.SetActive(false);
            if (CreditsPanel != null) CreditsPanel.SetActive(false);
            if (boxesDisplay != null) boxesDisplay.SetActive(false);
            return;
        }
        else
        {
            //Should appear in Level Generation
            if (player != null) player.SetActive(true);
            if (fruitsDisplay != null) fruitsDisplay.SetActive(true);
            if (boxesDisplay != null) boxesDisplay.SetActive(true);
            if (heartContainer != null) heartContainer.SetActive(true);
            if (pauseButton != null) pauseButton.SetActive(true);

            //Should stay off in level generation
            if (pauseMenu != null) pauseMenu.SetActive(false);
            if (GameOverPanel != null) GameOverPanel.SetActive(false);
            if (WinnerPanel != null) WinnerPanel.SetActive(false);
            if (CreditsPanel != null) CreditsPanel.SetActive(false);
        }

        // Set player spawn position
        switch (currentLevel)
        {
            case 1:
                spawnPosition = new Vector3(-5, -4, 0);
                FruitManager.instance.SetRequiredFruits(13);
                BoxManager.instance.SetRequiredBoxes(1);
                break;
            case 2:
                spawnPosition = new Vector3(16, -3, 0);
                FruitManager.instance.SetRequiredFruits(16);
                BoxManager.instance.SetRequiredBoxes(3);
                break;
            case 3:
                spawnPosition = new Vector3(-6, -2, 0);
                FruitManager.instance.SetRequiredFruits(44);
                BoxManager.instance.SetRequiredBoxes(3);
                break;
            default:
                Debug.Log("Level not configured for spawn positions.");
                return;
        }

        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player"); // Ensure player is found
        }

        if (player != null)
        {
            player.transform.position = spawnPosition;
            Debug.Log($"Player spawned at {spawnPosition} in Level {currentLevel}");
        }
        else
        {
            Debug.LogError("Player object is not assigned or found in GameManager!");
        }
    }

    private void ResetCollectibles()
    {
        if (FruitManager.instance != null)
        {
            FruitManager.instance.ResetFruits();
        }

        if (BoxManager.instance != null)
        {
            BoxManager.instance.ResetBoxes();
        }
    }

    private void ResetPlayerHealth()
    {
        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.ResetHealth();
        }
    }

    private void UpdateCinemachineConfiner()
    {
        if (cinemachineConfiner == null)
        {
            Debug.LogError("CinemachineConfiner2D is not assigned in GameManager!");
            return;
        }

        int currentLevel = SceneManager.GetActiveScene().buildIndex;
        Collider2D newBounds = null;

        switch (currentLevel)
        {
            case 1:
                newBounds = CinemachineColliderLevel1.GetComponent<Collider2D>();
                break;
            case 2:
                newBounds = CinemachineColliderLevel2.GetComponent<Collider2D>();
                break;
            case 3:
                newBounds = CinemachineColliderLevel3.GetComponent<Collider2D>();
                break;
        }

        if (newBounds != null)
        {
            cinemachineConfiner.m_BoundingShape2D = newBounds;
            cinemachineConfiner.InvalidateCache(); // Ensure the collider updates immediately
            Debug.Log("Cinemachine Confiner updated for Level " + currentLevel);
        }
        else
        {
            Debug.LogWarning("No bounding shape assigned for Level " + currentLevel);
        }
    }

    private void AdjustCameraSize()
    {
        if (cinemachineVirtualCamera == null)
        {
            Debug.LogError("Cinemachine Virtual Camera is not assigned in GameManager!");
            return;
        }

        int currentLevel = SceneManager.GetActiveScene().buildIndex;
        if (currentLevel == 1 || currentLevel == 2 || currentLevel == 3)
        {
            cinemachineVirtualCamera.m_Lens.OrthographicSize = OrthoSize;
            Debug.Log("Cinemachine Ortho Size for Level 1");
        }
    }
}
