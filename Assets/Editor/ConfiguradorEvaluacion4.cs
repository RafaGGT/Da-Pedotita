#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Menú: "Evaluacion 4" -> arma la escena automáticamente.
// Antes de usarlo: Window > TextMeshPro > Import TMP Essential Resources (solo la primera vez).
public static class ConfiguradorEvaluacion4
{
    const string CarpetaMat = "Assets/Material";

    // =====================================================================
    //  0) TODO EN UNO
    // =====================================================================
    [MenuItem("Evaluacion 4/0 - Construir TODO (recomendado)")]
    public static void TodoEnUno()
    {
        PrepararJugadorYColeccionables();
        CrearObstaculosEscenario1();
        CrearEscenario2YCompuerta();
        CrearHUDyGameManager();
        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        Debug.Log("[Eval4] Listo. Guarda la escena (Ctrl+S) y prueba con Play.");
    }

    // =====================================================================
    //  1) JUGADOR Y MONEDAS EXISTENTES
    // =====================================================================
    [MenuItem("Evaluacion 4/1 - Preparar jugador y monedas existentes")]
    public static void PrepararJugadorYColeccionables()
    {
        GameObject pj = GameObject.Find("Personaje");
        if (pj == null) { Debug.LogError("[Eval4] No encuentro el objeto 'Personaje'."); return; }

        if (pj.GetComponent<Movimiento>() == null) Undo.AddComponent<Movimiento>(pj);
        if (pj.GetComponent<CaidaVacio>() == null) Undo.AddComponent<CaidaVacio>(pj);

        Camera cam = Camera.main;
        if (cam != null)
        {
            CamaraController cc = cam.GetComponent<CamaraController>();
            if (cc == null) cc = Undo.AddComponent<CamaraController>(cam.gameObject);
            if (cc.jugador == null) { cc.jugador = pj; EditorUtility.SetDirty(cc); }
        }

        int n = 0;
        n += MarcarExistentes("Coleccionables", 1);
        n += MarcarExistentes("Coleccionables deluxe", 3);
        Debug.Log("[Eval4] Monedas del Escenario 1 convertidas a 'Coleccionable': " + n);
    }

    static int MarcarExistentes(string tag, int valor)
    {
        int cuenta = 0;
        GameObject[] objs;
        try { objs = GameObject.FindGameObjectsWithTag(tag); }
        catch { Debug.LogWarning("[Eval4] El tag '" + tag + "' no existe."); return 0; }

        foreach (GameObject go in objs)
        {
            Collider col = go.GetComponent<Collider>();
            if (col == null) continue; // contenedor vacío
            col.isTrigger = true;

            Coleccionable c = go.GetComponent<Coleccionable>();
            if (c == null) c = Undo.AddComponent<Coleccionable>(go);
            c.tipo = TipoItem.Moneda;
            c.escenario = 1;
            c.valor = valor;
            EditorUtility.SetDirty(c);
            cuenta++;
        }
        return cuenta;
    }

