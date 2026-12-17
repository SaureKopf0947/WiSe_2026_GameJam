using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine.UI;
using Group = System.Text.RegularExpressions.Group;

public class LootinChest : MonoBehaviour
{
    public CanvasGroup interactPrompt;
    private PlayerInput playerInput;
    private InputAction interactAction;
    private bool playerNearby;
    public TextMeshProUGUI chestText;
    private int goldAmount = 800;
    public bool isOpened = false;
    public S_GameController gameController;
    public CanvasGroup chestTextGroup;
    public float fadeDuration = 0.3f;
    private bool _promptVisible = false;
    private Coroutine _promptCoroutine;

    void Start()
    {
        interactPrompt.alpha = 0;
        chestTextGroup.alpha = 0;
        gameController = FindFirstObjectByType<S_GameController>();
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            playerInput = other.gameObject.GetComponent<PlayerInput>();
            interactAction = playerInput.actions.FindAction("Interact");
            playerNearby = true;
        }
    }

    void Update()
    {
        bool canOpen = playerNearby && !isOpened && gameController.currentState == S_GameController.GameState.Play && GameObject.FindGameObjectsWithTag("Player").Length > 0;

        if (canOpen != _promptVisible)
        {
            _promptVisible = canOpen;
            if (_promptCoroutine != null)
            {
                StopCoroutine(_promptCoroutine);
            }
            
            _promptCoroutine = StartCoroutine(Fade(interactPrompt, canOpen ? 1f : 0f));
        }

        if (canOpen && interactAction.WasPressedThisFrame())
        {
            isOpened = true;
            StartCoroutine(ShowGold());
        }
        
    }

    void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            playerNearby = false;
        }
    }

    IEnumerator ShowGold()
    {
        chestText.text = "You got " + goldAmount + " Gold";
        
        yield return StartCoroutine(Fade(chestTextGroup, 1f));
        yield return new WaitForSeconds(2f);
        yield return StartCoroutine(Fade(chestTextGroup, 0f));

        gameController.currentState = S_GameController.GameState.Win;
    }

    IEnumerator Fade(CanvasGroup group, float targetAlpha)
    {
        float startAlpha = group.alpha;
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            group.alpha = Mathf.Lerp(startAlpha, targetAlpha, timer / fadeDuration);
            yield return null;
        }
        group.alpha = targetAlpha;
    }
}
