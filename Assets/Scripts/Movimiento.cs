using UnityEngine;

// REEMPLAZA tu Movimiento.cs anterior.
// Ahora el puntaje, el reinicio y la UI viven en GameManager.
public class Movimiento : MonoBehaviour
{
    private Rigidbody rb;
    [SerializeField] private float velocidad = 6f;
    [SerializeField] private float fuerzaSalto = 7f;
    [SerializeField] private float distanciaSuelo = 0.7f;

    private bool quiereSaltar;

    // El GameManager lo pone en false al terminar la partida
    public bool ControlActivo { get; set; } = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Material sin fricción para que el jugador no se quede pegado a las paredes
        Collider col = GetComponent<Collider>();
        col.material = new PhysicsMaterial("SinFriccion")
        {
            dynamicFriction = 0f,
            staticFriction = 0f,
            frictionCombine = PhysicsMaterialCombine.Minimum
        };
    }

    void Update()
    {
        if (ControlActivo && Input.GetKeyDown(KeyCode.Space))
            quiereSaltar = true;
    }

    void FixedUpdate()
    {
        if (!ControlActivo)
        {
            rb.linearVelocity = Vector3.zero;
            return;
        }

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 dir = new Vector3(h, 0f, v);
        if (dir.sqrMagnitude > 1f) dir.Normalize();

        Vector3 vel = rb.linearVelocity;
        vel.x = dir.x * velocidad;
        vel.z = dir.z * velocidad;

        if (quiereSaltar && EnSuelo())
            vel.y = fuerzaSalto;

        quiereSaltar = false;
        rb.linearVelocity = vel;
    }

    bool EnSuelo()
    {
        return Physics.SphereCast(transform.position, 0.4f, Vector3.down,
                                  out _, distanciaSuelo, ~0, QueryTriggerInteraction.Ignore);
    }

    // Reubica al jugador ELIMINANDO todo el impulso previo (requisito de la rúbrica)
    public void Teletransportar(Vector3 posicion, Quaternion rotacion)
    {
        if (rb == null) rb = GetComponent<Rigidbody>();

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.position = posicion;
        rb.rotation = rotacion;
        transform.SetPositionAndRotation(posicion, rotacion);

        quiereSaltar = false;
        Physics.SyncTransforms();
    }
}
