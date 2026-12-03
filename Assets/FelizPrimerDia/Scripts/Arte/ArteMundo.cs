using UnityEngine;

// Tipos de piso que se pueden generar por código.
public enum TipoSuelo { Ceramica, Piedra, Pasto, Terracota, Alfombra, Madera, Clinico, Tecnico, Estudio, Azulejo, Calle }

// Arte del mundo generado por código: pisos, paredes, sombras, luces, muebles, afiches,
// detalles del suelo y la sangre.
public static partial class Arte
{
    // Suelos: texturas que se repiten
    public static Sprite Suelo(TipoSuelo tipo, Color c)
    {
        Sprite d = SueloDibujado(SueloPng(tipo, c));
        if (d != null) return d;
        string k = "suelo_" + tipo + ColorUtility.ToHtmlStringRGB(c);
        Sprite s;
        if (EnCache(k, out s)) return s;
        return Crear(k, DibujarSuelo(tipo, c), PivotCentro);
    }

    // Los suelos miden 64 x 64 px (4 x 4 m) para que no se note la repetición.
    // Todos tienen desgaste: manchas de suciedad, rayones y polvo en las juntas.
    public static Lienzo DibujarSuelo(TipoSuelo tipo, Color c)
    {
        const int N = 64;
        Lienzo L = new Lienzo(N, N);
        int sem = Semilla(tipo.ToString());
        System.Random r = new System.Random(sem);
        c = Col.Gastado(c, 0.22f);
        Color junta;
        switch (tipo)
        {
            case TipoSuelo.Ceramica:
                junta = Col.Oscuro(c, 0.62f);
                for (int y = 0; y < N; y++)
                    for (int x = 0; x < N; x++)
                    {
                        int tx = x / 16, ty = y / 16, lx = x % 16, ly = y % 16;
                        // cada baldosa con un tono distinto (algunas más viejas)
                        float var = 0.9f + 0.12f * Lienzo.RuidoSuave(tx * 16 + 8, ty * 16 + 8, 4, N, sem + 3);
                        Color p = Col.Oscuro(c, var);
                        if (lx == 0 || ly == 0) p = junta;
                        else if (lx == 1 || ly == 15) p = Col.Claro(p, 0.07f);
                        else if (lx == 15 || ly == 1) p = Col.Oscuro(p, 0.93f);
                        L.P(x, y, p);
                    }
                // una baldosa rajada
                Grieta(L, 21, 37, 6, Col.Alfa(junta, 0.55f), r);
                break;

            case TipoSuelo.Piedra:
                junta = Col.Oscuro(c, 0.7f);
                for (int y = 0; y < N; y++)
                    for (int x = 0; x < N; x++)
                    {
                        int fila = y / 16;
                        int xx = (x + fila * 8) % N;
                        float var = 0.9f + 0.14f * Lienzo.RuidoSuave((xx / 16) * 16 + 8, fila * 16 + 8, 4, N, sem);
                        Color p = (xx % 16 == 0 || y % 16 == 0) ? junta : Col.Oscuro(c, var);
                        L.P(x, y, p);
                    }
                for (int i = 0; i < 60; i++) L.Multiplicar(r.Next(N), r.Next(N), 0.86f);
                break;

            case TipoSuelo.Pasto:
                for (int y = 0; y < N; y++)
                    for (int x = 0; x < N; x++)
                    {
                        float m = Lienzo.Manchas(x, y, N, sem);
                        Color p = Col.Mezcla(Col.Oscuro(c, 0.72f), Col.Claro(c, 0.08f), m);
                        if (m < 0.3f) p = Col.Mezcla(p, Col.H("#5b4a36"), 0.45f);      // tierra pisada
                        L.P(x, y, p);
                    }
                for (int i = 0; i < 220; i++)
                {
                    int x = r.Next(N), y = r.Next(N - 1);
                    Color b = r.Next(2) == 0 ? Col.Oscuro(c, 0.62f) : Col.Claro(c, 0.12f);
                    L.P(x, y, b); L.P(x, y + 1, b);
                }
                for (int i = 0; i < 5; i++) L.P(r.Next(N), r.Next(N), Col.H("#d8cfa0"));
                break;

            case TipoSuelo.Terracota:
                junta = Col.Claro(Col.Gastado(c, 0.5f), 0.12f);
                for (int y = 0; y < N; y++)
                    for (int x = 0; x < N; x++)
                    {
                        bool alterna = ((x / 16) + (y / 16)) % 2 == 0;
                        Color p = alterna ? c : Col.Oscuro(c, 0.88f);
                        if (x % 16 == 0 || y % 16 == 0) p = junta;
                        L.P(x, y, p);
                    }
                break;

            case TipoSuelo.Alfombra:
                for (int y = 0; y < N; y++)
                    for (int x = 0; x < N; x++)
                    {
                        float m = Lienzo.RuidoSuave(x, y, 16, N, sem);
                        L.P(x, y, Col.Oscuro(c, 0.9f + 0.12f * m));
                    }
                for (int y = 4; y < N; y += 8)
                    for (int x = 4; x < N; x += 8)
                    {
                        Color d = Col.Claro(c, 0.08f);
                        L.P(x, y, d); L.P(x - 1, y, d); L.P(x + 1, y, d); L.P(x, y - 1, d); L.P(x, y + 1, d);
                    }
                break;

            case TipoSuelo.Madera:
                for (int y = 0; y < N; y++)
                {
                    int tabla = y / 4;
                    float var = 0.84f + (tabla * 37 % 10) / 55f;
                    for (int x = 0; x < N; x++)
                    {
                        float veta = Lienzo.RuidoSuave(x * 0.25f, y * 4f, 8, N, sem + tabla) * 0.1f;
                        Color p = Col.Oscuro(c, var - veta);
                        if (y % 4 == 0) p = Col.Oscuro(c, 0.58f);
                        if ((x + tabla * 23) % 32 == 0) p = Col.Oscuro(c, 0.55f);
                        L.P(x, y, p);
                    }
                }
                for (int i = 0; i < 18; i++) { int x = r.Next(N), y = r.Next(N); if (y % 4 != 0) L.P(x, y, Col.Oscuro(c, 0.5f)); }   // nudos
                break;

            case TipoSuelo.Clinico:
                junta = Col.Oscuro(c, 0.8f);
                for (int y = 0; y < N; y++)
                    for (int x = 0; x < N; x++)
                    {
                        float var = 0.94f + 0.08f * Lienzo.RuidoSuave((x / 8) * 8, (y / 8) * 8, 8, N, sem);
                        L.P(x, y, (x % 8 == 0 || y % 8 == 0) ? junta : Col.Oscuro(c, var));
                    }
                break;

            case TipoSuelo.Tecnico:
                for (int y = 0; y < N; y++)
                    for (int x = 0; x < N; x++)
                    {
                        Color p = c;
                        int lx = x % 16, ly = y % 16;
                        if (lx == 0 || ly == 0) p = Col.Oscuro(c, 0.55f);
                        else if (lx == 15 || ly == 15) p = Col.Oscuro(c, 0.8f);
                        else if (lx == 1 || ly == 14) p = Col.Claro(c, 0.08f);
                        else if (lx % 4 == 2 && ly % 4 == 2 && lx > 1 && ly > 1 && lx < 14 && ly < 14) p = Col.Oscuro(c, 0.7f);
                        L.P(x, y, p);
                    }
                break;

            case TipoSuelo.Estudio:
                for (int y = 0; y < N; y++)
                    for (int x = 0; x < N; x++) L.P(x, y, Col.Oscuro(c, 0.88f + 0.14f * Lienzo.RuidoSuave(x, y, 16, N, sem)));
                break;

            case TipoSuelo.Azulejo:
                junta = Col.Claro(c, 0.35f);
                for (int y = 0; y < N; y++)
                    for (int x = 0; x < N; x++)
                    {
                        float var = 0.92f + 0.1f * Lienzo.RuidoSuave((x / 8) * 8, (y / 8) * 8, 8, N, sem);
                        L.P(x, y, (x % 8 == 0 || y % 8 == 0) ? Col.Oscuro(junta, 0.85f) : Col.Oscuro(c, var));
                    }
                break;

            case TipoSuelo.Calle:
                for (int y = 0; y < N; y++)
                    for (int x = 0; x < N; x++) L.P(x, y, Col.Oscuro(c, 0.86f + 0.16f * Lienzo.Manchas(x, y, N, sem)));
                for (int i = 0; i < 120; i++) L.Multiplicar(r.Next(N), r.Next(N), r.Next(2) == 0 ? 0.8f : 1.15f);
                Grieta(L, 30, 20, 12, Col.Alfa(Col.Oscuro(c, 0.55f), 0.7f), r);
                break;
        }
        Desgaste(L, sem, tipo == TipoSuelo.Pasto ? 0.3f : tipo == TipoSuelo.Alfombra ? 0.6f : 1f, r);
        return L;
    }

