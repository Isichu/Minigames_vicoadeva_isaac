using UnityEngine;

public class PlayerManagerG1 : MonoBehaviour
{
    [SerializeField] float moveForce = 15f;
    [SerializeField] float turnTorque = 1f;

    MyinputActions inputActions;
    Rigidbody rb;

    void Awake()
    {
        inputActions = new MyinputActions();
        rb = GetComponent<Rigidbody>();
        // Solo gira en Y, así "adelante" siempre es horizontal
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    void FixedUpdate()
    {
        Vector2 move = inputActions.Player.Move.ReadValue<Vector2>();
        rb.AddForce(transform.forward * move.y * moveForce);
        rb.AddTorque(Vector3.up * move.x * turnTorque);
    }

    void OnEnable() => inputActions.Enable();
    void OnDisable() => inputActions.Disable();
}