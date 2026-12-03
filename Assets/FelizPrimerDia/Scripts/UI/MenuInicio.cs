using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Pantalla de inicio. De fondo se ve la entrada de la universidad de noche, con truenos,
// lluvia y el Pepino parado bajo un farol.
// Opciones: continuar, cargar partida, nueva partida, cuarto secreto, logros, opciones,
// cómo jugar y créditos. El cuarto secreto es un nivel escondido: solo aparece después
// de encontrarlo jugando la historia.
public class MenuInicio : MonoBehaviour
{
    // Opciones del menú: dependen de lo que ya se desbloqueó
    readonly List<string> ids = new List<string>();
    readonly List<string> nombres = new List<string>();

    Juego juego;
    RectTransform raiz, panelInfo;
    Text txtOpciones, txtInfo, txtTitulo, txtMateo;
    RawImage lluvia;
    int seleccion;
    bool empezar;
    bool infoAbierta, eligiendoNoche, eligiendoEspacio, ocupado;
    float tTrueno = 4f, tPepino = 2f, tTitulo;
    SpriteRenderer pepino, farol;

    // Fondo ilustrado (Resources/Fondos/Menu_Noche.png, 1600 x 540, en pixel art).
    // Se ajusta a cualquier pantalla: llena el alto y, si sobra ancho, muestra más ciudad a la izquierda.
    // El edificio queda siempre a la derecha y el menú sobre la ciudad y el Illimani.
    const float FondoW = 1600f, FondoH = 540f;
    const float FocoX = 1480f;   // borde derecho del edificio y el farol: siempre visibles
    RectTransform fondo, pepinoUI, farolUI, lobbyUI;
    Image imgPepino;
    float tLobby;

    // Indica si existe el fondo ilustrado.
    public static bool HayFondo { get { return TexturaFondo() != null; } }

    static Texture2D TexturaFondo()
    {
        Texture2D t = Resources.Load<Texture2D>("Fondos/Menu_Noche");
        if (t != null) { t.filterMode = FilterMode.Point; t.wrapMode = TextureWrapMode.Clamp; }
        return t;
    }

