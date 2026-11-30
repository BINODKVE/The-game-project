using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameMenuController : MonoBehaviour
{
    public GameObject mainMenu;
    public GameObject settingsMenu;
    public GameObject crosshair;
    public GameObject gameQuitButton;
    public HealthPlayer playerHealth;

    private int remainingEnemies;
    private bool victoryShown =false;
    private bool isPaused=false;
    private static bool restartDirectly = false;
    
    public GameObject HOWTOPLAY;

    public GameObject playerHPBar;

    void Start()
    {
        remainingEnemies=FindObjectsByType<Enemy>(FindObjectsSortMode.None).Length;
        Debug.Log("Toatal enemies :"+remainingEnemies);

        if(playerHPBar!=null)
        {
            playerHPBar.SetActive(false);
        }
        
        
        if (HOWTOPLAY !=null)
        {
            HOWTOPLAY.SetActive(false);
        }

        if(restartDirectly)
        {
            restartDirectly=false;
            StartGame();
            return;
        }
        // Game start हुँदा MainMenu देखियोस्
        mainMenu.SetActive(true);
        settingsMenu.SetActive(false);

        // Game रोक
        Time.timeScale = 0f;

        // Mouse देखाऊ
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (crosshair != null)
        {
             crosshair.SetActive(false);
        } 
        if (gameQuitButton!=null)
        {
            gameQuitButton.SetActive(false);
        }
        
        
    }

    public void EnemyDefeated()
{
    if (victoryShown || remainingEnemies <= 0)
        return;

    remainingEnemies--;

    Debug.Log("Enemies left: " + remainingEnemies);

    if (remainingEnemies == 0)
    {
        victoryShown = true;

        if (playerHealth != null)
        {
            playerHealth.WinGame();
        }
        else
        {
            Debug.LogError(
                "GameMenuController मा Player Health जोडिएको छैन!"
            );
        }
    }
}
    
  public void StartGame()
  {
    Debug.Log("START BUTTON CLICKED!");

    mainMenu.SetActive(false);
    settingsMenu.SetActive(false);

    // HP Bar देखाउने
    if (playerHPBar != null)
    {
        playerHPBar.SetActive(true);
    }

    Time.timeScale = 1f;

    Cursor.lockState = CursorLockMode.Locked;
    Cursor.visible = false;

    if (crosshair != null)
    {
        crosshair.SetActive(true);
    }

    if (gameQuitButton != null)
    {
        gameQuitButton.SetActive(true);
    }
}

    public void OpenSettings()
    {
        mainMenu.SetActive(false);
        settingsMenu.SetActive(true);
    }

    public void BackToMainMenu()
    {
        settingsMenu.SetActive(false);
        mainMenu.SetActive(true);
    }

    void Update()
{

    if (Time.timeScale==0f&& !isPaused)
        {
            return;
        }
    // Main menu वा Settings मा हुँदा यो नचलाउने।
    if (mainMenu.activeSelf || settingsMenu.activeSelf)
        return;

    if (Keyboard.current == null)
        return;

    if (Keyboard.current.escapeKey.wasPressedThisFrame)
    {
        isPaused = !isPaused;

        Time.timeScale = isPaused ? 0f : 1f;

        Cursor.lockState = isPaused
            ? CursorLockMode.None
            : CursorLockMode.Locked;

        Cursor.visible = isPaused;

        Debug.Log(isPaused ? "PAUSED - Click Quit" : "RESUMED");
    }
}

void LateUpdate()
 {
    // Pause हुँदा mouse खुलै राख्ने।
    if (isPaused)
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

  }
  public void RestartGame()
{
    restartDirectly = true;
    Time.timeScale = 1f;

    SceneManager.LoadScene(
        SceneManager.GetActiveScene().name
    );
}
    public void OpenHowToPlay()
    {
        mainMenu.SetActive(false);
        settingsMenu.SetActive(false);

        if (HOWTOPLAY != null)
        {
            HOWTOPLAY.SetActive(true);
        }
    }

    public void CloseHowToPlay()
    {
        if (HOWTOPLAY != null)
        {
            HOWTOPLAY.SetActive(false);
             mainMenu.SetActive(true);
        }

       
    }

    public void QuitGame()
    {
        Debug.Log("Quit button pressed");

        Time.timeScale = 1f;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}



