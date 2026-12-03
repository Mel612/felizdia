using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// =====================================================================
//  GESTOS DIBUJADOS PARA LOS RECUERDOS
//  Resources/Recuerdos/<Hoja>/01..04.png: cuatro cuadros de un mismo personaje.
//  Los cuadros ya vienen con los pies alineados (mismo tamaño de lienzo y los pies
//  abajo al centro), así que todos usan pivote inferior central y el mismo PPU.
//  El PPU sale de cuánto mide el personaje parado en la hoja (Alto) y cuánto
//  tiene que medir en el mundo, para que todos queden a la misma escala.
//  Si falta la hoja, el recuerdo usa el personaje dibujado por código de antes.
// =====================================================================
public static class Gestos
{
    // Alto en píxeles del personaje parado (cuadro 01) en cada hoja
    static readonly Dictionary<string, int> AltoPx = new Dictionary<string, int>
    {
        { "Abuela_Natitas", 288 }, { "Doctor", 240 }, { "Funcionario", 243 }, { "Pepino_Cinta", 243 },
        { "Seba_Mascara", 292 }, { "Valeria_Chat", 234 },
        { "Camila_Fiesta", 291 }, { "Camila_Bienvenida", 281 }, { "Camila_Clinica", 276 }, { "Camila_Denuncia", 288 },
        { "Camila_Grabacion", 284 }, { "Camila_Fuego", 403 },
        { "Camila_Despertar", 281 },          // está acostada: usa la escala de Camila_Bienvenida (misma hoja)
        { "Estudiante_Azul", 289 }, { "Estudiante_Ocre", 277 }, { "Estudiante_Rojo", 280 }, { "Estudiante_Verde", 274 },
        { "Extras", 417 },
        { "Destello", 1 }, { "Humo", 1 },      // efectos: se escalan por ancho (Efecto)
    };

    // Lo que mide cada uno en el mundo (los personajes del juego miden 1,74)
    public const float Adulto = 1.74f, Camila = 1.68f, Valeria = 1.62f, Abuela = 1.5f, Alto = 1.8f;

    static readonly Dictionary<string, Sprite[]> cache = new Dictionary<string, Sprite[]>();

