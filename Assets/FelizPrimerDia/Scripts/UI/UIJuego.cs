using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

// Toda la interfaz del juego: reloj, pasaporte con sellos, pruebas y objetivo, avisos,
// oscuridad, destellos de sangre, pantallas completas (intro, muerte, finales), cuaderno,
// y los efectos de cinemáticas y de recuerdos en VHS.
// Usa un Canvas en Screen Space Overlay que se escala desde 1920 x 1080.
public class UIJuego : MonoBehaviour
{
    public Canvas canvas;
    public RectTransform raizUI;

    Text txtHora, txtPiso, txtPasaporte, txtPrompt, txtToast, txtAyuda, txtLogro;
    RectTransform cajaLogro;
    // Cinemáticas: barras, subtítulos, cartel de lugar y telón
    RectTransform barraArriba, barraAbajo;
    Text txtSubtitulo, txtSaltar, txtCartel, txtCartelSub;
    Image telon;
    float barrasObjetivo, barrasActual, telonObjetivo, telonActual, velTelon = 1.5f;
    float cartelHasta, cartelAlpha;
    public bool HudVisible = true;
    // Recuerdos (efecto de cinta VHS)
    RectTransform vhs;
    Image vhsGrano;
    Text vhsTexto;
    float vhsT;
    float logroHasta;
    float oscuridadBase;
    Image oscuridad, ambiente, flash, vineta;
    Image portadaIzq, portadaDer, chorreado;
    RectTransform pantalla;
    Text pantTitulo, pantCuerpo, pantPie;
    RectTransform cuaderno;
    Text cuadernoTexto;
    bool cuadernoAbierto;
    public bool CuadernoAbierto { get { return cuadernoAbierto; } }

    float toastHasta;
    float oscuridadObjetivo, oscuridadActual;
    float flashAlpha;
    Color flashColor = new Color(0.6f, 0f, 0f);

    CanvasScaler escalador;

    public bool PantallaVisible { get { return pantalla.gameObject.activeSelf; } }

