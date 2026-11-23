using UnityEngine;

public class CameraManger : MonoBehaviour { }
 
public class CamaraSeguir : MonoBehaviour
{
    // Jugador al que seguirá la cámara
    public Transform Player;

    // Distancia respecto al jugador
    public Vector3 desplazamiento = new Vector3(0f, 5f, -8f);

    // Suavidad del movimiento
    public float suavidad = 5f;

    void LateUpdate()
    {
        if (Player == null)
            return;

        // Calcular la posición deseada
        Vector3 posicionDeseada = Player.position + desplazamiento;

        // Movimiento suave de la cámara
        transform.position = Vector3.Lerp(
            transform.position,
            posicionDeseada,
            suavidad * Time.deltaTime
        );

        // Hacer que la cámara mire al jugador
        transform.LookAt(Player);
    }
}

