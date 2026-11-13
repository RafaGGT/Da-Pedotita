using UnityEngine;
using UnityEngine.SceneManagement;

public class CaidaVacio : MonoBehaviour
{
    [SerializeField] private float limiteY = -10f;
    [SerializeField] private bool reiniciarNivel = false;

    private Rigidbody rb;
    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        posicionInicial = transform.position;
        rotacionInicial = transform.rotation;
    }

    void FixedUpdate()
    {
        if (transform.position.y < limiteY)
            Reaparecer();
    }

    void Reaparecer()
    {
        if (reiniciarNivel)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.position = posicionInicial;
        transform.SetPositionAndRotation(posicionInicial, rotacionInicial);
        Physics.SyncTransforms();
    }
}