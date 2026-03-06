using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 3f;
    public LayerMask obstacleLayer;

    [Header("Interaction")]
    public float interactionRange = 1.5f;
    [SerializeField]
    public InputActionReference InteractAction;
    [SerializeField]
    private InputActionReference moveAction;
    [Header("Current State")]
    public CollectibleObject heldObject = null;
    public GameObject interactionPrompt;

    private Rigidbody rb;
    private IInteractable currentInteractable;
    private Vector2 moveInput;

    private void OnEnable()
    {
        moveAction.action.Enable();
        InteractAction.action.Enable();
        InteractAction.action.performed += OnInteract;
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
        InteractAction.action.Disable();
        InteractAction.action.performed -= OnInteract;
    }
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.freezeRotation = true;
        }
    }

    private void Update()
    {
        if (GameManager.Instance.isPaused || GameManager.Instance.isGameOver)
            return;
            
        moveInput = moveAction.action.ReadValue<Vector2>();
        Vector3 movement = new Vector3(moveInput.x, 0, moveInput.y).normalized;

        if (movement.magnitude > 0)
        {
            transform.position += movement * moveSpeed * Time.deltaTime;

            Quaternion targetRotation = Quaternion.LookRotation(movement);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.deltaTime);
        }

        CheckForInteractable();
    }

    private void CheckForInteractable()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, interactionRange,
                                                     ~0, QueryTriggerInteraction.Collide);
        IInteractable closestInteractable = null;
        float closestDistance = interactionRange;

        foreach (Collider col in colliders)
        {
            IInteractable interactable = col.GetComponent<IInteractable>();
            if (interactable != null)
            {
                float distance = Vector3.Distance(transform.position, col.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestInteractable = interactable;
                }
            }
        }

        if (closestInteractable != currentInteractable)
        {
            if (closestInteractable != null)
                GameManager.Instance.SetSpeech(closestInteractable.GetProximityMessage(this), Color.white);
            else
                GameManager.Instance.StopSpeech();
        }

        currentInteractable = closestInteractable;
        if (interactionPrompt != null)
            interactionPrompt.SetActive(currentInteractable != null);
    }

    public void PickupObject(CollectibleObject obj)
    {
        SoundManager.Instance.PlayItemPickedup();
        GameManager.Instance.SetSpeech("Picked up: " + obj.objectName, Color.black);
        heldObject = obj;
        obj.gameObject.SetActive(false);
        
    }

    public bool HasObject(string objectName)
    {
        return heldObject != null && heldObject.objectName == objectName;
    }

    public void RemoveObject()
    {
        if (heldObject != null)
        {
            Destroy(heldObject.gameObject);
            heldObject = null;
        }
    }

    public void OnInteract(InputAction.CallbackContext ctx)
    {
        if (currentInteractable != null)
            currentInteractable.Interact(this);
    }

}
