using UnityEngine;
using UnityEngine.UI;

// Funciones de ayuda que usa todo el juego para crear por código sprites en el mundo,
// textos, colisiones y elementos de la interfaz.
public static class Util
{
    static Sprite cuadrado;
    static Material matSprite;
    static Font fuente;

    // Capa 2 de Unity ("Ignore Raycast"). Ahí van los personajes y las zonas, para que la
    // línea de visión del Pepino los atraviese y solo choque con paredes y muebles.
    public const int CapaSinVision = 2;

    // Fuentes del juego: Pixelify Sans para el texto y Bebas Neue para los títulos.
    // Se cargan desde Resources/Fuentes; si faltan, se usa la fuente de Unity.
    public static Font Fuente
    {
        get
        {
            if (fuente == null) fuente = Resources.Load<Font>("Fuentes/PixelifySans");
            if (fuente == null) fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            return fuente;
        }
    }

    static Font fuenteTitulo;
    public static Font FuenteTitulo
    {
        get
        {
            if (fuenteTitulo == null) fuenteTitulo = Resources.Load<Font>("Fuentes/BebasNeue");
            if (fuenteTitulo == null) fuenteTitulo = Fuente;
            return fuenteTitulo;
        }
    }

    // Colores de la interfaz (negro, rojo sangre y color hueso).
    public static class Tema
    {
        public static readonly Color Fondo = new Color(0.035f, 0.028f, 0.04f, 0.94f);
        public static readonly Color Borde = Col.H("#7a1b22");
        public static readonly Color Rojo = Col.H("#d62839");
        public static readonly Color Hueso = Col.H("#e9e2d3");
        public static readonly Color Gris = Col.H("#8b8290");
        public const string RojoHex = "#e0313f", HuesoHex = "#e9e2d3", GrisHex = "#8b8290", OroHex = "#d9b45a";

        // Cambia los bordes amarillos antiguos por rojo oscuro, para mantener el mismo estilo.
        public static Color BordeDe(Color c)
        {
            if (Mathf.Abs(c.r - 1f) < 0.02f && Mathf.Abs(c.g - 0.82f) < 0.03f && Mathf.Abs(c.b - 0.4f) < 0.03f) return Borde;   // #ffd166
            if (Mathf.Abs(c.r - 0.9f) < 0.02f && Mathf.Abs(c.g - 0.22f) < 0.03f && Mathf.Abs(c.b - 0.27f) < 0.03f) return Col.H("#a3202b");   // #e63946
            return c;
        }
    }

    // Aplica la fuente de títulos a un texto.
    public static Text Titulo(Text t)
    {
        t.font = FuenteTitulo;
        t.fontStyle = FontStyle.Normal;
        return t;
    }

    // Sprite blanco de 4 x 4 píxeles. Se estira y se colorea para dibujar rectángulos.
    public static Sprite Cuadrado
    {
        get
        {
            if (cuadrado == null)
            {
                Texture2D t = new Texture2D(4, 4);
                Color32[] px = new Color32[16];
                for (int i = 0; i < 16; i++) px[i] = new Color32(255, 255, 255, 255);
                t.SetPixels32(px);
                t.filterMode = FilterMode.Point;
                t.Apply();
                cuadrado = Sprite.Create(t, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f, 0, SpriteMeshType.FullRect);
                cuadrado.name = "cuadrado";
            }
            return cuadrado;
        }
    }

    // Material que no depende de las luces de URP, para que los sprites siempre se vean.
    public static Material MatSprite
    {
        get
        {
            if (matSprite == null)
            {
                Shader sh = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
                if (sh == null) sh = Shader.Find("Sprites/Default");
                if (sh != null) matSprite = new Material(sh);
            }
            return matSprite;
        }
    }

    // Asigna el material adecuado a un sprite.
    public static void AplicarMaterial(SpriteRenderer sr)
    {
        // En los pisos con iluminación se usa el material de Atmosfera; en el resto, el material sin luces.
        if (Atmosfera.ConLuz && !Horno.Horneando && !Atmosfera.BrillaSolo(sr.sprite) && Atmosfera.MatLuz != null) { sr.sharedMaterial = Atmosfera.MatLuz; return; }
        if (MatSprite != null) sr.sharedMaterial = MatSprite;
    }

    // Convierte un color escrito en hexadecimal (#rrggbb) a Color.
    public static Color Hex(string hex) { return Col.H(hex); }

    // Rectángulo de color en el mundo (1 unidad = 1 metro aproximadamente).
    public static SpriteRenderer Rect(string nombre, Transform padre, Vector2 centro, Vector2 tam, Color c, int orden)
    {
        string id;
        SpriteRenderer ya = Horno.Reusar<SpriteRenderer>(out id);
        if (ya != null) return ya;
        GameObject go = new GameObject(nombre);
        Horno.Marcar(go, id);
        go.transform.SetParent(padre, false);
        go.transform.position = new Vector3(centro.x, centro.y, 0f);
        go.transform.localScale = new Vector3(tam.x, tam.y, 1f);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Cuadrado;
        sr.color = c;
        sr.sortingOrder = orden;
        AplicarMaterial(sr);
        return sr;
    }

