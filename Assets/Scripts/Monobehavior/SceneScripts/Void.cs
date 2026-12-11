using UnityEngine;

public class Void : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Check OnTrigger if player has entered trigger to invoke event for player reaching the end
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") && other.TryGetComponent<PlayerController>(out PlayerController controller))
        {
            controller.TakeDamage(9999f);
        }
    }
}
