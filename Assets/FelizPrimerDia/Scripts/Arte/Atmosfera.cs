using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Atmósfera: penumbra, luces y efectos de terror. No necesita las luces de URP:
// - Una capa de oscuridad cubre el mundo y tiene "huecos" donde hay luz (fluorescentes,
//   la luz alrededor de la protagonista y el flash del celular). La luz se calcula en una
//   textura pequeña de 128 x 72 (mapa de luz) que se estira, por eso se ve suave.
// - La oscuridad cambia con la hora: mañana gris, tarde más oscura y noche casi negra.
// - Algunos fluorescentes parpadean y otros están quemados; en los sustos se va la luz.
// - Encima de todo hay grano de película y, cuando el Pepino persigue, la pantalla se tiñe de rojo.
public class Atmosfera : MonoBehaviour
{
    public static Atmosfera I { get; private set; }

    // Indica si esta escena usa la penumbra (los pisos, las persecuciones y la Bienvenida).
    public static bool ConLuz;

    // Sin URP los sprites no necesitan otro material: se oscurecen con la capa de oscuridad.
    public static Material MatLuz { get { return null; } }

    // Tipos de escena que usan la penumbra.
    public static bool EsTipoConLuz(TipoEscena t)
    {
        return t == TipoEscena.Piso || t == TipoEscena.Persecucion || t == TipoEscena.Bienvenida;
    }

    // Sprites que brillan solos (luces y pantallas) y no se oscurecen.
    public static bool BrillaSolo(Sprite s) { return Brilla(s); }

    static bool Brilla(Sprite s)
    {
        if (s == null) return false;
        string n = s.name;
        return n == "luz" || n.StartsWith("luz_") || n.StartsWith("cono_luz") || n.StartsWith("foco_");
    }

    // Una luz: posición, radio, intensidad y, si es un cono, su ángulo y dirección.
    class Luz
    {
        public Transform sigue;            // si no es null, la luz va pegada a este objeto
        public Vector2 pos, desfase;
        public float radio, intensidad, base_;
        public float angulo = 360f, direccion;  // cono (flash)
        public SpriteRenderer halo;
        public float haloAlfa, semilla, apagadaHasta;
        public bool parpadea, quemada, fluorescente, encendida = true;
    }

    readonly List<Luz> luces = new List<Luz>();
    Juego juego;
    TipoEscena tipo;
    Luz luzJugador, luzFlash, luzPepino;

    // Capa de oscuridad (resolución del mapa de luz)
    const int MW = 128, MH = 72;
    Texture2D mapa;
    Color32[] px;
    SpriteRenderer capa;
    float global = 0.5f;
    Color tinteOscuro = new Color(0.02f, 0.02f, 0.06f);

    // Efectos de pantalla
    RawImage grano;
    Image miedoImg;
    float tFlash, miedo, tSustoPantalla, apagon;
    bool cineAntes;

    // Crea la atmósfera en la escena actual.
    public static Atmosfera Montar(Juego j)
    {
        GameObject go = new GameObject("Atmósfera (penumbra y efectos)");
        go.transform.SetParent(j.Raiz, false);
        Atmosfera a = go.AddComponent<Atmosfera>();
        a.juego = j;
        a.tipo = j.tipoEscena;
        I = a;
        a.EfectosPantalla();
        if (ConLuz) { a.CrearCapa(); BuscarLuces(null); a.LuzJugador(); }
        AplicarCalidad();
        return a;
    }

    void OnDestroy() { if (I == this) I = null; }

    // Gráficos ALTO o BAJO (Opciones): BAJO quita la penumbra y el grano.
    public static void AplicarCalidad()
    {
        if (I == null) return;
        bool alto = Ajustes.Efectos3D;
        if (I.capa != null) I.capa.enabled = alto;
        if (I.grano != null) I.grano.enabled = alto;
    }

    // Capa de oscuridad
    // Crea la imagen de oscuridad sobre el mundo.
    void CrearCapa()
    {
        mapa = new Texture2D(MW, MH, TextureFormat.RGBA32, false);
        mapa.filterMode = FilterMode.Bilinear;
        mapa.wrapMode = TextureWrapMode.Clamp;
        px = new Color32[MW * MH];
        GameObject g = new GameObject("Oscuridad");
        g.transform.SetParent(transform, false);
        capa = g.AddComponent<SpriteRenderer>();
        capa.sprite = Sprite.Create(mapa, new Rect(0, 0, MW, MH), new Vector2(0.5f, 0.5f), 1f, 0, SpriteMeshType.FullRect);
        capa.sprite.name = "mapa_oscuridad";
        Util.AplicarMaterial(capa);
        capa.sortingOrder = 2990;          // encima del mundo, debajo de los nombres (3000+)
        ColorGlobal(true);
        ActualizarMapa();
    }

