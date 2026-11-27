using System.Collections;
using UnityEngine;

// Barrera que empieza cerrada. Al llamar Abrir() se levanta y DESAPARECE por completo.
public class Compuerta : MonoBehaviour
{
    [SerializeField] private float duracion = 2f;
    [SerializeField] private Color colorAbierta = new Color(0.2f, 1f, 0.3f);

    private bool abierta;

    public bool EstaAbierta => abierta;

    // Se mantiene por compatibilidad con el configurador (el desplazamiento ahora es automático)
    public void Configurar(Vector3 desplazamiento, float seg)
    {
        duracion = seg;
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

        // Sube exactamente su propia altura (sirve para cualquier tamaño)
        float altura = 10f;
        Collider col = GetComponent<Collider>();
        if (col != null) altura = col.bounds.size.y + 0.5f;

        Vector3 inicio = transform.position;
        Vector3 fin = inicio + Vector3.up * altura;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.01f, duracion);
            transform.position = Vector3.Lerp(inicio, fin, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }

        gameObject.SetActive(false); // desaparece
    }
}