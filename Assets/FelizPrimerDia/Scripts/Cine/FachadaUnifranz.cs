using UnityEngine;

// =====================================================================
//  LA ENTRADA DE LA UNIFRANZ (vista de frente), para la pantalla de inicio
//  (de noche) y la cinemática de llegada (de día).
//  Edificio blanco de 7 pisos con la torre gris, la marquesina oscura con el
//  letrero, banderas, la entrada de vidrio y "UNIFRANZ" abajo a la izquierda.
//  Detrás: el cielo de La Paz con el Illimani.
// =====================================================================
public static class FachadaUnifranz
{
    public const float Ancho = 16f;        // unidades (256 px / 16)

    // Dónde está dibujada en la escena de la Planta Baja (lejos del campus)
    public static readonly Vector2 OrigenNoche = new Vector2(-6000f, 0f);
    public static readonly Vector2 OrigenDia = new Vector2(-6000f, 100f);

    static Transform padre;
    static Cine cine;

    // Arma todo en "o" (centro de la base del edificio). Devuelve el punto de la puerta.
    // En OrigenNoche / OrigenDia queda dibujada en la escena (se puede ver y editar);
    // en cualquier otro lugar (recuerdos) se arma solo para la cinemática.
    public static Vector2 Construir(Cine c, Vector2 o, bool noche)
    {
        bool enEscena = (noche && (o - OrigenNoche).sqrMagnitude < 0.01f) || (!noche && (o - OrigenDia).sqrMagnitude < 0.01f);
        cine = enEscena ? null : c;
        if (enEscena)
        {
            Horno.Empezar("Fachada_" + (noche ? "noche" : "dia"));
            GameObject g = new GameObject("Entrada Unifranz (" + (noche ? "noche, menú" : "día, llegada") + ")");
            g.transform.SetParent(Juego.I != null && Juego.I.Raiz != null ? Juego.I.Raiz : null, false);
            padre = g.transform;
        }
        else
        {
            Horno.Suspender();
            padre = c.transform;
        }
        try
        {
            // De noche, si existe la ilustración (Resources/Fondos/Fachada.png), se usa esa como fondo
            Sprite ilustrada = noche && !EdificioDibujado(true) ? ArtePng.PorAncho("Fondos/Fachada", 30f, new Vector2(0.5f, 0.5f)) : null;
            if (ilustrada != null)
            {
                Plano("Fachada ilustrada", ilustrada, o + MenuInicio.CamaraOffset, -3020);
                return o + new Vector2(1.7f, 0f);
            }

            // Cielo con el Illimani
            Plano("Cielo", Cielo(noche), o + new Vector2(0f, -2f), -3100).transform.localScale = new Vector3(EscalaCielo, EscalaCielo, 1f);
            // Más cielo arriba (mismo color que el borde de arriba del dibujo) por si la cámara sube
            R(Util.Rect("Cielo alto", padre, o + new Vector2(0f, 38f), new Vector2(160f, 40f), Util.Hex(noche ? "#05070f" : "#4ea3dc"), -3101));

            // Edificios vecinos (siluetas) y el de la U
            if (!EdificioDibujado(noche)) R(Util.Rect("Edificio vecino", padre, o + new Vector2(-12.5f, 3f), new Vector2(9f, 6f), Util.Hex(noche ? "#2a2f45" : "#c9b79c"), -3060));
            if (!EdificioDibujado(noche)) R(Util.Rect("Edificio vecino", padre, o + new Vector2(14f, 1.5f), new Vector2(8f, 3f), Util.Hex(noche ? "#262b3f" : "#b9a58a"), -3060));
            Plano("Fachada Unifranz", Edificio(noche), o, -3050);

            // Letreros
            // (la fachada dibujada ya trae el rótulo)
            if (!EdificioDibujado(noche))
            {
                TextMesh t1 = Util.Texto(noche ? "UNIVERSIDAD FRANZ TAMAYO" : "Universidad Franz Tamayo", padre, o + new Vector2(1.2f, 2.32f), noche ? 0.75f : 0.6f, Util.Hex(noche ? "#c9c3b5" : "#f1faee"), -3000);
                if (cine != null) cine.Registrar(t1.gameObject);
                TextMesh t2 = Util.Texto("UNIFRANZ", padre, o + new Vector2(-5.25f, 0.62f), 0.9f, Util.Hex(noche ? "#14284f" : "#0b3d91"), -3000);
                t2.fontStyle = FontStyle.Bold;
                if (cine != null) cine.Registrar(t2.gameObject);
            }

            // Vereda y calle (Av. Héroes del Acre)
            R(Util.Mosaico("Vereda", padre, Arte.Suelo(TipoSuelo.Piedra, Util.Hex(noche ? "#7a7872" : "#b5b0a5")), o + new Vector2(0f, -1f), new Vector2(120f, 2f), -3040));
            R(Util.Rect("Cordón", padre, o + new Vector2(0f, -2.05f), new Vector2(120f, 0.15f), Util.Hex("#d9d9d9"), -3039));
            R(Util.Mosaico("Calle", padre, Arte.Suelo(TipoSuelo.Calle, Util.Hex(noche ? "#3a3a40" : "#55555c")), o + new Vector2(0f, -4.1f), new Vector2(120f, 4f), -3041));
            for (float x = -58f; x < 60f; x += 4f)
                R(Util.Rect("Línea", padre, o + new Vector2(x, -4.1f), new Vector2(1.8f, 0.14f), Util.Hex("#e9c46a"), -3038));

            // De noche está lloviendo: la vereda mojada refleja el edificio y las luces
            if (noche)
            {
                SpriteRenderer refl = Plano("Reflejo en el piso mojado", Edificio(true), o + new Vector2(0f, -0.08f), -3035);
                refl.transform.localScale = new Vector3(1f, -0.5f, 1f);
                refl.color = new Color(0.75f, 0.8f, 0.95f, 0.2f);
                for (int i = 0; i < 5; i++)
                {
                    SpriteRenderer ch = Plano("Charco", Arte.Charco(i % 2), o + new Vector2(-9f + i * 4.6f, -1.1f - (i % 2) * 0.5f), -3034);
                    ch.transform.localScale = new Vector3(1.8f, 1.2f, 1f);
                }
            }

            // Árboles a la derecha y faroles
            Plano("Árbol", Arte.Arbol(), o + new Vector2(8.6f, -0.3f), OrdenPorY.Orden(o.y - 0.3f));
            Plano("Árbol", Arte.Arbol(), o + new Vector2(9.8f, -0.5f), OrdenPorY.Orden(o.y - 0.5f));
            Farol(o + new Vector2(5.6f, -1.6f), noche);
            Farol(o + new Vector2(-7.2f, -1.6f), noche);
        }
        finally
        {
            if (enEscena) Horno.Terminar(); else Horno.Reanudar();
        }
        return o + new Vector2(EdificioDibujado(noche) ? 0f : 1.7f, 0f);   // la puerta de vidrio (al centro en el dibujo)
    }

