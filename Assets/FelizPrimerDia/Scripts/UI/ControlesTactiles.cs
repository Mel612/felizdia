using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
#endif

// Controles táctiles para celular y tablet. Aparecen solos en Android e iOS; para probarlos
// en la PC se marca "Forzar Controles Tactiles" en el objeto Juego (se usan con el mouse).
// - Abajo a la izquierda: joystick (moverse, y arriba o abajo en los menús).
// - Abajo a la derecha: E (usar o aceptar), CORRER, FLASH y BOTELLA si se tiene.
//   En la persecución: SALTAR (grande), AGACHAR y CORRER.
// - En los diálogos, tocar la mitad derecha de la pantalla avanza, como E.
// - Arriba a la izquierda: MENÚ, que despliega mapa, inventario, celular, botella, cuaderno y pausa,
//   y ESC, siempre visible: salta cinemáticas, cierra, vuelve atrás o pausa.
// - Centro abajo: números 1-6 (solo en las cámaras del cuarto secreto y los videos del cuaderno).
// Todo se acomoda a la zona segura de la pantalla (sin el notch).
// Cada botón "presiona" una tecla del juego, así el resto del código funciona igual que con teclado.
// Teclas virtuales: guarda qué botones táctiles están presionados, para que Entrada los lea como teclas.
public static class Tactil
{
    static readonly HashSet<Tecla> presionadas = new HashSet<Tecla>();
    static readonly HashSet<Tecla> bajadas = new HashSet<Tecla>();
    static readonly HashSet<Tecla> antes = new HashSet<Tecla>();
    public static Vector2 Joystick;
    static int frame = -1;

    // Indica si una tecla virtual está presionada (o se presionó en este cuadro).
    public static bool Revisar(Tecla t, bool bajada) { return bajada ? bajadas.Contains(t) : presionadas.Contains(t); }

    // Lo llama ControlesTactiles una vez por cuadro con los botones que están presionados.
    public static void Actualizar(HashSet<Tecla> ahora, Vector2 joy)
    {
        if (frame == Time.frameCount) return;
        frame = Time.frameCount;
        Joystick = joy;
        // El joystick también funciona como flechas (para menús, minijuegos y persecuciones)
        if (joy.y > 0.55f) ahora.Add(Tecla.Arriba);
        if (joy.y < -0.55f) ahora.Add(Tecla.Abajo);
        if (joy.x < -0.55f) ahora.Add(Tecla.Izquierda);
        if (joy.x > 0.55f) ahora.Add(Tecla.Derecha);
        bajadas.Clear();
        foreach (Tecla t in ahora) if (!antes.Contains(t)) bajadas.Add(t);
        presionadas.Clear();
        foreach (Tecla t in ahora) presionadas.Add(t);
        antes.Clear();
        foreach (Tecla t in ahora) antes.Add(t);
    }

    // Suelta todas las teclas virtuales.
    public static void Limpiar() { presionadas.Clear(); bajadas.Clear(); antes.Clear(); Joystick = Vector2.zero; }
}

// Dibuja los botones en pantalla y lee los dedos.
public class ControlesTactiles : MonoBehaviour
{
    public static bool Forzar;   // opción del objeto Juego para probar en la PC
    // Opción "Botones táctiles": AUTO (solo en el celular), SÍ (también en la PC, con el mouse) o NO.
    public static bool Activos
    {
        get
        {
            Ajustes.Cargar();
            if (Forzar || Ajustes.Tactiles == 1) return true;
            if (Ajustes.Tactiles == 2) return false;
            return Application.isMobilePlatform;   // Android, iOS y WebGL abierto desde el celular
        }
    }
    public static ControlesTactiles Instancia;
    float tamArmado;

    // UIJuego lo llama cada cuadro: crea, quita o rearma los botones si cambió la opción.
    public static void Revisar(UIJuego ui)
    {
        bool quiero = Activos;
        if (quiero && Instancia == null) Crear(ui);
        else if (!quiero && Instancia != null) { Destroy(Instancia.gameObject); Instancia = null; Tactil.Limpiar(); }
        else if (quiero && Instancia != null && !Mathf.Approximately(Instancia.tamArmado, Ajustes.FactorBotones))
        {
            Destroy(Instancia.gameObject); Instancia = null; Tactil.Limpiar();
            Crear(ui);
        }
    }

