using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class PlayerControler : MonoBehaviour
{
    public Camera cam;
    public NavMeshAgent agent;
    public Interactable focus; // The current interactable object that the player is focusing on

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit)) // If the ray hits something
            {
                agent.SetDestination(hit.point); // Move the player to the hit point

                Interactable interactable = hit.collider.GetComponent<Interactable>();

                if (interactable != null) // If the hit object has an Interactable component
                {
                    SetFocus(interactable);
                }
                else
                {
                    RemoveFocus();
                }
            }
        }
    }

    void SetFocus(Interactable newFocus)
    {
        if (newFocus != focus)
        {
            if (focus != null)
                focus.OnDefocused();

            focus = newFocus;
        }
        
        newFocus.OnFocused(transform);
    }
    void RemoveFocus()
    {
        if(focus != null) 
            focus.OnDefocused();
        
        focus = null;
    }
}
