using UnityEngine;

// Obstáculo que va y viene entre dos puntos (coordenadas de mundo).
[RequireComponent(typeof(Rigidbody))]
public class Patrulla : MonoBehaviour
{
    [SerializeField] private Vector3 puntoA;
    [SerializeField] private Vector3 puntoB;
    [SerializeField] private float velocidad = 3f;
    [SerializeField] private float esperaEnExtremos = 0.2f;

    private Rigidbody rb;
    private Vector3 destino;
    private float espera;

    public void Configurar(Vector3 a, Vector3 b, float vel)
    {
        puntoA = a; puntoB = b; velocidad = vel;
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        destino = puntoB;
    }

    void FixedUpdate()
    {
        if (espera > 0f) { espera -= Time.fixedDeltaTime; return; }

        Vector3 nueva = Vector3.MoveTowards(rb.position, destino, velocidad * Time.fixedDeltaTime);
        rb.MovePosition(nueva);

        if ((nueva - destino).sqrMagnitude < 0.0001f)
        {
            destino = (destino == puntoB) ? puntoA : puntoB;
            espera = esperaEnExtremos;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(puntoA, puntoB);
        Gizmos.DrawWireSphere(puntoA, 0.3f);
        Gizmos.DrawWireSphere(puntoB, 0.3f);
    }
}