    static SpriteRenderer Plano(string nombre, Sprite s, Vector2 pos, int orden) { return R(Util.Plano(nombre, padre, s, pos, orden)); }

    // Lo que no queda en la escena se borra al terminar la cinemática
    static SpriteRenderer R(SpriteRenderer sr)
    {
        if (cine != null && sr != null) cine.Registrar(sr.gameObject);
        return sr;
    }

    static void Farol(Vector2 pie, bool noche)
    {
        R(Util.Rect("Poste", padre, pie + new Vector2(0f, 1.7f), new Vector2(0.14f, 3.4f), Util.Hex("#2b2d42"), OrdenPorY.Orden(pie.y)));
        R(Util.Rect("Lámpara", padre, pie + new Vector2(0f, 3.45f), new Vector2(0.55f, 0.22f), Util.Hex(noche ? "#ffe8a3" : "#adb5bd"), OrdenPorY.Orden(pie.y) + 1));
        if (!noche) return;
        SpriteRenderer luz = Plano("Luz del farol", Arte.Luz(), pie + new Vector2(0f, 2.2f), 30000);
        luz.color = new Color(1f, 0.85f, 0.55f, 0.28f);
        luz.transform.localScale = new Vector3(2.6f, 3.2f, 1f);
        SpriteRenderer refl = Plano("Reflejo del farol", Arte.Luz(), pie + new Vector2(0f, -0.2f), -3033);
        refl.color = new Color(1f, 0.8f, 0.5f, 0.35f);
        refl.transform.localScale = new Vector3(1.6f, 0.7f, 1f);
    }

