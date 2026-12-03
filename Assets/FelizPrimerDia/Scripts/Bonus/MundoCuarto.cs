using UnityEngine;

// Oficina del cuarto secreto dibujada en la escena 7_CuartoSecreto.
// La oficina, las persianas y los disfraces en las puertas son objetos de la escena,
// así se pueden ver y mover en el editor. El minijuego (NocheMonitoreo) los usa al jugar.
// El monitor de cámaras es parte de la interfaz.
public class MundoCuarto
{
    public const float Zoom = 4.22f;   // con este zoom la oficina (15 x 8,4) llena una pantalla 16:9
    public static readonly Vector2 Centro = Vector2.zero;
    public static MundoCuarto Actual;

    // Partes de la oficina que el minijuego cambia mientras se juega.
    public SpriteRenderer oficina, persianaIzq, persianaDer, enPuertaIzq, enPuertaDer, luz;
    public readonly System.Collections.Generic.List<SpriteRenderer> partes = new System.Collections.Generic.List<SpriteRenderer>();
    public SpriteRenderer[] monitores;

    // Oficina armada con los dibujos de Resources/Arte/Cuarto
    static Sprite Dib(string n, float ancho) { return ArtePng.PorAncho("Arte/Cuarto/" + n, ancho, new Vector2(0.5f, 0.5f)); }
    static bool HayDibujos { get { return ArtePng.Textura("Arte/Cuarto/Escritorio") != null; } }

    // Coloca una parte de la oficina con su tamaño y posición en píxeles del dibujo.
    SpriteRenderer Parte(Transform t, string n, float anchoPx, float xPx, float yPx, int orden)
    {
        Sprite sp = Dib(n, anchoPx / 16f);
        if (sp == null) return null;
        SpriteRenderer r = Util.Plano(n, t, sp, Px(xPx, yPx), orden);
        partes.Add(r);
        return r;
    }

    // Estira un dibujo para que ocupe exactamente ancho x alto (en píxeles de la oficina).
    static void Estirar(SpriteRenderer r, float anchoPx, float altoPx)
    {
        if (r == null || r.sprite == null) return;
        float w = r.sprite.rect.width / r.sprite.pixelsPerUnit, h = r.sprite.rect.height / r.sprite.pixelsPerUnit;
        r.transform.localScale = new Vector3(anchoPx / 16f / w, altoPx / 16f / h, 1f);
    }

    // Arma la oficina: paredes, piso, puertas, botoneras, afiches, reloj, cámara y escritorio.
    void ArmarDibujada(Transform t)
    {
        // Pared de ladrillo y piso
        Sprite pared = ArtePng.Mosaico("CuartoPared", 2.2f);
        Sprite piso = ArtePng.Mosaico("CuartoPiso", 1.6f);
        oficina = pared != null ? Util.Mosaico("Pared", t, pared, Px(120f, 82.5f), new Vector2(15f, 105f / 16f), -110) : null;
        if (oficina == null) oficina = Util.Plano("Oficina (cuarto de monitoreo)", t, Arte.Oficina(), Px(120f, 67.5f), -110);
        if (piso != null) partes.Add(Util.Mosaico("Piso", t, piso, Px(120f, 15f), new Vector2(15f, 30f / 16f), -109));
        partes.Add(Util.Rect("Zócalo", t, Px(120f, 29.5f), new Vector2(15f, 0.14f), Util.Hex("#3a3340"), -108));
        // Huecos de las puertas
        Estirar(Parte(t, "Entrada_Oscura", 48f, 30f, 69f, -100), 48f, 90f);
        Estirar(Parte(t, "Entrada_Oscura", 48f, 210f, 69f, -100), 48f, 90f);
        // Botoneras, afiches, reloj y cámara
        Parte(t, "Panel_Interruptores", 9f, 58f, 70f, -99);
        Parte(t, "Panel_Interruptores", 9f, 182f, 70f, -99);
        Parte(t, "Poster_Rojo", 24f, 80f, 96f, -99);
        Parte(t, "Aviso_Azul", 22f, 161f, 97f, -99);
        Parte(t, "Reloj", 15f, 120f, 118f, -99);
        Parte(t, "Camara_CCTV", 22f, 226f, 124f, -99);
        Parte(t, "Lampara", 26f, 120f, 131f, -98);
        // Escritorio con los tres monitores, el ventilador y el botón de alarma
        Estirar(Parte(t, "Escritorio", 112f, 120f, 24f, -60), 112f, 48f);
        monitores = new SpriteRenderer[3];
        for (int i = 0; i < 3; i++) monitores[i] = Parte(t, "Monitor_Verde", 27f, 90f + i * 30f, 54f, -55);
        Parte(t, "Ventilador", 14f, 166f, 52f, -54);
        Parte(t, "Boton_Alarma", 9f, 72f, 46f, -54);
    }

