using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    private bool playerInRange = false;
    private PlayerKeyHolder keyHolder;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            keyHolder = other.GetComponent<PlayerKeyHolder>();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            if (keyHolder != null)
            {
                keyHolder.CollectKey();
                Destroy(gameObject);
            }
        }
    }
}
