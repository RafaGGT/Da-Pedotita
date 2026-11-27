using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public enum EstadoJuego { Jugando, Victoria, Derrota }

// Cerebro del juego: vidas, checkpoints, monedas, compuerta, tiempo, HUD y pantallas finales.
public class GameManager : MonoBehaviour
{
    public static GameManager Instancia { get; private set; }

    [Header("Referencias de escena")]
    [SerializeField] private Movimiento jugador;
    [SerializeField] private CamaraController camara;
    [SerializeField] private Compuerta compuerta;

    [Header("Reglas")]
    [SerializeField] private int vidasIniciales = 3;
    [SerializeField] private float tiempoInicial = 240f;
    [SerializeField] private float invulnerabilidadTrasDanio = 0.75f;

    [Header("HUD (TextMeshPro)")]
    [SerializeField] private TMP_Text txtMonedas;
    [SerializeField] private TMP_Text txtVidas;
    [SerializeField] private TMP_Text txtTiempo;
    [SerializeField] private TMP_Text txtAviso;

    [Header("Pantallas de fin")]
    [SerializeField] private GameObject panelVictoria;
    [SerializeField] private GameObject panelDerrota;
    [SerializeField] private TMP_Text resumenVictoria;
    [SerializeField] private TMP_Text resumenDerrota;
    [SerializeField] private Button botonReiniciarVictoria;
    [SerializeField] private Button botonReiniciarDerrota;

    private int vidas;
    private float tiempoRestante;
    private int totalEsc1, totalEsc2, recogidasEsc1, recogidasEsc2;
    private bool escenario2Desbloqueado;
    private Vector3 posReaparicion;
    private Quaternion rotReaparicion;
    private float proximoDanioPermitido;
    private EstadoJuego estado = EstadoJuego.Jugando;
    private Coroutine rutinaAviso;

    public EstadoJuego Estado => estado;
    private int TotalMonedas => totalEsc1 + totalEsc2;
    private int MonedasRecogidas => recogidasEsc1 + recogidasEsc2;

    void Awake()
    {
        Instancia = this;
        Time.timeScale = 1f;

        if (botonReiniciarVictoria != null) botonReiniciarVictoria.onClick.AddListener(Reiniciar);
        if (botonReiniciarDerrota != null) botonReiniciarDerrota.onClick.AddListener(Reiniciar);
    }

    void OnDestroy()
    {
        if (Instancia == this) Instancia = null;
    }

    void Start()
    {
        if (jugador == null) jugador = FindFirstObjectByType<Movimiento>();
        if (camara == null) camara = FindFirstObjectByType<CamaraController>();
        if (compuerta == null) compuerta = FindFirstObjectByType<Compuerta>();

        // Total de monedas disponibles en cada escenario
        foreach (Coleccionable c in FindObjectsByType<Coleccionable>(FindObjectsSortMode.None))
        {
            if (c.tipo != TipoItem.Moneda) continue;
            if (c.escenario == 2) totalEsc2 += c.valor; else totalEsc1 += c.valor;
        }
        if (totalEsc1 == 0)
            Debug.LogWarning("GameManager: no hay monedas del Escenario 1 con el script Coleccionable.");

        vidas = vidasIniciales;
        tiempoRestante = tiempoInicial;

        // Primer punto de reaparición = donde empieza el jugador
        posReaparicion = jugador.transform.position;
        rotReaparicion = jugador.transform.rotation;

        if (panelVictoria != null) panelVictoria.SetActive(false);
        if (panelDerrota != null) panelDerrota.SetActive(false);
        if (txtAviso != null) txtAviso.text = "";

        ActualizarHUD();
    }

    void Update()
    {
        if (estado != EstadoJuego.Jugando) return;

        tiempoRestante -= Time.deltaTime;
        if (tiempoRestante <= 0f)
        {
            tiempoRestante = 0f;
            ActualizarHUD();
            Terminar(false, "Se acabó el tiempo");
            return;
        }
        ActualizarTiempoHUD();
    }

    // ---------------- VIDAS / CHECKPOINTS ----------------