    // Coloca un elemento en coordenadas del dibujo (x desde la izquierda, y desde arriba, en px del fondo).
    RectTransform EnFondo(string nombre, Sprite s, float x, float yPies, float alto, Color c, Vector2 pivote)
    {
        Image im = Util.Imagen(fondo, nombre, s, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
        im.color = c;
        im.raycastTarget = false;
        im.preserveAspect = true;
        RectTransform r = im.rectTransform;
        float ancho = s != null ? alto * s.rect.width / s.rect.height : alto;
        Vector2 a = new Vector2(x / FondoW, 1f - yPies / FondoH);
        r.anchorMin = r.anchorMax = a;
        r.pivot = pivote;
        r.sizeDelta = Vector2.zero;
        r.gameObject.AddComponent<TamFondo>().Iniciar(ancho / FondoW, alto / FondoH);
        return r;
    }

    // Arma el fondo con sus luces y el Pepino.
    void ArmarFondo(Vector2 cero, Vector2 uno)
    {
        Texture2D tx = TexturaFondo();
        if (tx == null) return;
        Util.Panel(raiz, "Negro", Color.black, cero, uno, cero, cero).GetComponent<Image>().raycastTarget = false;
        RawImage ri = new GameObject("Fondo (Menu_Noche.png)", typeof(RectTransform)).AddComponent<RawImage>();
        ri.transform.SetParent(raiz, false);
        ri.texture = tx;
        ri.uvRect = new Rect(0f, 0f, 1f, 1f);
        ri.raycastTarget = false;
        fondo = ri.rectTransform;
        fondo.anchorMin = fondo.anchorMax = new Vector2(0f, 0f);
        fondo.pivot = Vector2.zero;
        AjustarFondo();

        // Lobby encendido; el tubo falla de vez en cuando
        lobbyUI = EnFondo("Lobby (parpadeo)", Arte.Luz(), 1255f, 462f, 120f, new Color(0.55f, 0.85f, 0.85f, 0.18f), new Vector2(0.5f, 0f));
        // El Pepino parado en la calle, bajo la lluvia, frente a la universidad
        Sprite sp = Arte.Pepino() != null ? Arte.Pepino().Frente : null;
        pepinoUI = EnFondo("Pepino", sp, 1392f, 506f, 84f, new Color(0.5f, 0.48f, 0.58f, 1f), new Vector2(0.5f, 0f));
        imgPepino = pepinoUI.GetComponent<Image>();
        EnFondo("Sombra del Pepino", Arte.Sombra(), 1392f, 509f, 8f, new Color(0f, 0f, 0f, 0.55f), new Vector2(0.5f, 0.5f));
        pepinoUI.SetAsLastSibling();
        // Halo del farol de la derecha, que parpadea
        farolUI = EnFondo("Luz del farol", Arte.Luz(), 1498f, 360f, 120f, new Color(1f, 0.82f, 0.5f, 0.25f), new Vector2(0.5f, 0.5f));
    }

    // Ajusta el fondo al tamaño de la pantalla.
    void AjustarFondo()
    {
        if (fondo == null || raiz == null) return;
        Rect r = raiz.rect;
        if (r.width <= 1f || r.height <= 1f) { r = new Rect(0, 0, 1920, 1080); }
        float esc = Mathf.Max(r.height / FondoH, r.width / FondoW);
        float dw = FondoW * esc, dh = FondoH * esc;
        float x = r.width * 0.985f - FocoX * esc;   // el edificio pegado a la derecha
        x = Mathf.Clamp(x, r.width - dw, 0f);
        fondo.sizeDelta = new Vector2(dw, dh);
        fondo.anchoredPosition = new Vector2(x, 0f);   // la calle siempre abajo; si sobra, se corta el cielo
    }

    // Encuadre de la cámara cuando no hay fondo ilustrado: el cielo con la luna, el edificio y la vereda
    public static Vector2 CamaraOffset { get { return FachadaUnifranz.EdificioDibujado(true) ? new Vector2(-6.2f, 4.4f) : new Vector2(-0.6f, 5.1f); } }
    public const float CamaraZoom = 7.5f;

    // Muestra el menú y espera a que se elija nueva partida (o se cargue una).
    public static IEnumerator Mostrar(Juego j)
    {
        Cine c = Cine.Empezar(true);
        j.ui.Barras(false);
        j.ui.HudVisible = false;
        // Fachada de la universidad de noche (se arma lejos del campus)
        Vector2 o = FachadaUnifranz.OrigenNoche;
        bool conFondo = TexturaFondo() != null;   // con la ilustración no hace falta armar la fachada
        if (!conFondo) FachadaUnifranz.Construir(c, o, true);
        c.Camara(o + CamaraOffset, CamaraZoom);
        j.ui.Telon(1f, 0f);
        j.ui.Telon(0f, 2.5f);
        Sonido.Musica("m_menu", 2f);
        Sonido.Ambiente(null, 0f);

        // Necesita un RectTransform que ocupe toda la pantalla; si no, el texto sale en una columna
        GameObject go = new GameObject("Menú de inicio", typeof(RectTransform));
        go.transform.SetParent(j.ui.transform, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        MenuInicio m = go.AddComponent<MenuInicio>();
        m.juego = j;
        if (!conFondo)
        {
            m.pepino = c.Actor("Pepino", Arte.Pepino(), o + new Vector2(5.6f, -0.9f));   // bajo el farol
            m.farol = c.Objeto("Luz del farol (parpadeo)", Arte.Luz(), o + new Vector2(5.6f, 0.6f), 30001);
            m.farol.color = new Color(1f, 0.85f, 0.55f, 0.2f);
            m.farol.transform.localScale = new Vector3(2.4f, 2.4f, 1f);
        }
        m.Construir();

        while (!m.empezar) yield return null;

        Sonido.Efecto("susto", 0.6f, 0.7f);
        j.ui.Telon(1f, 0.8f);
        yield return new WaitForSeconds(0.9f);
        Destroy(go);
        j.ui.HudVisible = true;
        yield return c.Terminar();
        j.ui.Telon(1f, 0f);
    }

    // Dibuja el menú en la escena 00_Menu para verlo en el editor. Es solo una muestra:
    // al jugar se borra y el menú real se arma desde el código.
    public static GameObject VistaPrevia()
    {
        GameObject go = new GameObject("(muestra) Menú de inicio", typeof(RectTransform));
        Canvas cv = go.AddComponent<Canvas>();
        cv.renderMode = RenderMode.ScreenSpaceOverlay;
        cv.sortingOrder = 100;
        CanvasScaler cs = go.AddComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920, 1080);
        cs.matchWidthOrHeight = 0.5f;
        go.AddComponent<SoloEnEditor>();

        ArmarEn(go.transform);
        return go;
    }

    // Dibuja el menú, sin lógica, dentro de un objeto que ocupa toda la pantalla.
    public static void ArmarEn(Transform padre)
    {
        GameObject g = new GameObject("Menú de inicio", typeof(RectTransform));
        g.transform.SetParent(padre, false);
        RectTransform rt = g.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
        MenuInicio m = g.AddComponent<MenuInicio>();
        m.Construir();
        if (Application.isPlaying) Destroy(m); else DestroyImmediate(m);
    }

    // Arma la lista de opciones según lo que hay guardado y desbloqueado.
    void ArmarOpciones()
    {
        ids.Clear(); nombres.Clear();
        if (Guardado.HayAlguno)
        {
            ids.Add("continuar"); nombres.Add("CONTINUAR");
            ids.Add("cargar"); nombres.Add("CARGAR PARTIDA");
        }
        ids.Add("nueva"); nombres.Add("NUEVA PARTIDA");
        if (NocheMonitoreo.CuartoEncontrado) { ids.Add("cuarto"); nombres.Add("CUARTO SECRETO"); }
        ids.Add("logros"); nombres.Add("LOGROS");
        ids.Add("opciones"); nombres.Add("OPCIONES");
        ids.Add("como"); nombres.Add("CÓMO JUGAR");
        ids.Add("creditos"); nombres.Add("CRÉDITOS");
        ids.Add("salir"); nombres.Add("SALIR");
        seleccion = Mathf.Clamp(seleccion, 0, ids.Count - 1);
    }

    // Arma la lluvia, la niebla, el título y la caja de opciones.
    void Construir()
    {
        Vector2 cero = Vector2.zero, uno = Vector2.one;
        raiz = Util.Panel(transform, "Menú", new Color(0.01f, 0.01f, 0.04f, 0.2f), cero, uno, cero, cero);
        ArmarFondo(cero, uno);

        // Lluvia (se mueve en Update), niebla abajo y sombra a la izquierda para que el menú se lea
        lluvia = new GameObject("Lluvia", typeof(RectTransform)).AddComponent<RawImage>();
        lluvia.transform.SetParent(raiz, false);
        RectTransform rl = lluvia.rectTransform;
        rl.anchorMin = cero; rl.anchorMax = uno; rl.offsetMin = rl.offsetMax = cero;
        lluvia.texture = Arte.TexturaLluvia();
        lluvia.uvRect = new Rect(0f, 0f, 1920f / 384f, 1080f / 384f);
        lluvia.raycastTarget = false;
        Util.Imagen(raiz, "Niebla", Arte.Degradado("niebla", false, new Color(0.55f, 0.6f, 0.72f, 0.28f), 1.6f), cero, new Vector2(1f, 0.32f), cero, cero).raycastTarget = false;
        Util.Imagen(raiz, "Sombra del menú", Arte.Degradado("sombra_menu", true, new Color(0f, 0f, 0.01f, fondo != null ? 0.78f : 0.88f), 1.2f), cero, new Vector2(fondo != null ? 0.55f : 0.62f, 1f), cero, cero).raycastTarget = false;

        // Título: "FELIZ PRIMER" en color hueso y "DÍA" en rojo
        txtTitulo = Util.Titulo(Util.TextoUI(raiz, "FELIZ PRIMER <color=" + Util.Tema.RojoHex + ">DÍA</color>", 200, Util.Tema.Hueso, TextAnchor.LowerLeft, new Vector2(0.05f, 0.62f), new Vector2(0.97f, 0.9f), cero, cero));
        txtTitulo.horizontalOverflow = HorizontalWrapMode.Wrap;
        txtTitulo.verticalOverflow = VerticalWrapMode.Truncate;
        txtTitulo.resizeTextForBestFit = true;
        txtTitulo.resizeTextMinSize = 60;
        txtTitulo.resizeTextMaxSize = 200;
        Shadow sh = txtTitulo.gameObject.AddComponent<Shadow>();
        sh.effectColor = new Color(0f, 0f, 0f, 0.9f);
        sh.effectDistance = new Vector2(6, -6);
        Util.Panel(raiz, "Línea roja", Util.Tema.Rojo, new Vector2(0.055f, 0.605f), new Vector2(0.055f, 0.605f), new Vector2(0, -3), new Vector2(560, 3));
        Util.TextoUI(raiz, "UNIFRANZ  <color=" + Util.Tema.RojoHex + ">·</color>  SEDE LA PAZ     <color=#5f5866>SURVIVAL HORROR 2D</color>", 28, Util.Tema.Gris, TextAnchor.UpperLeft, new Vector2(0.055f, 0.53f), new Vector2(0.9f, 0.59f), cero, cero);

        // Opciones en una caja que se ajusta sola para no encimarse con el pie
        txtOpciones = Util.Titulo(Util.TextoUI(raiz, "", 60, Color.white, TextAnchor.UpperLeft, new Vector2(0.06f, 0.09f), new Vector2(0.5f, 0.51f), cero, cero));
        txtOpciones.verticalOverflow = VerticalWrapMode.Truncate;
        txtOpciones.resizeTextForBestFit = true;
        txtOpciones.resizeTextMinSize = 24;
        txtOpciones.resizeTextMaxSize = 60;
        txtOpciones.lineSpacing = 0.95f;
        Shadow so = txtOpciones.gameObject.AddComponent<Shadow>();
        so.effectColor = new Color(0f, 0f, 0f, 0.85f);
        so.effectDistance = new Vector2(3, -3);

        Util.TextoUI(raiz, "↑ ↓  elegir      E  aceptar      M  sonido", 22, new Color(0.6f, 0.56f, 0.62f, 0.8f), TextAnchor.LowerLeft, new Vector2(0.06f, 0.015f), new Vector2(0.5f, 0.07f), cero, cero);
        txtMateo = Util.TextoUI(raiz, "", 22, Color.white, TextAnchor.LowerRight, new Vector2(0.5f, 0.015f), new Vector2(0.97f, 0.07f), cero, cero);
        txtMateo.gameObject.AddComponent<Outline>().effectColor = Color.black;
        panelInfo = Util.PanelArteCentro(raiz, "Info", new Color(0.04f, 0.03f, 0.07f, 0.95f), Util.Hex("#ffd166"), new Vector2(380, -40), new Vector2(1000, 820));
        txtInfo = Util.TextoRelleno(panelInfo, "", 26, Color.white, TextAnchor.UpperLeft, 30);
        panelInfo.gameObject.SetActive(false);
        ArmarOpciones();
        Dibujar();
    }

    // Dibuja las opciones con la elegida resaltada.
    void Dibujar()
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        for (int i = 0; i < nombres.Count; i++)
        {
            string color = ids[i] == "cuarto" ? "#b07de0" : "#b9b1a6";
            sb.Append(i == seleccion ? "<color=" + Util.Tema.RojoHex + ">▸ " + nombres[i] + "</color>" : "<color=" + color + ">   " + nombres[i] + "</color>");
            if (i < nombres.Count - 1) sb.Append("\n");
        }
        txtOpciones.text = sb.ToString();
        txtMateo.text = Protagonista.MateoDesbloqueado
            ? "<color=#4cc9f0>Nuevo personaje: MATEO  (elígelo en Nueva partida)</color>"
            : "<color=#777777>MATEO  ·  bloqueado  (termina la historia de Valeria)</color>";
    }

