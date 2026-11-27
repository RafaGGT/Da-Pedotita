using UnityEngine;

// Zona trigger. Al entrar el jugador, se guarda como último punto de reaparición.
[RequireComponent(typeof(Collider))]
public class Checkpoint : MonoBehaviour
{
    [Tooltip("Opcional: hijo donde reaparecerá el jugador. Si está vacío usa la posición del checkpoint + offset")]
    [SerializeField] private Transform puntoReaparicion;
    [SerializeField] private Vector3 offset = new Vector3(0f, 1.2f, 0f);
    [SerializeField] private Color colorActivo = new Color(0.2f, 1f, 0.3f);

    private bool activado;

    public void Configurar(Transform punto) { puntoReaparicion = punto; }

    void Awake()
    {
        Collider col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (activado) return;
        if (other.GetComponentInParent<Movimiento>() == null) return;
        if (GameManager.Instancia == null) return;

        activado = true;
        Vector3 pos = puntoReaparicion != null ? puntoReaparicion.position : transform.position + offset;
        GameManager.Instancia.EstablecerCheckpoint(pos);

        Renderer r = GetComponent<Renderer>();
        if (r != null) r.material.color = colorActivo;
    }
}