    // Suciedad general: manchas grandes y suaves, polvo y rayones.
    static void Desgaste(Lienzo L, int sem, float fuerza, System.Random r)
    {
        int N = L.w;
        for (int y = 0; y < L.h; y++)
            for (int x = 0; x < N; x++)
            {
                float m = Lienzo.Manchas(x, y, N, sem + 101);
                float sucio = Mathf.Clamp01((m - 0.45f) * 2.2f);
                L.Multiplicar(x, y, 1f - 0.22f * sucio * fuerza);
                if (sucio > 0.55f) L.Tenir(x, y, new Color(0.25f, 0.22f, 0.16f), 0.12f * fuerza);
            }
        // Rayones de zapatos
        for (int i = 0; i < (int)(7 * fuerza); i++)
        {
            int x = r.Next(N), y = r.Next(L.h), largo = 3 + r.Next(6);
            for (int k = 0; k < largo; k++) L.Multiplicar((x + k) % N, y, 0.84f);
        }
        // Motas de polvo
        for (int i = 0; i < (int)(40 * fuerza); i++) L.Multiplicar(r.Next(N), r.Next(L.h), r.Next(3) == 0 ? 1.08f : 0.9f);
    }

    // Grieta en el piso.
    static void Grieta(Lienzo L, int x, int y, int largo, Color c, System.Random r)
    {
        for (int i = 0; i < largo; i++)
        {
            L.P(x, y, c);
            x += r.Next(3) - 1 == 0 ? 1 : 1;
            y += r.Next(3) - 1;
            if (r.Next(5) == 0) L.P(x, y + 1, Col.Alfa(c, 0.5f));
        }
    }

