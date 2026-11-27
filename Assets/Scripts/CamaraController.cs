using UnityEngine;

// REEMPLAZA tu CamaraController.cs anterior (se agregó AjustarAlInstante).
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
        offset = transform.position - jugador.transform.position;
    }

    void LateUpdate()
    {
        Vector3 destino = jugador.transform.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, destino, ref velocidadRef, suavizado);
    }

    // Se usa al reaparecer para que la cámara no "viaje" por todo el mapa
    public void AjustarAlInstante()
    {
        if (jugador == null) return;
        velocidadRef = Vector3.zero;
        transform.position = jugador.transform.position + offset;
    }
}
