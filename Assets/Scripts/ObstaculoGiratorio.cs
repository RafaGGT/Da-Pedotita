using UnityEngine;

// Obstáculo con rotación constante (aspas, barras giratorias).
[RequireComponent(typeof(Rigidbody))]
public class ObstaculoGiratorio : MonoBehaviour
{
    [SerializeField] private Vector3 gradosPorSegundo = new Vector3(0f, 90f, 0f);

    private Rigidbody rb;

    public void Configurar(Vector3 grados) { gradosPorSegundo = grados; }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void FixedUpdate()
    {
        rb.MoveRotation(rb.rotation * Quaternion.Euler(gradosPorSegundo * Time.fixedDeltaTime));
    }
}