    // Rectángulo que además bloquea el paso (tiene collider).
    public static GameObject Muro(Transform padre, Vector2 centro, Vector2 tam, Color c)
    {
        SpriteRenderer sr = Rect("Muro", padre, centro, tam, c, 0);
        Colision(sr.gameObject);
        return sr.gameObject;
    }

    // Devuelve el BoxCollider2D del objeto y lo crea si no tiene, para no duplicarlo en objetos de la escena.
    public static BoxCollider2D Colision(GameObject go)
    {
        BoxCollider2D bc = go.GetComponent<BoxCollider2D>();
        if (bc == null) bc = go.AddComponent<BoxCollider2D>();
        return bc;
    }

    // Texto en el mundo (carteles y nombres sobre los personajes). Se dibuja encima del resto.
    public static TextMesh Texto(string texto, Transform padre, Vector2 pos, float tam, Color c, int orden)
    {
        string id;
        TextMesh ya = Horno.Reusar<TextMesh>(out id);
        if (ya != null) return ya;
        GameObject go = new GameObject("Texto: " + (texto.Length > 24 ? texto.Substring(0, 24) : texto));
        Horno.Marcar(go, id);
        go.transform.SetParent(padre, false);
        go.transform.position = new Vector3(pos.x, pos.y, 0f);
        TextMesh tm = go.AddComponent<TextMesh>();
        tm.text = texto;
        tm.font = Fuente;
        tm.fontSize = 96;   // tamaño grande y luego escalado, para que las letras se vean nítidas
        tm.characterSize = 0.03f * tam;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.color = c;
        MeshRenderer mr = go.GetComponent<MeshRenderer>();
        if (Fuente != null) mr.sharedMaterial = Fuente.material;
        mr.sortingOrder = 3000 + orden;
        return tm;
    }

    // Texto pegado a una pared o placa: respeta el orden de dibujo de la pared y se oscurece con ella.
    public static TextMesh TextoEnPared(string texto, Transform padre, Vector2 pos, float tam, Color c, int ordenAbsoluto)
    {
        TextMesh tm = Texto(texto, padre, pos, tam, c, 0);
        if (tm != null) tm.GetComponent<MeshRenderer>().sortingOrder = ordenAbsoluto;
        return tm;
    }

    // Pixel art (los dibujos están en la carpeta Arte)
    // Atajos para obtener el sprite de un personaje o del Pepino.
    public static Sprite SpritePersonaje(Color ropa, Color piel, Color pelo, Color pantalon)
    {
        Apariencia a = new Apariencia();
        a.ropa = ropa; a.piel = piel; a.pelo = pelo; a.pantalon = pantalon;
        a.zapatos = Hex("#2b2230"); a.acc = UnityEngine.Color.white;
        return Arte.Personaje(a).Frente;
    }

    public static Sprite SpritePepino() { return Arte.Pepino().Frente; }

    // Coloca un objeto con sprite en el mundo, ordenado por profundidad. Si "colision" no es cero,
    // agrega un collider de ese tamaño solo en la base, para poder pasar por detrás de los muebles altos.
    public static SpriteRenderer Objeto(string nombre, Transform padre, Sprite sprite, Vector2 pos, Vector2 colision)
    {
        string id;
        SpriteRenderer ya = Horno.Reusar<SpriteRenderer>(out id);
        if (ya != null) return ya;
        GameObject go = new GameObject(nombre);
        Horno.Marcar(go, id);
        go.transform.SetParent(padre, false);
        go.transform.position = new Vector3(pos.x, pos.y, 0f);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        AplicarMaterial(sr);
        sr.sortingOrder = OrdenPorY.Orden(pos.y);
        go.AddComponent<OrdenPorY>();
        if (colision.x > 0f && colision.y > 0f)
        {
            BoxCollider2D bc = go.AddComponent<BoxCollider2D>();
            bc.size = colision;
            bc.offset = new Vector2(0f, colision.y / 2f);
        }
        return sr;
    }

    public static SpriteRenderer Objeto(string nombre, Transform padre, Sprite sprite, Vector2 pos)
    {
        return Objeto(nombre, padre, sprite, pos, Vector2.zero);
    }

    // Sprite plano pegado al suelo o a la pared. No se ordena por profundidad.
    public static SpriteRenderer Plano(string nombre, Transform padre, Sprite sprite, Vector2 centro, int orden)
    {
        string id;
        SpriteRenderer ya = Horno.Reusar<SpriteRenderer>(out id);
        if (ya != null) return ya;
        GameObject go = new GameObject(nombre);
        Horno.Marcar(go, id);
        go.transform.SetParent(padre, false);
        go.transform.position = new Vector3(centro.x, centro.y, 0f);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = orden;
        AplicarMaterial(sr);
        return sr;
    }

