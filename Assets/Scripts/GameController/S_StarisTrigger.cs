using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections;

public class S_StarisTrigger : MonoBehaviour
{
   
    public GameObject interactPrompt;
    public Image fadeImage;
    public Transform TP_Point1;
    public Transform TP_Point2;
    private PlayerInput playerInput;
    private InputAction interactAction;
    private bool playerNearby;
    public bool transitioning;



    void Start()
    {
        Color color = fadeImage.color;
        color.a = 0f;
        fadeImage.color = color;

        interactPrompt.SetActive(false);
    }
    
    void Update()
    {
        if (playerNearby && interactAction.WasPressedThisFrame())
        {
            playerInput.DeactivateInput();
            StartCoroutine(FadeOut());
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInput = other.GetComponentInParent<PlayerInput>();
            interactAction = playerInput.actions.FindAction("Interact");
            playerNearby = true;
            interactPrompt.SetActive(true);
        }
    }
    
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            interactPrompt.SetActive(false);
        }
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
        
        CharacterController controller = playerInput.GetComponent<CharacterController>();

        controller.enabled = false;
        yield return new WaitForSecondsRealtime(0.3f);
        Debug.Log("Teleport destination: " + TP_Point1.name);

        playerInput.transform.position = TP_Point1.position;
        playerInput.transform.rotation = TP_Point1.rotation;
        yield return new WaitForSecondsRealtime(0.3f);

        StartCoroutine(FadeIn());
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

        CharacterController controller = playerInput.GetComponent<CharacterController>();
        
        playerNearby = false;
        controller.enabled = true;
    }

}
