using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Los 4 símbolos básicos de un diagrama de flujo.
public enum Simbolo { Terminal, Proceso, Decision, Datos }

// Diagrama de flujo (Ingeniería de Sistemas). Se dibuja un diagrama de arriba hacia abajo,
// con la leyenda de los 4 símbolos a la derecha. Tiene dos modos:
// - Armar: en cada paso se elige qué símbolo va (izquierda = óvalo, arriba = rectángulo,
//   derecha = rombo, abajo = paralelogramo; en la PC también los números 1-4).
// - Buscar error: el diagrama ya está armado, pero un paso tiene el símbolo equivocado.
//   Se elige con arriba y abajo y se marca con E.
// Puede tener varios diagramas seguidos.
public class MJDiagrama : Minijuego
{
    public bool buscarError;   // false = armar; true = encontrar el paso equivocado
    public int maxErrores = 2;
    public string textoExito = "¡DIAGRAMA CORRECTO!";
    public string textoFallo = "EL DIAGRAMA NO FUNCIONA";

    // Un paso del diagrama: su texto, el símbolo correcto y el que se dibuja.
    class Paso
    {
        public string texto;
        public Simbolo simbolo;   // el símbolo correcto
        public Simbolo dibujado;   // el que se ve (en "buscar error" uno de los pasos es distinto)
        public Image forma;
        public Text txt;
    }

    // Un diagrama completo, con su nombre y sus pasos.
    class Diagrama
    {
        public string nombre;
        public readonly List<Paso> pasos = new List<Paso>();
        public int erroneo = -1;
        public string porque = "";
    }

    readonly List<Diagrama> diagramas = new List<Diagrama>();
    readonly List<GameObject> dibujados = new List<GameObject>();
    int ronda, actual, errores;
    float tPausa;
    bool siguienteRonda;
    Text txtNombre, txtFeedback, txtMarcador;

    // Nombre, uso, color y flecha de cada símbolo, en el orden del enum Simbolo.
    static readonly string[] NombreSimbolo = { "ÓVALO", "RECTÁNGULO", "ROMBO", "PARALELOGRAMO" };
    static readonly string[] UsoSimbolo = { "inicio o fin", "proceso / acción", "decisión (sí o no)", "entrada o salida de datos" };
    static readonly string[] ColorSimbolo = { "#7bd389", "#4cc9f0", "#ffd166", "#c77dff" };
    static readonly Tecla[] TeclaSimbolo = { Tecla.Izquierda, Tecla.Arriba, Tecla.Derecha, Tecla.Abajo };

    // Posiciones y tamaño de las formas en el panel.
    const float XDiagrama = -230f, XLeyenda = 390f;
    static readonly Vector2 TamForma = new Vector2(360f, 60f);

    // Para cargar el contenido desde cada facultad
    // Empieza un diagrama nuevo.
    public void NuevoDiagrama(string nombre)
    {
        Diagrama d = new Diagrama();
        d.nombre = nombre;
        diagramas.Add(d);
    }

    // Agrega un paso correcto al último diagrama.
    public void AgregarPaso(string texto, Simbolo s)
    {
        Paso p = new Paso();
        p.texto = texto;
        p.simbolo = s;
        p.dibujado = s;
        Ultimo().pasos.Add(p);
    }

    // Solo para "buscar error": agrega un paso que se dibuja con el símbolo equivocado.
    public void AgregarPasoErroneo(string texto, Simbolo correcto, Simbolo dibujado, string porque)
    {
        Diagrama d = Ultimo();
        d.erroneo = d.pasos.Count;
        d.porque = porque;
        Paso p = new Paso();
        p.texto = texto;
        p.simbolo = correcto;
        p.dibujado = dibujado;
        d.pasos.Add(p);
    }

    // Último diagrama agregado.
    Diagrama Ultimo()
    {
        if (diagramas.Count == 0) NuevoDiagrama("");
        return diagramas[diagramas.Count - 1];
    }

    // Construcción
    // Dibuja la leyenda y el primer diagrama.
    protected override void Construir()
    {
        txtNombre = TextoEn(area, "", 28, Util.Hex("#ffd166"), new Vector2(XDiagrama, 238f), new Vector2(640f, 40f), TextAnchor.MiddleCenter);
        txtMarcador = TextoEn(area, "→", 44, Util.Hex("#ff4d4d"), Vector2.zero, new Vector2(60f, 60f), TextAnchor.MiddleCenter);

        // Leyenda de símbolos, a la derecha
        TextoEn(area, "<b>SÍMBOLOS</b>", 26, Util.Hex("#cfcfcf"), new Vector2(XLeyenda, 205f), new Vector2(420f, 36f), TextAnchor.MiddleCenter);
        for (int i = 0; i < 4; i++)
        {
            float y = 140f - i * 82f;
            Image icono = Forma(area, (Simbolo)i, new Vector2(XLeyenda - 140f, y), new Vector2(110f, 40f));
            icono.color = Util.Hex(ColorSimbolo[i]);
            string tecla = buscarError ? "" : "<color=#ffd166>" + Entrada.Simbolo((int)TeclaSimbolo[i]) + Teclas.M(" " + (i + 1), "") + "</color>  ";
            TextoEn(area, tecla + "<b>" + NombreSimbolo[i] + "</b>\n<size=20><color=#bbbbbb>" + UsoSimbolo[i] + "</color></size>",
                    22, Color.white, new Vector2(XLeyenda + 60f, y), new Vector2(290f, 70f), TextAnchor.MiddleLeft);
        }
        txtFeedback = TextoEn(area, "", 22, Util.Hex("#ffd166"), new Vector2(XLeyenda, -205f), new Vector2(440f, 110f), TextAnchor.MiddleCenter);
        Dibujar();
    }

