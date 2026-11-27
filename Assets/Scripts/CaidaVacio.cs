using UnityEngine;

// REEMPLAZA tu CaidaVacio.cs anterior. Ahora caer al vacío cuesta 1 vida.
public class CaidaVacio : MonoBehaviour
{
    [SerializeField] private float limiteY = -10f;

    private Movimiento mov;
    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;

    void Start()
    {
        mov = GetComponent<Movimiento>();
        posicionInicial = transform.position;
        rotacionInicial = transform.rotation;
    }

    void FixedUpdate()
    {
        if (transform.position.y >= limiteY) return;

        if (GameManager.Instancia != null)
            GameManager.Instancia.PerderVida("Caíste al vacío");
        else if (mov != null)
            mov.Teletransportar(posicionInicial, rotacionInicial); // respaldo si no hay GameManager
    }
}