    // Crea la interfaz con su Canvas, el escalador y, en el celular, los controles táctiles.
    public static UIJuego Crear(Transform raiz)
    {
        GameObject go = new GameObject("UI");
        go.transform.SetParent(raiz, false);
        UIJuego ui = go.AddComponent<UIJuego>();

        ui.canvas = go.AddComponent<Canvas>();
        ui.canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        ui.canvas.sortingOrder = 100;
        CanvasScaler cs = go.AddComponent<CanvasScaler>();
        if (ControlesTactiles.Activos) ControlesTactiles.Crear(ui);   // en Update se revisa si cambió la opción
        ui.escalador = cs;
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920, 1080);
        cs.matchWidthOrHeight = 0.5f;
        ui.raizUI = go.GetComponent<RectTransform>();
        ui.Construir();
        return ui;
    }

    // Crea todos los elementos de la interfaz.
    void Construir()
    {
        Transform t = transform;
        Vector2 cero = Vector2.zero, uno = Vector2.one;

        // Capas de ambiente (atardecer) y de oscuridad (apagones)
        ambiente = Util.Panel(t, "Ambiente", new Color(0.05f, 0.02f, 0.12f, 0f), cero, uno, cero, cero).GetComponent<Image>();
        vineta = Util.Imagen(t, "Viñeta", Arte.Vineta("vineta", 0.6f, 1.45f), cero, uno, cero, cero);
        vineta.color = new Color(0, 0, 0, 0.55f);
        oscuridad = Util.Imagen(t, "Oscuridad", Arte.Vineta("linterna", 0.1f, 0.6f), new Vector2(-0.35f, -0.35f), new Vector2(1.35f, 1.35f), cero, cero);
        oscuridad.color = new Color(0f, 0f, 0f, 0f);
        Color hudFondo = new Color(0.05f, 0.04f, 0.08f, 0.85f), hudBorde = Util.Hex("#ffd166");

        // Reloj, arriba a la izquierda
        RectTransform cajaHora = Util.PanelArte(t, "Reloj", hudFondo, hudBorde, new Vector2(0, 1), new Vector2(0, 1), new Vector2(20, -150), new Vector2(380, -20));
        txtHora = Util.Titulo(Util.TextoRelleno(cajaHora, "", 58, Util.Tema.Hueso, TextAnchor.UpperLeft, 14));
        txtPiso = Util.TextoUI(cajaHora, "", 24, Util.Hex("#cfcfcf"), TextAnchor.LowerLeft, cero, uno, new Vector2(16, 12), new Vector2(-12, -12));

        // Pasaporte, arriba a la derecha. En el celular es más chico
        // (el detalle está en el inventario y el mapa)
        bool movil = ControlesTactiles.Activos;
        RectTransform cajaPas = Util.PanelArte(t, "Pasaporte", hudFondo, hudBorde, new Vector2(1, 1), new Vector2(1, 1),
                                               movil ? new Vector2(-400, -290) : new Vector2(-470, -345), new Vector2(-20, -20));
        txtPasaporte = Util.TextoRelleno(cajaPas, "", movil ? 17 : 20, Color.white, TextAnchor.UpperLeft, movil ? 10 : 12);
        // Si el pasaporte tiene mucho texto, la letra se achica sola para que todo quepa en el recuadro
        txtPasaporte.horizontalOverflow = HorizontalWrapMode.Wrap;
        txtPasaporte.verticalOverflow = VerticalWrapMode.Truncate;
        txtPasaporte.resizeTextForBestFit = true;
        txtPasaporte.resizeTextMinSize = movil ? 12 : 14;
        txtPasaporte.resizeTextMaxSize = movil ? 17 : 20;

        // Texto de interacción "[E] ...", abajo al centro
        txtPrompt = Util.TextoUI(t, "", 32, Util.Hex("#ffe8a3"), TextAnchor.MiddleCenter, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(-600, 250), new Vector2(600, 310));
        Outline o = txtPrompt.gameObject.AddComponent<Outline>();
        o.effectColor = Color.black;

        // Avisos cortos, arriba al centro
        txtToast = Util.TextoUI(t, "", 32, Color.white, TextAnchor.MiddleCenter, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(-560, -220), new Vector2(560, -100));
        Outline o2 = txtToast.gameObject.AddComponent<Outline>();
        o2.effectColor = Color.black;

        txtAyuda = Util.TextoUI(t, "[Q] Mapa   [C] Celular   [X] Flash   [Tab] Cuaderno   [P] Menú", 22, new Color(1, 1, 1, 0.6f), TextAnchor.LowerLeft, cero, cero, new Vector2(20, 16), new Vector2(1200, 50));

        // Aviso de logro, abajo a la derecha
        cajaLogro = Util.PanelArte(t, "Logro", new Color(0.08f, 0.06f, 0.02f, 0.92f), Util.Hex("#ffd166"), new Vector2(1, 0), new Vector2(1, 0), new Vector2(-560, 20), new Vector2(-20, 130));
        txtLogro = Util.TextoRelleno(cajaLogro, "", 28, Color.white, TextAnchor.MiddleLeft, 16);
        cajaLogro.gameObject.SetActive(false);

        // Destello de color sobre toda la pantalla (sangre o golpe)
        flash = Util.Panel(t, "Flash", new Color(0.6f, 0, 0, 0), cero, uno, cero, cero).GetComponent<Image>();

        // Cuaderno de pistas
        cuaderno = Util.PanelArteCentro(t, "Cuaderno", Util.Hex("#f3ead2"), Util.Hex("#6b4a2f"), Vector2.zero, new Vector2(1200, 860));
        Image hojas = Util.Imagen(cuaderno, "Líneas", Arte.PapelCuaderno(), Vector2.zero, Vector2.one, new Vector2(20, 20), new Vector2(-20, -90));
        hojas.type = Image.Type.Tiled;
        Util.Panel(cuaderno, "Margen", Util.Hex("#e5989b"), new Vector2(0, 0), new Vector2(0, 1), new Vector2(34, 20), new Vector2(37, -20));
        Text tituloCuaderno = Util.TextoUI(cuaderno, "CUADERNO DE VALERIA", 40, Util.Hex("#3b2a1a"), TextAnchor.UpperCenter, cero, uno, new Vector2(30, 30), new Vector2(-30, -24));
        tituloCuaderno.fontStyle = FontStyle.Bold;
        cuadernoTexto = Util.TextoUI(cuaderno, "", 25, Util.Hex("#2b2015"), TextAnchor.UpperLeft, cero, uno, new Vector2(46, 40), new Vector2(-46, -90));
        cuaderno.gameObject.SetActive(false);

        // Cinemáticas: barras de cine (un degradado oscuro suave arriba y abajo), subtítulos,
        // cartel de lugar y telón para los fundidos
        barraArriba = Util.Panel(t, "Barra cine arriba", new Color(0, 0, 0, 0.6f), new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, 0), new Vector2(0, 0));
        barraAbajo = Util.Panel(t, "Barra cine abajo", new Color(0, 0, 0, 0.6f), new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 0), new Vector2(0, 0));
        Image ia = barraArriba.GetComponent<Image>(), ib = barraAbajo.GetComponent<Image>();
        ia.sprite = Arte.DegradadoCine(true); ib.sprite = Arte.DegradadoCine(false);
        ia.raycastTarget = ib.raycastTarget = false;
        txtSubtitulo = Util.TextoUI(barraAbajo, "", 34, Color.white, TextAnchor.MiddleCenter, cero, uno, new Vector2(140, 10), new Vector2(-140, -10));
        Outline os = txtSubtitulo.gameObject.AddComponent<Outline>();
        os.effectColor = new Color(0, 0, 0, 0.9f);
        os.effectDistance = new Vector2(2, -2);
        Shadow ss = txtSubtitulo.gameObject.AddComponent<Shadow>();
        ss.effectColor = new Color(0, 0, 0, 0.8f);
        ss.effectDistance = new Vector2(3, -3);
        txtSaltar = Util.TextoUI(barraArriba, "[Esc] saltar", 22, new Color(1, 1, 1, 0.6f), TextAnchor.MiddleRight, cero, uno, new Vector2(20, 0), new Vector2(-30, 0));
        txtSaltar.gameObject.AddComponent<Outline>().effectColor = new Color(0, 0, 0, 0.8f);
        txtCartel = Util.TextoUI(t, "", 64, Color.white, TextAnchor.MiddleCenter, new Vector2(0, 0.5f), new Vector2(1, 0.62f), cero, cero);
        txtCartel.fontStyle = FontStyle.Bold;
        Shadow sc = txtCartel.gameObject.AddComponent<Shadow>();
        sc.effectColor = new Color(0, 0, 0, 0.9f);
        sc.effectDistance = new Vector2(4, -4);
        txtCartelSub = Util.TextoUI(t, "", 30, Util.Hex("#ffd166"), TextAnchor.UpperCenter, new Vector2(0, 0.42f), new Vector2(1, 0.5f), cero, cero);
        txtCartelSub.gameObject.AddComponent<Outline>().effectColor = Color.black;
        // Efecto de recuerdo: sepia, líneas de TV, grano y "REC"
        vhs = Util.Panel(t, "Recuerdo (VHS)", new Color(0.55f, 0.33f, 0.12f, 0.22f), cero, uno, cero, cero);
        vhs.GetComponent<Image>().raycastTarget = false;
        Image lineas = Util.Imagen(vhs, "Líneas", Arte.LineasTV(), cero, uno, cero, cero);
        lineas.color = new Color(1, 1, 1, 0.35f);
        vhsGrano = Util.Imagen(vhs, "Grano", Arte.Estatica(0), cero, uno, cero, cero);
        vhsGrano.color = new Color(1, 1, 1, 0.07f);
        Util.Imagen(vhs, "Viñeta", Arte.Vineta("vineta_vhs", 0.45f, 1.2f), cero, uno, cero, cero).color = new Color(0.1f, 0.05f, 0f, 0.6f);
        vhsTexto = Util.TextoUI(vhs, "", 34, Util.Hex("#f1faee"), TextAnchor.UpperLeft, new Vector2(0, 0.8f), new Vector2(1, 1), new Vector2(40, 0), new Vector2(-40, -168));
        vhsTexto.gameObject.AddComponent<Outline>().effectColor = Color.black;
        vhs.gameObject.SetActive(false);

        telon = Util.Panel(t, "Telón (fundidos)", Color.black, cero, uno, cero, cero).GetComponent<Image>();
        telon.color = new Color(0, 0, 0, 0);
        telon.raycastTarget = false;

        // Pantalla completa (intro, muerte y finales)
        pantalla = Util.Panel(t, "Pantalla", Color.black, cero, uno, cero, cero);
        portadaIzq = Util.Imagen(pantalla, "Pepino", Arte.Pepino().Frente, new Vector2(0.03f, 0.18f), new Vector2(0.2f, 0.78f), cero, cero);
        portadaIzq.preserveAspect = true;
        portadaDer = Util.Imagen(pantalla, "Valeria", Arte.Valeria().Frente, new Vector2(0.8f, 0.18f), new Vector2(0.97f, 0.78f), cero, cero);
        portadaDer.preserveAspect = true;
        chorreado = Util.Imagen(pantalla, "Sangre", Arte.Chorreado(), new Vector2(0, 0.78f), new Vector2(1, 1), cero, cero);
        pantTitulo = Util.TextoUI(pantalla, "", 96, Color.white, TextAnchor.MiddleCenter, new Vector2(0, 0.7f), new Vector2(1, 0.92f), new Vector2(60, 0), new Vector2(-60, 0));
        pantTitulo.fontStyle = FontStyle.Bold;
        Shadow sombraTitulo = pantTitulo.gameObject.AddComponent<Shadow>();
        sombraTitulo.effectColor = new Color(0, 0, 0, 0.9f);
        sombraTitulo.effectDistance = new Vector2(6, -6);
        pantCuerpo = Util.TextoUI(pantalla, "", 34, Util.Hex("#eeeeee"), TextAnchor.UpperCenter, new Vector2(0, 0.14f), new Vector2(1, 0.7f), new Vector2(160, 0), new Vector2(-160, 0));
        pantPie = Util.TextoUI(pantalla, "", 28, Util.Hex("#ffd166"), TextAnchor.MiddleCenter, new Vector2(0, 0.02f), new Vector2(1, 0.14f), new Vector2(60, 0), new Vector2(-60, 0));
        pantalla.gameObject.SetActive(false);
    }

    // Cada cuadro: actualiza el reloj, el pasaporte, los avisos, la oscuridad, el destello y el cuaderno.
    void Update()
    {
        if (Time.frameCount % 20 == 0) ControlesTactiles.Revisar(this);   // revisa si cambió la opción de botones táctiles o su tamaño
        AnimarCine();
        Juego j = Juego.I;
        if (j == null) return;

        // Reloj y piso
        int piso = j.jugador != null ? j.jugador.Piso : 0;
        string dia = Dificultad.BuclesMax > 0 ? "Bucle " + Memoria.Dia + "/" + Dificultad.BuclesMax : "Día " + Memoria.Dia;
        txtHora.text = j.HoraTexto + "   <size=34><color=" + Util.Tema.RojoHex + ">" + dia.ToUpper() + "</color>" +
                       (Dificultad.Contrarreloj ? "  <color=#8ecae6>" + Dificultad.Formato(Dificultad.TiempoTotal) + "</color>" : "") + "</size>";
        string extra = j.jugador != null && j.jugador.Escondido ? "   <color=#8ecae6>(escondida)</color>" : "";
        if (Partida.SimulacroEstado == 1 && Partida.Evento == "simulacro")
        {
            int min = Mathf.Max(0, Mathf.CeilToInt((Partida.SimulacroLimite - j.Hora) * 60f));
            extra = "   <color=#ff4d4d>¡SIMULACRO! Baja a la PB (" + min + " min)</color>";
        }
        else if (oscuridadBase > 0f) extra += "   <color=#aaaaaa>(sin luz)</color>";
        txtPiso.text = Mapa.NombresPiso[piso] + extra;

        // Pasaporte y pruebas (Mateo tiene el suyo)
        StringBuilder sb = new StringBuilder();
        if (Protagonista.EsMateo) { PasaporteMateo(sb, j); txtPasaporte.text = sb.ToString(); }
        else {
        sb.Append("<b>PASAPORTE DE CARRERAS</b>  <color=").Append(Dificultad.ColorHex).Append(">· ").Append(Dificultad.Nombre).Append("</color>\n");
        sb.Append("<color=#bbbbbb>Retos de las carreras: </color><color=").Append(Dificultad.ColorReto).Append(">").Append(Dificultad.NombreReto).Append("</color>\n");
        sb.Append(Linea(Ids.SelloMedicina, "Medicina (Piso 3)"));
        sb.Append(Linea(Ids.SelloDerecho, "Derecho (Piso 1)"));
        sb.Append(Linea(Ids.SelloPeriodismo, "Periodismo (Piso 2)"));
        sb.Append(Linea(Ids.SelloSistemas, "Ing. de Sistemas (Piso 4)"));
        sb.Append("\n<b>PRUEBAS</b>  ").Append(Memoria.Cuantos(Ids.Pruebas)).Append("/4");
        sb.Append("     <b>CARRERAS</b>  ").Append(Historia.CarrerasConocidas());
        sb.Append("\n").Append(Misiones.Resumen());
        sb.Append("\n<b>GRABACIONES</b>  ").Append(Memoria.CuantosRecuerdos(Ids.Audios)).Append("/8");
        if (Memoria.Sabe("natita")) sb.Append("     <b>OFRENDA</b>  ").Append(Memoria.Tiene("ofrenda_natita") ? "<color=#7bd389>puesta</color>" : Memoria.Cuantos(Ids.Ofrenda) + "/3");
        if (Memoria.Tiene("tarjeta")) sb.Append("\n<color=#8ecae6>Tarjeta del ascensor</color>");
        if (Dificultad.MarcarObjetivo) sb.Append("\n<color=#ffd166>→ ").Append(Objetivo(j)).Append("</color>");
        txtPasaporte.text = sb.ToString();
        }

        // Aviso temporal
        if (Time.time > toastHasta) txtToast.text = "";

        // Si la ventana es angosta, la interfaz se achica para no tapar el juego
        if (escalador != null)
            escalador.matchWidthOrHeight = Screen.width < Screen.height * 1.6f ? 0f : 0.5f;

        // Ambiente: oscurece al acercarse la noche
        float tarde = Mathf.InverseLerp(15f, 19.5f, j.Hora);
        // Con las luces activadas, la penumbra la pone Atmosfera; aquí solo se agrega un poco
        bool conLuces = Atmosfera.ConLuz && Ajustes.Efectos3D;
        ambiente.color = new Color(0.05f, 0.02f, 0.12f, tarde * (conLuces ? 0.1f : 0.4f));
        float parpadeo = (tarde > 0.3f && Random.value < 0.004f) ? 0.25f : 0f;
        vineta.color = new Color(0, 0, 0, Mathf.Clamp01((conLuces ? 0.15f + tarde * 0.15f : 0.45f + tarde * 0.4f) + parpadeo - Mathf.Max(0f, Ajustes.Brillo - 1f) * 0.5f));

        // Apagones
        oscuridadActual = Mathf.MoveTowards(oscuridadActual, Mathf.Max(oscuridadObjetivo, oscuridadBase), Time.deltaTime * 2.5f);

        // Aviso de logro
        if (cajaLogro.gameObject.activeSelf && Time.time > logroHasta) cajaLogro.gameObject.SetActive(false);
        oscuridad.color = new Color(0, 0, 0, oscuridadActual);

        // Destello: se desvanece poco a poco
        flashAlpha = Mathf.MoveTowards(flashAlpha, 0f, Time.deltaTime * 0.8f);
        flash.color = new Color(flashColor.r, flashColor.g, flashColor.b, flashAlpha);

        // Cuaderno: Tab lo abre o cierra
        if (Entrada.Bajada(Tecla.Cuaderno) && !PantallaVisible)
        {
            if (cuadernoAbierto) CerrarCuaderno();
            else if (!j.Bloqueado) AbrirCuaderno();
        }
        else if (cuadernoAbierto && Entrada.Bajada(Tecla.Saltar)) CerrarCuaderno();   // Esc (o ATRÁS en el celular) también lo cierra
    }

    // Pasaporte de Mateo
    static void PasaporteMateo(StringBuilder sb, Juego j)
    {
        sb.Append("<b>MATEO  ·  NIVEL EXTRA</b>\n");
        sb.Append("<b>VIDEOS</b>  ").Append(Memoria.Cuantos(Historia.ArchivosMateo)).Append("/4\n");
        for (int i = 0; i < 4; i++)
        {
            bool ok = Memoria.Tiene(Historia.ArchivosMateo[i]);
            sb.Append(ok ? "<color=#7bd389>■ " : "<color=#888888>□ ").Append("Video ").Append(i + 1).Append("  ·  ").Append(Historia.LugarArchivo[i]).Append("</color>\n");
        }
        string[] nombres = { "Joaquín", "Paola", "Teodoro" };
        sb.Append("<b>ALIADOS</b>  ");
        for (int i = 0; i < 3; i++) sb.Append(Memoria.Tiene(Historia.AliadosMateo[i]) ? "<color=#7bd389>" : "<color=#777777>").Append(nombres[i]).Append("</color> ");
        sb.Append("\n<b>CARRERAS</b>  ").Append(Historia.CarrerasConocidas());
        if (Memoria.Tiene("llave_cabina")) sb.Append("    <color=#8ecae6>Llave de la cabina</color>");
        if (Dificultad.MarcarObjetivo) sb.Append("\n<color=#ffd166>→ ").Append(ObjetivoMateo(j)).Append("</color>");
    }

    // Objetivo actual en la historia de Mateo.
    static string ObjetivoMateo(Juego j)
    {
        if (!Memoria.Tiene("clave_vargas")) return "Habla con el Ing. Vargas (Laboratorio, Piso 4)";
        for (int i = 0; i < 4; i++)
            if (!Memoria.Tiene(Historia.ArchivosMateo[i])) return "Recupera el video " + (i + 1) + " en " + Historia.LugarArchivo[i];
        if (!Memoria.Tiene(Historia.AliadosMateo[0])) return "Pide a Joaquín (Radio, Piso 2) que transmita";
        if (!Memoria.Tiene(Historia.AliadosMateo[1])) return "Pide ayuda a Paola (Psicología, Piso 1)";
        if (!Memoria.Tiene(Historia.AliadosMateo[2])) return "Pide la llave de la cabina a Don Teodoro (PB)";
        if (!Memoria.Sabe("m_aviso")) return "Escribe la advertencia en el directorio (PB)";
        return j.Hora < j.horaBienvenida ? "Espera las 18:00 (Auditorio, PB)" : "¡Entra a la Bienvenida y sube a la cabina!";
    }

    // Objetivo actual (se muestra en Cachimbo): qué hacer ahora.
    static string Objetivo(Juego j)
    {
        string[] sellos = { Ids.SelloDerecho, Ids.SelloPeriodismo, Ids.SelloMedicina, Ids.SelloSistemas };
        string[] donde = { "Piso 1: sello de Derecho", "Piso 2: sello de Periodismo", "Piso 3: sello de Medicina", "Piso 4: sello de Sistemas" };
        bool puedeSubir = Memoria.Tiene("escaleras_ok") || Memoria.Tiene("con_diego") || Memoria.Tiene("tarjeta") || j.Hora >= 9f;
        if (Partida.SimulacroEstado == 1 && Partida.Evento == "simulacro") return "¡Baja a la Planta Baja!";
        // Sin credencial no se pueden pasar los molinetes del Ingreso, así que es lo primero
        if (!Memoria.Tiene(Molinetes.Credencial) && j.piso == 0) return "Pide tu credencial en Recepción (Ingreso)";
        if (!puedeSubir && Memoria.Sabe("escaleras")) return "Pide a Diego que suba contigo o la tarjeta a Don Teodoro";

        // El objetivo sigue lo que el jugador ya está haciendo, en este orden de prioridad

        // 1. Si lleva el objeto de una misión, entregarlo
        for (int i = 0; i < 4; i++)
        {
            Misiones.Mision m = MisionPendiente(sellos[i]);
            if (m != null && Memoria.Tiene(Misiones.Objeto(m)))
                return "Lleva " + m.objeto + " a " + m.guiaNombre + " (" + Misiones.NombreSala(m.guiaSala) + ")";
        }
        // 2. Si aceptó una misión, buscar lo que le pidieron
        for (int i = 0; i < 4; i++)
        {
            Misiones.Mision m = MisionPendiente(sellos[i]);
            if (m != null && Memoria.Tiene(Misiones.Activa(m))) return TextoBuscar(m);
        }
        // 3. Si ya tiene la prenda de una facultad, ir por su sello
        for (int i = 0; i < 4; i++)
        {
            if (Memoria.Tiene(sellos[i])) continue;
            if (MisionPendiente(sellos[i]) == null) return "Ve al " + donde[i];
        }
        // 4. Si no, empezar la siguiente misión de indumentaria
        for (int i = 0; i < 4; i++)
        {
            Misiones.Mision m = MisionPendiente(sellos[i]);
            if (m != null) return "Pide " + m.prenda.ToLower() + " a " + m.guiaNombre + " (" + Misiones.NombreSala(m.guiaSala) + ")";
        }
        if (j.Hora < j.horaBienvenida) return "Busca pruebas o espera las 18:00 (Auditorio, PB)";
        return "¡Entra al Auditorio (Planta Baja)!";
    }

    // Misión de indumentaria que falta para ese sello (null si ya tiene el sello o la prenda).
    static Misiones.Mision MisionPendiente(string sello)
    {
        if (Memoria.Tiene(sello)) return null;
        Misiones.Mision m = Misiones.DeSello(sello);
        if (m == null || Memoria.Tiene(Misiones.Prenda(m))) return null;
        return m;
    }

    // Texto de qué buscar para una misión.
    static string TextoBuscar(Misiones.Mision m)
    {
        // El manual no se busca: Doña Rosa lo presta en la Biblioteca
        if (m.id == "bata") return "Pide el Manual de Bioseguridad a Doña Rosa (la Biblioteca, Planta Baja)";
        return "Busca " + m.objeto + " en " + m.dondeObjeto;
    }

    // Muestra el aviso de un logro conseguido.
    public void Logro(string titulo)
    {
        txtLogro.text = "<color=#ffd166><b>LOGRO DESBLOQUEADO</b></color>\n" + titulo;
        cajaLogro.gameObject.SetActive(true);
        Sonido.Efecto("logro");
        cajaLogro.SetAsLastSibling();
        logroHasta = Time.time + 4.5f;
    }

    // Oscuridad fija del piso (por ejemplo, durante un apagón).
    public void OscuridadBase(float alpha) { oscuridadBase = Mathf.Clamp01(alpha); }

    // Cinemáticas
    // Muestra u oculta las barras de cine.
    public void Barras(bool mostrar)
    {
        barrasObjetivo = mostrar ? 1f : 0f;
        if (mostrar) { Prompt(null); txtToast.text = ""; }
    }

    // Muestra un subtítulo con el nombre de quien habla.
    public void Subtitulo(string quien, string texto)
    {
        if (string.IsNullOrEmpty(texto)) { txtSubtitulo.text = ""; return; }
        txtSubtitulo.text = string.IsNullOrEmpty(quien) ? "<i>" + texto + "</i>" : "<color=#ffd166><b>" + quien + ":</b></color>  " + texto;
    }

    // Cartel grande de lugar y hora, como en las películas.
    public void Cartel(string titulo, string sub, float duracion)
    {
        txtCartel.text = titulo ?? "";
        txtCartelSub.text = sub ?? "";
        cartelHasta = Time.time + duracion;
        cartelAlpha = 0f;
    }

    // Fundido a negro (alpha 1) o desde negro (alpha 0).
    public void Telon(float alpha, float segundos)
    {
        telonObjetivo = Mathf.Clamp01(alpha);
        velTelon = 1f / Mathf.Max(0.01f, segundos);
        if (segundos <= 0f) telonActual = telonObjetivo;
    }

    public void TelonColor(Color c) { telon.color = new Color(c.r, c.g, c.b, telonActual); }

    // Activa el efecto de cinta vieja para los recuerdos. fecha es el texto del contador de la cámara.
    public void Recuerdo(bool activo, string fecha)
    {
        vhs.gameObject.SetActive(activo);
        vhsT = 0f;
        if (activo) vhsTexto.text = "<color=#ff4d4d>●</color> REC     " + fecha + "\n<size=24><color=#ffd166>RECUERDO</color></size>";
    }

    // Anima las barras, el telón y el efecto de recuerdo.
    void AnimarCine()
    {
        if (vhs.gameObject.activeSelf)
        {
            vhsT += Time.deltaTime;
            vhsGrano.sprite = Arte.Estatica(((int)(vhsT * 20f)) % 4);
            vhsGrano.color = new Color(1, 1, 1, 0.05f + Random.value * 0.05f);
            vhs.SetAsLastSibling();
            vhsTexto.enabled = ((int)(vhsT * 1.5f)) % 2 == 0 || vhsT > 2f;
        }
        barrasActual = Mathf.MoveTowards(barrasActual, barrasObjetivo, Time.deltaTime * 2.5f);
        float k = barrasActual * barrasActual * (3f - 2f * barrasActual);
        float alto = 150f * k;
        barraArriba.offsetMin = new Vector2(0, -alto);
        barraAbajo.offsetMax = new Vector2(0, alto);
        txtSaltar.enabled = barrasActual > 0.9f;
        if (barrasActual <= 0f) txtSubtitulo.text = "";
        bool hudVisible = barrasActual < 0.5f && HudVisible;
        if (txtHora != null)
        {
            txtHora.transform.parent.gameObject.SetActive(hudVisible);
            txtPasaporte.transform.parent.gameObject.SetActive(hudVisible);
            txtAyuda.enabled = hudVisible && !ControlesTactiles.Activos;   // en el celular no se muestra la ayuda de teclado
            if (hudVisible && Juego.I != null && Juego.I.tipoEscena == TipoEscena.Piso)
            {
                string ayuda = "[Q] Mapa   [I] Inventario   [C] Celular   [X] Flash " + Mathf.FloorToInt(Partida.Bateria) + "%   " +
                               (Partida.Lanzables > 0 ? "[F] Lanzar botella (" + Partida.Lanzables + ")   " : "") + "[Tab] Cuaderno   [P] Menú";
                if (txtAyuda.text != ayuda) txtAyuda.text = ayuda;
            }
        }

        telonActual = Mathf.MoveTowards(telonActual, telonObjetivo, Time.deltaTime * velTelon);
        Color c = telon.color;
        telon.color = new Color(c.r, c.g, c.b, telonActual);
        telon.transform.SetAsLastSibling();
        if (PantallaVisible) pantalla.SetAsLastSibling();

        float objetivoCartel = Time.time < cartelHasta ? 1f : 0f;
        cartelAlpha = Mathf.MoveTowards(cartelAlpha, objetivoCartel, Time.deltaTime * 1.5f);
        txtCartel.color = new Color(1, 1, 1, cartelAlpha);
        Color cs = txtCartelSub.color;
        txtCartelSub.color = new Color(cs.r, cs.g, cs.b, cartelAlpha);
    }

    // Línea del pasaporte para un sello: marcada si ya se tiene.
    string Linea(string sello, string nombre)
    {
        bool ok = Memoria.Tiene(sello);
        return (ok ? "<color=#7bd389>■ " : "<color=#888888>□ ") + nombre + "</color>\n";
    }

    // Avisos
    // Prompt muestra el texto de interacción; Toast muestra un aviso por unos segundos.
    public void Prompt(string texto) { txtPrompt.text = texto ?? ""; }

    public void Toast(string texto, float duracion)
    {
        txtToast.text = texto;
        toastHasta = Time.time + duracion;
    }

    public void Toast(string texto) { Toast(texto, 3.5f); }

    // Sello gigante que cae en la pantalla al conseguir un sello
    public void SelloGrande(string carrera, int n, Color tinta)
    {
        StartCoroutine(AnimarSello(carrera, n, tinta));
    }

    IEnumerator AnimarSello(string carrera, int n, Color tinta)
    {
        GameObject go = new GameObject("Sello gigante", typeof(RectTransform));
        go.transform.SetParent(transform, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.55f);
        rt.sizeDelta = new Vector2(820, 420);
        CanvasGroup cg = go.AddComponent<CanvasGroup>();
        cg.blocksRaycasts = false;
        RectTransform caja = Util.PanelArteCentro(go.transform, "Tinta", new Color(tinta.r, tinta.g, tinta.b, 0.16f), tinta, Vector2.zero, new Vector2(820, 420));
        Util.PanelArteCentro(caja, "Borde interior", new Color(0, 0, 0, 0), tinta, Vector2.zero, new Vector2(770, 370));
        Text t1 = Util.TextoUI(caja, "SELLO OBTENIDO", 40, tinta, TextAnchor.UpperCenter, Vector2.zero, Vector2.one, new Vector2(0, 0), new Vector2(0, -40));
        t1.fontStyle = FontStyle.Bold;
        Text t2 = Util.TextoUI(caja, carrera.ToUpper(), 96, tinta, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, new Vector2(20, 0), new Vector2(-20, 0));
        t2.fontStyle = FontStyle.Bold;
        t2.resizeTextForBestFit = true; t2.resizeTextMinSize = 40; t2.resizeTextMaxSize = 96;
        Text t3 = Util.TextoUI(caja, n + " / 4", 44, tinta, TextAnchor.LowerCenter, Vector2.zero, Vector2.one, new Vector2(0, 36), Vector2.zero);
        t3.fontStyle = FontStyle.Bold;
        rt.localRotation = Quaternion.Euler(0f, 0f, -11f);

        // Cae desde grande y rebota
        float t = 0f;
        while (t < 0.2f)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / 0.2f);
            float esc = Mathf.Lerp(3.2f, 1f, k * k);
            rt.localScale = new Vector3(esc, esc, 1f);
            cg.alpha = k;
            yield return null;
        }
        rt.localScale = Vector3.one;
        cg.alpha = 1f;
        Golpe(0.5f);
        Sonido.Efecto("sello", 1f, 0.8f);
        Sonido.Efecto("golpe", 0.6f, 0.6f);
        if (n >= 4) Sonido.Efecto("logro", 0.7f, 1f);
        t = 0f;
        while (t < 1.4f) { t += Time.unscaledDeltaTime; yield return null; }
        t = 0f;
        while (t < 0.5f) { t += Time.unscaledDeltaTime; cg.alpha = 1f - t / 0.5f; yield return null; }
        Destroy(go);
    }

    // Brillo de Opciones: 1 normal, menos de 1 más oscuro, más de 1 más claro. Va encima de todo.
    Image capaBrillo;
    public void Brillo(float b)
    {
        if (capaBrillo == null)
        {
            GameObject go = new GameObject("Brillo", typeof(RectTransform));
            go.transform.SetParent(transform, false);
            Canvas c = go.AddComponent<Canvas>();
            c.overrideSorting = true;
            c.sortingOrder = 500;
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            capaBrillo = go.AddComponent<Image>();
            capaBrillo.raycastTarget = false;
        }
        if (b < 1f) capaBrillo.color = new Color(0f, 0f, 0f, Mathf.Clamp01((1f - b) * 1.3f));
        else capaBrillo.color = new Color(1f, 0.97f, 0.9f, Mathf.Clamp01((b - 1f) * 0.45f));
        capaBrillo.enabled = Mathf.Abs(b - 1f) > 0.01f;
    }

    // Oscurece la pantalla de a poco o al instante.
    public void Oscuridad(float alpha) { oscuridadObjetivo = Mathf.Clamp01(alpha); }
    public void OscuridadInstantanea(float alpha) { oscuridadObjetivo = oscuridadActual = Mathf.Clamp01(alpha); }

    // Sangre: destello rojo oscuro que cubre la pantalla y se desvanece. Golpe y Destello hacen lo mismo con otro color.
    public void Sangre()
    {
        flashColor = new Color(0.55f, 0f, 0f);
        flashAlpha = 1f;
    }

    public void Golpe(float intensidad)
    {
        flashColor = new Color(0.8f, 0.05f, 0.05f);
        flashAlpha = Mathf.Max(flashAlpha, intensidad);
    }

    public void Destello(Color c, float intensidad)
    {
        flashColor = c;
        flashAlpha = Mathf.Max(flashAlpha, intensidad);
    }

    public void MostrarPantalla(string titulo, string cuerpo, string pie, Color fondo)
    {
        MostrarPantalla(titulo, cuerpo, pie, fondo, 0);
    }

    // Pantalla completa con título, texto y pie. estilo: 0 normal, 1 portada, 2 muerte.
    public void MostrarPantalla(string titulo, string cuerpo, string pie, Color fondo, int estilo)
    {
        portadaIzq.gameObject.SetActive(estilo == 1);
        portadaDer.gameObject.SetActive(estilo == 1);
        chorreado.gameObject.SetActive(estilo == 2);
        pantTitulo.color = estilo == 1 ? Util.Hex("#e63946") : Color.white;
        pantalla.GetComponent<Image>().color = fondo;
        pantTitulo.text = titulo;
        pantCuerpo.text = cuerpo;
        pantPie.text = pie;
        pantalla.gameObject.SetActive(true);
        pantalla.SetAsLastSibling();
    }

    // Oculta la pantalla completa.
    public void OcultarPantalla() { pantalla.gameObject.SetActive(false); }

    // Cuaderno de pistas: las pistas aprendidas (las más nuevas primero) y una última página con los logros
    const int PistasPorPagina = 5;
    int paginaCuaderno;
    readonly System.Collections.Generic.List<string> bloquesCuaderno = new System.Collections.Generic.List<string>();
    readonly System.Collections.Generic.List<string> videosCuaderno = new System.Collections.Generic.List<string>();

    // Abre el cuaderno, arma las páginas y pausa el juego.
    void AbrirCuaderno()
    {
        cuadernoAbierto = true;
        Juego.I.Bloquear(this);
        bloquesCuaderno.Clear();
        videosCuaderno.Clear();
        foreach (string id in Memoria.Recuerdos)
        {
            Pistas.Pista p;
            if (!Pistas.Catalogo.TryGetValue(id, out p)) continue;
            bloquesCuaderno.Add("<b>• " + p.titulo + "</b>{VIDEO}\n" + p.texto + "\n\n");
            videosCuaderno.Add(Recuerdos.VideoDe(id));
        }
        // Lo más nuevo primero
        bloquesCuaderno.Reverse();
        videosCuaderno.Reverse();
        paginaCuaderno = 0;
        DibujarCuaderno();
        cuaderno.gameObject.SetActive(true);
        cuaderno.SetAsLastSibling();
    }

    // Dibuja la página actual del cuaderno.
    void DibujarCuaderno()
    {
        StringBuilder sb = new StringBuilder();
        int paginasPistas = Mathf.Max(1, Mathf.CeilToInt(bloquesCuaderno.Count / (float)PistasPorPagina));
        int paginas = paginasPistas + 1;   // la última página es la de logros
        paginaCuaderno = Mathf.Clamp(paginaCuaderno, 0, paginas - 1);
        if (paginaCuaderno == paginas - 1)
        {
            sb.Append("<size=22>").Append(Logros.Texto()).Append("</size>\n");
            sb.Append("<color=#7a6a55>Página ").Append(paginas).Append("/").Append(paginas).Append("  (←/→)      [").Append(Teclas.Cerrar("Tab")).Append("] cerrar</color>");
            cuadernoTexto.text = sb.ToString();
            return;
        }
        if (bloquesCuaderno.Count == 0)
            sb.Append("Todavía no anotaste nada.\n\nCada vez que algo salga mal, lo que aprendas quedará aquí...\naunque el día vuelva a empezar.\n\n");
        for (int i = paginaCuaderno * PistasPorPagina; i < Mathf.Min(bloquesCuaderno.Count, (paginaCuaderno + 1) * PistasPorPagina); i++)
        {
            int tecla = i - paginaCuaderno * PistasPorPagina + 1;
            sb.Append(bloquesCuaderno[i].Replace("{VIDEO}", videosCuaderno[i] != null ? "   <color=#a4161a>[" + tecla + "] ver recuerdo</color>" : ""));
        }
        sb.Append("<color=#7a6a55>Página ").Append(paginaCuaderno + 1).Append("/").Append(paginas)
          .Append("  (←/→)      Charlas con Camila: ").Append(Memoria.CuantosRecuerdos(Ids.CharlasCamila))
          .Append("/4      [").Append(Teclas.Cerrar("Tab")).Append("] cerrar</color>");
        cuadernoTexto.text = sb.ToString();
    }

    // Mientras el cuaderno está abierto: cambiar de página y volver a ver un recuerdo.
    void LateUpdate()
    {
        if (!cuadernoAbierto) return;
        if (Entrada.Bajada(Tecla.Derecha)) { paginaCuaderno++; DibujarCuaderno(); }
        if (Entrada.Bajada(Tecla.Izquierda)) { paginaCuaderno--; DibujarCuaderno(); }
        // Volver a ver un recuerdo (video) con su número
        int n = Entrada.NumeroBajado();
        int i = paginaCuaderno * PistasPorPagina + n - 1;
        if (n >= 1 && n <= PistasPorPagina && i < videosCuaderno.Count && videosCuaderno[i] != null)
        {
            CerrarCuaderno();
            StartCoroutine(Recuerdos.Reproducir(videosCuaderno[i]));
        }
    }

    // Cierra el cuaderno y restaura el tiempo.
    void CerrarCuaderno()
    {
        cuadernoAbierto = false;
        cuaderno.gameObject.SetActive(false);
        Juego.I.Desbloquear(this);
    }
}