    // Superficie con una textura repetida (modo Tiled): suelos, paredes y cortinas.
    public static SpriteRenderer Mosaico(string nombre, Transform padre, Sprite sprite, Vector2 centro, Vector2 tam, int orden)
    {
        string id;
        SpriteRenderer ya = Horno.Reusar<SpriteRenderer>(out id);
        if (ya != null) return ya;
        Horno.Suspender();
        SpriteRenderer sr = Plano(nombre, padre, sprite, centro, orden);
        Horno.Reanudar();
        Horno.Marcar(sr.gameObject, id);
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = tam;
        return sr;
    }

    // Agrega a un personaje la animación, la sombra y el orden por profundidad.
    public static AnimadorPersonaje Animar(GameObject go, SpriteRenderer sr, SpritesPersonaje sprites)
    {
        Horno.Suspender();
        AnimadorPersonaje an = go.AddComponent<AnimadorPersonaje>();
        an.Iniciar(sprites, sr);
        OrdenPorY o = go.AddComponent<OrdenPorY>();
        o.dinamico = true;
        SpriteRenderer sombra = Plano("Sombra", go.transform, Arte.Sombra(), (Vector2)go.transform.position + new Vector2(0f, -0.72f), -900);
        sombra.color = UnityEngine.Color.white;
        Horno.Reanudar();
        return an;
    }

    // Interfaz por código
    // Panel de color con anclas y márgenes.
    public static RectTransform Panel(Transform padre, string nombre, Color c, Vector2 anclaMin, Vector2 anclaMax, Vector2 offMin, Vector2 offMax)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anclaMin;
        rt.anchorMax = anclaMax;
        rt.offsetMin = offMin;
        rt.offsetMax = offMax;
        Image img = go.AddComponent<Image>();
        img.color = c;
        img.raycastTarget = false;
        return rt;
    }

    // Panel con borde pixelado que se estira sin deformarse (9-slice).
    public static RectTransform PanelArte(Transform padre, string nombre, Color fondo, Color borde, Vector2 anclaMin, Vector2 anclaMax, Vector2 offMin, Vector2 offMax)
    {
        RectTransform rt = Panel(padre, nombre, UnityEngine.Color.white, anclaMin, anclaMax, offMin, offMax);
        Image img = rt.GetComponent<Image>();
        img.sprite = Arte.Panel(fondo, Tema.BordeDe(borde));
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = 0.3f;
        return rt;
    }

    // Panel con borde pixelado, centrado y de tamaño fijo.
    public static RectTransform PanelArteCentro(Transform padre, string nombre, Color fondo, Color borde, Vector2 pos, Vector2 tam)
    {
        RectTransform rt = PanelArte(padre, nombre, fondo, borde, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        rt.sizeDelta = tam;
        rt.anchoredPosition = pos;
        return rt;
    }

    // Imagen de la interfaz con anclas y márgenes.
    public static Image Imagen(Transform padre, string nombre, Sprite sprite, Vector2 anclaMin, Vector2 anclaMax, Vector2 offMin, Vector2 offMax)
    {
        RectTransform rt = Panel(padre, nombre, UnityEngine.Color.white, anclaMin, anclaMax, offMin, offMax);
        Image img = rt.GetComponent<Image>();
        img.sprite = sprite;
        return img;
    }

    // Panel de color centrado y de tamaño fijo.
    public static RectTransform PanelCentro(Transform padre, string nombre, Color c, Vector2 pos, Vector2 tam)
    {
        RectTransform rt = Panel(padre, nombre, c, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        rt.sizeDelta = tam;
        rt.anchoredPosition = pos;
        return rt;
    }

    // Texto de la interfaz con la fuente del juego.
    public static Text TextoUI(Transform padre, string texto, int tam, Color c, TextAnchor alineacion,
                               Vector2 anclaMin, Vector2 anclaMax, Vector2 offMin, Vector2 offMax)
    {
        GameObject go = new GameObject("Texto");
        go.transform.SetParent(padre, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anclaMin;
        rt.anchorMax = anclaMax;
        rt.offsetMin = offMin;
        rt.offsetMax = offMax;
        Text t = go.AddComponent<Text>();
        t.font = Fuente;
        t.text = texto;
        t.fontSize = tam;
        t.color = c;
        t.alignment = alineacion;
        t.supportRichText = true;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        return t;
    }

    // Texto que ocupa todo su contenedor, con un margen.
    public static Text TextoRelleno(Transform padre, string texto, int tam, Color c, TextAnchor alineacion, float margen)
    {
        return TextoUI(padre, texto, tam, c, alineacion, Vector2.zero, Vector2.one,
                       new Vector2(margen, margen), new Vector2(-margen, -margen));
    }

    // Pinta un texto de un color usando etiquetas de texto enriquecido.
    public static string Pintar(string texto, string hex)
    {
        return "<color=" + hex + ">" + texto + "</color>";
    }
}
