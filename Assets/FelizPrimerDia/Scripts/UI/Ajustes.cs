using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Opciones del juego: volumen de la música y de los efectos, brillo, zoom de la cámara,
// calidad de gráficos y botones táctiles. Se guardan en PlayerPrefs y se aplican al instante.
// Se abren desde el menú de inicio o desde la pausa.
// Este archivo también tiene los paneles de opciones, pausa, espacios de guardado y confirmación.
public static class Ajustes
{
    // Volumen de la música y de los efectos (de 0 a 1).
    public static float Musica = 0.5f;
    public static float Efectos = 0.9f;
    public static float Brillo = 1f;   // de 0,5 (oscuro) a 1,5 (claro)
    public static int Camara = 0;   // 0 cerca, 1 normal, 2 lejos
    public static readonly string[] NombresCamara = { "CERCA", "NORMAL", "LEJOS" };
    public static int Graficos = 0;   // 0 alto (luces y filtro de terror), 1 bajo (para celulares lentos)
    public static readonly string[] NombresGraficos = { "ALTO", "BAJO" };
    public static bool Efectos3D { get { return Graficos == 0; } }   // luces y filtro de cámara activados
    public static int Tactiles = 0;   // 0 automático (solo en celular), 1 siempre, 2 nunca
    public static readonly string[] NombresTactiles = { "AUTO", "SÍ", "NO" };
    public static int TamBotones = 1;   // 0 chicos, 1 normales, 2 grandes
    public static readonly string[] NombresTam = { "CHICOS", "NORMALES", "GRANDES" };
    // Tamaño de los botones táctiles y zoom de la cámara según la opción elegida.
    public static float FactorBotones { get { return new[] { 0.85f, 1f, 1.2f }[Mathf.Clamp(TamBotones, 0, 2)]; } }
    public static float ZoomJuego { get { return new[] { 4.3f, 5.2f, 6.2f }[Mathf.Clamp(Camara, 0, 2)]; } }
    static bool cargado;

    // Lee las opciones guardadas (solo la primera vez).
    public static void Cargar()
    {
        if (cargado) return;
        cargado = true;
        try
        {
            Musica = PlayerPrefs.GetFloat("fpd_vol_musica", Musica);
            Efectos = PlayerPrefs.GetFloat("fpd_vol_efectos", Efectos);
            Brillo = PlayerPrefs.GetFloat("fpd_brillo", Brillo);
            Camara = PlayerPrefs.GetInt("fpd_camara", Camara);
            Graficos = PlayerPrefs.GetInt("fpd_graficos", Graficos);
            Tactiles = PlayerPrefs.GetInt("fpd_tactiles", Tactiles);
            TamBotones = PlayerPrefs.GetInt("fpd_tam_botones", TamBotones);
        }
        catch { }
        Aplicar();
    }

    // Guarda las opciones en PlayerPrefs.
    public static void Guardar()
    {
        try
        {
            PlayerPrefs.SetFloat("fpd_vol_musica", Musica);
            PlayerPrefs.SetFloat("fpd_vol_efectos", Efectos);
            PlayerPrefs.SetFloat("fpd_brillo", Brillo);
            PlayerPrefs.SetInt("fpd_camara", Camara);
            PlayerPrefs.SetInt("fpd_graficos", Graficos);
            PlayerPrefs.SetInt("fpd_tactiles", Tactiles);
            PlayerPrefs.SetInt("fpd_tam_botones", TamBotones);
            PlayerPrefs.Save();
        }
        catch { }
    }

    // Aplica el volumen, el brillo y el zoom a la escena actual.
    public static void Aplicar()
    {
        Sonido.VolumenMusica = Musica;
        Sonido.VolumenEfectos = Efectos;
        if (Juego.I != null && Juego.I.ui != null) Juego.I.ui.Brillo(Brillo);
        Juego j = Juego.I;
        if (j != null && j.camara != null && !Cine.Activa && j.camaraSeguir == null &&
            j.tipoEscena == TipoEscena.Piso)
            j.camara.orthographicSize = j.zoomCamara;
        Atmosfera.AplicarCalidad();
    }

