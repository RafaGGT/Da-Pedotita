using UnityEngine;

public class AnimarPiernas : MonoBehaviour
{
    [SerializeField] Transform modelo, pivotIzq, pivotDer, cabeza;
    [SerializeField] float angulo = 35f;
    [SerializeField] float frecuencia = 1.5f;
    [SerializeField] float rebote = 0.05f;
    [SerializeField] float suavizado = 15f;
    [SerializeField] float giro = 12f;

    Rigidbody rb;
    Vector3 cabezaBase;
    float fase;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        cabezaBase = cabeza.localPosition;
    }

    void Update()
    {
        Vector3 v = rb.linearVelocity; // en Unity anteriores a 6: rb.velocity
        v.y = 0f;
        float rapidez = v.magnitude;
        float k = Mathf.Clamp01(rapidez / 4f);

        // mirar hacia donde se mueve
        if (rapidez > 0.1f)
        {
            Quaternion destino = Quaternion.LookRotation(v.normalized);
            modelo.rotation = Quaternion.Slerp(modelo.rotation, destino, giro * Time.deltaTime);
        }

        // el ciclo avanza más rápido mientras más rápido se mueve
        fase += rapidez * frecuencia * Time.deltaTime;
        float swing = Mathf.Sin(fase * Mathf.PI) * angulo * k;

        pivotIzq.localRotation = Quaternion.Lerp(pivotIzq.localRotation, Quaternion.Euler(swing, 0, 0), suavizado * Time.deltaTime);
        pivotDer.localRotation = Quaternion.Lerp(pivotDer.localRotation, Quaternion.Euler(-swing, 0, 0), suavizado * Time.deltaTime);

        float y = Mathf.Abs(Mathf.Sin(fase * Mathf.PI)) * rebote * k;
        cabeza.localPosition = cabezaBase + Vector3.up * y;
    }
}