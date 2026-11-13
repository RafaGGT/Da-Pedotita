using UnityEngine;

public class CamaraController : MonoBehaviour
{
    public GameObject jugador;
    [SerializeField] private float suavizado = 0.15f; // más alto = más lenta

    private Vector3 offset;
    private Vector3 velocidadRef;

    void Start()
    {
        if (jugador == null)
        {
            Debug.LogWarning("CamaraController: asigna el jugador en el Inspector.");
            enabled = false;
            return;
        }
        // Guarda la distancia inicial entre cámara y jugador
        offset = transform.position - jugador.transform.position;
    }

    void LateUpdate()
    {
        Vector3 destino = jugador.transform.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, destino, ref velocidadRef, suavizado);
    }
}