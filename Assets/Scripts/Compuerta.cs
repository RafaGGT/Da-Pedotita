using System.Collections;
using UnityEngine;

// Barrera que empieza cerrada y se levanta cuando el GameManager llama a Abrir().
public class Compuerta : MonoBehaviour
{
    [SerializeField] private Vector3 desplazamientoAbierta = new Vector3(0f, 9f, 0f);
    [SerializeField] private float duracion = 2f;
    [SerializeField] private Color colorAbierta = new Color(0.2f, 1f, 0.3f);

    private bool abierta;

    public bool EstaAbierta => abierta;

    public void Configurar(Vector3 desplazamiento, float seg)
    {
        desplazamientoAbierta = desplazamiento; duracion = seg;
    }

    public void Abrir()
    {
        if (abierta) return;
        abierta = true;
        StartCoroutine(Levantar());
    }

    IEnumerator Levantar()
    {
        Renderer r = GetComponent<Renderer>();
        if (r != null) r.material.color = colorAbierta;

        Vector3 inicio = transform.position;
        Vector3 fin = inicio + desplazamientoAbierta;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.01f, duracion);
            transform.position = Vector3.Lerp(inicio, fin, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }

        foreach (Collider c in GetComponents<Collider>()) c.enabled = false;
    }
}
