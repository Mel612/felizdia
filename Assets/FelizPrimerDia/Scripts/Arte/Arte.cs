using System.Collections.Generic;
using UnityEngine;

// =====================================================================
//  ARTE: todo el pixel art del juego se genera por código (16 píxeles = 1 metro).
//  Está dividido en: Arte.cs (base), ArtePersonajes.cs, ArteMundo.cs, ArteUI.cs.
//  Si más adelante tienes sprites dibujados a mano, solo reemplaza lo que devuelven
//  estas funciones.
// =====================================================================
public static partial class Arte
{
    public const float PPU = 16f;

    static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

    public static readonly Vector2 PivotCentro = new Vector2(0.5f, 0.5f);
    public static readonly Vector2 PivotPies = new Vector2(0.5f, 0f);

    // Convierte un lienzo en Sprite (con caché para no repetir texturas cada día del loop).
    public static Sprite Crear(string clave, Lienzo L, Vector2 pivot)
    {
        return Crear(clave, L, pivot, PPU, Vector4.zero);
    }

    public static Sprite Crear(string clave, Lienzo L, Vector2 pivot, float ppu, Vector4 borde)
    {
        Sprite s;
        if (clave != null && cache.TryGetValue(clave, out s) && s != null) return s;
        // ¿Hay un dibujo PNG para este sprite? (ver ArtePng.cs)
        s = ArtePng.Reemplazo(clave, L.w / ppu, L.h / ppu, pivot);
        if (s != null) { cache[clave] = s; return s; }
        Texture2D t = new Texture2D(L.w, L.h, TextureFormat.RGBA32, false);
        t.filterMode = FilterMode.Point;
        t.wrapMode = TextureWrapMode.Clamp;
        Color32[] c32 = new Color32[L.px.Length];
        for (int i = 0; i < c32.Length; i++) c32[i] = L.px[i];
        t.SetPixels32(c32);
        t.Apply();
        s = Sprite.Create(t, new Rect(0, 0, L.w, L.h), pivot, ppu, 0, SpriteMeshType.FullRect, borde);
        s.name = clave ?? "sprite";
        if (clave != null) cache[clave] = s;
        return s;
    }

    // Pisos y paredes dibujados (Resources/Suelos). Cada textura mide 3 m en el mundo.
    public const float TamSuelo = 3f;

    static string SueloPng(TipoSuelo t, Color c)
    {
        switch (t)
        {
            case TipoSuelo.Ceramica: return c.r + c.g + c.b > 2.2f && c.r > c.b + 0.05f ? "CeramicaBeige" : "Ceramica";
            case TipoSuelo.Piedra: return "Pavimento";
            case TipoSuelo.Pasto: return "Pasto";
            case TipoSuelo.Terracota: return "Terracota";
            case TipoSuelo.Alfombra: return c.r > c.g * 1.4f ? "AlfombraVino" : "AlfombraVerde";
            case TipoSuelo.Madera: return "Madera";
            case TipoSuelo.Clinico: return "Clinico";
            case TipoSuelo.Tecnico: return "Tecnico";
            case TipoSuelo.Estudio: return "Estudio";
            case TipoSuelo.Azulejo: return "Azulejo";
        }
        return null;     // la calle sigue dibujada por código (la textura tiene las líneas en vertical)
    }

    // Piso por nombre de archivo (o null si no está)
    public static Sprite SueloDibujado(string nombre) { return SueloDibujado(nombre, PivotCentro); }

    public static Sprite SueloDibujado(string nombre, Vector2 pivote)
    {
        if (nombre == null) return null;
        string k = "suelopng_" + nombre + pivote.y;
        Sprite s;
        if (EnCache(k, out s)) return s;
        s = ArtePng.Mosaico(nombre, TamSuelo, pivote);
        if (s != null) cache[k] = s;
        return s;
    }

    // Pared por color de pintura: se elige la más parecida (beige, gris, lavanda, turquesa, madera)
    public static Sprite ParedDibujada(Color pintura, float alto, bool lateral)
    {
        float h, sat, v;
        Color.RGBToHSV(pintura, out h, out sat, out v);
        string n;
        if (sat < 0.12f) n = v > 0.62f ? "Beige" : "Gris";
        else if (h > 0.70f && h < 0.95f) n = "Lavanda";
        else if (h > 0.38f && h < 0.62f) n = "Turquesa";
        else if (h < 0.12f && v < 0.5f) n = "Madera";
        else n = "Beige";
        string archivo = "Pared" + n;
        string k = "paredpng_" + archivo + alto + lateral;
        Sprite s;
        if (EnCache(k, out s)) return s;
        s = ArtePng.Mosaico(archivo, alto, lateral ? new Vector2(0.5f, 0f) : PivotCentro);
        if (s != null) cache[k] = s;
        return s;
    }

    public static bool EnCache(string clave, out Sprite s)
    {
        return cache.TryGetValue(clave, out s) && s != null;
    }

    static int Semilla(string s)
    {
        int h = 17;
        foreach (char ch in s) h = h * 31 + ch;
        return h;
    }
}