    // Paredes (vista 3/4: se ve el frente de las paredes horizontales)
    // Pared vista de frente (64 x 20 px = 4 x 1,25 m): pintura de dos tonos de colegio viejo,
    // humedad que chorrea desde arriba, suciedad abajo y pintura descascarada.
    public static Sprite ParedFrente(Color pintura)
    {
        Sprite d = ParedDibujada(pintura, Mapa.AltoPared, false);
        if (d != null) return d;
        string k = "pared3_" + ColorUtility.ToHtmlStringRGB(pintura);
        Sprite s;
        if (EnCache(k, out s)) return s;
        const int W = 64, H = 20;
        Lienzo L = new Lienzo(W, H);
        int sem = Semilla(k);
        System.Random r = new System.Random(sem);
        Color arriba = Col.Gastado(pintura, 0.25f);
        Color abajoC = Col.Gastado(Col.Mezcla(Col.Oscuro(pintura, 0.62f), Col.H("#3d4a44"), 0.35f), 0.2f);
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
            {
                Color p;
                if (y <= 1) p = Col.Oscuro(abajoC, 0.55f);                 // zócalo
                else if (y <= 8) p = abajoC;                                 // franja inferior pintada
                else if (y == 9) p = Col.Oscuro(abajoC, 0.7f);              // moldura
                else if (y == 10) p = Col.Claro(arriba, 0.1f);
                else if (y == H - 1) p = Col.Oscuro(arriba, 0.6f);          // sombra bajo el techo
                else p = arriba;
                L.P(x, y, p);
            }
        // Manchas de humedad que bajan desde el techo
        for (int i = 0; i < 4; i++)
        {
            int x0 = r.Next(W), ancho = 2 + r.Next(5), largo = 3 + r.Next(7);
            for (int dx = 0; dx < ancho; dx++)
            {
                int l = largo - Mathf.Abs(dx - ancho / 2) * 2 + r.Next(3);
                for (int dy = 0; dy < l; dy++)
                {
                    float t = 1f - (float)dy / Mathf.Max(1, l);
                    L.Tenir((x0 + dx) % W, H - 2 - dy, new Color(0.32f, 0.28f, 0.18f), 0.32f * t);
                }
            }
        }
        // Suciedad general y manos sucias a la altura de la cadera
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
            {
                float m = Lienzo.Manchas(x, y * 3, W, sem);
                L.Multiplicar(x, y, 0.9f + 0.12f * m);
                if (y >= 2 && y <= 5) L.Multiplicar(x, y, 0.94f);
            }
        // Pintura descascarada (se ve el revoque)
        for (int i = 0; i < 3; i++)
        {
            int x = r.Next(W - 3), y = 11 + r.Next(5);
            Color rev = Col.H("#8f8778");
            L.P(x, y, rev); L.P(x + 1, y, rev); L.P(x + 1, y + 1, rev); L.P(x + 2, y, Col.Oscuro(rev, 0.8f));
        }
        // Rayones y una grieta
        Grieta(L, r.Next(W - 10), 12 + r.Next(5), 6 + r.Next(5), Col.Oscuro(arriba, 0.6f), r);
        return Crear(k, L, PivotCentro);
    }

    // Sombra suave que proyecta una pared sobre el piso (degradado vertical).
    public static Sprite SombraPared()
    {
        Sprite s;
        if (EnCache("sombra_pared", out s)) return s;
        Lienzo L = new Lienzo(4, 16);
        for (int y = 0; y < 16; y++)
        {
            float t = y / 15f;                              // 1 arriba (pegado a la pared)
            L.R(0, y, 3, y, new Color(0.05f, 0.03f, 0.08f, 0.55f * t * t));
        }
        Sprite sp = Crear("sombra_pared", L, PivotCentro, 16f, Vector4.zero);
        sp.texture.filterMode = FilterMode.Bilinear;
        return sp;
    }

