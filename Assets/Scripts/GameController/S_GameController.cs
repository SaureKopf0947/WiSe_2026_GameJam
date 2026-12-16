using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class S_GameController : MonoBehaviour
{

    public enum GameState
    {
        Start,
        Play,
        Win,
        Death,
    }
    public GameState currentState;
    public GameObject playerPrefab;
    public Transform playerSpawnArea;
    public GameObject spawnedPlayer;
    public CinemachineCamera cmPlayer;
    private bool _deathSequenceStarted = false;
    private bool _winSequenceStarted = false;
    public Image fadeImage;

    
    
    void Start()
    {
        currentState = GameState.Start;
    }
    
    
    void Update()
    {
        switch (currentState)
        {
            case GameState.Start: // Start state behaviour
                StartState();
                break;

            case GameState.Play:                 // Play state behaviour
                PlayState();
                break;
            
            case GameState.Win:                  // Win state behaviour
                WinState();
                break;

            case GameState.Death:               // Death state behaviour
                DeathState();
                break;
            
        }
    }

    void StartState()
    {
        spawnedPlayer = Instantiate(playerPrefab, playerSpawnArea.position, playerSpawnArea.rotation);
        MimicAttack mimicAttack = FindAnyObjectByType<MimicAttack>();
        if (mimicAttack != null)
        {
            mimicAttack.target = spawnedPlayer.transform;
        }
        MimicChase mimicChase = FindAnyObjectByType<MimicChase>();
        if (mimicChase != null)
        {
            mimicChase.target = spawnedPlayer.transform;
        }
        spawnedPlayer.GetComponent<Shooting.Shooting>().gameController = this;
        spawnedPlayer.GetComponent<Player_Controller>().gameController = this;
        spawnedPlayer.GetComponent<PlayerLook>().gameController = this;
        cmPlayer.Follow = spawnedPlayer.transform;
        StartCoroutine(FadeIn());
        currentState = GameState.Play;
    }

    void PlayState()
    {
        if (GameObject.FindGameObjectsWithTag("Enemy").Length <= 0)
        {
            currentState = GameState.Win;
        }
    }

    void WinState()
    {
        if (_winSequenceStarted) return;

        _winSequenceStarted = true;

        StartCoroutine(WinSequence());
    }

    void DeathState()
    {
        if (_deathSequenceStarted) return;

        _deathSequenceStarted = true;
        
        CharacterController controller = spawnedPlayer.GetComponent<CharacterController>();
        controller.enabled = false;
        
        CustomEvent.Trigger(spawnedPlayer, "Death_Sound");
        
        StartCoroutine(DeathSequence());
    }
    
    IEnumerator DeathSequence()
    {
        yield return new WaitForSecondsRealtime(2f);
        StartCoroutine(FadeOut());
        yield return new WaitForSecondsRealtime(1f);
        UnityEngine.SceneManagement.SceneManager.LoadScene("Death");
    }

    
    System.Collections.IEnumerator WinSequence()
    {
        yield return new WaitForSecondsRealtime(1f);
        StartCoroutine(FadeOut());
        yield return new WaitForSecondsRealtime(1f);
        UnityEngine.SceneManagement.SceneManager.LoadScene("Win");
    }
    
    
    IEnumerator FadeIn()
    {
        float duration = 1f;
        float elapsed = 0f;

        Color color = fadeImage.color;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            color.a = 1.5f - Mathf.Clamp01(elapsed / duration);
            fadeImage.color = color;

            yield return null;
        }

        color.a = 0f;
        fadeImage.color = color;
    }
    
    IEnumerator FadeOut()
    {
        float duration = 1f;
        float elapsed = 0f;

        Color color = fadeImage.color;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            color.a = Mathf.Clamp01(elapsed / duration);
            fadeImage.color = color;

            yield return null;
        }

        color.a = 1f;
        fadeImage.color = color;
    }
}
