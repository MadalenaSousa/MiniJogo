using UnityEngine;

public class Interactable : MonoBehaviour
{
    public float radius = 10f; // The radius within which the player can interact with this object

    bool isFocus; // Whether the player is currently focusing on this object
    Transform player; // Reference to the player's transform

    bool hasInteracted = false; // Whether the player has already interacted with this object

    public virtual void Interact()
    {
        // This method is meant to be overridden by subclasses to define specific interaction behavior
        Debug.Log("Interacting with " + transform.name);
    }

    void Update()
    {
        if (isFocus && hasInteracted == false)
        {
            float distance = Vector3.Distance(player.position, transform.position); // Calculate the distance between the player and this object

            if (distance <= radius)
            {
                // The player is within the interaction radius, you can add interaction logic here
                Interact();
                hasInteracted = true;
            }
        }
    }

    public void OnFocused(Transform playerTransform)
    {
        isFocus = true;
        player = playerTransform; // Set the player's transform reference
        hasInteracted = false; // Reset interaction state when focused
    }

    public void OnDefocused()
    {
        isFocus = false;    
        player = null;
        hasInteracted = false; // Reset interaction state when defocused
    }

    void OnDrawGizmosSelected()
    {
        // Draw a yellow sphere in the editor to visualize the interaction radius
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