    public void PerderVida(string motivo = "")
    {
        if (estado != EstadoJuego.Jugando) return;
        if (Time.time < proximoDanioPermitido) return;
        proximoDanioPermitido = Time.time + invulnerabilidadTrasDanio;

        vidas = Mathf.Max(0, vidas - 1);
        ActualizarHUD();

        if (vidas <= 0)
        {
            Terminar(false, "Te quedaste sin vidas");
            return;
        }

        jugador.Teletransportar(posReaparicion, rotReaparicion);
        if (camara != null) camara.AjustarAlInstante();
        MostrarAviso("¡Perdiste una vida! Te quedan " + vidas, 2f);
    }

    public void EstablecerCheckpoint(Vector3 posicion)
    {
        posReaparicion = posicion;
        MostrarAviso("Checkpoint guardado", 1.5f);
    }

    // ---------------- COLECCIONABLES ----------------

    public void Recoger(Coleccionable item)
    {
        if (estado != EstadoJuego.Jugando) return;

        if (item.tipo == TipoItem.BonusTiempo)
        {
            tiempoRestante += item.segundosBonus;
            MostrarAviso("+" + Mathf.RoundToInt(item.segundosBonus) + " segundos", 2f);
            ActualizarHUD();
            return;
        }

        if (item.escenario == 2) recogidasEsc2 += item.valor; else recogidasEsc1 += item.valor;

        if (!escenario2Desbloqueado && totalEsc1 > 0 && recogidasEsc1 >= totalEsc1)
            DesbloquearEscenario2();

        ActualizarHUD();

        if (TotalMonedas > 0 && MonedasRecogidas >= TotalMonedas)
            Terminar(true, "");
    }

    void DesbloquearEscenario2()
    {
        escenario2Desbloqueado = true;
        if (compuerta != null) compuerta.Abrir();
        MostrarAviso("¡Escenario 2 desbloqueado! La compuerta se abrió", 5f);
    }

    // ---------------- FIN DE PARTIDA ----------------

    void Terminar(bool victoria, string motivo)
    {
        if (estado != EstadoJuego.Jugando) return;
        estado = victoria ? EstadoJuego.Victoria : EstadoJuego.Derrota;

        jugador.ControlActivo = false;

        string resumen = (motivo != "" ? motivo + "\n" : "") +
                         "Monedas recolectadas: " + MonedasRecogidas + " / " + TotalMonedas + "\n" +
                         "Vidas restantes: " + vidas + "\n" +
                         "Tiempo restante: " + FormatoTiempo(tiempoRestante);

        if (victoria)
        {
            if (resumenVictoria != null) resumenVictoria.text = resumen;
            if (panelVictoria != null) panelVictoria.SetActive(true);
        }
        else
        {
            if (resumenDerrota != null) resumenDerrota.text = resumen;
            if (panelDerrota != null) panelDerrota.SetActive(true);
        }

        Time.timeScale = 0f; // congela el juego de fondo
    }

    public void Reiniciar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // ---------------- HUD ----------------

    void ActualizarHUD()
    {
        if (txtMonedas != null)
        {
            string compuertaTxt = escenario2Desbloqueado
                ? "Compuerta: ABIERTA"
                : "Compuerta: " + recogidasEsc1 + " / " + totalEsc1;
            txtMonedas.text = "Monedas: " + MonedasRecogidas + " / " + TotalMonedas + "\n" + compuertaTxt;
        }
        if (txtVidas != null) txtVidas.text = "Vidas: " + vidas;
        ActualizarTiempoHUD();
    }

    void ActualizarTiempoHUD()
    {
        if (txtTiempo != null) txtTiempo.text = FormatoTiempo(tiempoRestante);
    }

    static string FormatoTiempo(float t)
    {
        int s = Mathf.CeilToInt(Mathf.Max(0f, t));
        return (s / 60).ToString("00") + ":" + (s % 60).ToString("00");
    }

    void MostrarAviso(string mensaje, float segundos)
    {
        if (txtAviso == null) return;
        if (rutinaAviso != null) StopCoroutine(rutinaAviso);
        rutinaAviso = StartCoroutine(RutinaAviso(mensaje, segundos));
    }

    IEnumerator RutinaAviso(string mensaje, float segundos)
    {
        txtAviso.text = mensaje;
        yield return new WaitForSecondsRealtime(segundos);
        txtAviso.text = "";
    }
}