    // =================================================================
    //  ARTE
    // =================================================================
    static float Azar(int n)
    {
        unchecked { uint x = (uint)n * 2654435761u; x ^= x >> 15; x *= 2246822519u; x ^= x >> 13; return (x & 0xFFFF) / 65535f; }
    }

    // Fachada dibujada (Resources/Fondos/Unifranz_Frente_Dia/Noche.png), 18 m de ancho
    const float AnchoDibujado = 12.3f;          // ~10 m de alto (5 pisos y la planta baja)
    public static bool EdificioDibujado(bool noche) { return ArtePng.Textura("Fondos/Unifranz_Frente_" + (noche ? "Noche" : "Dia")) != null; }

    public static Sprite Edificio(bool noche)
    {
        Sprite dib = ArtePng.PorAncho("Fondos/Unifranz_Frente_" + (noche ? "Noche" : "Dia"), AnchoDibujado, Arte.PivotPies);
        if (dib != null) return dib;
        Sprite s;
        string k = "fachada_unifranz_" + noche;
        if (Arte.EnCache(k, out s)) return s;
        Lienzo L = new Lienzo(256, 180);
        // De noche: concreto azulado oscuro y ventanas con luz cálida (como en el afiche)
        Color pared = Col.H(noche ? "#5d6478" : "#f4f5f7"), paredS = Col.H(noche ? "#454b5c" : "#d5d9e0");
        Color marco = Col.H(noche ? "#1b1f2a" : "#5c6675");
        Color vidOsc = Col.H(noche ? "#0e131d" : "#86b2d3"), vidBrillo = Col.H(noche ? "#1b2333" : "#c8e2f3");
        Color luz = Col.H("#f2b85e"), luzB = Col.H("#ffe2a6");
        Color torre = Col.H(noche ? "#373c48" : "#7d848f"), torreS = Col.H(noche ? "#2a2e38" : "#646b75");
        int baseY = 42, piso = 18, pisos = 7, top = baseY + pisos * piso;      // 168

        // Planta baja y alas
        L.R(16, 0, 240, baseY, pared);
        L.R(16, baseY, 112, top, pared);
        L.R(140, baseY, 240, top, pared);
        L.R(228, 0, 240, top, paredS);                    // sombra de la esquina
        L.R(14, top, 114, top + 3, paredS);               // cornisas
        L.R(138, top, 242, top + 3, paredS);
        for (int f = 0; f <= pisos; f++)
        {
            int y = baseY + f * piso;
            L.R(16, y, 112, y, paredS);
            L.R(140, y, 240, y, paredS);
        }

        // Ventanas de las dos alas
        int semilla = 0;
        int[][] alas = { new[] { 18, 110 }, new[] { 142, 228 } };
        foreach (int[] ala in alas)
            for (int f = 0; f < pisos; f++)
                for (int x = ala[0] + 4; x + 10 <= ala[1]; x += 14)
                {
                    int y = baseY + f * piso + 4;
                    L.R(x - 1, y - 1, x + 10, y + 10, marco);
                    bool encendida = noche && Azar(semilla++ * 7 + f) < 0.38f;
                    L.R(x, y, x + 9, y + 9, encendida ? luz : vidOsc);
                    L.R(x, y + 7, x + 9, y + 9, encendida ? luzB : vidBrillo);
                    L.R(x + 4, y, x + 5, y + 9, marco);               // parante
                }

        // Torre gris del medio (sobresale arriba)
        L.R(112, baseY - 2, 140, top + 10, torre);
        L.R(112, baseY - 2, 114, top + 10, torreS);
        L.R(138, baseY - 2, 140, top + 10, torreS);
        L.R(118, baseY + 2, 133, top + 4, marco);
        for (int f = 0; f < pisos; f++)
        {
            int y = baseY + f * piso + 3;
            bool encendida = noche && Azar(900 + f) < 0.5f;
            L.R(119, y, 132, y + 13, encendida ? luz : vidOsc);
            L.R(119, y + 10, 132, y + 13, encendida ? luzB : vidBrillo);
        }

        // Marquesina oscura con el letrero
        L.R(56, 33, 238, 41, Col.H("#1f2633"));
        L.R(56, 33, 238, 33, Col.H("#3b4456"));
        L.R(56, 41, 238, 41, Col.H("#3b4456"));

        // Banderas sobre la marquesina
        string[][] banderas =
        {
            new[] { "#d52b1e", "#f9e300", "#007934" },    // Bolivia
            new[] { "#0b3d91", "#ffffff", "#0b3d91" },
            new[] { "#d52b1e", "#ffffff", "#d52b1e" },
            new[] { "#f9e300", "#0038a8", "#ce1126" },
            new[] { "#d52b1e", "#f9e300", "#007934" },
            new[] { "#75aadb", "#ffffff", "#75aadb" },
            new[] { "#009b3a", "#fedf00", "#002776" },
            new[] { "#d52b1e", "#f9e300", "#007934" },
        };
        for (int i = 0; i < banderas.Length; i++)
        {
            int x = 146 + i * 10;
            L.R(x, 42, x, 60, Col.H("#d9d9d9"));
            for (int k2 = 0; k2 < 3; k2++) L.R(x + 1, 58 - k2 * 2, x + 7, 59 - k2 * 2, Col.H(banderas[i][k2]));
        }

        // Entrada de vidrio con columnas
        Color interior = Col.H(noche ? "#d9a85a" : "#6f8fa6"), interiorB = Col.H(noche ? "#f5d698" : "#9fbfd6");
        L.R(110, 0, 204, 31, interior);
        L.R(110, 22, 204, 31, interiorB);
        for (int x = 110; x <= 204; x += 12) L.R(x, 0, x, 31, marco);
        L.R(150, 0, 151, 24, marco); L.R(162, 0, 163, 24, marco);        // puertas
        L.R(104, 0, 110, 32, pared); L.R(204, 0, 210, 32, pared);
        L.R(104, 0, 105, 32, paredS); L.R(209, 0, 210, 32, paredS);

        // Local a la derecha y panel de UNIFRANZ a la izquierda
        L.R(214, 4, 236, 28, marco); L.R(215, 5, 235, 27, vidOsc); L.R(215, 22, 235, 27, vidBrillo);
        L.R(20, 4, 68, 16, Col.H(noche ? "#9aa3b5" : "#ffffff"));
        L.R(20, 4, 68, 4, paredS);
        L.R(70, 0, 102, 31, marco); L.R(71, 1, 101, 30, vidOsc); L.R(71, 24, 101, 30, vidBrillo);

        // De noche: manchas de humedad y suciedad en el concreto
        if (noche)
            for (int y = 0; y < L.h; y++)
                for (int x = 0; x < L.w; x++)
                {
                    Color c = L.G(x, y);
                    if (c.a < 0.5f || Lienzo.Igual(c, luz) || Lienzo.Igual(c, luzB) || Lienzo.Igual(c, interior) || Lienzo.Igual(c, interiorB)) continue;
                    float m = Lienzo.Manchas(x, y * 0.7f, 256, 77);
                    L.Multiplicar(x, y, 0.86f + 0.2f * m);
                }

        L.Borde(Col.H("#14161c"));
        return Arte.Crear(k, L, Arte.PivotPies);
    }

