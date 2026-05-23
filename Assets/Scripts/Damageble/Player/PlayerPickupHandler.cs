using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPickupHandler : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private float pickupRange = 3f;
    [SerializeField] private LayerMask pickupLayer;

    private PlayerInputs input;

    private void Awake()
    {
        input = new PlayerInputs();
    }

    private void OnEnable()
    {
        input.Player.Pickup.performed += OnPickupPressed;
        input.Player.Pickup.Enable();
    }

    private void OnDisable()
    {
        input.Player.Pickup.performed -= OnPickupPressed;
        input.Player.Pickup.Enable();
    }

    private void OnPickupPressed(InputAction.CallbackContext context)
    {
        // 1. Находим все коллайдеры в радиусе
        Collider[] hits = Physics.OverlapSphere(transform.position, pickupRange, pickupLayer);

        WorldPickup closest = null;
        float minDistSqr = Mathf.Infinity;

        // 2. Ищем ближайший предмет
        foreach (var col in hits)
        {
            WorldPickup pickup = col.GetComponent<WorldPickup>();
            if (pickup != null)
            {
                float distSqr = Vector3.SqrMagnitude(transform.position - pickup.transform.position);
                if (distSqr < minDistSqr)
                {
                    minDistSqr = distSqr;
                    closest = pickup;
                }
            }
        }

        // 3. Подбираем
        if (closest != null)
        {
            closest.TryPickup(inventory);
        }
    }
}
