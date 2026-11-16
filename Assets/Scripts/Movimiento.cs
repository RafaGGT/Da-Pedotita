using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Movimiento : MonoBehaviour
{
    private Rigidbody rb;
    [SerializeField] private float velocidad = 6f;
    [SerializeField] private float fuerzaSalto = 7f;
    [SerializeField] private float distanciaSuelo = 0.7f;

    [Header("Puntaje")]
    [SerializeField] private int valorNormal = 1;
    [SerializeField] private int valorDeluxe = 3;
    [SerializeField] private int metaPuntos = 15; // se reemplaza en Start por el total disponible
    [SerializeField] private float retardoReinicio = 1.5f;

    private int puntos = 0;
    private bool quiereSaltar;
    private bool reiniciando;
    public Text puntaje;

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

        // La meta es recoger todos los puntos disponibles en la escena
        int total = ContarConCollider("Coleccionables") * valorNormal
                  + ContarConCollider("Coleccionables deluxe") * valorDeluxe;
        if (total > 0) metaPuntos = total;

        Debug.Log("Puntos disponibles en la escena: " + total + " | Meta: " + metaPuntos);
        ActualizarTexto();
    }

    // Cuenta solo objetos recolectables reales (ignora contenedores vacíos con el mismo tag)
    int ContarConCollider(string tag)
    {
        int n = 0;
        foreach (GameObject go in GameObject.FindGameObjectsWithTag(tag))
            if (go.GetComponent<Collider>() != null) n++;
        return n;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            quiereSaltar = true;
    }

    void FixedUpdate()
    {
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

    private void OnTriggerEnter(Collider other)
    {
        if (reiniciando) return;

        int valor;
        if (other.CompareTag("Coleccionables")) valor = valorNormal;
        else if (other.CompareTag("Coleccionables deluxe")) valor = valorDeluxe;
        else return;

        other.gameObject.SetActive(false);
        puntos += valor;

        Debug.Log($"Recogido: {other.gameObject.name} | Tag: {other.tag} | +{valor} | Puntaje total: {puntos}/{metaPuntos}");
        ActualizarTexto();

        if (puntos >= metaPuntos)
        {
            reiniciando = true;
            Debug.Log($"¡Meta alcanzada ({puntos} puntos)! Reiniciando partida...");
            Invoke(nameof(ReiniciarPartida), retardoReinicio);
        }
    }

    void ActualizarTexto()
    {
        if (puntaje != null)
            puntaje.text = "Puntaje: " + puntos;
    }

    void ReiniciarPartida()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}