    // Cielo de La Paz con el Illimani al fondo (320x200 px, se dibuja a 1,6x)
    public const float EscalaCielo = 1.6f;
    public static Sprite Cielo(bool noche)
    {
        Sprite s;
        string k = "cielo_lapaz3_" + noche;
        if (Arte.EnCache(k, out s)) return s;
        // 960 px de ancho (96 m en el mundo): alcanza para pantallas muy anchas sin bordes negros.
        // El dibujo original (320 px) queda en el centro: OX corre todo 320 px a la derecha.
        const int W = 960, H = 200, OX = 320;
        Lienzo L = new Lienzo(W, H);
        Color arriba = Col.H(noche ? "#05070f" : "#4ea3dc"), abajo = Col.H(noche ? "#1c2645" : "#cfe8f7");
        for (int y = 0; y < H; y++) L.R(0, y, W - 1, y, Col.Mezcla(abajo, arriba, Mathf.Pow(y / (float)H, 0.8f)));
        if (noche)
        {
            for (int i = 0; i < 270; i++)
            {
                int x = (int)(Azar(i * 3 + 1) * (W - 1)), y = 90 + (int)(Azar(i * 5 + 2) * (H - 91));
                L.P(x, y, new Color(0.85f, 0.9f, 1f, 0.2f + Azar(i) * 0.5f));
            }
            // Luna llena con halo (arriba a la derecha)
            float mx = 236f + OX, my = 126f;
            for (int r = 26; r > 9; r -= 3) L.Circulo(mx, my, r, new Color(0.7f, 0.78f, 1f, 0.035f));
            L.Circulo(mx, my, 9f, Col.H("#e9ecef"));
            L.Circulo(mx - 3f, my + 2f, 2.2f, Col.H("#c9ced8")); L.Circulo(mx + 3f, my - 3f, 1.6f, Col.H("#cfd3dc")); L.P((int)mx + 4, (int)my + 3, Col.H("#d0d4dc"));
            // Nubes oscuras que pasan delante
            for (int i = 0; i < 20; i++)
            {
                float cx = 20f + i * 48f + Azar(i + 50) * 20f, cy = 120f + Azar(i + 60) * 60f;
                L.Elipse(cx, cy, 30f, 4.5f, new Color(0.03f, 0.04f, 0.08f, 0.5f));
                L.Elipse(cx + 12f, cy + 3f, 16f, 3.5f, new Color(0.05f, 0.06f, 0.11f, 0.45f));
            }
        }
        else
        {
            for (int i = 0; i < 15; i++)
            {
                float cx = 30f + i * 66f, cy = 156f + Azar(i) * 28f;
                L.Elipse(cx, cy, 20f, 6f, new Color(1f, 1f, 1f, 0.85f));
                L.Elipse(cx + 10f, cy + 4f, 12f, 6f, new Color(1f, 1f, 1f, 0.9f));
            }
        }
        // Illimani (tres picos nevados)
        Color roca = Col.H(noche ? "#232b45" : "#7f8fa8"), nieve = Col.H(noche ? "#7f8bb0" : "#ffffff");
        float[] picos = { 224f + OX, 256f + OX, 292f + OX };
        float[] altos = noche ? new[] { 84f, 100f, 90f } : new[] { 60f, 76f, 66f };
        for (int x = 0; x < W; x++)
        {
            float h = 12f;
            for (int p = 0; p < picos.Length; p++) h = Mathf.Max(h, altos[p] - Mathf.Abs(x - picos[p]) * 0.75f + Mathf.Sin(x * 0.9f) * 1.2f);
            for (int y = 0; y < (int)h; y++) L.P(x, y, y > h - 16f ? (Azar(x * 7 + y) < 0.04f ? roca : nieve) : roca);
        }
        // Laderas de La Paz llenas de lucecitas (las casas de los cerros)
        if (noche)
        {
            Color cerro = Col.H("#10142a");
            for (int x = 0; x < W; x++)
            {
                float h = 40f + 18f * Mathf.Sin(x * 0.022f + 1.2f) + 6f * Mathf.Sin(x * 0.085f);
                for (int y = 0; y < (int)h; y++) L.P(x, y, cerro);
                for (int y = 2; y < (int)h - 2; y++)
                {
                    float a = Azar(x * 131 + y * 17);
                    float dens = 0.05f * (1f - y / h * 0.6f);
                    if (a < dens) L.P(x, y, a < dens * 0.25f ? Col.H("#ffe2a6") : Col.H("#c9853c"));
                    else if (a < dens * 1.3f) L.P(x, y, Col.H("#5a6a95"));
                }
            }
        }
        return Arte.Crear(k, L, Arte.PivotPies);
    }
}