    // Grupos de botones, para mostrar u ocultar cada grupo según la situación.
    enum Grupo { Siempre, Accion, Menu, ItemMenu, Atras, Numero, Saltar, Agachar, Botella }

    // Un botón: su texto, la tecla que presiona, su posición y su grupo.
    class Boton
    {
        public RectTransform rt;
        public Image img;
        public Text txt;
        public Tecla tecla;
        public Grupo grupo;
        public int numero;   // 1 a 6 para los botones de números
        public Vector2 pos;   // posición normal (en la persecución algunos se mueven)
        public float tam;
    }

    UIJuego ui;
    RectTransform raiz, zona, baseJoy, palanca, filaNumeros, barraMenu;
    readonly List<Boton> botones = new List<Boton>();
    Boton botonMenu, botonSaltar, botonE, botonCorrer, botonEsc;
    float F = 1f;   // tamaño elegido en Opciones
    bool desplegado, cerrarMenu, menuTocadoAntes;
    int dedoJoy = -1;
    Vector2 centroJoy;
    readonly HashSet<Tecla> ahora = new HashSet<Tecla>();
    Rect ultimaZona;

    // Radio y posición del joystick.
    const float RadioJoy = 150f;
    static readonly Vector2 PosJoy = new Vector2(240, 230);

    // Crea el canvas de los controles encima de la interfaz.
    public static void Crear(UIJuego ui)
    {
        GameObject go = new GameObject("Controles táctiles", typeof(RectTransform));
        go.transform.SetParent(ui.transform, false);
        Canvas cv = go.AddComponent<Canvas>();
        cv.overrideSorting = true;
        cv.sortingOrder = 450;   // encima de diálogos y menús (el brillo va en 500)
        ControlesTactiles c = go.AddComponent<ControlesTactiles>();
        c.ui = ui;
        c.F = c.tamArmado = Ajustes.FactorBotones;
        Instancia = c;
        c.raiz = go.GetComponent<RectTransform>();
        c.raiz.anchorMin = Vector2.zero; c.raiz.anchorMax = Vector2.one; c.raiz.offsetMin = c.raiz.offsetMax = Vector2.zero;
        // Zona segura: sin el notch ni los bordes curvos del celular
        GameObject gz = new GameObject("Zona segura", typeof(RectTransform));
        gz.transform.SetParent(go.transform, false);
        c.zona = gz.GetComponent<RectTransform>();
        c.zona.anchorMin = Vector2.zero; c.zona.anchorMax = Vector2.one; c.zona.offsetMin = c.zona.offsetMax = Vector2.zero;
        c.Armar();
    }

