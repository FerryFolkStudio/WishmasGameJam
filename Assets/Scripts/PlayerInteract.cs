using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    private bool interacting;
    public void OnInteract(InputValue value)
    {
        Debug.Log("OnInteract called");

        if (value.isPressed)
        {
            Debug.Log("Interaction Attempt Made");
            StartCoroutine(CheckForInteractable());
        }
    }

    private IEnumerator CheckForInteractable()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, 2f);

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Player"))
                continue;

            Debug.Log("Hit: " + hit.name);

            Interactable interactable =
                hit.GetComponentInParent<Interactable>();

            if (interactable != null)
            {
                interactable.Interact();
                yield break;
            }
        }
    }
}
