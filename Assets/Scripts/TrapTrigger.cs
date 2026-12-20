using Unity.VectorGraphics;
using UnityEngine;

public class TrapTrigger : MonoBehaviour
{

    [SerializeField] private TrapScript trapScript;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            trapScript.isTrapActive = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            trapScript.isTrapActive = false;
        }
    }
}