    // Crea el joystick y todos los botones.
    void Armar()
    {
        // Joystick, abajo a la izquierda
        baseJoy = Circulo("Joystick", PosJoy * F, new Vector2(260, 260) * F, new Color(1, 1, 1, 0.1f));
        palanca = Circulo("Palanca", Vector2.zero, new Vector2(115, 115) * F, new Color(1, 1, 1, 0.3f));
        palanca.SetParent(baseJoy, false);
        palanca.anchorMin = palanca.anchorMax = new Vector2(0.5f, 0.5f);
        palanca.anchoredPosition = Vector2.zero;

        // Botones de acción, abajo a la derecha, donde llega el pulgar
        Vector2 abajoDer = new Vector2(1, 0);
        botonE = Agregar("E", Tecla.Interactuar, abajoDer, new Vector2(-150, 170), 190, Util.Hex("#ffd166"), Grupo.Siempre, 64);
        botonCorrer = Agregar("CORRER", Tecla.Correr, abajoDer, new Vector2(-350, 105), 135, Util.Hex("#4cc9f0"), Grupo.Accion, 24);
        botonSaltar = Agregar("SALTAR", Tecla.Accion, abajoDer, new Vector2(-340, 285), 125, Util.Hex("#7bd389"), Grupo.Saltar, 24);
        Agregar("FLASH", Tecla.Flash, abajoDer, new Vector2(-150, 380), 115, Util.Hex("#ffffff"), Grupo.Accion, 24);
        // Persecución: AGACHAR (para pasar bajo tubos y carteles). Pasillos: BOTELLA si se tiene alguna
        Agregar("AGACHAR", Tecla.Abajo, abajoDer, new Vector2(-370, 120), 150, Util.Hex("#ff9f1c"), Grupo.Agachar, 22);
        Agregar("BOTELLA", Tecla.Lanzar, abajoDer, new Vector2(-345, 300), 115, Util.Hex("#a3e635"), Grupo.Botella, 20);

        // Arriba a la izquierda, debajo del reloj: MENÚ (en el juego) o ATRÁS (en menús y cinemáticas)
        Vector2 arribaIzq = new Vector2(0, 1);
        botonMenu = Agregar("MENÚ", Tecla.Saltar, arribaIzq, new Vector2(85, -235), 115, Util.Hex("#ffd166"), Grupo.Menu, 24);
        // ESC: salta cinemáticas y tutorial, cierra menús y pantallas y vuelve atrás;
        // en la persecución, en el cuarto secreto y jugando libre, pausa
        botonEsc = Agregar("ESC", Tecla.Saltar, arribaIzq, new Vector2(85, -235), 115, Util.Hex("#ff8080"), Grupo.Atras, 28);

        // Menú desplegable: una barra con los demás botones
        GameObject gb = new GameObject("Menú desplegado", typeof(RectTransform));
        gb.transform.SetParent(zona, false);
        barraMenu = gb.GetComponent<RectTransform>();
        barraMenu.anchorMin = barraMenu.anchorMax = arribaIzq;
        barraMenu.pivot = new Vector2(0f, 0.5f);
        barraMenu.sizeDelta = new Vector2(7 * 128 + 24, 140) * F;
        barraMenu.anchoredPosition = new Vector2(155, -235) * F;
        Image fondo = gb.AddComponent<Image>();
        fondo.color = new Color(0.04f, 0.03f, 0.07f, 0.85f);
        fondo.raycastTarget = false;
        string[] nombres = { "MAPA", "INVENTARIO", "CELULAR", "BOTELLA", "CUADERNO", "PAUSA", "CERRAR" };
        Tecla[] teclas = { Tecla.Mapa, Tecla.Inventario, Tecla.Celular, Tecla.Lanzar, Tecla.Cuaderno, Tecla.Pausa, Tecla.Saltar };
        for (int i = 0; i < nombres.Length; i++)
        {
            Boton b = Agregar(nombres[i], teclas[i], arribaIzq, new Vector2(85 + 128 + 12 + i * 128, -235), 112, new Color(1, 1, 1, 0.95f), Grupo.ItemMenu, 18);
            if (i == nombres.Length - 1) b.tecla = Tecla.N6 + 100;   // CERRAR no presiona ninguna tecla
        }

        // Números (solo para las cámaras del cuarto secreto y los videos del cuaderno)
        GameObject gf = new GameObject("Números 1-6", typeof(RectTransform));
        gf.transform.SetParent(zona, false);
        filaNumeros = gf.GetComponent<RectTransform>();
        filaNumeros.anchorMin = filaNumeros.anchorMax = new Vector2(0.5f, 0f);
        filaNumeros.anchoredPosition = Vector2.zero;
        Tecla[] nums = { Tecla.N1, Tecla.N2, Tecla.N3, Tecla.N4, Tecla.N5, Tecla.N6 };
        for (int i = 0; i < 6; i++)
        {
            Boton b = Agregar((i + 1).ToString(), nums[i], new Vector2(0.5f, 0f), new Vector2(-375 + i * 150, 80), 110, Util.Hex("#ffd166"), Grupo.Numero, 44);
            b.rt.SetParent(filaNumeros, true);
            b.numero = i + 1;
        }
    }