    // Barra de texto para mostrar un valor (por ejemplo, el volumen).
    public static string Barra(float v, float min, float max)
    {
        int n = Mathf.RoundToInt(Mathf.InverseLerp(min, max, v) * 10f);
        return "<color=#ffd166>" + new string('|', n * 2) + "</color><color=#555555>" + new string('|', (10 - n) * 2) + "</color>  " + (n * 10) + "%";
    }
}

// Panel de opciones: arriba y abajo eligen, izquierda y derecha cambian el valor, E o Esc cierran.
public class PanelOpciones : MonoBehaviour
{
    const int N = 7;   // cantidad de opciones (después viene "Volver")
    Text txt;
    int sel;
    bool listo;

    // Abre el panel y espera a que se cierre.
    public static IEnumerator Abrir(Transform padre)
    {
        Ajustes.Cargar();
        PanelOpciones p = Crear(padre);
        GameObject go = p.gameObject;
        yield return null;
        while (!p.listo) yield return null;
        Ajustes.Guardar();
        Destroy(go);
    }

    // Arma el panel (también lo usa la escena 10_Pantallas para dibujarlo).
    public static PanelOpciones Crear(Transform padre)
    {
        GameObject go = new GameObject("Opciones", typeof(RectTransform));
        go.transform.SetParent(padre, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
        PanelOpciones p = go.AddComponent<PanelOpciones>();
        RectTransform panel = Util.PanelArteCentro(go.transform, "Panel", new Color(0.04f, 0.03f, 0.07f, 0.95f), Util.Hex("#ffd166"), new Vector2(0, 0), new Vector2(940, 1010));
        p.txt = Util.TextoRelleno(panel, "", 27, Color.white, TextAnchor.UpperLeft, 34);
        p.Dibujar();
        return p;
    }

    // Dibuja la lista de opciones con sus valores.
    void Dibujar()
    {
        string[] nombres = { "Música", "Efectos", "Brillo", "Cámara", "Gráficos", "Botones táctiles", "Tamaño de los botones" };
        string cam = "", gra = "", tac = "", tam = "";
        for (int i = 0; i < 3; i++) tac += (i == Ajustes.Tactiles ? "<color=#ffd166>[" + Ajustes.NombresTactiles[i] + "]</color>" : "<color=#777777> " + Ajustes.NombresTactiles[i] + " </color>") + "  ";
        tac += "<size=18><color=#777777>" + (Ajustes.Tactiles == 0 ? "solo en el celular" : Ajustes.Tactiles == 1 ? "también en la PC (con el mouse)" : "ocultos") + "</color></size>";
        for (int i = 0; i < 3; i++) tam += (i == Ajustes.TamBotones ? "<color=#ffd166>[" + Ajustes.NombresTam[i] + "]</color>" : "<color=#777777> " + Ajustes.NombresTam[i] + " </color>") + "  ";
        for (int i = 0; i < 3; i++) cam += (i == Ajustes.Camara ? "<color=#ffd166>[" + Ajustes.NombresCamara[i] + "]</color>" : "<color=#777777> " + Ajustes.NombresCamara[i] + " </color>") + "  ";
        for (int i = 0; i < 2; i++) gra += (i == Ajustes.Graficos ? "<color=#ffd166>[" + Ajustes.NombresGraficos[i] + "]</color>" : "<color=#777777> " + Ajustes.NombresGraficos[i] + " </color>") + "  ";
        gra += "<size=20><color=#777777>" + (Ajustes.Graficos == 0 ? "luces y filtro de terror" : "sin luces (celulares lentos)") + "</color></size>";
        string[] barras = { Ajustes.Barra(Ajustes.Musica, 0f, 1f), Ajustes.Barra(Ajustes.Efectos, 0f, 1f), Ajustes.Barra(Ajustes.Brillo, 0.5f, 1.5f), cam, gra, tac, tam };
        System.Text.StringBuilder sb = new System.Text.StringBuilder("<b>OPCIONES</b>\n\n");
        for (int i = 0; i < N; i++)
            sb.Append(i == sel ? "<color=#ff4d4d>> " : "   ").Append(nombres[i]).Append(i == sel ? "</color>" : "")
              .Append("\n      ").Append(barras[i]).Append("\n\n");
        sb.Append(sel == N ? "<color=#ff4d4d>> Volver</color>" : "   Volver");
        sb.Append("\n\n<size=22><color=#888888>Arriba/abajo: elegir · Izquierda/derecha: cambiar · E: aceptar</color></size>");
        txt.text = sb.ToString();
    }

    // Lee las teclas para elegir y cambiar opciones.
    void Update()
    {
        transform.SetAsLastSibling();
        if (Entrada.Bajada(Tecla.Arriba)) { sel = (sel + N) % (N + 1); Sonido.Efecto("click", 0.5f, 1f); Dibujar(); }
        if (Entrada.Bajada(Tecla.Abajo)) { sel = (sel + 1) % (N + 1); Sonido.Efecto("click", 0.5f, 1f); Dibujar(); }
        int dir = Entrada.Bajada(Tecla.Derecha) ? 1 : Entrada.Bajada(Tecla.Izquierda) ? -1 : 0;
        if (dir != 0 && sel < N)
        {
            if (sel == 5) Ajustes.Tactiles = (Ajustes.Tactiles + dir + 3) % 3;
            if (sel == 6) Ajustes.TamBotones = Mathf.Clamp(Ajustes.TamBotones + dir, 0, 2);
            if (sel == 0) Ajustes.Musica = Mathf.Clamp01(Mathf.Round((Ajustes.Musica + dir * 0.1f) * 10f) / 10f);
            if (sel == 1) Ajustes.Efectos = Mathf.Clamp01(Mathf.Round((Ajustes.Efectos + dir * 0.1f) * 10f) / 10f);
            if (sel == 2) Ajustes.Brillo = Mathf.Clamp(Mathf.Round((Ajustes.Brillo + dir * 0.1f) * 10f) / 10f, 0.5f, 1.5f);
            if (sel == 3) Ajustes.Camara = Mathf.Clamp(Ajustes.Camara + dir, 0, 2);
            if (sel == 4) Ajustes.Graficos = Mathf.Clamp(Ajustes.Graficos + dir, 0, 1);
            Ajustes.Aplicar();
            Sonido.Efecto("blip", 0.6f, 1f);
            Dibujar();
        }
        if (Entrada.Bajada(Tecla.Saltar) || (sel == N && Entrada.Avanzar())) listo = true;
    }
}

// Menú de pausa (tecla P): continuar, guardar partida, opciones, guardar y volver al menú,
// volver al menú sin guardar o salir del juego.
public class PanelPausa : MonoBehaviour
{
    static readonly string[] Ops = { "CONTINUAR", "GUARDAR PARTIDA", "OPCIONES", "GUARDAR Y VOLVER AL MENÚ", "VOLVER AL MENÚ SIN GUARDAR", "SALIR DEL JUEGO" };
    Text txt;
    int sel;
    bool listo, puedeGuardar;
    string aviso = "";

