using UnityEngine;

public class AnimarPiernas : MonoBehaviour
{
    [Header("Partes del personaje")]
    [SerializeField] Transform modelo, pivotIzq, pivotDer, cabeza;
    [SerializeField] Transform pivotBrazoIzq, pivotBrazoDer;

    [Header("Caminar")]
    [SerializeField] float angulo = 35f;          // balanceo de piernas
    [SerializeField] float anguloBrazos = 25f;    // balanceo de brazos (0 = solo se mueve el antebrazo)
    [SerializeField] float anguloCodo = 40f;      // cuánto baja el antebrazo + mano al caminar
    [SerializeField] float frecuencia = 1.5f;
    [SerializeField] float rebote = 0.05f;
    [SerializeField] float suavizado = 15f;
    [SerializeField] float giro = 12f;

    [Header("Salto")]
    [SerializeField] float brazosSubiendo = -100f; // brazos arriba al saltar
    [SerializeField] float brazosCayendo = -70f;   // brazos algo más bajos al caer
    [SerializeField] float piernasEnAire = -20f;   // piernas un poco al frente
    [SerializeField] float distanciaSuelo = 0.7f;  // igual que en Movimiento

    [Header("Ajustes de brazos")]
    [SerializeField] bool reubicarPivotesEnHombro = true;
    [SerializeField] bool quitarColisionesBrazos = true;

    Rigidbody rb;
    Vector3 cabezaBase;
    Quaternion baseBrazoIzq = Quaternion.identity, baseBrazoDer = Quaternion.identity;
    Transform codoIzq, codoDer;
    float fase;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        cabezaBase = cabeza.localPosition;

        // si no los arrastraste en el Inspector, los busca por nombre dentro de "modelo"
        if (pivotBrazoIzq == null) pivotBrazoIzq = modelo.Find("PivotBrazoIzq");
        if (pivotBrazoDer == null) pivotBrazoDer = modelo.Find("PivotBrazoDer");
        if (pivotBrazoIzq == null || pivotBrazoDer == null)
            Debug.LogWarning("AnimarPiernas: no se encontraron PivotBrazoIzq / PivotBrazoDer. Asígnalos en el Inspector.");
        else
            Debug.Log("AnimarPiernas: brazos encontrados y listos.");

        PrepararBrazo(pivotBrazoIzq);
        PrepararBrazo(pivotBrazoDer);
        if (pivotBrazoIzq != null) baseBrazoIzq = pivotBrazoIzq.localRotation;
        if (pivotBrazoDer != null) baseBrazoDer = pivotBrazoDer.localRotation;

