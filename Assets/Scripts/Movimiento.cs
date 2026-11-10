using UnityEngine;
using UnityEngine.UI;

public class Movimiento : MonoBehaviour
{
    private Rigidbody rb;
    [SerializeField] private float velocidad = 10f;
    private int contador_coleccionables = 0;
    public Text puntaje;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float movimientoH = Input.GetAxis("Horizontal");
        float movimientoV = Input.GetAxis("Vertical");

        Vector3 movimiento = new Vector3(movimientoH, 0f, movimientoV);

        rb.AddForce(movimiento * velocidad);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Coleccionables"))
        {
            other.gameObject.SetActive(false);
            Debug.Log("Recogidos: " + ++contador_coleccionables);
            puntaje.text = "Da´s: " + contador_coleccionables + "";
        }
    }
}