    // =====================================================================
    //  2) OBSTÁCULOS DEL ESCENARIO 1
    // =====================================================================
    [MenuItem("Evaluacion 4/2 - Crear obstaculos del Escenario 1")]
    public static void CrearObstaculosEscenario1()
    {
        BorrarSiExiste("Obstaculos Escenario 1");
        GameObject raiz = new GameObject("Obstaculos Escenario 1");
        Undo.RegisterCreatedObjectUndo(raiz, "Obstaculos E1");

        Material muro = Mat("E4_Muro", new Color(0.35f, 0.35f, 0.4f));
        Material rojo = Mat("E4_Peligro", new Color(0.9f, 0.12f, 0.12f));

        // Estáticos: dos chicanas (estrechamientos) en zigzag
        Cubo("Barrera Estatica 1", raiz.transform, new Vector3(-12f, 1.5f, 5f), new Vector3(1.5f, 3f, 10f), muro);
        Cubo("Barrera Estatica 2", raiz.transform, new Vector3(-24f, 1.5f, -5f), new Vector3(1.5f, 3f, 10f), muro);

        // Dinámicos (3)
        CrearPatrulla("Patrulla E1-1", raiz.transform, new Vector3(-18f, 1f, -6f), new Vector3(-18f, 1f, 6f), new Vector3(2f, 2f, 2f), 3.5f, rojo);
        CrearGiratorio("Aspa E1-2", raiz.transform, new Vector3(-40f, 0.8f, 22f), new Vector3(10f, 0.8f, 0.8f), new Vector3(0f, 80f, 0f), rojo);
        CrearPatrulla("Patrulla E1-3", raiz.transform, new Vector3(-46f, 1f, 34f), new Vector3(-34f, 1f, 34f), new Vector3(2f, 2f, 2f), 4f, rojo);

        // Checkpoint y bonificador del Escenario 1
        CrearCheckpoint("Checkpoint Escenario 1", raiz.transform, new Vector3(-40f, 0.1f, 12f), new Vector3(6f, 0.2f, 3f), new Vector3(-40f, 1.2f, 12f));
        CrearBonus("Bonus Tiempo E1", raiz.transform, new Vector3(-46f, 1.2f, 6f), 1, 15f);

        Debug.Log("[Eval4] Obstaculos del Escenario 1 creados (ajusta sus posiciones si chocan con tu nivel).");
    }

