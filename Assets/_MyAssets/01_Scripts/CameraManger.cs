using UnityEngine;

public class CameraManger : MonoBehaviour
{
    public Transform Player;
    public Vector3 desplazamiento = new Vector3(0f, 5f, -8f);
    public float suavidad = 5f;

    void LateUpdate()
    {
        Quaternion giro = Quaternion.Euler(0f, Player.eulerAngles.y, 0f);
        Vector3 destino = Player.position + giro * desplazamiento;
        transform.position = Vector3.Lerp(transform.position, destino, suavidad * Time.deltaTime);
        transform.LookAt(Player);
    }
}
