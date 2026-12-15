using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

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
        UnityEngine.SceneManagement.SceneManager.LoadScene("Win");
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
        UnityEngine.SceneManagement.SceneManager.LoadScene("Death");
    }
}