    // Cierra el texto de información (logros, cómo jugar, cargar partida).
    void CerrarInfo()
    {
        infoAbierta = eligiendoNoche = eligiendoEspacio = false;
        panelInfo.gameObject.SetActive(false);
    }

    // Cada cuadro: anima el fondo y lee las teclas para moverse por el menú.
    void Update()
    {
        if (ocupado) return;   // hay otra pantalla abierta (cuarto secreto, opciones o créditos)
        raiz.SetAsLastSibling();
        transform.SetAsLastSibling();

        // Título que late, truenos y el Pepino que se mueve
        tTitulo += Time.deltaTime;
        txtTitulo.color = Color.Lerp(Util.Tema.Hueso, Util.Hex("#f5c9c9"), (Mathf.Sin(tTitulo * 2f) + 1f) * 0.2f);
        if (lluvia != null) { Rect u = lluvia.uvRect; u.x = tTitulo * -0.35f; u.y = tTitulo * 1.9f; lluvia.uvRect = u; }
        tTrueno -= Time.deltaTime;
        if (tTrueno <= 0f)
        {
            tTrueno = Random.Range(7f, 13f);
            Sonido.Efecto("trueno", 0.6f, Random.Range(0.85f, 1.1f));
            juego.ui.Destello(Color.white, 0.35f);
        }
        tPepino -= Time.deltaTime;
        if (tPepino <= 0f && pepino != null) pepino.flipX = !pepino.flipX;
        if (farol != null) farol.color = new Color(1f, 0.85f, 0.55f, Random.value < 0.03f ? 0.05f : 0.35f);
        if (fondo != null)
        {
            AjustarFondo();
            if (farolUI != null) farolUI.GetComponent<Image>().color = new Color(1f, 0.82f, 0.5f, Random.value < 0.03f ? 0.04f : 0.25f);
            tLobby -= Time.deltaTime;
            if (lobbyUI != null)
            {
                if (tLobby <= 0f) tLobby = Random.value < 0.15f ? 0.12f : Random.Range(0.4f, 2f);
                lobbyUI.GetComponent<Image>().color = new Color(0.55f, 0.85f, 0.85f, tLobby < 0.15f && Random.value < 0.6f ? 0.02f : 0.18f);
            }
            if (tPepino <= 0f && imgPepino != null)
            {
                Vector3 s = pepinoUI.localScale; s.x = -s.x; pepinoUI.localScale = s;   // mira a un lado y al otro
            }
        }
        if (tPepino <= 0f) tPepino = Random.Range(1.5f, 3.5f);

        int n = Entrada.NumeroBajado();
        if (eligiendoNoche || eligiendoEspacio)
        {
            // Flechas para moverse, E para aceptar, Esc para volver; los números sirven de atajo
            int total = eligiendoNoche ? NocheMonitoreo.NochesDesbloqueadas + 1 : Guardado.Espacios + 1;   // la última opción es "Volver"
            if (Entrada.Bajada(Tecla.Arriba)) { selInfo = (selInfo + total - 1) % total; Sonido.Efecto("click", 0.5f, 1f); DibujarInfo(); }
            if (Entrada.Bajada(Tecla.Abajo)) { selInfo = (selInfo + 1) % total; Sonido.Efecto("click", 0.5f, 1f); DibujarInfo(); }
            if (n < 1 && Entrada.Avanzar()) n = selInfo == total - 1 ? 99 : selInfo + 1;
            if (Entrada.Bajada(Tecla.Saltar) || n == 99) { CerrarInfo(); Sonido.Efecto("click"); return; }
            if (eligiendoNoche && n >= 1 && n <= NocheMonitoreo.NochesDesbloqueadas) { CerrarInfo(); StartCoroutine(JugarNoche(n)); return; }
            if (eligiendoEspacio && n >= 1 && n <= Guardado.Espacios)
            {
                if (Guardado.Existe(n)) { CerrarInfo(); StartCoroutine(CargarEspacio(n)); }
                else Sonido.Efecto("blip", 0.5f, 0.6f);          // espacio vacío
            }
            return;
        }
        if (infoAbierta)
        {
            if (Entrada.Avanzar() || Entrada.Bajada(Tecla.Saltar) || n > 0) { CerrarInfo(); Sonido.Efecto("click"); }
            return;
        }
        if (Entrada.Bajada(Tecla.Saltar)) { StartCoroutine(PreguntarSalir()); return; }   // Esc en el menú pregunta si se quiere salir
        if (Entrada.Bajada(Tecla.Arriba)) { seleccion = (seleccion + ids.Count - 1) % ids.Count; Sonido.Efecto("click", 0.6f, 1f); Dibujar(); }
        if (Entrada.Bajada(Tecla.Abajo)) { seleccion = (seleccion + 1) % ids.Count; Sonido.Efecto("click", 0.6f, 1f); Dibujar(); }
        if (n >= 1 && n <= ids.Count) { seleccion = n - 1; Dibujar(); Elegir(); }
        else if (Entrada.Avanzar()) Elegir();
    }

