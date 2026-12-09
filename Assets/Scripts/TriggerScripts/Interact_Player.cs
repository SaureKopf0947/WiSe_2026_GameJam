using UnityEngine;

public class Interact_Player : MonoBehaviour
{
    public IInteractable IsInteractable = null;

    public void SetCurrentInteractable(IInteractable interactable)
    {
        IsInteractable = interactable;
    }

    public void ClearCurrentInteractable(IInteractable interactable)
    {
        if (IsInteractable == interactable)
        {
            IsInteractable = null;
        }
    }
}
