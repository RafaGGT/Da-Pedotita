using UnityEngine;

public enum TipoItem { Moneda, BonusTiempo }

// Va en cada moneda y en cada bonificador de tiempo.
[RequireComponent(typeof(Collider))]
public class Coleccionable : MonoBehaviour
{
    public TipoItem tipo = TipoItem.Moneda;
    [Tooltip("1 = Escenario 1, 2 = Escenario 2")]
    public int escenario = 1;
    [Tooltip("Valor de la moneda (normal = 1, deluxe = 3)")]
    public int valor = 1;
    [Tooltip("Solo para BonusTiempo: segundos que suma al reloj")]
    public float segundosBonus = 15f;

    private bool recogido;

    void Awake()
    {
        Collider col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (recogido) return;
        if (other.GetComponentInParent<Movimiento>() == null) return;

        recogido = true;
        if (GameManager.Instancia != null)
            GameManager.Instancia.Recoger(this);
        gameObject.SetActive(false);
    }
}