    // Juega una noche del cuarto secreto desde el menú.
    IEnumerator JugarNoche(int n)
    {
        ocupado = true;
        if (Partida.PuedeCargar(Partida.EscenaCuarto))
        {
            juego.ui.Telon(1f, 0.5f);
            yield return new WaitForSeconds(0.6f);
            Partida.IrACuarto(n, true);   // la escena dibujada del cuarto secreto
            yield break;
        }
        raiz.gameObject.SetActive(false);
        Resultado<bool> r = new Resultado<bool>();
        yield return StartCoroutine(NocheMonitoreo.Jugar(n, r));
        raiz.gameObject.SetActive(true);
        Sonido.Musica("m_menu", 1.5f);
        Dibujar();
        ocupado = false;
    }

    // Carga la partida de un espacio.
    IEnumerator CargarEspacio(int espacio)
    {
        ocupado = true;
        Sonido.Efecto("susto", 0.6f, 0.7f);
        juego.ui.Telon(1f, 0.8f);
        yield return new WaitForSeconds(0.9f);
        if (!Guardado.Cargar(espacio))
        {
            juego.ui.Telon(0f, 0.5f);
            juego.ui.Toast("No se pudo cargar esa partida.", 4f);
            ocupado = false;
        }
    }

    // Abre el panel de opciones.
    IEnumerator AbrirOpciones()
    {
        ocupado = true;
        raiz.gameObject.SetActive(false);
        yield return StartCoroutine(PanelOpciones.Abrir(transform));
        raiz.gameObject.SetActive(true);
        Dibujar();
        ocupado = false;
    }

