using System;
using UnityEngine;
using Unity.AI.Navigation;

public class ColorTriggeredMover : MonoBehaviour
{
    [Header("Filtro de Ativação")]
    public FlowerColor triggerFlowerColor;

    [Header("Movimentação")]
    public Transform targetPosition; // Ponto final para onde se deve mover
    public float moveSpeed = 3f;
    private bool shouldMove = false;
    [SerializeField] private NavMeshSurface navMeshSurface;

    private void OnEnable()
    {
        // Inscreve-se no evento do item
        ItemPickup.OnItemPickedUp += HandleItemPickedUp;
    }

    private void OnDisable()
    {
        // Cancela a inscrição para evitar memory leaks/erros de referência
        ItemPickup.OnItemPickedUp -= HandleItemPickedUp;
    }

    private void HandleItemPickedUp(FlowerColor color)
    {
        // Só ativa se a cor apanhada for igual à cor esperada por este objeto
        if (color == triggerFlowerColor)
        {
            shouldMove = true;
        }
    }

    private void Update()
    {
        if (shouldMove && targetPosition != null)
        {
            // Move suavemente até à posição de destino
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition.position,
                moveSpeed * Time.deltaTime
            );

            // Para de mover ao chegar ao destino
            if (Vector3.Distance(transform.position, targetPosition.position) < 0.01f)
            {
                transform.position = targetPosition.position;
                shouldMove = false;

                if (navMeshSurface != null)
                {
                    navMeshSurface.BuildNavMesh();
                }
            }
        }
    }
}