    // Agrega una luz.
    Luz NuevaLuz(Vector2 pos, float radio, float intensidad)
    {
        Luz l = new Luz();
        l.pos = pos; l.radio = radio; l.intensidad = l.base_ = intensidad;
        luces.Add(l);
        return l;
    }

    // Crea la luz que acompaña a la protagonista.
    void LuzJugador()
    {
        if (juego.jugador != null) Seguir(juego.jugador.transform);
    }

    // Pone una luz donde hay un charco de luz dibujado (fluorescentes y focos de la persecución).
    public static void BuscarLuces(Transform raiz)
    {
        if (I == null || !ConLuz) return;
        SpriteRenderer[] todos = raiz != null ? raiz.GetComponentsInChildren<SpriteRenderer>(true) : FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None);
        foreach (SpriteRenderer sr in todos)
        {
            if (sr == null || sr.sprite == null) continue;
            string n = sr.sprite.name;
            bool cono = n.StartsWith("cono_luz"), foco = n.StartsWith("foco_");
            if (n != "luz" && !n.StartsWith("luz_") && !cono && !foco) continue;
            bool ya = false;
            foreach (Luz x in I.luces) if (x.halo == sr) { ya = true; break; }
            if (ya) continue;
            Vector2 p = sr.transform.position;
            if (I.tipo == TipoEscena.Piso && Vector2.Distance(p, Mapa.Origen(I.juego.piso)) > 60f) continue;   // cinemáticas lejos del mapa
            if (cono) p += new Vector2(0f, -1.6f);
            if (foco) p += new Vector2(0f, -2.5f);
            float esc = Mathf.Max(sr.transform.lossyScale.x, sr.transform.lossyScale.y);
            Luz l = I.NuevaLuz(p, cono ? 5.2f : Mathf.Clamp(esc * 1.9f, 3.2f, 5.6f), cono ? 1.0f : 0.85f);
            l.fluorescente = true;
            l.halo = sr;
            l.haloAlfa = sr.color.a;
            l.semilla = (Mathf.Abs(p.x * 7.13f + p.y * 3.71f) % 97f) + I.luces.Count * 0.37f;
            int h = Mathf.Abs(Mathf.FloorToInt(p.x * 7f + p.y * 13f)) % 11;
            l.quemada = I.tipo == TipoEscena.Piso && h == 3;
            l.parpadea = h == 1 || h == 6 || h == 9;
            if (l.quemada) sr.enabled = false;
        }
    }

    // La luz de la protagonista sigue a este objeto (en las persecuciones, a la protagonista de lado).
    public static void Seguir(Transform t)
    {
        if (I == null || !ConLuz || t == null) return;
        if (I.luzJugador == null) I.luzJugador = I.NuevaLuz(t.position, 4.6f, 0.6f);
        I.luzJugador.sigue = t;
        I.luzJugador.desfase = new Vector2(0f, 0.4f);
        if (I.luzFlash == null)
        {
            I.luzFlash = I.NuevaLuz(t.position, 9f, 0f);
            I.luzFlash.angulo = 70f;
        }
        I.luzFlash.sigue = t;
    }

    // Oscuridad según la hora: mañana fría, tarde gris y noche casi a oscuras.
    void ColorGlobal(bool inmediato)
    {
        float i;
        if (tipo == TipoEscena.Persecucion) i = 0.32f;
        else if (tipo == TipoEscena.Bienvenida) i = 0.28f;
        else
        {
            float h = juego.Hora;
            if (h < juego.HoraPepino) i = 0.42f;
            else if (h < 16f) i = Mathf.Lerp(0.36f, 0.3f, Mathf.InverseLerp(juego.HoraPepino, 16f, h));
            else if (h < 18.5f) i = Mathf.Lerp(0.3f, 0.14f, Mathf.InverseLerp(16f, 18.5f, h));
            else i = 0.12f;
        }
        if (Cine.Activa) i = 1f;          // las cinemáticas se ven con su propia luz
        global = inmediato ? i : Mathf.Lerp(global, i, 1f - Mathf.Exp(-2f * Time.deltaTime));
    }

    // Calcula el mapa de luz: para cada píxel suma la luz de las luces cercanas.
    void ActualizarMapa()
    {
        if (capa == null || juego.camara == null) return;
        Camera cam = juego.camara;
        float alto = cam.orthographicSize * 2f * 1.1f, ancho = alto * cam.aspect;
        Vector3 c = cam.transform.position;
        capa.transform.position = new Vector3(c.x, c.y, 0f);
        capa.transform.localScale = new Vector3(ancho / MW, alto / MH, 1f);

        // Solo cuentan las luces que tocan la vista
        List<Luz> vis = new List<Luz>();
        foreach (Luz l in luces)
        {
            if (!l.encendida || l.intensidad <= 0.01f) continue;
            if (Mathf.Abs(l.pos.x - c.x) > ancho / 2f + l.radio || Mathf.Abs(l.pos.y - c.y) > alto / 2f + l.radio) continue;
            vis.Add(l);
        }
        float x0 = c.x - ancho / 2f, y0 = c.y - alto / 2f, dx = ancho / MW, dy = alto / MH;
        byte r = (byte)(tinteOscuro.r * 255), g = (byte)(tinteOscuro.g * 255), b = (byte)(tinteOscuro.b * 255);
        for (int y = 0; y < MH; y++)
        {
            float wy = y0 + (y + 0.5f) * dy;
            for (int x = 0; x < MW; x++)
            {
                float wx = x0 + (x + 0.5f) * dx;
                float L = global;
                for (int k = 0; k < vis.Count; k++)
                {
                    Luz l = vis[k];
                    float ex = wx - l.pos.x, ey = wy - l.pos.y;
                    float d2 = ex * ex + ey * ey;
                    if (d2 >= l.radio * l.radio) continue;
                    float t = 1f - Mathf.Sqrt(d2) / l.radio;
                    t = t * t * (3f - 2f * t);
                    if (l.angulo < 360f)
                    {
                        float ang = Mathf.Abs(Mathf.DeltaAngle(Mathf.Atan2(ey, ex) * Mathf.Rad2Deg, l.direccion));
                        if (ang > l.angulo / 2f) continue;
                        t *= 1f - ang / (l.angulo / 2f);
                    }
                    L += t * l.intensidad;
                }
                float a = Mathf.Pow(Mathf.Clamp01(1f - L), 0.85f) * 0.95f;
                px[y * MW + x] = new Color32(r, g, b, (byte)(a * 255));
            }
        }
        mapa.SetPixels32(px);
        mapa.Apply(false);
    }

    // Grano de película y tinte de miedo (encima de todo, debajo del HUD)
    void EfectosPantalla()
    {
        if (juego.ui == null) return;
        Transform ui = juego.ui.transform;
        Texture2D ruido = new Texture2D(96, 96, TextureFormat.RGBA32, false);
        ruido.filterMode = FilterMode.Point;
        ruido.wrapMode = TextureWrapMode.Repeat;
        System.Random rnd = new System.Random(3);
        Color32[] c = new Color32[96 * 96];
        for (int i = 0; i < c.Length; i++)
        {
            byte v = (byte)rnd.Next(256);
            c[i] = new Color32(v, v, v, (byte)(rnd.Next(100) < 50 ? 14 : 0));
        }
        ruido.SetPixels32(c);
        ruido.Apply();
        GameObject g = new GameObject("Grano de película", typeof(RectTransform));
        g.transform.SetParent(ui, false);
        g.transform.SetAsFirstSibling();
        grano = g.AddComponent<RawImage>();
        grano.texture = ruido;
        grano.raycastTarget = false;
        RectTransform rt = grano.rectTransform;
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
        grano.uvRect = new Rect(0, 0, 1920f / 288f, 1080f / 288f);

        miedoImg = Util.Imagen(ui, "Miedo (rojo)", Arte.Vineta("vineta_miedo", 0.35f, 1.3f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        miedoImg.color = new Color(0.55f, 0f, 0.02f, 0f);
        miedoImg.raycastTarget = false;
        miedoImg.transform.SetSiblingIndex(1);
    }

    // Eventos: flash, sustos y apagones
    // El flash del celular (X): un cono de luz blanca muy fuerte.
    public static void Flash(Vector2 hacia)
    {
        if (I == null) return;
        I.tFlash = 0.35f;
        if (I.luzFlash != null && hacia.sqrMagnitude > 0.01f) I.luzFlash.direccion = Mathf.Atan2(hacia.y, hacia.x) * Mathf.Rad2Deg;
    }

    // Golpe de miedo (sustos): la pantalla se pone roja un instante.
    public static void Susto(float fuerza)
    {
        if (I == null) return;
        I.tSustoPantalla = Mathf.Max(I.tSustoPantalla, 0.6f * fuerza);
    }

    // Apagón: todos los fluorescentes se apagan unos instantes.
    public static void Apagon(float segundos)
    {
        if (I == null) return;
        I.apagon = Time.time + segundos;
    }

    // Cada cuadro: parpadeo de fluorescentes, luz de la protagonista, flash, brillo del Pepino y miedo.
    void Update()
    {
        if (juego == null) return;
        float dt = Time.deltaTime, t = Time.time;
        bool cine = Cine.Activa;
        ColorGlobal(cine != cineAntes);
        cineAntes = cine;

        // Fluorescentes que parpadean o están quemados
        bool tarde = juego.Hora >= juego.HoraPepino;
        foreach (Luz l in luces)
        {
            if (l.sigue != null) l.pos = (Vector2)l.sigue.position + l.desfase;
            if (!l.fluorescente) continue;
            if (l.quemada) { l.encendida = false; continue; }
            float k;
            bool parpadea = l.parpadea || (tarde && Pepino.Cazando > 0);
            if (t < apagon) k = Mathf.PerlinNoise(t * 30f, l.semilla) > 0.85f ? 0.6f : 0.02f;
            else if (parpadea)
            {
                if (t < l.apagadaHasta) k = 0.05f;
                else
                {
                    if (Mathf.PerlinNoise(l.semilla, t * 3.1f) > 0.78f) l.apagadaHasta = t + Random.Range(0.04f, tarde ? 0.5f : 0.18f);
                    k = 0.82f + 0.18f * Mathf.PerlinNoise(t * 17f, l.semilla);
                }
            }
            else k = 0.96f + 0.04f * Mathf.Sin(t * 50f + l.semilla);
            l.intensidad = l.base_ * k;
            if (l.halo != null) { Color c = l.halo.color; c.a = l.haloAlfa * k; l.halo.color = c; }
        }

        // Luz de la protagonista (más chica si está escondida) y flash
        if (luzJugador != null)
            luzJugador.intensidad = Mathf.Lerp(luzJugador.intensidad, juego.jugador != null && juego.jugador.Escondido ? 0.15f : 0.6f, 1f - Mathf.Exp(-4f * dt));
        if (luzFlash != null)
        {
            tFlash = Mathf.Max(0f, tFlash - dt);
            luzFlash.intensidad = tFlash > 0f ? 2.2f * (tFlash / 0.35f) : 0f;
        }

        // Brillo rojo alrededor del Pepino
        if (ConLuz && luzPepino == null && Pepino.Todos.Count > 0 && Pepino.Todos[0] != null)
        {
            luzPepino = NuevaLuz(Pepino.Todos[0].transform.position, 1.8f, 0.25f);
            luzPepino.sigue = Pepino.Todos[0].transform;
            luzPepino.desfase = new Vector2(0f, 0.6f);
        }

        // Miedo: si el Pepino está cerca o persiguiendo, la pantalla se tiñe de rojo
        float objetivo = 0f;
        if (Pepino.Cazando > 0) objetivo = 1f;
        else if (juego.jugador != null)
            foreach (Pepino p in Pepino.Todos)
            {
                if (p == null || !p.gameObject.activeInHierarchy) continue;
                float d = Vector2.Distance(p.transform.position, juego.jugador.Posicion);
                objetivo = Mathf.Max(objetivo, Mathf.InverseLerp(9f, 3f, d) * 0.7f);
            }
        miedo = Mathf.MoveTowards(miedo, objetivo, dt * 1.5f);
        tSustoPantalla = Mathf.Max(0f, tSustoPantalla - dt);
        if (miedoImg != null)
        {
            float pulso = miedo * (0.5f + 0.5f * Mathf.Sin(t * 7.5f));
            miedoImg.color = new Color(0.55f, 0f, 0.02f, Mathf.Clamp01(miedo * 0.45f + pulso * 0.15f + tSustoPantalla * 0.8f));
        }
        if (grano != null && grano.enabled)
        {
            Rect u = grano.uvRect;
            u.x = Random.value; u.y = Random.value;
            grano.uvRect = u;
        }
    }

    // Actualiza el mapa de luz después de que todo se movió.
    void LateUpdate()
    {
        if (capa == null || !capa.enabled) return;
        ActualizarMapa();      // 128x72 puntos: liviano incluso en el celular
    }
}