    // Nueva partida cuando ya hay algo guardado: avisa que se va a borrar y pregunta.
    IEnumerator ConfirmarNueva()
    {
        ocupado = true;
        Resultado<bool> r = new Resultado<bool>();
        yield return StartCoroutine(PanelConfirmar.Preguntar(transform, "¿Empezar una NUEVA PARTIDA?",
            "<color=#ff6b6b>Se borrará tu partida guardada</color> y empezarás desde el Día 1.\nTus logros y lo que desbloqueaste no se pierden.", r));
        if (r.valor)
        {
            Guardado.BorrarTodo();
            ArmarOpciones();
            Dibujar();
            empezar = true;
        }
        ocupado = false;
    }

    // Pregunta si se quiere salir del juego.
    IEnumerator PreguntarSalir()
    {
        ocupado = true;
        Resultado<bool> r = new Resultado<bool>();
        yield return StartCoroutine(PanelConfirmar.Preguntar(transform, "¿Seguro que quieres salir del juego?",
            Guardado.HayAlguno ? "Tus partidas guardadas no se pierden." : "", r));
        if (r.valor)
        {
            juego.ui.Telon(1f, 0.6f);
            Sonido.Musica(null, 0.6f);
            yield return new WaitForSeconds(0.7f);
            PanelConfirmar.SalirDelJuego();
        }
        ocupado = false;
    }