    // Dibuja el diagrama de la ronda actual.
    void Dibujar()
    {
        foreach (GameObject g in dibujados) Destroy(g);
        dibujados.Clear();
        actual = 0;
        Diagrama d = diagramas[ronda];
        txtNombre.text = d.nombre + (diagramas.Count > 1 ? "   (" + (ronda + 1) + "/" + diagramas.Count + ")" : "");

        int n = d.pasos.Count;
        float paso = Mathf.Min(80f, 400f / Mathf.Max(1, n - 1));
        float yArriba = -20f + (n - 1) * paso / 2f;
        for (int i = 0; i < n; i++)
        {
            Paso p = d.pasos[i];
            Vector2 pos = new Vector2(XDiagrama, yArriba - i * paso);
            p.forma = Forma(area, buscarError ? p.dibujado : Simbolo.Proceso, pos, TamForma);
            dibujados.Add(p.forma.gameObject);
            p.txt = TextoEn(p.forma.transform, "", 22, Util.Hex("#14121a"), Vector2.zero, new Vector2(TamForma.x - 70f, TamForma.y), TextAnchor.MiddleCenter);
            if (buscarError) Pintar(p, p.dibujado);
            else Pendiente(p);
            if (i < n - 1)
            {
                Text flecha = TextoEn(area, "↓", 26, Util.Hex("#9a9a9a"), pos + new Vector2(0f, -paso / 2f), new Vector2(40f, 30f), TextAnchor.MiddleCenter);
                dibujados.Add(flecha.gameObject);
            }
        }
        Marcar();
        Estado();
    }

    // Pinta un paso con la forma y el color de un símbolo.
    void Pintar(Paso p, Simbolo s)
    {
        p.forma.sprite = SpriteForma(s);
        p.forma.color = Util.Hex(ColorSimbolo[(int)s]);
        p.txt.color = Util.Hex("#14121a");
        p.txt.text = p.texto;
    }

    // Muestra un paso que todavía no tiene símbolo.
    void Pendiente(Paso p)
    {
        p.forma.sprite = SpriteForma(Simbolo.Proceso);
        p.forma.color = Util.Hex("#3a3a4a");
        p.txt.color = Color.white;
        p.txt.text = "?   " + p.texto;
    }

    // Resalta el paso seleccionado.
    void Marcar()
    {
        Diagrama d = diagramas[ronda];
        bool ver = actual < d.pasos.Count;
        txtMarcador.gameObject.SetActive(ver);
        if (ver) txtMarcador.rectTransform.anchoredPosition = d.pasos[actual].forma.rectTransform.anchoredPosition + new Vector2(-TamForma.x / 2f - 40f, 0f);
    }

    // Texto de ayuda y cantidad de errores.
    void Estado()
    {
        string ayuda = buscarError ? Teclas.M("Arriba/abajo", "Joystick arriba/abajo") + ": elegir paso  ·  E: marcar el paso equivocado"
                                   : "Elige el símbolo de cada paso con " + Teclas.Mover;
        txtEstado.text = ayuda + "     Errores: " + errores + "/" + maxErrores;
    }

    // Juego
    // Llama a la lógica del modo elegido.
    protected override void Tick(float dt)
    {
        if (tPausa > 0f)
        {
            tPausa -= dt;
            if (tPausa <= 0f && siguienteRonda)
            {
                siguienteRonda = false;
                ronda++;
                if (ronda >= diagramas.Count) Terminar(true, textoExito);
                else { txtFeedback.text = ""; Dibujar(); }
            }
            return;
        }
        if (buscarError) TickBuscar();
        else TickArmar();
    }

    // Modo armar: compara la flecha presionada con el símbolo correcto del paso actual.
    void TickArmar()
    {
        int elegido = -1;
        int num = Entrada.NumeroBajado();
        if (num >= 1 && num <= 4) elegido = num - 1;
        else
        {
            int dir = Entrada.DireccionBajada();
            for (int i = 0; i < 4; i++) if ((int)TeclaSimbolo[i] == dir) elegido = i;
        }
        if (elegido < 0) return;

        Diagrama d = diagramas[ronda];
        Paso p = d.pasos[actual];
        if ((Simbolo)elegido == p.simbolo)
        {
            Sonido.Efecto("click", 0.6f, 1.3f);
            Pintar(p, p.simbolo);
            txtFeedback.text = "<color=#7bd389>¡Bien!</color> " + NombreSimbolo[(int)p.simbolo] + ": " + UsoSimbolo[(int)p.simbolo] + ".";
            actual++;
            Marcar();
            if (actual >= d.pasos.Count) { siguienteRonda = true; tPausa = 0.8f; }
        }
        else Error("Ese no es. Pista: \"" + p.texto + "\" es " + UsoSimbolo[(int)p.simbolo] + ".");
    }

