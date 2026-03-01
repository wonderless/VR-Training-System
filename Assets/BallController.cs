using UnityEngine;

public class BallController : MonoBehaviour
{
    public float speed = 10f;
    private Vector3 targetPosition;

    void Update()
    {
        // Obtener posición del mouse en el mundo
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = 10f; // distancia desde la cámara
        targetPosition = Camera.main.ScreenToWorldPoint(mousePos);
        targetPosition.z = 0f; // mantener en plano 2D

        // Mover la bola suavemente hacia el mouse
        transform.position = Vector3.Lerp(transform.position, targetPosition, speed * Time.deltaTime);
    }
}