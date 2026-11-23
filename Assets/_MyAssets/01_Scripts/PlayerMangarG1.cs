using UnityEngine;
using UnityEngine.InputSystem;

public class RotacionEsfera : MonoBehaviour
{
    [Header("Configuración")]
    public float velocidadRotacion = 150f;
    public float sensibilidad = 1f;

    [Header("Input Actions")]
    public InputActionReference Move;

    private void OnEnable()
    {
        Move.action.Enable();
    }

    private void OnDisable()
    {
        Move.action.Disable();
    }

    void Update()
    {
        // Leer el joystick izquierdo
        Vector2 direccion = Move.action.ReadValue<Vector2>();

        // Calcular la rotación
        float rotacionX = direccion.y * velocidadRotacion *
                          sensibilidad * Time.deltaTime;

        float rotacionZ = -direccion.x * velocidadRotacion *
                          sensibilidad * Time.deltaTime;

        // Aplicar la rotación
        transform.Rotate(rotacionX, 0f, rotacionZ, Space.World);
    }
}