    // Modo buscar error: mueve la selección y revisa si el paso marcado es el equivocado.
    void TickBuscar()
    {
        Diagrama d = diagramas[ronda];
        int dir = Entrada.DireccionBajada();
        if (dir == (int)Tecla.Arriba) { actual = (actual + d.pasos.Count - 1) % d.pasos.Count; Sonido.Efecto("click", 0.5f, 1.1f); Marcar(); }
        if (dir == (int)Tecla.Abajo) { actual = (actual + 1) % d.pasos.Count; Sonido.Efecto("click", 0.5f, 1.1f); Marcar(); }
        int num = Entrada.NumeroBajado();
        if (num >= 1 && num <= d.pasos.Count) { actual = num - 1; Marcar(); }
        if (!Entrada.Avanzar() && num < 1) return;

        if (actual == d.erroneo)
        {
            Paso p = d.pasos[actual];
            Sonido.Efecto("click", 0.6f, 1.3f);
            Pintar(p, p.simbolo);            // se corrige delante del jugador
            txtFeedback.text = "<color=#7bd389>¡Encontraste el error!</color>\n" + d.porque;
            siguienteRonda = true;
            tPausa = 2.2f;
        }
        else Error("Ese paso está bien: " + NombreSimbolo[(int)d.pasos[actual].dibujado].ToLower() + " = " + UsoSimbolo[(int)d.pasos[actual].dibujado] + ".");
    }

    // Suma un error y muestra el mensaje. Si supera el máximo, pierde.
    void Error(string mensaje)
    {
        errores++;
        Juego.I.ui.Golpe(0.25f);
        Sonido.Efecto("golpe", 0.5f, 1.2f);
        txtFeedback.text = "<color=#ff4d4d>" + mensaje + "</color>";
        Estado();
        if (errores > maxErrores) Terminar(false, textoFallo);
    }

    // Formas dibujadas por código
    // Crea la imagen de una forma en una posición.
    Image Forma(Transform padre, Simbolo s, Vector2 pos, Vector2 tam)
    {
        GameObject go = new GameObject("Forma " + s);
        go.transform.SetParent(padre, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = tam;
        rt.anchoredPosition = pos;
        Image img = go.AddComponent<Image>();
        img.sprite = SpriteForma(s);
        img.raycastTarget = false;
        return img;
    }

    static readonly Dictionary<Simbolo, Sprite> cache = new Dictionary<Simbolo, Sprite>();

    // Dibuja cada forma píxel por píxel: relleno blanco con borde oscuro.
    // El color se aplica después con Image.color.
    public static Sprite SpriteForma(Simbolo s)
    {
        Sprite sp;
        if (cache.TryGetValue(s, out sp) && sp != null) return sp;
        const int W = 180, H = 30;
        Texture2D tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
        Color32[] px = new Color32[W * H];
        Color32 vacio = new Color32(0, 0, 0, 0), relleno = new Color32(255, 255, 255, 255), borde = new Color32(40, 40, 40, 255);
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
            {
                float fx = x + 0.5f, fy = y + 0.5f;
                bool dentro = Dentro(s, fx, fy, W, H, 0f);
                bool adentro = Dentro(s, fx, fy, W, H, 2f);
                px[y * W + x] = !dentro ? vacio : adentro ? relleno : borde;
            }
        tex.SetPixels32(px);
        tex.Apply();
        sp = Sprite.Create(tex, new Rect(0, 0, W, H), new Vector2(0.5f, 0.5f), 100f);
        sp.name = "forma_" + s;
        cache[s] = sp;
        return sp;
    }

    // Indica si un píxel está dentro de la forma. m es un margen hacia adentro, para dejar el borde.
    static bool Dentro(Simbolo s, float x, float y, int w, int h, float m)
    {
        switch (s)
        {
            case Simbolo.Proceso:
                return x >= m && x <= w - m && y >= m && y <= h - m;
            case Simbolo.Terminal:
            {
                float r = h / 2f - m;
                float cx = Mathf.Clamp(x, h / 2f, w - h / 2f);
                float dx = x - cx, dy = y - h / 2f;
                return dx * dx + dy * dy <= r * r;
            }
            case Simbolo.Decision:
            {
                float rx = w / 2f - m * 3f, ry = h / 2f - m;
                return Mathf.Abs(x - w / 2f) / rx + Mathf.Abs(y - h / 2f) / ry <= 1f;
            }
            default:
            {
                float sesgo = h * 0.6f;
                float izq = sesgo * (1f - y / h) + m * 1.5f;
                float der = w - sesgo * (y / h) - m * 1.5f;
                return x >= izq && x <= der && y >= m && y <= h - m;
            }
        }
    }
}
