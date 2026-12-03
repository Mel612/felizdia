using System.Collections.Generic;
using UnityEngine;

// Arte generado por código. El pixel art se dibuja con la clase Lienzo y se convierte en sprite,
// con 16 píxeles por metro. Si existe un dibujo PNG con el mismo nombre (ver ArtePng.cs),
// se usa ese dibujo en lugar del generado.
// Está dividido en: Arte.cs (base), ArtePersonajes.cs, ArteMundo.cs, ArteUI.cs y otros archivos Arte*.
public static partial class Arte
{
    // Píxeles por unidad del mundo (16 píxeles = 1 metro).
    public const float PPU = 16f;

    // Sprites ya creados, por nombre, para no generarlos otra vez.
    static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

    // Pivote en el centro o en los pies (abajo al centro).
    public static readonly Vector2 PivotCentro = new Vector2(0.5f, 0.5f);
    public static readonly Vector2 PivotPies = new Vector2(0.5f, 0f);

    // Convierte un lienzo en sprite y lo guarda en caché, para no crear texturas nuevas en cada bucle.
    public static Sprite Crear(string clave, Lienzo L, Vector2 pivot)
    {
        return Crear(clave, L, pivot, PPU, Vector4.zero);
    }

    public static Sprite Crear(string clave, Lienzo L, Vector2 pivot, float ppu, Vector4 borde)
    {
        Sprite s;
        if (clave != null && cache.TryGetValue(clave, out s) && s != null) return s;
        // Si hay un dibujo PNG para este sprite, se usa ese (ver ArtePng.cs)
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

    // Nombre del PNG de piso que corresponde a un tipo y color de suelo.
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
        return null;   // la calle sigue dibujada por código
    }

    // Piso dibujado por nombre de archivo, o null si no existe.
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

    // Pared dibujada según el color de pintura: se elige la más parecida (beige, gris, lavanda, turquesa o madera).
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

    // Busca un sprite en la caché.
    public static bool EnCache(string clave, out Sprite s)
    {
        return cache.TryGetValue(clave, out s) && s != null;
    }

    // Número fijo a partir de un texto, para que el "azar" de cada dibujo sea siempre igual.
    static int Semilla(string s)
    {
        int h = 17;
        foreach (char ch in s) h = h * 31 + ch;
        return h;
    }
}
