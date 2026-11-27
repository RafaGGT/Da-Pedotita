using UnityEngine;

// Pónselo a cualquier obstáculo que debe quitar 1 vida al tocar al jugador.
public class Peligro : MonoBehaviour
{
    void OnCollisionEnter(Collision c) { Intentar(c.collider); }
    void OnTriggerEnter(Collider o)    { Intentar(o); }

    void Intentar(Collider otro)
    {
        if (otro.GetComponentInParent<Movimiento>() == null) return;
        if (GameManager.Instancia != null)
            GameManager.Instancia.PerderVida("Chocaste con un obstáculo");
    }
}
