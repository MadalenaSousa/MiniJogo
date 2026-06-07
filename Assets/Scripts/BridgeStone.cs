using UnityEngine;
using UnityEngine.AI;

public class BridgeStone : MonoBehaviour
{
    [SerializeField] private FlowerColor requiredColor;
    [SerializeField] private Transform raisedPosition;
    [SerializeField] private float riseSpeed = 2f;
    [SerializeField] private bool startsUnderwater = true;
    [SerializeField] private Collider stoneCollider;
    [SerializeField] private NavMeshObstacle navMeshObstacle;

    private Vector3 targetPosition;
    private bool isRising;
    private bool isRaised;

    private void Awake()
    {
        if (stoneCollider == null)
        {
            stoneCollider = GetComponent<Collider>();
        }

        if (navMeshObstacle == null)
        {
            navMeshObstacle = GetComponent<NavMeshObstacle>();
        }

        targetPosition = raisedPosition != null ? raisedPosition.position : transform.position;

        if (startsUnderwater)
        {
            SetWalkable(false);
        }
        else
        {
            isRaised = true;
            SetWalkable(true);
        }

        Debug.Log("Raised Y Position: " + raisedPosition.position.y + "Current Y Position: " + transform.position.y);
    }

    private void OnEnable()
    {
        ItemPickup.OnItemPickedUp += HandleItemPickedUp;
    }

    private void OnDisable()
    {
        ItemPickup.OnItemPickedUp -= HandleItemPickedUp;
    }

    private void Update()
    {
        if (!isRising)
        {
            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, riseSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPosition) <= 0.01f)
        {
            transform.position = targetPosition;
            isRising = false;
            isRaised = true;
            SetWalkable(true);
            Debug.Log("Raised Y Position: " + raisedPosition.position.y + "Current Y Position: " + transform.position.y);
        }
    }

    private void HandleItemPickedUp(FlowerColor pickedColor)
    {
        if (isRaised || pickedColor != requiredColor)
        {
            return;
        }

        isRising = true;
    }

    private void SetWalkable(bool walkable)
    {
        if (stoneCollider != null)
        {
            stoneCollider.enabled = walkable;
        }

        if (navMeshObstacle != null)
        {
            navMeshObstacle.enabled = !walkable;
        }
    }
}