    // Estado de los monitores: 0 normal (verde), 1 alguien en una puerta (rojo), 2 sin energía.
    int estadoMon = -1;
    public void Monitores(int estado)
    {
        if (monitores == null || estado == estadoMon) return;
        estadoMon = estado;
        string n = estado == 1 ? "Monitor_Rojo" : estado == 2 ? "Monitor_Reposo" : "Monitor_Verde";
        Sprite sp = Dib(n, 27f / 16f);
        if (sp == null) return;
        foreach (SpriteRenderer m in monitores) if (m != null) m.sprite = sp;
    }

    // Ajusta el tamaño de un disfraz parado en la puerta para que llene el hueco.
    public static void AjustarEnPuerta(SpriteRenderer r)
    {
        if (r == null || r.sprite == null) return;
        float alto = r.sprite.rect.height / r.sprite.pixelsPerUnit;
        float k = alto > 0.01f ? 4.9f / alto : 3.3f;
        r.transform.localScale = new Vector3(k, k, 1f);
    }

    // Tiñe toda la oficina de un color (por ejemplo, al quedarse sin energía).
    public void Tenir(Color c)
    {
        if (oficina != null) oficina.color = c;
        foreach (SpriteRenderer r in partes) if (r != null) r.color = c;
    }

    // Convierte píxeles del dibujo de la oficina (240 x 135 a 16 px por unidad) a posición en el mundo.
    static Vector2 Px(float x, float y) { return Centro + new Vector2((x - 120f) / 16f, (y - 67.5f) / 16f); }

    // Construye la oficina en la escena (con los dibujos si existen, o con pixel art por código).
    public static MundoCuarto Construir(Transform raiz)
    {
        MundoCuarto m = new MundoCuarto();
        Horno.Empezar("Cuarto");
        try
        {
            GameObject g = new GameObject("Cuarto secreto");
            g.transform.SetParent(raiz, false);
            Transform t = g.transform;
            if (HayDibujos) m.ArmarDibujada(t);
            else m.oficina = Util.Plano("Oficina (cuarto de monitoreo)", t, Arte.Oficina(), Px(120f, 67.5f), -100);

            // Disfraces parados en las puertas (detrás de las persianas)
            m.enPuertaIzq = Util.Plano("Maniquí en la puerta izquierda", t, Arte.Maniqui().Frente, Px(30f, 69f), -90);
            m.enPuertaDer = Util.Plano("Pepino en la puerta derecha", t, Arte.Pepino().Frente, Px(210f, 69f), -90);
            AjustarEnPuerta(m.enPuertaIzq); AjustarEnPuerta(m.enPuertaDer);
            m.enPuertaIzq.color = m.enPuertaDer.color = new Color(0.55f, 0.55f, 0.6f, 1f);

            // Persianas metálicas
            Sprite pers = HayDibujos ? Dib("Persiana_Cerrada", 46f / 16f) : null;
            m.persianaIzq = Util.Plano("Persiana izquierda", t, pers ?? Arte.Persiana(), Px(30f, 69f), -80);
            m.persianaDer = Util.Plano("Persiana derecha", t, pers ?? Arte.Persiana(), Px(210f, 69f), -80);
            if (pers != null) { Estirar(m.persianaIzq, 48f, 90f); Estirar(m.persianaDer, 48f, 90f); }
            // En el editor se ve la puerta izquierda abierta (con el Maniquí) y la derecha cerrada
            if (Horno.Horneando) m.persianaIzq.enabled = false;

            // Luz de la lámpara
            m.luz = Util.Plano("Luz de la lámpara", t, Arte.Luz(), Px(120f, 100f), -70);
            m.luz.color = new Color(1f, 0.95f, 0.75f, 0.18f);
            m.luz.transform.localScale = new Vector3(6f, 5f, 1f);
        }
        finally { Horno.Terminar(); }
        Actual = m;
        return m;
    }
}