    // Crea un círculo de color en la pantalla.
    RectTransform Circulo(string nombre, Vector2 pos, Vector2 tam, Color c)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform));
        go.transform.SetParent(zona, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = Vector2.zero;
        rt.sizeDelta = tam;
        rt.anchoredPosition = pos;
        Image im = go.AddComponent<Image>();
        im.sprite = Arte.CirculoUI();
        im.color = c;
        im.raycastTarget = false;
        return rt;
    }

    // Crea un botón con su texto, su tecla, su posición, su tamaño y su grupo.
    Boton Agregar(string texto, Tecla tecla, Vector2 ancla, Vector2 pos, float tam, Color c, Grupo grupo, int letra)
    {
        GameObject go = new GameObject("Botón " + texto, typeof(RectTransform));
        go.transform.SetParent(zona, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = ancla;
        rt.sizeDelta = new Vector2(tam, tam) * F;
        rt.anchoredPosition = pos * F;
        Image im = go.AddComponent<Image>();
        im.sprite = Arte.CirculoUI();
        im.color = new Color(0.05f, 0.04f, 0.08f, 0.5f);
        im.raycastTarget = false;
        // Aro de color para distinguir el botón aunque el fondo sea oscuro
        GameObject ga = new GameObject("Aro", typeof(RectTransform));
        ga.transform.SetParent(rt, false);
        RectTransform ra = ga.GetComponent<RectTransform>();
        ra.anchorMin = Vector2.zero; ra.anchorMax = Vector2.one; ra.offsetMin = new Vector2(-3, -3); ra.offsetMax = new Vector2(3, 3);
        Image aro = ga.AddComponent<Image>();
        aro.sprite = Arte.CirculoUI();
        aro.color = new Color(c.r, c.g, c.b, 0.16f);
        aro.raycastTarget = false;
        ga.transform.SetAsFirstSibling();
        Text t = Util.TextoUI(rt, texto, Mathf.RoundToInt(letra * F), c, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, new Vector2(4, 0), new Vector2(-4, 0));
        t.fontStyle = FontStyle.Bold;
        t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        Boton b = new Boton { rt = rt, img = im, txt = t, tecla = tecla, grupo = grupo, pos = pos * F, tam = tam * F };
        botones.Add(b);
        return b;
    }

    // Dedos en la pantalla
    struct Dedo { public int id; public Vector2 pos; public bool empezo; }
    readonly List<Dedo> dedos = new List<Dedo>();
    // Dedos que ya estaban en la pantalla cuando aparecieron los controles (por ejemplo, el dedo sobre E
    // al elegir piso en el ascensor). Se ignoran hasta que se levanten, para que no presionen E otra vez en el piso nuevo.
    readonly HashSet<int> dedosViejos = new HashSet<int>();
    bool primerCuadro = true;
    float creado;

    // Lee los dedos que están tocando la pantalla, sin contar los viejos.
    void LeerDedos()
    {
        LeerDedosCrudo();
        if (primerCuadro) { primerCuadro = false; creado = Time.unscaledTime; foreach (Dedo d in dedos) dedosViejos.Add(d.id); }
        HashSet<int> vivos = new HashSet<int>();
        foreach (Dedo d in dedos) vivos.Add(d.id);
        dedosViejos.RemoveWhere(id => !vivos.Contains(id));
        dedos.RemoveAll(d => dedosViejos.Contains(d.id));
    }

    // Lee los toques de la pantalla (o el mouse en la PC).
    void LeerDedosCrudo()
    {
        dedos.Clear();
#if ENABLE_INPUT_SYSTEM
        Touchscreen ts = Touchscreen.current;
        if (ts != null)
            foreach (TouchControl t in ts.touches)
                if (t.press.isPressed)
                    dedos.Add(new Dedo { id = t.touchId.ReadValue(), pos = t.position.ReadValue(), empezo = t.press.wasPressedThisFrame });
        if (dedos.Count == 0 && Forzar && Mouse.current != null && Mouse.current.leftButton.isPressed)
            dedos.Add(new Dedo { id = 999, pos = Mouse.current.position.ReadValue(), empezo = Mouse.current.leftButton.wasPressedThisFrame });
#else
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch t = Input.GetTouch(i);
            if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) continue;
            dedos.Add(new Dedo { id = t.fingerId, pos = t.position, empezo = t.phase == TouchPhase.Began });
        }
        if (dedos.Count == 0 && Forzar && Input.GetMouseButton(0))
            dedos.Add(new Dedo { id = 999, pos = Input.mousePosition, empezo = Input.GetMouseButtonDown(0) });
