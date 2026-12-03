using UnityEngine;

// Arte de la interfaz: paneles, lluvia, degradados, papel del cuaderno y viñeta.
public static partial class Arte
{
    // Panel oscuro con borde fino que se estira sin deformarse (9-slice): marco negro, borde de color,
    // una línea interior más tenue y el fondo con una textura sucia muy suave.
    public static Sprite Panel(Color fondo, Color borde)
    {
        string k = "panel3_" + ColorUtility.ToHtmlStringRGBA(fondo) + ColorUtility.ToHtmlStringRGBA(borde);
        Sprite s;
        if (EnCache(k, out s)) return s;
        const int N = 24;
        Lienzo L = new Lienzo(N, N);
        Color negro = new Color(0.01f, 0.008f, 0.012f, Mathf.Max(fondo.a, 0.85f));
        Color interior = Col.Alfa(Col.Mezcla(borde, fondo, 0.6f), Mathf.Max(fondo.a, 0.6f));
        bool claro = fondo.r + fondo.g + fondo.b > 1.6f;   // los paneles claros (el cuaderno) no llevan textura oscura
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                int dx = Mathf.Min(x, N - 1 - x), dy = Mathf.Min(y, N - 1 - y);
                int d = Mathf.Min(dx, dy);
                if (dx + dy < 2) continue;                          // esquina recortada
                Color c;
                if (d == 0) c = negro;
                else if (d <= 2) c = borde;
                else if (d == 3) c = interior;
                else
                {
                    c = fondo;
                    if (!claro) { float v = 0.96f + 0.08f * (y / (float)N); c = new Color(c.r * v, c.g * v, c.b * v, c.a); }
                }
                if (d <= 2 && d >= 1 && dx + dy < 4) c = Col.Oscuro(borde, 0.7f);
                L.P(x, y, c);
            }
        // Brillo en el borde de arriba
        for (int x = 3; x < N - 3; x++) L.P(x, N - 2, Col.Claro(borde, 0.18f));
        return Crear(k, L, PivotCentro, 100f, new Vector4(8, 8, 8, 8));
    }

    // Lluvia: textura que se repite y se desliza en el menú.
    static Texture2D lluvia;
    public static Texture2D TexturaLluvia()
    {
        if (lluvia != null) return lluvia;
        const int N = 128;
        Lienzo L = new Lienzo(N, N);
        System.Random r = new System.Random(19);
        for (int i = 0; i < 70; i++)
        {
            int x = r.Next(N), y = r.Next(N), largo = 5 + r.Next(9);
            float a = 0.12f + 0.25f * (float)r.NextDouble();
            for (int k = 0; k < largo; k++)
            {
                int xx = ((x - k / 3) % N + N) % N, yy = ((y - k) % N + N) % N;
                L.P(xx, yy, new Color(0.75f, 0.82f, 0.95f, a * (1f - k / (float)largo * 0.5f)));
            }
        }
        lluvia = new Texture2D(N, N, TextureFormat.RGBA32, false);
        lluvia.filterMode = FilterMode.Point;
        lluvia.wrapMode = TextureWrapMode.Repeat;
        Color32[] c32 = new Color32[L.px.Length];
        for (int i = 0; i < c32.Length; i++) c32[i] = L.px[i];
        lluvia.SetPixels32(c32);
        lluvia.Apply();
        return lluvia;
    }

    // Degradado vertical (niebla abajo) u horizontal (sombra a la izquierda del menú).
    public static Sprite Degradado(string clave, bool horizontal, Color c, float potencia)
    {
        Sprite s;
        if (EnCache(clave, out s)) return s;
        int n = 64;
        Lienzo L = horizontal ? new Lienzo(n, 4) : new Lienzo(4, n);
        for (int i = 0; i < n; i++)
        {
            float t = 1f - i / (float)(n - 1);
            Color k = Col.Alfa(c, c.a * Mathf.Pow(t, potencia));
            if (horizontal) L.R(i, 0, i, 3, k); else L.R(0, i, 3, i, k);
        }
        Sprite sp = Crear(clave, L, PivotCentro, 100f, Vector4.zero);
        sp.texture.filterMode = FilterMode.Bilinear;
        return sp;
    }

    // Hoja de cuaderno con líneas (se repite).
    public static Sprite PapelCuaderno()
    {
        Sprite s;
        if (EnCache("papel", out s)) return s;
        Lienzo L = new Lienzo(64, 32);
        L.R(0, 0, 63, 31, Col.H("#f3ead2"));
        L.Ruido(0.025f, 41);
        L.R(0, 0, 63, 0, Col.H("#9fb7d9"));
        return Crear("papel", L, PivotCentro, 100f, Vector4.zero);
    }

    // Viñeta: transparente en el centro y oscura en los bordes.
    public static Sprite Vineta(string clave, float radioInterior, float radioExterior)
    {
        Sprite s;
        if (EnCache(clave, out s)) return s;
        int n = 128;
        Lienzo L = new Lienzo(n, n);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float dx = (x + 0.5f) / n - 0.5f, dy = (y + 0.5f) / n - 0.5f;
                float d = Mathf.Sqrt(dx * dx + dy * dy) * 2f;
                float a = Mathf.Clamp01((d - radioInterior) / Mathf.Max(0.001f, radioExterior - radioInterior));
                a = a * a * (3f - 2f * a);
                L.P(x, y, new Color(0, 0, 0, a));
            }
        Sprite sp = Crear(clave, L, PivotCentro, 100f, Vector4.zero);
        sp.texture.filterMode = FilterMode.Bilinear;
        return sp;
    }

    // Gotas de sangre que chorrean desde arriba (pantalla de muerte).
    public static Sprite Chorreado()
    {
        Sprite s;
        if (EnCache("chorreado", out s)) return s;
        Lienzo L = new Lienzo(128, 40);
        System.Random r = new System.Random(77);
        Color c = Col.H("#8a0010"), cO = Col.H("#5c000b");
        L.R(0, 30, 127, 39, c);
        int x = 0;
        while (x < 128)
        {
            int ancho = 2 + r.Next(5), largo = 4 + r.Next(26);
            L.R(x, 30 - largo, x + ancho - 1, 30, c);
            L.Circulo(x + ancho / 2f, 30 - largo + 1, ancho / 2f + 0.6f, c);
            L.R(x, 31, x + ancho - 1, 31, cO);
            x += ancho + 1 + r.Next(6);
        }
        return Crear("chorreado", L, PivotCentro, 100f, Vector4.zero);
    }
}