    // Muestra los créditos.
    IEnumerator VerCreditos()
    {
        ocupado = true;
        raiz.gameObject.SetActive(false);
        yield return StartCoroutine(Creditos.Rodar(transform));
        raiz.gameObject.SetActive(true);
        Sonido.Musica("m_menu", 1.5f);
        Dibujar();
        ocupado = false;
    }

    int selInfo;   // opción marcada en Cargar partida o Cuarto secreto

    // Dibuja la pantalla de información de la opción elegida.
    void DibujarInfo()
    {
        string t;
        if (eligiendoEspacio)
        {
            t = "<b>CARGAR PARTIDA</b>\n\nLas partidas se guardan en las MÁQUINAS DE ESCRIBIR\nque hay junto a las escaleras de cada piso.\n\n";
            for (int i = 1; i <= Guardado.Espacios; i++)
                t += (selInfo == i - 1 ? "<color=#ff4d4d><b>></b></color> " : "   ") + "<color=#ffd166>" + i + "</color>   " + Guardado.Resumen(Guardado.Leer(i)) + "\n\n";
            t += (selInfo == Guardado.Espacios ? "<color=#ff4d4d><b>>  VOLVER</b></color>" : "   <color=#888888>VOLVER</color>");
            txtInfo.text = t + "\n\n<color=#888888>↑ ↓ elegir  ·  E cargar  ·  Esc volver</color>";
        }
        else if (eligiendoNoche)
        {
            int max = NocheMonitoreo.NochesDesbloqueadas;
            t = "<b><color=#c77dff>CUARTO SECRETO</color></b>\n<size=22><color=#888888>nivel escondido · lo encontraste</color></size>\n\n" +
                "Sobrevive de 12 AM a 6 AM en el viejo cuarto de monitoreo.\n\n" +
                "<color=#ffd166>A / D</color>  cerrar o abrir las puertas\n<color=#ffd166>W</color>  subir o bajar el monitor\n<color=#ffd166>1-6</color>  elegir cámara\n" +
                "Las puertas y las cámaras gastan energía.\n\n";
            for (int i = 1; i <= 3; i++)
            {
                if (i > max) { t += "<color=#555555>     NOCHE " + i + " (bloqueada)</color>\n"; continue; }
                t += selInfo == i - 1 ? "<color=#ff4d4d><b>>  NOCHE " + i + "</b></color>\n" : "<color=#7bd389>     NOCHE " + i + "</color>\n";
            }
            t += selInfo == max ? "\n<color=#ff4d4d><b>>  VOLVER</b></color>" : "\n<color=#888888>     VOLVER</color>";
            txtInfo.text = t + "\n\n<color=#888888>↑ ↓ elegir  ·  E aceptar  ·  Esc volver</color>";
        }
    }

