using UnityEngine;
using UnityEngine.InputSystem;
using Unity.VisualScripting;


public class S_PauseMenu : MonoBehaviour
{
    
    public S_GameController gameController;
    public PlayerInput playerInput;
    private InputAction pauseAction;
    public bool gamePaused = false;
    
    public GameObject pauseMenu;
    public GameObject optionsMenu;
    public GameObject controlsMenu;
    
    public GameObject audioManager;
    
    
    void Update()
    {
        FindPlayerInput();
    }

    void FindPlayerInput()
    {
        if (gameController.spawnedPlayer != null)
        {
            playerInput = gameController.spawnedPlayer.GetComponentInChildren<PlayerInput>();
            pauseAction = playerInput.actions.FindAction("Pause");
            pauseAction.performed += pausePressed;
        }
    }
    
    
    void pausePressed(InputAction.CallbackContext obj)
    {
        if (gamePaused == false)
        {
            gamePaused = true;
            Time.timeScale = 0;
            pauseMenu.SetActive(true);
        }
        else if (gamePaused == true)
        {
            if (pauseMenu.activeInHierarchy)
            {
                ResumeGame();
            }
            else if (optionsMenu.activeInHierarchy)
            {
                BackO();
            }
            else if (controlsMenu.activeInHierarchy)
            {
               BackC();
            }
        }
    }

    public void ResumeGame()
    {
        CustomEvent.Trigger(audioManager, "Click_Sound");
        gamePaused = false;
        Time.timeScale = 1;
        pauseMenu.SetActive(false);
    }

    public void OptionsMenu()
    {
        CustomEvent.Trigger(audioManager, "Click_Sound");
        pauseMenu.SetActive(false);
        optionsMenu.SetActive(true);
    }
    
    public void ReturnHome()
    {
        CustomEvent.Trigger(audioManager, "Click_Sound");
        gamePaused = false;
        Time.timeScale = 1;
        UnityEngine.SceneManagement.SceneManager.LoadScene("Main_Menu");
    }

    public void ControlsMenu()
    {
        CustomEvent.Trigger(audioManager, "Click_Sound");
        controlsMenu.SetActive(true);
        optionsMenu.SetActive(false);
    }

    public void BackC()
    {
        CustomEvent.Trigger(audioManager, "Click_Sound");
        optionsMenu.SetActive(true);
        controlsMenu.SetActive(false);
        
    }

    public void BackO()
    {
        CustomEvent.Trigger(audioManager, "Click_Sound");
        pauseMenu.SetActive(true);
        optionsMenu.SetActive(false);
    }
    
    
    private void OnDestroy()
    {
        if (pauseAction != null)
        {
            pauseAction.performed -= pausePressed;
        }
    }
}
