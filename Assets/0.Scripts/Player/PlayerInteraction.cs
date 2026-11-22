using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth _playerHealth;

    private IInteractable _currentInteractable;

    private void Update()
    {
        if(InputManager.InteractWasPressed)
        {
            Interact();
        }
    }

    private void Interact()
    {
        if (_currentInteractable == null) return;

        _currentInteractable.Interact();

        if(_currentInteractable is Bench)
        {
            _playerHealth.SetToMaxHealth();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        IInteractable interactable = collision.GetComponent<IInteractable>();

        if (interactable != null)
        {
            _currentInteractable = interactable;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        IInteractable interactable = collision.GetComponent<IInteractable>();

        if (interactable == _currentInteractable)
        {
            _currentInteractable = null;
        }
    }

}