    public static Sprite[] Cuadros(string hoja, float alto)
    {
        string k = hoja + "@" + alto;
        Sprite[] f;
        if (cache.TryGetValue(k, out f)) return f;
        f = null;
        int px;
        if (!AltoPx.TryGetValue(hoja, out px)) px = 280;
        float ppu = px / alto;
        Sprite[] l = new Sprite[4];
        for (int i = 0; i < 4; i++)
        {
            Texture2D t = ArtePng.Textura("Recuerdos/" + hoja + "/" + (i + 1).ToString("00"));
            if (t == null) { l = null; break; }
            l[i] = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0f), ppu, 0, SpriteMeshType.FullRect);
            l[i].name = hoja + "_" + (i + 1);
        }
        f = l;
        cache[k] = f;
        return f;
    }

    public static bool Hay(string hoja) { return Cuadros(hoja, 1f) != null; }

    // Un personaje dibujado parado en x (piso del set). Sin la hoja: el de código, de lado.
    public static SpriteRenderer Poner(string hoja, float alto, float x, bool espejo, SpritesPersonaje respaldo, int cuadro = 0, int orden = 500)
    {
        Sprite[] f = Cuadros(hoja, alto);
        if (f == null)
        {
            if (respaldo == null) return null;
            SpriteRenderer r = CineFinales.Pj(respaldo, x, espejo);
            r.sortingOrder = orden;
            return r;
        }
        SpriteRenderer sr = CineFinales.Obj(f[Mathf.Clamp(cuadro, 0, 3)], x, 0f, orden);
        sr.flipX = espejo;
        return sr;
    }

    // Cambia al cuadro n (si la hoja existe)
    public static void Cuadro(SpriteRenderer sr, string hoja, float alto, int n)
    {
        Sprite[] f = Cuadros(hoja, alto);
        if (sr != null && f != null) sr.sprite = f[Mathf.Clamp(n, 0, 3)];
    }

    // Reproduce los cuadros desde..hasta UNA vez y se queda en el último (lo que dure el diálogo)
    public static IEnumerator Gesto(Cine c, SpriteRenderer sr, string hoja, float alto, int desde, int hasta, float paso = 0.16f)
    {
        Sprite[] f = Cuadros(hoja, alto);
        if (sr == null || f == null) yield break;
        int d = hasta >= desde ? 1 : -1;
        for (int i = desde; ; i += d)
        {
            sr.sprite = f[Mathf.Clamp(i, 0, 3)];
            if (i == hasta) break;
            if (!c.Saltada) yield return c.Esperar(paso);
        }
    }

    // Lo mismo sin esperar (el gesto pasa mientras sigue el diálogo)
    public static void Hacer(Cine c, SpriteRenderer sr, string hoja, float alto, int desde, int hasta, float paso = 0.16f)
    {
        if (sr == null) return;
        if (c.Saltada) { Cuadro(sr, hoja, alto, hasta); return; }
        c.StartCoroutine(Gesto(c, sr, hoja, alto, desde, hasta, paso));
    }

    // Un extra que va cambiando de gesto solo (burlas, celulares), con su propio ritmo.
    // Termina cuando "seguir" deja de ser verdadero o se salta el recuerdo; queda en "final".
    public static void Gesticular(Cine c, SpriteRenderer sr, string hoja, float alto, int[] orden, float desfase, float ritmo, System.Func<bool> seguir, int final)
    {
        if (sr == null || Cuadros(hoja, alto) == null) return;
        if (c.Saltada) { Cuadro(sr, hoja, alto, final); return; }
        c.StartCoroutine(GesticularCo(c, sr, hoja, alto, orden, desfase, ritmo, seguir, final));
    }

    static IEnumerator GesticularCo(Cine c, SpriteRenderer sr, string hoja, float alto, int[] orden, float desfase, float ritmo, System.Func<bool> seguir, int final)
    {
        yield return c.Esperar(desfase);
        int k = 0;
        float limite = 40f, t = 0f;
        while (!c.Saltada && seguir() && t < limite && sr != null)
        {
            Cuadro(sr, hoja, alto, orden[k % orden.Length]);
            k++;
            float espera = ritmo * Random.Range(0.75f, 1.35f);
            t += espera;
            yield return c.Esperar(espera);
        }
        if (sr != null) Cuadro(sr, hoja, alto, final);
    }

    // Efecto (fuego, humo) en su propio SpriteRenderer, de "ancho" unidades. Empieza apagado.
    static float AltoEfecto(string hoja, float ancho)
    {
        Texture2D t = ArtePng.Textura("Recuerdos/" + hoja + "/01");
        return t == null ? 1f : ancho * AltoPx[hoja] / t.width;
    }

    public static SpriteRenderer Efecto(string hoja, float ancho, float x, float y, int orden)
    {
        Sprite[] f = Cuadros(hoja, AltoEfecto(hoja, ancho));
        if (f == null) return null;
        SpriteRenderer sr = CineFinales.Obj(f[0], x, y, orden);
        sr.enabled = false;
        return sr;
    }

    // Reproduce el efecto 01..04 una vez; al final se apaga, o se queda en el último cuadro
    public static IEnumerator EfectoUnaVez(Cine c, SpriteRenderer sr, string hoja, float ancho, float paso, bool quedar)
    {
        Sprite[] f = Cuadros(hoja, AltoEfecto(hoja, ancho));
        if (sr == null || f == null) yield break;
        sr.enabled = true;
        for (int i = 0; i < 4; i++)
        {
            sr.sprite = f[i];
            if (!c.Saltada) yield return c.Esperar(paso);
        }
        if (!quedar) sr.enabled = false;
    }
}