#endif
    }

    // Relación entre píxeles de la pantalla y unidades del canvas.
    float Escala { get { return raiz.rect.width > 0f ? Screen.width / raiz.rect.width : 1f; } }

    // Ajusta los controles a la zona segura de la pantalla.
    void AjustarZonaSegura()
    {
        Rect s = Screen.safeArea;
        if (s == ultimaZona || Screen.width <= 0) return;
        ultimaZona = s;
        float e = Escala;
        zona.offsetMin = new Vector2(s.xMin / e, s.yMin / e);
        zona.offsetMax = new Vector2(-(Screen.width - s.xMax) / e, -(Screen.height - s.yMax) / e);
    }

    // Cada cuadro: muestra los botones que corresponden, lee los dedos y presiona las teclas virtuales.
    void Update()
    {
        transform.SetAsLastSibling();
        AjustarZonaSegura();
        Juego j = Juego.I;
        TipoEscena tipo = j != null ? j.tipoEscena : TipoEscena.Menu;

        // Si hay algo a pantalla completa (pausa, mapa, inventario, cuaderno, celular), se ocultan los botones del juego
        bool pantallaCompleta = j == null || j.Pausado || MiniMapa.HayUnoAbierto || Inventario.HayUnoAbierto ||
                                ui.CuadernoAbierto || Celular.HayUnoAbierto || ui.PantallaVisible;
        bool jugandoLibre = tipo == TipoEscena.Piso && !pantallaCompleta && !Cine.Activa && j != null && !j.Bloqueado;
        bool persecucion = tipo == TipoEscena.Persecucion && !pantallaCompleta;
        bool minijuego = Minijuego.Actual != null;
        bool verAtras = pantallaCompleta || Cine.Activa || tipo == TipoEscena.Menu || tipo == TipoEscena.Cuarto || tipo == TipoEscena.Galeria || tipo == TipoEscena.Pantallas;
        if (!jugandoLibre) desplegado = false;

        int n = 0;
        if (tipo == TipoEscena.Cuarto && !pantallaCompleta) n = 6;
        else if (ui.CuadernoAbierto) n = 5;

        botonSaltar.txt.text = persecucion ? "SALTAR" : "ACCIÓN";
        // ESC: jugando libre va debajo de MENÚ; en todo lo demás, arriba a la izquierda
        Posicionar(botonEsc, jugandoLibre ? new Vector2(85, -375) * F : botonEsc.pos, botonEsc.tam * (jugandoLibre ? 0.85f : 1f));
        bool escPausa = !pantallaCompleta && !Cine.Activa && !Tutorial.Activo &&
                        (persecucion || tipo == TipoEscena.Cuarto || jugandoLibre);
        // En la persecución SALTAR va donde está E (el botón grande del pulgar) y CORRER sube
        Posicionar(botonSaltar, persecucion ? new Vector2(-150, 170) * F : botonSaltar.pos, persecucion ? 190f * F : botonSaltar.tam);
        Posicionar(botonCorrer, persecucion ? new Vector2(-330, 330) * F : botonCorrer.pos, botonCorrer.tam);
        foreach (Boton b in botones)
        {
            bool ver;
            switch (b.grupo)
            {
                case Grupo.Siempre: ver = !persecucion; break;            // en la persecución no hay nada que usar
                case Grupo.Accion: ver = jugandoLibre || (persecucion && b.tecla == Tecla.Correr); break;
                case Grupo.Saltar: ver = persecucion || minijuego; break;
                case Grupo.Agachar: ver = persecucion; break;
                case Grupo.Botella: ver = jugandoLibre && Partida.Lanzables > 0; break;
                case Grupo.Menu: ver = jugandoLibre; break;
                case Grupo.ItemMenu: ver = jugandoLibre && desplegado; break;
                case Grupo.Atras: ver = true; break;
                default: ver = b.numero <= n; break;
            }
            if (b.rt.gameObject.activeSelf != ver) b.rt.gameObject.SetActive(ver);
        }
        if (barraMenu.gameObject.activeSelf != (jugandoLibre && desplegado)) barraMenu.gameObject.SetActive(jugandoLibre && desplegado);
        barraMenu.SetAsFirstSibling();
        filaNumeros.anchoredPosition = new Vector2((6 - n) * 75f * F, 0f);

        LeerDedos();
        ahora.Clear();
        Vector2 joy = Vector2.zero;
        bool joyVivo = false, menuTocado = false, itemTocado = false;
        foreach (Dedo d in dedos)
        {
            if (d.id == dedoJoy) { joyVivo = true; joy = MoverJoy(d.pos); continue; }
            Boton tocado = null;
            foreach (Boton b in botones)
                if (b.rt.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(b.rt, d.pos, null)) { tocado = b; break; }
            if (tocado != null)
            {
                if (tocado.grupo == Grupo.Menu) { menuTocado = true; continue; }       // MENÚ abre/cierra la barra
                if (tocado.grupo == Grupo.ItemMenu) { itemTocado = true; cerrarMenu = true; }
                if (tocado == botonEsc && escPausa) { ahora.Add(Tecla.Pausa); continue; }
                if ((int)tocado.tecla < 100) ahora.Add(tocado.tecla);
                continue;
            }
            // En un diálogo, tocar la mitad derecha de la pantalla avanza (como E)
            if (d.empezo && j != null && j.dialogo != null && j.dialogo.Abierto && d.pos.x >= Screen.width * 0.45f)
            {
                ahora.Add(Tecla.Interactuar);
                continue;
            }
            // Un dedo nuevo en la mitad izquierda de la pantalla toma el joystick
            if (d.empezo && dedoJoy < 0 && d.pos.x < Screen.width * 0.45f && !(desplegado && d.pos.y > Screen.height * 0.6f))
            {
                dedoJoy = d.id;
                joyVivo = true;
                centroJoy = d.pos;
            }
        }
        if (menuTocado && !menuTocadoAntes) { desplegado = !desplegado; Sonido.Efecto("click", 0.5f, 1.2f); }
        menuTocadoAntes = menuTocado;
        if (cerrarMenu && !itemTocado) { desplegado = false; cerrarMenu = false; }   // el menú se cierra al soltar el botón elegido
        if (!joyVivo) { dedoJoy = -1; palanca.anchoredPosition = Vector2.zero; baseJoy.anchoredPosition = PosJoy * F; }

        // Los botones presionados se iluminan
        foreach (Boton b in botones)
        {
            bool on = (b.grupo == Grupo.Menu && desplegado) || ((int)b.tecla < 100 && ahora.Contains(b.tecla)) || (b == botonEsc && ahora.Contains(Tecla.Pausa));
            b.img.color = on ? new Color(1f, 1f, 1f, 0.35f) : new Color(0.05f, 0.04f, 0.08f, 0.5f);
        }
        Tactil.Actualizar(ahora, joy);
    }

    // Coloca un botón en una posición y tamaño.
    static void Posicionar(Boton b, Vector2 pos, float tam)
    {
        if (b == null) return;
        if (b.rt.anchoredPosition != pos) b.rt.anchoredPosition = pos;
        if (!Mathf.Approximately(b.rt.sizeDelta.x, tam)) b.rt.sizeDelta = new Vector2(tam, tam);
    }

    // Calcula la dirección del joystick a partir de la posición del dedo.
    Vector2 MoverJoy(Vector2 dedo)
    {
        // La base del joystick sigue al dedo donde se apoyó
        float escala = Escala;
        baseJoy.anchoredPosition = (centroJoy - new Vector2(Screen.safeArea.xMin, Screen.safeArea.yMin)) / escala;
        Vector2 delta = (dedo - centroJoy) / escala;
        float radio = RadioJoy * F;
        if (delta.magnitude > radio) delta = delta.normalized * radio;
        palanca.anchoredPosition = delta;
        Vector2 v = delta / radio;
        return v.magnitude < 0.15f ? Vector2.zero : v;
    }

    void OnDisable() { Tactil.Limpiar(); }
    void OnDestroy() { if (Instancia == this) Instancia = null; }
}
