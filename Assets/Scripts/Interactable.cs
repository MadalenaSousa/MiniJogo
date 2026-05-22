using UnityEngine;

public class Interactable : MonoBehaviour
{
    public float radius = 3f; // The radius within which the player can interact with this object

    void OnDrawGizmosSelected()
    {
        // Draw a yellow sphere in the editor to visualize the interaction radius
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