    // =====================================================================
    //  3) ESCENARIO 2 + COMPUERTA
    // =====================================================================
    [MenuItem("Evaluacion 4/3 - Crear Escenario 2 y Compuerta")]
    public static void CrearEscenario2YCompuerta()
    {
        BorrarSiExiste("Escenario 2");
        GameObject raiz = new GameObject("Escenario 2");
        Undo.RegisterCreatedObjectUndo(raiz, "Escenario 2");
        Transform r = raiz.transform;

        // --- La compuerta es tu "Pared 3.1" (muro final del pasillo superior) ---
        GameObject pared = GameObject.Find("Pared 3.1");
        if (pared == null) pared = GameObject.Find("Compuerta"); // al repetir el paso no se duplica
        Vector3 O; // centro de la compuerta, a nivel del suelo
        GameObject puerta = pared;
        if (pared != null)
        {
            Transform t = pared.transform;
            O = new Vector3(t.position.x, t.position.y - t.lossyScale.y / 2f, t.position.z);
        }
        else
        {
            O = new Vector3(-1f, 3.7f, 70f);
            puerta = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Undo.RegisterCreatedObjectUndo(puerta, "Compuerta");
            puerta.transform.localScale = new Vector3(20.5f, 2f, 0.5f);
        }

        // Muy alta para que no se pueda saltar por encima
        Vector3 s = puerta.transform.localScale;
        puerta.name = "Compuerta";
        puerta.transform.localScale = new Vector3(24f, 14f, 2f);
        puerta.transform.position = new Vector3(O.x, O.y + 7f, O.z);
        puerta.GetComponent<Renderer>().sharedMaterial = Mat("E4_CompuertaCerrada", new Color(0.85f, 0.1f, 0.1f));
        Compuerta comp = puerta.GetComponent<Compuerta>();
        if (comp == null) comp = Undo.AddComponent<Compuerta>(puerta);
        comp.Configurar(Vector3.zero, 2f);
        EditorUtility.SetDirty(comp);

        // --- Materiales con otra ambientación (morado / naranja) ---
        Material piso = Mat("E4_PisoE2", new Color(0.28f, 0.12f, 0.4f));
        Material puente = Mat("E4_PuenteE2", new Color(0.85f, 0.4f, 0.1f));
        Material pilar = Mat("E4_PilarE2", new Color(0.8f, 0.2f, 0.9f));
        Material peligro = Mat("E4_Peligro", new Color(0.9f, 0.12f, 0.12f));

        // --- Geometría (coordenadas relativas a O) ---
        Cubo("Plataforma Entrada", r, O + new Vector3(0f, -0.5f, 6.25f), new Vector3(20f, 1f, 12f), piso);
        Cubo("Puente A", r, O + new Vector3(0f, -0.5f, 19.25f), new Vector3(3f, 1f, 14f), puente);
        Cubo("Plataforma B", r, O + new Vector3(0f, -0.5f, 32.25f), new Vector3(16f, 1f, 12f), piso);
        Cubo("Puente C", r, O + new Vector3(0f, -0.5f, 45.25f), new Vector3(2.5f, 1f, 14f), puente);
        Cubo("Plataforma Final", r, O + new Vector3(0f, -0.5f, 60.25f), new Vector3(20f, 1f, 16f), piso);

        // Pilares decorativos
        foreach (float x in new[] { -9.5f, 9.5f })
            foreach (float z in new[] { 52.8f, 67.7f })
                Cilindro("Pilar", r, O + new Vector3(x, 2f, z), new Vector3(1f, 2f, 1f), pilar);

        // Luces de ambientación
        CrearLuz("Luz E2 A", r, O + new Vector3(0f, 8f, 18f), new Color(1f, 0.5f, 0.1f));
        CrearLuz("Luz E2 B", r, O + new Vector3(0f, 8f, 50f), new Color(0.8f, 0.2f, 1f));

        // --- Obstáculos de mayor dificultad ---
        CrearPatrulla("Patrulla E2-1 (entrada)", r, O + new Vector3(-7f, 1f, 6.5f), O + new Vector3(7f, 1f, 6.5f), new Vector3(2f, 2f, 2f), 4.5f, peligro);
        CrearGiratorio("Aspa E2-2 (plataforma B)", r, O + new Vector3(0f, 0.7f, 32.25f), new Vector3(8f, 0.6f, 0.6f), new Vector3(0f, 110f, 0f), peligro);
        CrearPatrulla("Patrulla E2-3 (puente C)", r, O + new Vector3(-3.5f, 0.6f, 45f), O + new Vector3(3.5f, 0.6f, 45f), new Vector3(1.2f, 1.2f, 1.2f), 5f, peligro);
        CrearGiratorio("Aspa E2-4 (final)", r, O + new Vector3(0f, 0.7f, 60.25f), new Vector3(12f, 0.6f, 0.6f), new Vector3(0f, 130f, 0f), peligro);

        // --- Checkpoints (el primero actualiza el reaparecer al entrar al Escenario 2) ---
        CrearCheckpoint("Checkpoint E2 Entrada", r, O + new Vector3(0f, 0.1f, 2f), new Vector3(16f, 0.2f, 2f), O + new Vector3(0f, 1.2f, 4f));
        CrearCheckpoint("Checkpoint E2 Plataforma B", r, O + new Vector3(0f, 0.1f, 27.5f), new Vector3(6f, 0.2f, 2f), O + new Vector3(0f, 1.2f, 27.5f));
        CrearCheckpoint("Checkpoint E2 Final", r, O + new Vector3(0f, 0.1f, 52.8f), new Vector3(8f, 0.2f, 1.5f), O + new Vector3(0f, 1.2f, 53f));

        // --- Monedas del Escenario 2 (10) ---
        Vector3[] monedas =
        {
            new Vector3(-8f, 1.2f, 3f), new Vector3(8f, 1.2f, 10f),
            new Vector3(0f, 1.2f, 19f),
            new Vector3(-6f, 1.2f, 30f), new Vector3(-6f, 1.2f, 36f),
            new Vector3(0f, 1.2f, 41f), new Vector3(0f, 1.2f, 49.5f),
            new Vector3(-7f, 1.2f, 57f), new Vector3(7f, 1.2f, 57f), new Vector3(0f, 1.2f, 66f)
        };
        for (int i = 0; i < monedas.Length; i++)
            CrearMoneda("Moneda E2 " + (i + 1), r, O + monedas[i], 2);

        // --- Bonificadores de tiempo del Escenario 2 ---
        CrearBonus("Bonus Tiempo E2-1", r, O + new Vector3(6f, 1.2f, 34f), 2, 15f);
        CrearBonus("Bonus Tiempo E2-2", r, O + new Vector3(7f, 1.2f, 54.5f), 2, 15f);

        Debug.Log("[Eval4] Escenario 2 creado detrás de la compuerta en " + O + ".");
    }