    // Charco de luz de una lámpara del techo (radial y suave).
    public static Sprite Luz()
    {
        Sprite s;
        if (EnCache("luz", out s)) return s;
        int n = 64;
        Lienzo L = new Lienzo(n, n);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float dx = (x + 0.5f) / n - 0.5f, dy = (y + 0.5f) / n - 0.5f;
                float d = Mathf.Sqrt(dx * dx + dy * dy) * 2f;
                float a = Mathf.Clamp01(1f - d);
                L.P(x, y, new Color(1f, 0.95f, 0.78f, a * a * 0.34f));
            }
        Sprite sp = Crear("luz", L, PivotCentro, 16f, Vector4.zero);
        sp.texture.filterMode = FilterMode.Bilinear;
        return sp;
    }

    // Parte de arriba de una pared.
    public static Sprite ParedTope()
    {
        Sprite s;
        if (EnCache("pared_tope", out s)) return s;
        Lienzo L = new Lienzo(8, 8);
        L.R(0, 0, 7, 7, Col.H("#2a2733"));
        L.R(0, 7, 7, 7, Col.H("#3b3746"));
        L.Ruido(0.06f, 12);
        return Crear("pared_tope", L, PivotCentro);
    }

    // Muebles (con el pivote en la base, para ordenarlos por profundidad)
    // Convierte el lienzo de un mueble en sprite, con contorno si se pide.
    static Sprite Mueble(string k, Lienzo L, bool contorno)
    {
        Envejecer(L, Semilla(k), 1f);
        if (contorno) L.Borde(Col.H("#120d16"));
        return Crear(k, L, PivotPies);
    }

    // Muebles viejos: colores apagados, sombra en la base, rayones y polvo.
    public static void Envejecer(Lienzo L, int sem, float fuerza)
    {
        System.Random r = new System.Random(sem);
        for (int y = 0; y < L.h; y++)
            for (int x = 0; x < L.w; x++)
            {
                Color c = L.G(x, y);
                if (c.a <= 0f) continue;
                Color g = Col.Gastado(c, 0.28f * fuerza);
                float base_ = y < L.h * 0.25f ? Mathf.Lerp(0.78f, 1f, y / (L.h * 0.25f)) : 1f;   // oclusión abajo
                float m = 0.94f + 0.1f * Lienzo.RuidoSuave(x, y, 4, Mathf.Max(L.w, L.h), sem);
                float f = Mathf.Lerp(1f, base_ * m, fuerza);
                L.px[y * L.w + x] = new Color(g.r * f, g.g * f, g.b * f, c.a);
            }
        for (int i = 0; i < (int)(L.w * L.h / 60 * fuerza); i++) L.Multiplicar(r.Next(L.w), r.Next(L.h), r.Next(2) == 0 ? 0.85f : 1.1f);
    }

    public static Sprite Escritorio(bool conPC, string pantallaHex)
    {
        string k = "escritorio_" + conPC + pantallaHex;
        Sprite s;
        if (EnCache(k, out s)) return s;
        Lienzo L = new Lienzo(32, 24);
        Color mad = Col.H("#9c6b45"), madO = Col.H("#6e4a30"), madC = Col.H("#b98a5e");
        L.R(1, 1, 2, 9, madO); L.R(29, 1, 30, 9, madO);
        L.R(1, 6, 30, 12, madO);
        L.R(1, 12, 30, 21, mad); L.R(1, 21, 30, 21, madC); L.R(1, 12, 30, 12, Col.Oscuro(mad, 0.85f));
        if (conPC)
        {
            Color bisel = Col.H("#1e1e24"), pant = Col.H(pantallaHex);
            L.R(15, 14, 16, 15, bisel);
            L.R(9, 15, 22, 23, bisel);
            L.R(10, 16, 21, 22, pant);
            L.R(11, 21, 15, 21, Col.Claro(pant, 0.4f));
            L.R(11, 18, 18, 18, Col.Claro(pant, 0.25f));
            L.R(8, 13, 23, 13, Col.H("#4a4a55"));
        }
        else
        {
            L.R(5, 15, 11, 19, Col.H("#f1f1f1")); L.R(6, 18, 10, 18, Col.H("#9aa5b1"));
            L.R(20, 15, 21, 18, Col.H("#3a86ff"));
        }
        return Mueble(k, L, true);
    }

    public static Sprite Silla(string colorHex)
    {
        string k = "silla_" + colorHex;
        Sprite s;
        if (EnCache(k, out s)) return s;
        Lienzo L = new Lienzo(12, 14);
        Color c = Col.H(colorHex), cO = Col.Oscuro(c, 0.7f);
        L.R(2, 0, 2, 4, Col.H("#333")); L.R(9, 0, 9, 4, Col.H("#333"));
        L.R(1, 4, 10, 7, c); L.R(1, 4, 10, 4, cO);
        L.R(2, 8, 9, 13, cO); L.R(3, 9, 8, 12, c);
        return Mueble(k, L, true);
    }

    public static Sprite Planta()
    {
        Sprite s;
        if (EnCache("planta", out s)) return s;
        Lienzo L = new Lienzo(14, 22);
        Color hoja = Col.H("#2d8a4e"), hojaO = Col.H("#1f5f36"), hojaC = Col.H("#52b788");
        L.Circulo(7f, 13f, 5f, hojaO);
        L.Circulo(5f, 15f, 4f, hoja);
        L.Circulo(9f, 16f, 4f, hoja);
        L.Circulo(7f, 18.5f, 3.5f, hoja);
        L.P(5, 17, hojaC); L.P(9, 18, hojaC); L.P(7, 20, hojaC); L.P(4, 14, hojaC);
        Color maceta = Col.H("#c8553d"), macetaO = Col.H("#8f3b2a");
        L.R(3, 0, 10, 7, maceta); L.R(2, 6, 11, 8, macetaO); L.R(3, 0, 3, 5, macetaO);
        return Mueble("planta", L, true);
    }

    public static Sprite Arbol()
    {
        Sprite s;
        if (EnCache("arbol", out s)) return s;
        Lienzo L = new Lienzo(36, 46);
        L.R(15, 0, 20, 14, Col.H("#6b4226")); L.R(15, 0, 16, 14, Col.H("#4e2f1b"));
        Color h = Col.H("#2f7d4a"), hO = Col.H("#1d5432"), hC = Col.H("#5cb85c");
        L.Circulo(18f, 26f, 13f, hO);
        L.Circulo(12f, 28f, 9f, h);
        L.Circulo(24f, 29f, 9f, h);
        L.Circulo(18f, 35f, 9f, h);
        L.Circulo(14f, 33f, 4f, hC); L.Circulo(23f, 36f, 3f, hC); L.Circulo(20f, 27f, 3f, hC);
        L.Ruido(0.08f, 21);
        return Mueble("arbol", L, true);
    }

    public static Sprite MesaRedonda()
    {
        Sprite s;
        if (EnCache("mesa_redonda", out s)) return s;
        Lienzo L = new Lienzo(24, 20);
        L.R(10, 0, 13, 8, Col.H("#4a4a4a"));
        L.Elipse(12f, 12f, 11f, 7f, Col.H("#6e4a30"));
        L.Elipse(12f, 13f, 11f, 6f, Col.H("#a47148"));
        L.Elipse(10f, 15f, 4f, 2f, Col.H("#c08a5e"));
        L.Circulo(15f, 13f, 1.6f, Col.H("#ffffff"));      // vaso
        return Mueble("mesa_redonda", L, true);
    }

    public static Sprite Camilla()
    {
        Sprite s;
        if (EnCache("camilla", out s)) return s;
        Lienzo L = new Lienzo(24, 40);
        Color metal = Col.H("#9aa5b1"), metalO = Col.H("#5c6773");
        L.R(2, 0, 3, 6, metalO); L.R(20, 0, 21, 6, metalO);
        L.R(1, 4, 22, 38, metal);
        L.R(3, 6, 20, 36, Col.H("#e9f5f9"));
        L.R(3, 6, 20, 24, Col.H("#a8dadc"));            // sábana
        L.R(3, 24, 20, 24, Col.H("#7fb8bb"));
        L.R(6, 30, 17, 35, Col.H("#ffffff"));           // almohada
        L.R(1, 4, 22, 5, metalO);
        return Mueble("camilla", L, true);
    }

    public static Sprite Estante()
    {
        Sprite s;
        if (EnCache("estante", out s)) return s;
        Lienzo L = new Lienzo(32, 30);
        Color mad = Col.H("#7a4f2e"), madO = Col.H("#52331d");
        L.R(0, 0, 31, 29, madO);
        L.R(1, 1, 30, 28, mad);
        string[] libros = { "#e63946", "#457b9d", "#f4a261", "#2a9d8f", "#8338ec", "#ffb703", "#06d6a0", "#ef476f" };
        System.Random r = new System.Random(5);
        for (int fila = 0; fila < 3; fila++)
        {
            int y0 = 2 + fila * 9;
            L.R(1, y0 - 1, 30, y0 - 1, madO);
            int x = 2;
            while (x < 29)
            {
                int ancho = 1 + r.Next(2), alto = 5 + r.Next(3);
                Color c = Col.H(libros[r.Next(libros.Length)]);
                L.R(x, y0, x + ancho, y0 + alto, c);
                L.R(x, y0 + alto - 1, x + ancho, y0 + alto - 1, Col.Claro(c, 0.3f));
                x += ancho + 1;
            }
        }
        return Mueble("estante", L, true);
    }

    public static Sprite Casillero()
    {
        Sprite s;
        if (EnCache("casillero", out s)) return s;
        Lienzo L = new Lienzo(16, 28);
        Color m = Col.H("#56676b"), mO = Col.H("#3a4649"), mC = Col.H("#7d8f92");
        L.R(0, 0, 15, 27, mO);
        L.R(1, 1, 14, 26, m);
        L.R(1, 26, 14, 26, mC);
        for (int y = 20; y <= 24; y += 2) L.R(4, y, 11, y, mO);
        L.R(11, 10, 12, 14, Col.H("#b9b9b0"));
        L.R(7, 1, 8, 26, mO);
        // Óxido y una abolladura
        Color oxido = Col.H("#7a4a2a");
        L.P(2, 3, oxido); L.P(3, 3, oxido); L.P(2, 4, Col.Alfa(oxido, 0.6f)); L.P(13, 25, oxido); L.P(12, 2, Col.Alfa(oxido, 0.7f));
        L.R(3, 14, 5, 16, Col.Oscuro(m, 0.85f)); L.P(4, 16, mC);
        return Mueble("casillero", L, true);
    }

    public static Sprite Rack()
    {
        Sprite s;
        if (EnCache("rack", out s)) return s;
        Lienzo L = new Lienzo(24, 38);
        L.R(0, 0, 23, 37, Col.H("#0d1117"));
        L.R(2, 2, 21, 35, Col.H("#1f2630"));
        for (int y = 4; y < 34; y += 5)
        {
            L.R(3, y, 20, y + 3, Col.H("#2d3743"));
            L.P(5, y + 1, Col.H("#39ff14")); L.P(7, y + 1, y % 2 == 0 ? Col.H("#39ff14") : Col.H("#ff3b3b"));
            L.R(12, y + 1, 18, y + 1, Col.H("#11161d"));
        }
        return Mueble("rack", L, true);
    }

    public static Sprite UPS()
    {
        Sprite s;
        if (EnCache("ups", out s)) return s;
        Lienzo L = new Lienzo(16, 14);
        L.R(0, 0, 15, 13, Col.H("#3c4148"));
        L.R(1, 1, 14, 12, Col.H("#5a6069"));
        L.R(3, 8, 7, 10, Col.H("#9be15d"));
        L.R(10, 3, 10, 6, Col.H("#e63946")); L.R(11, 3, 11, 6, Col.H("#3a86ff")); L.R(12, 3, 12, 6, Col.H("#ffd60a")); L.R(13, 3, 13, 6, Col.H("#2dc653"));
        return Mueble("ups", L, true);
    }

    public static Sprite CamaraTV()
    {
        Sprite s;
        if (EnCache("camaratv", out s)) return s;
        Lienzo L = new Lienzo(18, 30);
        Color n = Col.H("#1b1b1f");
        L.R(8, 0, 9, 14, n); L.R(2, 0, 3, 3, n); L.R(14, 0, 15, 3, n);
        L.R(3, 3, 8, 4, n); L.R(9, 3, 14, 4, n);
        L.R(2, 15, 15, 25, Col.H("#2d2d35"));
        L.R(12, 18, 17, 23, Col.H("#111"));
        L.Circulo(15f, 20.5f, 2f, Col.H("#4cc9f0"));
        L.P(4, 23, Col.H("#ff3b3b"));
        return Mueble("camaratv", L, true);
    }

    public static Sprite Reflector()
    {
        Sprite s;
        if (EnCache("reflector", out s)) return s;
        Lienzo L = new Lienzo(20, 16);
        L.R(1, 2, 18, 13, Col.H("#3a3a42"));
        L.Circulo(10f, 8f, 5f, Col.H("#fff3b0"));
        L.Circulo(10f, 8f, 3f, Col.H("#ffffff"));
        L.R(8, 13, 11, 15, Col.H("#222"));
        L.Borde(Col.H("#120d16"));
        return Crear("reflector", L, PivotCentro);
    }

    public static Sprite MesaLarga(string colorHex, int ancho)
    {
        string k = "mesalarga_" + colorHex + ancho;
        Sprite s;
        if (EnCache(k, out s)) return s;
        Lienzo L = new Lienzo(ancho, 22);
        Color c = Col.H(colorHex), cO = Col.Oscuro(c, 0.68f), cC = Col.Claro(c, 0.2f);
        L.R(0, 0, ancho - 1, 10, cO);
        L.R(0, 10, ancho - 1, 21, c);
        L.R(0, 21, ancho - 1, 21, cC);
        L.R(ancho / 2 - 6, 3, ancho / 2 + 5, 7, cC);
        return Mueble(k, L, true);
    }

    public static Sprite Banca()
    {
        Sprite s;
        if (EnCache("banca", out s)) return s;
        Lienzo L = new Lienzo(64, 12);
        Color m = Col.H("#8b5e3c"), mO = Col.H("#5e3d24");
        L.R(2, 0, 3, 4, mO); L.R(60, 0, 61, 4, mO);
        L.R(0, 4, 63, 7, m); L.R(0, 4, 63, 4, mO);
        L.R(0, 8, 63, 11, mO); L.R(0, 11, 63, 11, Col.Claro(m, 0.2f));
        return Mueble("banca", L, true);
    }

    public static Sprite Butaca()
    {
        Sprite s;
        if (EnCache("butaca", out s)) return s;
        Lienzo L = new Lienzo(14, 14);
        Color r = Col.H("#9d0208"), rO = Col.H("#6a040f");
        L.R(1, 0, 12, 6, rO); L.R(2, 2, 11, 6, r);
        L.R(1, 7, 12, 13, rO); L.R(2, 8, 11, 12, r);
        return Mueble("butaca", L, true);
    }

    public static Sprite Sofa(string colorHex)
    {
        string k = "sofa_" + colorHex;
        Sprite s;
        if (EnCache(k, out s)) return s;
        Lienzo L = new Lienzo(40, 20);
        Color c = Col.H(colorHex), cO = Col.Oscuro(c, 0.7f), cC = Col.Claro(c, 0.15f);
        L.R(0, 2, 39, 19, cO);
        L.R(4, 3, 35, 9, c); L.R(4, 9, 35, 9, cC);
        L.R(4, 10, 35, 17, c); L.R(19, 10, 20, 17, cO);
        L.R(0, 2, 4, 14, c); L.R(35, 2, 39, 14, c);
        return Mueble(k, L, true);
    }

    public static Sprite Mostrador()
    {
        Sprite s;
        if (EnCache("mostrador", out s)) return s;
        Lienzo L = new Lienzo(48, 22);
        L.R(0, 0, 47, 14, Col.H("#22313f"));
        L.R(0, 14, 47, 21, Col.H("#d9d9d9"));
        L.R(0, 21, 47, 21, Col.H("#ffffff"));
        L.R(4, 4, 43, 6, Col.H("#2f6fb0"));
        L.R(30, 15, 40, 20, Col.H("#1e1e24")); L.R(31, 16, 39, 19, Col.H("#4cc9f0"));
        return Mueble("mostrador", L, true);
    }

    public static Sprite Pizarra()
    {
        Sprite s;
        if (EnCache("pizarra", out s)) return s;
        Lienzo L = new Lienzo(48, 14);
        L.R(0, 0, 47, 13, Col.H("#8d99ae"));
        L.R(1, 1, 46, 12, Col.H("#f8f9fa"));
        L.R(4, 9, 20, 9, Col.H("#3a86ff")); L.R(4, 6, 28, 6, Col.H("#3a86ff")); L.R(4, 3, 14, 3, Col.H("#e63946"));
        L.R(34, 3, 42, 10, Col.H("#adb5bd"));
        return Crear("pizarra", L, PivotCentro);
    }

    // Afiches de la pared: viejos, despegados, y uno de "SE BUSCA".
    public static Sprite Afiche(int variante)
    {
        int v = ((variante % 6) + 6) % 6;
        string k = "afiche2_" + v;
        Sprite s;
        if (EnCache(k, out s)) return s;
        Lienzo L = new Lienzo(14, 16);
        System.Random r = new System.Random(v * 31 + 5);
        Color papel = Col.H("#d8d2c0"), tinta = Col.H("#2a2522"), cinta = Col.Alfa(Col.H("#e8e0b8"), 0.85f);
        switch (v)
        {
            case 1:   // SE BUSCA: hoja blanca, foto, franja roja
                L.R(1, 0, 12, 15, papel);
                L.R(2, 12, 11, 14, Col.H("#8d1b1b"));
                for (int x = 3; x <= 10; x += 2) L.P(x, 13, Col.H("#e9d8d0"));
                L.R(4, 5, 9, 11, Col.H("#6f6a62"));                  // foto
                L.Circulo(6.5f, 9f, 1.6f, Col.H("#3b3632")); L.R(5, 5, 8, 7, Col.H("#3b3632"));
                L.R(3, 3, 10, 3, tinta); L.R(3, 1, 8, 1, tinta);
                break;
            case 2:   // afiche de evento, roto por la mitad
                L.R(0, 0, 13, 15, Col.Gastado(Col.H("#c99a2e"), 0.4f));
                L.R(2, 10, 11, 13, Col.H("#3a2f28")); L.R(3, 11, 10, 12, Col.H("#d9c79a"));
                L.Circulo(7f, 5f, 3f, Col.H("#8e3b2e"));
                for (int y = 0; y < 16; y++) { int corte = 7 + (int)(2.5f * Mathf.Sin(y * 1.7f)); for (int x = corte; x < 14; x++) if (y < 9) L.Borrar(x, y); }
                break;
            case 3:   // hoja con letras escritas a mano (rojo)
                L.R(1, 1, 12, 15, papel);
                for (int y = 3; y <= 13; y += 3) for (int x = 2; x <= 11; x++) if (r.Next(4) != 0) L.P(x, y, Col.H("#7d1010"));
                break;
            case 4:   // comunicado de la U
                L.R(0, 0, 13, 15, Col.H("#c9ccc8"));
                L.R(0, 12, 13, 15, Col.H("#1d3557"));
                L.R(2, 13, 6, 14, Col.H("#d9d9d9"));
                for (int y = 2; y <= 10; y += 2) L.R(2, y, 2 + 5 + r.Next(5), y, Col.H("#4a4e55"));
                break;
            case 5:   // restos de un afiche arrancado
                L.R(2, 2, 5, 6, papel); L.R(9, 10, 12, 14, Col.Gastado(Col.H("#2a6f97"), 0.4f)); L.R(3, 12, 5, 14, papel);
                break;
            default:  // afiche de la Semana de Inducción, descolorido
                L.R(0, 0, 13, 15, Col.Gastado(Col.H("#4b2a6b"), 0.35f));
                L.R(2, 10, 11, 13, Col.H("#d8b45a")); L.R(2, 2, 11, 3, Col.H("#d8d2c0")); L.Circulo(7f, 6.5f, 2.2f, Col.H("#a83a3a"));
                break;
        }
        // Cinta en las esquinas y papel ondulado
        L.P(1, 15, cinta); L.P(12, 15, cinta); L.P(0, 14, cinta); L.P(13, 14, cinta);
        for (int y = 0; y < 16; y++) for (int x = 0; x < 14; x++) L.Multiplicar(x, y, 0.88f + 0.12f * Lienzo.RuidoSuave(x, y, 4, 16, v));
        // Esquina despegada
        if (v != 5) { L.Borrar(13, 0); L.Borrar(12, 0); L.Borrar(13, 1); L.P(12, 1, Col.Oscuro(papel, 0.7f)); }
        return Crear(k, L, PivotCentro);
    }

    // Detalles del suelo: suciedad, papeles y charcos
    public static Sprite ManchaSuelo(int v)
    {
        string k = "mancha_suelo_" + v;
        Sprite s;
        if (EnCache(k, out s)) return s;
        Lienzo L = new Lienzo(40, 24);
        for (int y = 0; y < 24; y++)
            for (int x = 0; x < 40; x++)
            {
                float dx = (x - 20f) / 20f, dy = (y - 12f) / 12f;
                float d = dx * dx + dy * dy;
                float m = Lienzo.Manchas(x * 1.6f, y * 1.6f, 64, v * 17 + 3);
                float a = Mathf.Clamp01((1f - d) * 1.4f) * Mathf.Clamp01((m - 0.35f) * 2.5f);
                if (a > 0.02f) L.P(x, y, new Color(0.12f, 0.1f, 0.07f, a * 0.4f));
            }
        return Crear(k, L, PivotCentro);
    }

    public static Sprite Papeles(int v)
    {
        string k = "papeles_" + v;
        Sprite s;
        if (EnCache(k, out s)) return s;
        Lienzo L = new Lienzo(20, 12);
        System.Random r = new System.Random(v * 7 + 1);
        Color papel = Col.H("#cfc8b5"), linea = Col.H("#8a8f9a");
        for (int i = 0; i < 3; i++)
        {
            int x = r.Next(12), y = r.Next(6), w = 4 + r.Next(3), h = 3 + r.Next(3);
            L.R(x, y, x + w, y + h, Col.Oscuro(papel, 0.85f + 0.15f * (float)r.NextDouble()));
            for (int yy = y + 1; yy < y + h; yy += 2) L.R(x + 1, yy, x + w - 1, yy, linea);
            L.P(x + w, y + h, Col.Oscuro(papel, 0.6f));
        }
        if (v % 2 == 0) { L.P(15, 2, Col.H("#6b0f0f")); L.P(16, 2, Col.H("#6b0f0f")); L.P(16, 3, Col.Alfa(Col.H("#6b0f0f"), 0.6f)); }   // gotas de sangre
        return Crear(k, L, PivotCentro);
    }

    // Charco de agua: oscuro y con brillos.
    public static Sprite Charco(int v)
    {
        string k = "agua_charco_" + v;
        Sprite s;
        if (EnCache(k, out s)) return s;
        Lienzo L = new Lienzo(36, 16);
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 36; x++)
            {
                float dx = (x - 18f) / 18f, dy = (y - 8f) / 8f;
                float m = Lienzo.RuidoSuave(x, y * 2f, 4, 36, v + 9);
                float d = dx * dx + dy * dy + (m - 0.5f) * 0.7f;
                if (d > 0.85f) continue;
                Color c = new Color(0.1f, 0.13f, 0.18f, 0.28f);
                if (d > 0.7f) c = new Color(0.55f, 0.62f, 0.7f, 0.18f);         // borde brillante
                L.P(x, y, c);
            }
        // Reflejos
        for (int x = 9; x < 17; x++) L.P(x, 10, new Color(0.85f, 0.9f, 1f, 0.45f));
        for (int x = 20; x < 24; x++) L.P(x, 6, new Color(0.85f, 0.9f, 1f, 0.35f));
        return Crear(k, L, PivotCentro);
    }

    public static Sprite Basurero()
    {
        Sprite s;
        if (EnCache("basurero", out s)) return s;
        Lienzo L = new Lienzo(8, 10);
        L.R(1, 0, 6, 8, Col.H("#2a9d8f"));
        L.R(0, 8, 7, 9, Col.H("#1f7067"));
        L.R(2, 2, 2, 6, Col.H("#36b5a5"));
        return Mueble("basurero", L, true);
    }

    public static Sprite SillonDental()
    {
        Sprite s;
        if (EnCache("sillon_dental", out s)) return s;
        Lienzo L = new Lienzo(20, 34);
        L.R(8, 0, 11, 8, Col.H("#adb5bd"));
        L.R(3, 6, 16, 18, Col.H("#4cc9f0")); L.R(3, 6, 16, 7, Col.H("#3aa0c0"));
        L.R(4, 18, 15, 30, Col.H("#4cc9f0")); L.R(6, 28, 13, 32, Col.H("#3aa0c0"));
        L.Circulo(17f, 30f, 2.5f, Col.H("#fff3b0"));
        return Mueble("sillon_dental", L, true);
    }

    public static Sprite MesaLab()
    {
        Sprite s;
        if (EnCache("mesa_lab", out s)) return s;
        Lienzo L = new Lienzo(40, 24);
        L.R(0, 0, 39, 10, Col.H("#d9d9d9"));
        L.R(0, 10, 39, 16, Col.H("#212529"));
        L.R(5, 16, 8, 22, Col.Alfa(Col.H("#90e0ef"), 0.9f)); L.R(6, 17, 7, 19, Col.H("#06d6a0"));
        L.R(14, 16, 15, 21, Col.Alfa(Col.H("#90e0ef"), 0.9f)); L.P(14, 17, Col.H("#ef476f")); L.P(15, 17, Col.H("#ef476f"));
        L.R(24, 16, 29, 18, Col.H("#adb5bd")); L.R(26, 18, 27, 23, Col.H("#495057"));   // microscopio
        L.R(33, 16, 36, 20, Col.Alfa(Col.H("#90e0ef"), 0.9f)); L.R(34, 17, 35, 18, Col.H("#ffd166"));
        return Mueble("mesa_lab", L, true);
    }

    public static Sprite Cama()
    {
        Sprite s;
        if (EnCache("cama", out s)) return s;
        Lienzo L = new Lienzo(26, 36);
        L.R(0, 0, 25, 35, Col.H("#6d4c35"));
        L.R(2, 2, 23, 33, Col.H("#f8f9fa"));
        L.R(2, 2, 23, 22, Col.H("#e9c46a"));
        L.R(5, 26, 20, 31, Col.H("#ffffff"));
        return Mueble("cama", L, true);
    }

    public static Sprite Microfono()
    {
        Sprite s;
        if (EnCache("microfono", out s)) return s;
        Lienzo L = new Lienzo(10, 18);
        L.R(4, 0, 5, 12, Col.H("#333"));
        L.R(1, 0, 8, 1, Col.H("#333"));
        L.R(2, 12, 7, 17, Col.H("#6c757d")); L.R(3, 13, 6, 16, Col.H("#adb5bd"));
        return Mueble("microfono", L, true);
    }

    public static Sprite Escaleras()
    {
        Sprite s;
        if (EnCache("escaleras", out s)) return s;
        Lienzo L = new Lienzo(32, 34);
        for (int i = 0; i < 8; i++)
        {
            Color c = Col.Mezcla(Col.H("#8d8d99"), Col.H("#3b3b46"), i / 8f);
            L.R(2, i * 4, 29, i * 4 + 3, c);
            L.R(2, i * 4 + 3, 29, i * 4 + 3, Col.Claro(c, 0.2f));
        }
        L.R(0, 0, 1, 33, Col.H("#5c4033")); L.R(30, 0, 31, 33, Col.H("#5c4033"));
        return Mueble("escaleras", L, true);
    }

    public static Sprite Ascensor()
    {
        Sprite s;
        if (EnCache("ascensor", out s)) return s;
        Lienzo L = new Lienzo(32, 34);
        L.R(0, 0, 31, 33, Col.H("#5c636e"));
        L.R(3, 0, 28, 30, Col.H("#b8c0cc"));
        L.R(15, 0, 16, 30, Col.H("#6c7480"));
        L.R(5, 2, 13, 28, Col.H("#c9d0da")); L.R(18, 2, 26, 28, Col.H("#c9d0da"));
        L.R(12, 31, 19, 32, Col.H("#1b1b1b")); L.P(14, 31, Col.H("#ff6b35")); L.P(17, 31, Col.H("#ff6b35"));
        return Mueble("ascensor", L, true);
    }

    public static Sprite Cortina()
    {
        Sprite s;
        if (EnCache("cortina", out s)) return s;
        Lienzo L = new Lienzo(16, 16);
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                float f = 0.7f + 0.3f * Mathf.Abs(Mathf.Sin(x * 0.8f));
                L.P(x, y, Col.Oscuro(Col.H("#9d0208"), f));
            }
        return Crear("cortina", L, PivotCentro);
    }

    public static Sprite Alfombrilla(string colorHex)
    {
        string k = "alfombrilla_" + colorHex;
        Sprite s;
        if (EnCache(k, out s)) return s;
        Lienzo L = new Lienzo(32, 12);
        Color c = Col.H(colorHex);
        L.R(0, 0, 31, 11, Col.Oscuro(c, 0.7f));
        L.R(2, 2, 29, 9, c);
        L.Ruido(0.1f, 31);
        return Crear(k, L, PivotCentro);
    }

    // Mancha de sangre: elipse roja oscura con salpicaduras al azar alrededor y un brillo.
    // Cada variante tiene su propia semilla, así las manchas no se ven iguales.
    public static Sprite Sangre(int variante)
    {
        string k = "sangre_" + variante;
        Sprite s;
        if (EnCache(k, out s)) return s;
        Lienzo L = new Lienzo(32, 24);
        System.Random r = new System.Random(variante * 97 + 3);
        Color c = Col.H("#7a0010"), cC = Col.H("#a4161a");
        L.Elipse(16f, 12f, 9f, 6f, c);
        for (int i = 0; i < 9; i++) L.Circulo(4 + r.Next(24), 3 + r.Next(18), 1 + r.Next(3), c);
        L.Elipse(14f, 13f, 4f, 2f, cC);
        return Crear(k, L, PivotCentro);
    }

    // Un píxel blanco (se estira y se colorea para gotas y chorros).
    public static Sprite Pixel()
    {
        Sprite s;
        if (EnCache("pixel", out s)) return s;
        Lienzo L = new Lienzo(4, 4);
        L.R(0, 0, 3, 3, Color.white);
        return Crear("pixel", L, PivotCentro, 4f, Vector4.zero);
    }
}