    // Abre la pausa y devuelve en r la opción elegida.
    public static IEnumerator Abrir(Transform padre, Resultado<int> r, bool puedeGuardar, string aviso)
    {
        PanelPausa p = Crear(padre, puedeGuardar, aviso);
        GameObject go = p.gameObject;
        Sonido.Efecto("click", 0.6f, 0.8f);
        yield return null;
        while (!p.listo) yield return null;
        r.valor = p.sel;
        Destroy(go);
    }

    // Arma el panel de pausa.
    public static PanelPausa Crear(Transform padre, bool puedeGuardar, string aviso)
    {
        GameObject go = new GameObject("Pausa", typeof(RectTransform));
        go.transform.SetParent(padre, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
        Util.Panel(go.transform, "Oscuro", new Color(0f, 0f, 0f, 0.6f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        PanelPausa p = go.AddComponent<PanelPausa>();
        p.puedeGuardar = puedeGuardar;
        p.aviso = aviso ?? "";
        RectTransform panel = Util.PanelArteCentro(go.transform, "Panel", new Color(0.04f, 0.03f, 0.07f, 0.95f), Util.Hex("#e63946"), Vector2.zero, new Vector2(900, 740));
        p.txt = Util.TextoRelleno(panel, "", 34, Color.white, TextAnchor.UpperCenter, 36);
        p.Dibujar();
        return p;
    }

    // Las opciones de guardar solo están disponibles en los pisos.
    bool Habilitada(int i) { return puedeGuardar || (i != 1 && i != 3); }

    // Dibuja las opciones; las que no están disponibles se ven en gris.
    void Dibujar()
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder("<b><color=#e63946>PAUSA</color></b>\n");
        sb.Append("<size=22><color=#999999>").Append(Protagonista.Nombre).Append("  ·  Día ").Append(Memoria.Dia);
        if (Juego.I != null) sb.Append("  ·  ").Append(Juego.I.HoraTexto);
        sb.Append("</color></size>\n\n");
        for (int i = 0; i < Ops.Length; i++)
        {
            string o = Ops[i];
            if (!Habilitada(i)) sb.Append("<color=#555555>").Append(o).Append("</color>");
            else sb.Append(i == sel ? "<color=#ff4d4d>>  " + o + "  <</color>" : "<color=#bbbbbb>" + o + "</color>");
            sb.Append("\n\n");
        }
        if (!puedeGuardar) sb.Append("<size=20><color=#888888>Aquí no se puede guardar (solo en los pisos del edificio).</color></size>\n");
        if (aviso != "") sb.Append("<size=22><color=#7bd389>").Append(aviso).Append("</color></size>");
        txt.text = sb.ToString();
    }

    // Mueve la selección saltando las opciones no disponibles.
    void Mover(int d)
    {
        do sel = (sel + Ops.Length + d) % Ops.Length; while (!Habilitada(sel));
        Sonido.Efecto("click", 0.5f, 1f);
        Dibujar();
    }

    // Lee las teclas: flechas para elegir, E para aceptar, Esc o P para continuar.
    void Update()
    {
        transform.SetAsLastSibling();
        if (Entrada.Bajada(Tecla.Arriba)) Mover(-1);
        if (Entrada.Bajada(Tecla.Abajo)) Mover(1);
        if (Entrada.Bajada(Tecla.Pausa) || Entrada.Bajada(Tecla.Saltar)) { sel = 0; listo = true; }
        else if (Entrada.Avanzar()) { Sonido.Efecto("blip", 0.6f, 0.8f); listo = true; }
    }
}

// Elegir uno de los 3 espacios para guardar (devuelve 0 si se cancela).
public class PanelEspacios : MonoBehaviour
{
    Text txt;
    int sel;
    bool listo;
    string titulo;

    public static IEnumerator Abrir(Transform padre, string titulo, Resultado<int> r)
    {
        PanelEspacios p = Crear(padre, titulo);
        GameObject go = p.gameObject;
        yield return null;
        while (!p.listo) yield return null;
        r.valor = p.sel < Guardado.Espacios ? p.sel + 1 : 0;
        Destroy(go);
    }

    public static PanelEspacios Crear(Transform padre, string titulo)
    {
        GameObject go = new GameObject("Espacios", typeof(RectTransform));
        go.transform.SetParent(padre, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
        PanelEspacios p = go.AddComponent<PanelEspacios>();
        p.titulo = titulo;
        RectTransform panel = Util.PanelArteCentro(go.transform, "Panel", new Color(0.04f, 0.03f, 0.07f, 0.97f), Util.Hex("#ffd166"), Vector2.zero, new Vector2(1100, 600));
        p.txt = Util.TextoRelleno(panel, "", 28, Color.white, TextAnchor.UpperLeft, 36);
        p.Dibujar();
        return p;
    }

    // Dibuja los espacios con un resumen de la partida guardada en cada uno.
    void Dibujar()
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder("<b>").Append(titulo).Append("</b>\n\n");
        for (int i = 0; i < Guardado.Espacios; i++)
            sb.Append(i == sel ? "<color=#ff4d4d>> </color>" : "   ").Append("<color=#ffd166>ESPACIO ").Append(i + 1).Append("</color>   ")
              .Append(Guardado.Resumen(Guardado.Leer(i + 1))).Append("\n\n");
        sb.Append(sel == Guardado.Espacios ? "<color=#ff4d4d>> Cancelar</color>" : "   Cancelar");
        sb.Append("\n\n<size=20><color=#888888>Arriba/abajo o 1-3: elegir · E: aceptar · Esc: cancelar</color></size>");
        txt.text = sb.ToString();
    }

    void Update()
    {
        transform.SetAsLastSibling();
        int n = Entrada.NumeroBajado();
        if (n >= 1 && n <= Guardado.Espacios) { sel = n - 1; listo = true; return; }
        if (Entrada.Bajada(Tecla.Arriba)) { sel = (sel + Guardado.Espacios) % (Guardado.Espacios + 1); Sonido.Efecto("click", 0.5f, 1f); Dibujar(); }
        if (Entrada.Bajada(Tecla.Abajo)) { sel = (sel + 1) % (Guardado.Espacios + 1); Sonido.Efecto("click", 0.5f, 1f); Dibujar(); }
        if (Entrada.Bajada(Tecla.Saltar)) { sel = Guardado.Espacios; listo = true; }
        else if (Entrada.Avanzar()) listo = true;
    }
}

// Pregunta de confirmación Sí / No (flechas para elegir, E para aceptar, Esc responde No).
public class PanelConfirmar : MonoBehaviour
{
    Text txt;
    bool si, listo;
    string pregunta, detalle;

    public static IEnumerator Preguntar(Transform padre, string pregunta, string detalle, Resultado<bool> r)
    {
        GameObject go = new GameObject("Confirmar", typeof(RectTransform));
        go.transform.SetParent(padre, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
        Util.Panel(go.transform, "Oscuro", new Color(0f, 0f, 0f, 0.65f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        PanelConfirmar p = go.AddComponent<PanelConfirmar>();
        p.pregunta = pregunta;
        p.detalle = detalle ?? "";
        RectTransform panel = Util.PanelArteCentro(go.transform, "Panel", new Color(0.05f, 0.02f, 0.04f, 0.97f), Util.Hex("#e63946"), Vector2.zero, new Vector2(860, 400));
        p.txt = Util.TextoRelleno(panel, "", 40, Color.white, TextAnchor.MiddleCenter, 36);
        p.Dibujar();
        Sonido.Efecto("blip", 0.6f, 0.7f);
        yield return null;
        while (!p.listo) yield return null;
        r.valor = p.si;
        Sonido.Efecto("click", 0.6f, p.si ? 0.8f : 1.2f);
        Destroy(go);
    }

    void Dibujar()
    {
        string bSi = si ? "<color=#ff4d4d>>  SÍ  <</color>" : "<color=#888888>SÍ</color>";
        string bNo = !si ? "<color=#7bd389>>  NO  <</color>" : "<color=#888888>NO</color>";
        txt.text = "<b>" + pregunta + "</b>\n" +
                   (detalle != "" ? "<size=24><color=#bbbbbb>" + detalle + "</color></size>\n" : "") +
                   "\n" + bSi + "          " + bNo;
    }

    void Update()
    {
        transform.SetAsLastSibling();
        if (Entrada.Bajada(Tecla.Izquierda) || Entrada.Bajada(Tecla.Derecha) || Entrada.Bajada(Tecla.Arriba) || Entrada.Bajada(Tecla.Abajo))
        { si = !si; Sonido.Efecto("click", 0.5f, 1f); Dibujar(); }
        if (Entrada.Bajada(Tecla.N1)) { si = true; listo = true; }
        else if (Entrada.Bajada(Tecla.N2) || Entrada.Bajada(Tecla.Saltar)) { si = false; listo = true; }
        else if (Entrada.Avanzar()) listo = true;
    }

    // Cierra el juego (en el editor de Unity, detiene el modo Play).
    public static void SalirDelJuego()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