    // Ejecuta la opción elegida del menú.
    void Elegir()
    {
        Sonido.Efecto("blip", 0.6f, 0.8f);
        string id = ids[seleccion];
        switch (id)
        {
            case "nueva":
                if (Guardado.HayAlguno) { StartCoroutine(ConfirmarNueva()); return; }
                empezar = true;
                return;
            case "continuar":
            {
                int ultimo = Guardado.Ultimo();
                if (ultimo > 0) StartCoroutine(CargarEspacio(ultimo));
                return;
            }
            case "opciones": StartCoroutine(AbrirOpciones()); return;
            case "creditos": StartCoroutine(VerCreditos()); return;
            case "salir": StartCoroutine(PreguntarSalir()); return;
        }

        infoAbierta = true;
        panelInfo.gameObject.SetActive(true);
        if (id == "cargar") { eligiendoEspacio = true; selInfo = Mathf.Max(0, Guardado.Ultimo() - 1); DibujarInfo(); }
        else if (id == "cuarto") { eligiendoNoche = true; selInfo = 0; DibujarInfo(); }
        else if (id == "logros") txtInfo.text = "<size=22>" + Logros.Texto() + "</size>\n<color=#888888>E para volver</color>";
        else if (id == "como")
            txtInfo.text =
                "<b>CÓMO JUGAR</b>\n\n" +
                "Valeria Quispe vive su primer día en la U... una y otra vez.\n" +
                "Consigue los 4 sellos del Pasaporte de Carreras (Medicina, Derecho,\nPeriodismo e Ing. de Sistemas) y entra a la Bienvenida a las 18:00.\n" +
                "Cada vez que mueres, el día vuelve a empezar, pero lo que aprendes queda en tu cuaderno.\n" +
                "Para guardar, usa las <color=#ffd166>máquinas expendedoras</color> del pasillo (una en cada piso).\n\n" +
                Teclas.M(
                "<color=#ffd166>WASD / Flechas</color>  moverse     <color=#ffd166>Shift</color>  correr\n" +
                "<color=#ffd166>E</color>  hablar / usar     <color=#ffd166>1-4</color>  elegir opciones\n" +
                "<color=#ffd166>Tab</color>  cuaderno de pistas y logros     <color=#ffd166>M</color>  sonido\n" +
                "<color=#ffd166>P</color>  pausa (opciones, volver al menú)\n" +
                "<color=#ffd166>Espacio</color>  saltar y acción en minijuegos     <color=#ffd166>Esc</color>  saltar cinemáticas\n\n",
                "<color=#ffd166>Joystick</color>  moverse y elegir     <color=#ffd166>CORRER</color>  correr\n" +
                "<color=#ffd166>E</color>  hablar / usar / aceptar     <color=#ffd166>ACCIÓN</color>  minijuegos (RCP, respirar)\n" +
                "<color=#ffd166>MENÚ</color>  mapa, inventario, celular, cuaderno y pausa\n" +
                "<color=#ffd166>SALTAR / AGACHAR</color>  en las persecuciones     <color=#ffd166>ESC</color>  volver o saltar cinemáticas\n\n") +
                "<color=#888888>E para volver</color>";
    }
}

// Tamaño de un elemento del fondo como fracción del fondo, para que acompañe al fondo si cambia la pantalla.
public class TamFondo : MonoBehaviour
{
    float fw, fh;
    RectTransform rt, padre;
    public void Iniciar(float anchoFrac, float altoFrac) { fw = anchoFrac; fh = altoFrac; Aplicar(); }
    void LateUpdate() { Aplicar(); }
    void Aplicar()
    {
        if (rt == null) rt = GetComponent<RectTransform>();
        if (padre == null && rt != null) padre = rt.parent as RectTransform;
        if (rt == null || padre == null) return;
        Vector2 p = padre.sizeDelta;
        rt.sizeDelta = new Vector2(p.x * fw, p.y * fh);
    }
}
