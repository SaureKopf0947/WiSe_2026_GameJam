using UnityEngine;
using UnityEngine.InputSystem;

public class S_PauseMenu : MonoBehaviour
{
    
    public PlayerInput playerInput;
    private InputAction pauseAction;
    public bool gamePaused = false;
    
    public GameObject pauseMenu;
    public GameObject optionsMenu;
    public GameObject controlsMenu;
    
    
    
    void Start()
    {
        playerInput = FindAnyObjectByType<PlayerInput>();

        pauseAction = playerInput.actions.FindAction("Pause");
        pauseAction.performed += pausePressed;
    }
    
    /*
    void Start()
    {
        playerInput = FindAnyObjectByType<PlayerInput>();

        playerInput.actions.FindAction("Pause").performed += pausePressed;
    }
    */
    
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
        gamePaused = false;
        Time.timeScale = 1;
        pauseMenu.SetActive(false);
    }

    public void OptionsMenu()
    {
        pauseMenu.SetActive(false);
        optionsMenu.SetActive(true);
    }
    
    public void ReturnHome()
    {
        gamePaused = false;
        Time.timeScale = 1;
        UnityEngine.SceneManagement.SceneManager.LoadScene("Main_Menu");
    }

    public void ControlsMenu()
    {
        controlsMenu.SetActive(true);
        optionsMenu.SetActive(false);
    }

    public void BackC()
    {
        optionsMenu.SetActive(true);
        controlsMenu.SetActive(false);
        
    }

    public void BackO()
    {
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
    /*
    private void OnDestroy()
    {
        if (playerInput != null)
        {
            playerInput.actions.FindAction("Pause").performed -= pausePressed;
        }
    }
    */

}