        codoIzq = CrearCodo(pivotBrazoIzq);
        codoDer = CrearCodo(pivotBrazoDer);
    }

    // Crea un pivote en el codo (extremo de "sup" lejos del cuerpo) y cuelga de él
    // el antebrazo ("inf") y la mano ("Mano"), para que giren desde el codo.
    Transform CrearCodo(Transform pivot)
    {
        if (pivot == null) return null;
        Transform sup = pivot.Find("sup");
        Transform inf = pivot.Find("inf");
        Transform mano = pivot.Find("Mano");
        if (sup == null || inf == null) return null;

        Vector3 arriba = sup.position + sup.up * sup.lossyScale.y;
        Vector3 abajo = sup.position - sup.up * sup.lossyScale.y;
        Vector3 codoPos = DistanciaHorizontal(arriba) < DistanciaHorizontal(abajo) ? abajo : arriba;

        GameObject go = new GameObject("Codo");
        go.transform.SetParent(pivot, false);
        go.transform.position = codoPos;
        go.transform.localRotation = Quaternion.identity;

        inf.SetParent(go.transform, true);
        if (mano != null) mano.SetParent(go.transform, true);
        return go.transform;
    }

    // Mueve el pivote al hombro (la punta de "sup" más cercana al cuerpo)
    // y quita los colliders de los brazos para que no se peguen a las paredes.
    void PrepararBrazo(Transform pivot)
    {
        if (pivot == null) return;

        if (quitarColisionesBrazos)
            foreach (Collider c in pivot.GetComponentsInChildren<Collider>())
                Destroy(c);

        if (!reubicarPivotesEnHombro) return;
        Transform sup = pivot.Find("sup");
        if (sup == null) return;

        Vector3 arriba = sup.position + sup.up * sup.lossyScale.y;
        Vector3 abajo = sup.position - sup.up * sup.lossyScale.y;
        Vector3 hombro = DistanciaHorizontal(arriba) < DistanciaHorizontal(abajo) ? arriba : abajo;

        int n = pivot.childCount;
        Vector3[] pos = new Vector3[n];
        Quaternion[] rot = new Quaternion[n];
        for (int i = 0; i < n; i++)
        {
            pos[i] = pivot.GetChild(i).position;
            rot[i] = pivot.GetChild(i).rotation;
        }

        pivot.position = hombro;

        for (int i = 0; i < n; i++)
            pivot.GetChild(i).SetPositionAndRotation(pos[i], rot[i]);
    }

    float DistanciaHorizontal(Vector3 punto)
    {
        Vector3 d = punto - modelo.position;
        d.y = 0f;
        return d.magnitude;
    }

    bool EnSuelo()
    {
        return Physics.SphereCast(transform.position, 0.4f, Vector3.down,
                                  out _, distanciaSuelo, ~0, QueryTriggerInteraction.Ignore);
    }

    void Update()
    {
        Vector3 v = rb.linearVelocity; // en Unity anteriores a 6: rb.velocity
        float vy = v.y;
        v.y = 0f;
        float rapidez = v.magnitude;
        bool enAire = !EnSuelo();
        float k = enAire ? 0f : Mathf.Clamp01(rapidez / 4f);

        // mirar hacia donde se mueve
        if (rapidez > 0.1f)
        {
            Quaternion destino = Quaternion.LookRotation(v.normalized);
            modelo.rotation = Quaternion.Slerp(modelo.rotation, destino, giro * Time.deltaTime);
        }

        // el ciclo avanza más rápido mientras más rápido se mueve
        if (!enAire) fase += rapidez * frecuencia * Time.deltaTime;
        float onda = Mathf.Sin(fase * Mathf.PI);
        float t = suavizado * Time.deltaTime;

        float angPiernaIzq, angPiernaDer, angBrazoIzq, angBrazoDer;
        float angCodoIzq = 0f, angCodoDer = 0f;

        if (enAire)
        {
            // pose de salto: brazos arriba (más bajos y con leve aleteo al caer), piernas al frente
            float brazos = vy > 0.5f ? brazosSubiendo : brazosCayendo + Mathf.Sin(Time.time * 15f) * 8f;
            angBrazoIzq = brazos;
            angBrazoDer = brazos;
            angPiernaIzq = piernasEnAire;
            angPiernaDer = piernasEnAire;
        }
        else
        {
            float swing = onda * angulo * k;
            float swingBrazos = onda * anguloBrazos * k;
            angPiernaIzq = swing;
            angPiernaDer = -swing;
            // cada brazo va al revés que la pierna de su mismo lado
            angBrazoIzq = -swingBrazos;
            angBrazoDer = swingBrazos;

            // antebrazo + mano: bajan y vuelven a su posición normal; un brazo en cada fase
            float ciclo = 0.5f * (1f - Mathf.Cos(fase * Mathf.PI)); // 0 -> 1 -> 0
            angCodoIzq = anguloCodo * k * ciclo;
            angCodoDer = anguloCodo * k * (1f - ciclo);
        }

        pivotIzq.localRotation = Quaternion.Lerp(pivotIzq.localRotation, Quaternion.Euler(angPiernaIzq, 0, 0), t);
        pivotDer.localRotation = Quaternion.Lerp(pivotDer.localRotation, Quaternion.Euler(angPiernaDer, 0, 0), t);

        if (pivotBrazoIzq != null)
            pivotBrazoIzq.localRotation = Quaternion.Lerp(pivotBrazoIzq.localRotation, baseBrazoIzq * Quaternion.Euler(angBrazoIzq, 0, 0), t);
        if (pivotBrazoDer != null)
            pivotBrazoDer.localRotation = Quaternion.Lerp(pivotBrazoDer.localRotation, baseBrazoDer * Quaternion.Euler(angBrazoDer, 0, 0), t);

        if (codoIzq != null)
            codoIzq.localRotation = Quaternion.Lerp(codoIzq.localRotation, Quaternion.Euler(angCodoIzq, 0, 0), t);
        if (codoDer != null)
            codoDer.localRotation = Quaternion.Lerp(codoDer.localRotation, Quaternion.Euler(angCodoDer, 0, 0), t);

        float y = Mathf.Abs(onda) * rebote * k;
        cabeza.localPosition = cabezaBase + Vector3.up * y;
    }
}