    // =====================================================================
    //  4) HUD + PANTALLAS + GAMEMANAGER
    // =====================================================================
    [MenuItem("Evaluacion 4/4 - Crear HUD, pantallas y GameManager")]
    public static void CrearHUDyGameManager()
    {
        if (TMP_Settings.instance == null)
        {
            Debug.LogError("[Eval4] Importa primero TextMeshPro: Window > TextMeshPro > Import TMP Essential Resources. Luego repite este paso.");
            return;
        }

        BorrarSiExiste("HUD Canvas");
        BorrarSiExiste("GameManager");

        // El Canvas con Text (Legacy) del proyecto anterior se desactiva
        GameObject viejo = GameObject.Find("Canvas");
        if (viejo != null) viejo.SetActive(false);

        if (Object.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
            Debug.LogWarning("[Eval4] No hay EventSystem en la escena: GameObject > UI > Event System (necesario para el botón).");

        // Canvas escalable
        GameObject cgo = new GameObject("HUD Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Undo.RegisterCreatedObjectUndo(cgo, "HUD Canvas");
        Canvas canvas = cgo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler cs = cgo.GetComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920f, 1080f);
        cs.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        cs.matchWidthOrHeight = 0.5f;

        Transform c = cgo.transform;
        TMP_Text txtMonedas = Texto(c, "Txt Monedas", "Monedas: 0 / 0\nCompuerta: 0 / 0", 40, TextAlignmentOptions.TopLeft,
                                    new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40f, -30f), new Vector2(620f, 120f), Color.white);
        TMP_Text txtTiempo = Texto(c, "Txt Tiempo", "00:00", 72, TextAlignmentOptions.Top,
                                   new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -25f), new Vector2(420f, 100f), new Color(1f, 0.95f, 0.5f));
        TMP_Text txtVidas = Texto(c, "Txt Vidas", "Vidas: 3", 48, TextAlignmentOptions.TopRight,
                                  new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-40f, -30f), new Vector2(420f, 80f), new Color(1f, 0.4f, 0.4f));
        TMP_Text txtAviso = Texto(c, "Txt Aviso", "", 44, TextAlignmentOptions.Top,
                                  new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -150f), new Vector2(1300f, 90f), new Color(0.5f, 1f, 0.6f));

        TMP_Text resV, resD;
        Button btnV, btnD;
        GameObject pV = Panel(c, "Panel Victoria", "¡VICTORIA!", new Color(0.05f, 0.35f, 0.1f, 0.92f), out resV, out btnV);
        GameObject pD = Panel(c, "Panel Derrota", "DERROTA", new Color(0.4f, 0.05f, 0.05f, 0.92f), out resD, out btnD);

        // GameManager
        GameObject gmGO = new GameObject("GameManager");
        Undo.RegisterCreatedObjectUndo(gmGO, "GameManager");
        GameManager gm = gmGO.AddComponent<GameManager>();

        SerializedObject so = new SerializedObject(gm);
        Asignar(so, "jugador", Object.FindFirstObjectByType<Movimiento>());
        Asignar(so, "camara", Object.FindFirstObjectByType<CamaraController>());
        Asignar(so, "compuerta", Object.FindFirstObjectByType<Compuerta>());
        Asignar(so, "txtMonedas", txtMonedas);
        Asignar(so, "txtVidas", txtVidas);
        Asignar(so, "txtTiempo", txtTiempo);
        Asignar(so, "txtAviso", txtAviso);
        Asignar(so, "panelVictoria", pV);
        Asignar(so, "panelDerrota", pD);
        Asignar(so, "resumenVictoria", resV);
        Asignar(so, "resumenDerrota", resD);
        Asignar(so, "botonReiniciarVictoria", btnV);
        Asignar(so, "botonReiniciarDerrota", btnD);
        so.ApplyModifiedProperties();

        pV.SetActive(false);
        pD.SetActive(false);
        Debug.Log("[Eval4] HUD, paneles y GameManager creados.");
    }

    // =====================================================================
    //  AYUDANTES
    // =====================================================================
    static void Asignar(SerializedObject so, string prop, Object valor)
    {
        SerializedProperty p = so.FindProperty(prop);
        if (p == null) { Debug.LogWarning("[Eval4] GameManager no tiene el campo '" + prop + "'."); return; }
        p.objectReferenceValue = valor;
    }

    static void BorrarSiExiste(string nombre)
    {
        GameObject go = GameObject.Find(nombre);
        if (go != null) Undo.DestroyObjectImmediate(go);
    }

    static Material Mat(string nombre, Color color)
    {
        string ruta = CarpetaMat + "/" + nombre + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (m == null)
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Lit");
            if (sh == null) sh = Shader.Find("Standard");
            m = new Material(sh);
            AssetDatabase.CreateAsset(m, ruta);
        }
        m.color = color;
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
        EditorUtility.SetDirty(m);
        return m;
    }

    static GameObject Cubo(string nombre, Transform padre, Vector3 pos, Vector3 escala, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Undo.RegisterCreatedObjectUndo(go, "Crear " + nombre);
        go.name = nombre;
        go.transform.SetParent(padre, true);
        go.transform.position = pos;
        go.transform.localScale = escala;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    static GameObject Cilindro(string nombre, Transform padre, Vector3 pos, Vector3 escala, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Undo.RegisterCreatedObjectUndo(go, "Crear " + nombre);
        go.name = nombre;
        go.transform.SetParent(padre, true);
        go.transform.position = pos;
        go.transform.localScale = escala;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    static void CrearLuz(string nombre, Transform padre, Vector3 pos, Color color)
    {
        GameObject go = new GameObject(nombre);
        Undo.RegisterCreatedObjectUndo(go, "Luz");
        go.transform.SetParent(padre, true);
        go.transform.position = pos;
        Light l = go.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = color;
        l.range = 30f;
        l.intensity = 6f;
    }

    static void PonerPeligro(GameObject go)
    {
        if (go.GetComponent<Peligro>() == null) go.AddComponent<Peligro>();
    }

    static Rigidbody RBKinematico(GameObject go)
    {
        Rigidbody rb = go.GetComponent<Rigidbody>();
        if (rb == null) rb = go.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        return rb;
    }

    static void CrearPatrulla(string nombre, Transform padre, Vector3 a, Vector3 b, Vector3 escala, float vel, Material mat)
    {
        GameObject go = Cubo(nombre, padre, a, escala, mat);
        RBKinematico(go);
        PonerPeligro(go);
        Patrulla p = go.AddComponent<Patrulla>();
        p.Configurar(a, b, vel);
        EditorUtility.SetDirty(p);
    }

    static void CrearGiratorio(string nombre, Transform padre, Vector3 pos, Vector3 escala, Vector3 gradosPorSeg, Material mat)
    {
        GameObject go = Cubo(nombre, padre, pos, escala, mat);
        RBKinematico(go);
        PonerPeligro(go);
        ObstaculoGiratorio g = go.AddComponent<ObstaculoGiratorio>();
        g.Configurar(gradosPorSeg);
        EditorUtility.SetDirty(g);
    }

    static void CrearCheckpoint(string nombre, Transform padre, Vector3 pos, Vector3 escala, Vector3 puntoReaparicion)
    {
        GameObject go = Cubo(nombre, padre, pos, escala, Mat("E4_Checkpoint", new Color(1f, 0.85f, 0.1f)));

        BoxCollider bc = go.GetComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.size = new Vector3(1f, 25f, 1f);   // zona alta (≈ 5 m en mundo)
        bc.center = new Vector3(0f, 10f, 0f);

        GameObject spawn = new GameObject("Punto de reaparicion");
        Undo.RegisterCreatedObjectUndo(spawn, "Spawn");
        spawn.transform.SetParent(padre, true);   // hijo del grupo para no heredar escala del pad
        spawn.transform.position = puntoReaparicion;

        Checkpoint cp = go.AddComponent<Checkpoint>();
        cp.Configurar(spawn.transform);
        EditorUtility.SetDirty(cp);
    }

    static GameObject CrearMoneda(string nombre, Transform padre, Vector3 pos, int escenario)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/ItemNormal.prefab");
        GameObject go;
        if (prefab != null)
        {
            go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        }
        else
        {
            go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.transform.localScale = Vector3.one * 0.6f;
            go.GetComponent<Renderer>().sharedMaterial = Mat("E4_Moneda", new Color(1f, 0.85f, 0.1f));
        }
        Undo.RegisterCreatedObjectUndo(go, "Crear " + nombre);
        go.name = nombre;
        go.transform.SetParent(padre, true);
        go.transform.position = pos;

        Collider col = go.GetComponent<Collider>();
        if (col == null) col = go.AddComponent<SphereCollider>();
        col.isTrigger = true;

        Coleccionable c = go.GetComponent<Coleccionable>();
        if (c == null) c = go.AddComponent<Coleccionable>();
        c.tipo = TipoItem.Moneda;
        c.escenario = escenario;
        c.valor = 1;
        EditorUtility.SetDirty(c);
        return go;
    }

    static void CrearBonus(string nombre, Transform padre, Vector3 pos, int escenario, float segundos)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Undo.RegisterCreatedObjectUndo(go, "Crear " + nombre);
        go.name = nombre;
        go.transform.SetParent(padre, true);
        go.transform.position = pos;
        go.transform.localScale = Vector3.one * 0.8f;
        go.GetComponent<Renderer>().sharedMaterial = Mat("E4_BonusTiempo", new Color(0.1f, 0.9f, 1f));

        SphereCollider sc = go.GetComponent<SphereCollider>();
        sc.isTrigger = true;
        sc.radius = 0.7f;

        Coleccionable c = go.AddComponent<Coleccionable>();
        c.tipo = TipoItem.BonusTiempo;
        c.escenario = escenario;
        c.segundosBonus = segundos;
        EditorUtility.SetDirty(c);

        go.AddComponent<Rotador>(); // tu script existente, para que gire
    }

    // ---- UI ----
    static TMP_Text Texto(Transform padre, string nombre, string texto, int tam, TextAlignmentOptions alin,
                          Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, Color color)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(go, "Crear " + nombre);
        go.transform.SetParent(padre, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchor; rt.anchorMax = anchor; rt.pivot = pivot;
        rt.anchoredPosition = pos; rt.sizeDelta = size;

        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        t.text = texto;
        t.fontSize = tam;
        t.alignment = alin;
        t.color = color;
        t.fontStyle = FontStyles.Bold;
        t.raycastTarget = false;
        return t;
    }

    static GameObject Panel(Transform padre, string nombre, string titulo, Color fondo, out TMP_Text resumen, out Button boton)
    {
        GameObject p = new GameObject(nombre, typeof(RectTransform), typeof(Image));
        Undo.RegisterCreatedObjectUndo(p, "Crear " + nombre);
        p.transform.SetParent(padre, false);
        RectTransform rt = p.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        p.GetComponent<Image>().color = fondo;

        Texto(p.transform, "Titulo", titulo, 120, TextAlignmentOptions.Center,
              new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 230f), new Vector2(1400f, 180f), Color.white);
        resumen = Texto(p.transform, "Resumen", "", 50, TextAlignmentOptions.Center,
              new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 10f), new Vector2(1300f, 300f), Color.white);

        GameObject b = new GameObject("Boton Reiniciar", typeof(RectTransform), typeof(Image), typeof(Button));
        Undo.RegisterCreatedObjectUndo(b, "Boton");
        b.transform.SetParent(p.transform, false);
        RectTransform brt = b.GetComponent<RectTransform>();
        brt.anchorMin = new Vector2(0.5f, 0.5f); brt.anchorMax = new Vector2(0.5f, 0.5f); brt.pivot = new Vector2(0.5f, 0.5f);
        brt.anchoredPosition = new Vector2(0f, -230f); brt.sizeDelta = new Vector2(520f, 120f);
        Image img = b.GetComponent<Image>();
        img.color = new Color(0.95f, 0.95f, 0.95f);
        boton = b.GetComponent<Button>();
        boton.targetGraphic = img;

        Texto(b.transform, "Texto", "Reiniciar partida", 52, TextAlignmentOptions.Center,
              new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(500f, 110f), new Color(0.1f, 0.1f, 0.1f));
        return p;
    }
}
#endif