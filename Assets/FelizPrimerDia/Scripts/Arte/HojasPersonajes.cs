using System.Collections.Generic;
using UnityEngine;

// =====================================================================
//  HOJAS DE PERSONAJES DIBUJADAS (PNG)
//
//  Si existe Assets/FelizPrimerDia/Resources/Personajes/<Nombre>_caminar.png,
//  el personaje usa esa hoja en vez del pixel art generado por código.
//
//  Formato de la hoja: 4 columnas x 4 filas, cada cuadro de 96 x 144 px.
//    Fila 1 (arriba): de frente   · Fila 2: hacia la izquierda
//    Fila 3: hacia la derecha     · Fila 4 (abajo): de espaldas
//    Columnas: 1 pie derecho adelante · 2 de pie · 3 pie izquierdo adelante · 4 de pie
//  Los pies van a 4 px del borde inferior de cada cuadro, centrados.
// =====================================================================
public static class HojasPersonajes
{
    public const int AnchoCuadro = 96, AltoCuadro = 144;
    public const float PPU = 76f;               // 132 px de alto = 1,74 m
    const float PiesDesdeAbajo = 4f;
    const float PiesBajoElCentro = 0.75f;      // igual que los sprites anteriores (sombra y colisión no cambian)

    static readonly Dictionary<string, SpritesPersonaje> cache = new Dictionary<string, SpritesPersonaje>();
    static readonly HashSet<string> faltan = new HashSet<string>();

    // Poses de las persecuciones: Resources/Personajes/<Nombre>_salto.png (cuadro de 144x144, mirando a la derecha)
    static Sprite Pose(string nombre, string pose)
    {
        Texture2D t = Resources.Load<Texture2D>("Personajes/" + nombre + "_" + pose);
        if (t == null) return null;
        t.filterMode = FilterMode.Point;
        float pivY = (PiesDesdeAbajo + PiesBajoElCentro * PPU) / t.height;
        Sprite s = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, pivY), PPU, 0, SpriteMeshType.FullRect);
        s.name = "pose_" + nombre + "_" + pose;
        return s;
    }

    // Carrera: Resources/Personajes/<Nombre>_correr.png (4x4 cuadros de 128x144; filas abajo, izquierda, derecha, arriba)
    static void CargarCarrera(string nombre, SpritesPersonaje sp)
    {
        Texture2D t = Resources.Load<Texture2D>("Personajes/" + nombre + "_correr");
        if (t == null) return;
        t.filterMode = FilterMode.Point;
        t.wrapMode = TextureWrapMode.Clamp;
        int cw = t.width / 4, ch = t.height / 4;
        Vector2 pivote = new Vector2(0.5f, (PiesDesdeAbajo + PiesBajoElCentro * PPU) / ch);
        Sprite[][] filas = new Sprite[4][];
        for (int f = 0; f < 4; f++)
        {
            filas[f] = new Sprite[4];
            for (int c = 0; c < 4; c++)
            {
                Sprite s = Sprite.Create(t, new Rect(c * cw, t.height - (f + 1) * ch, cw, ch), pivote, PPU, 0, SpriteMeshType.FullRect);
                s.name = "correr_" + nombre + "_" + f + "_" + c;
                filas[f][c] = s;
            }
        }
        sp.correrAbajo = filas[0]; sp.correrIzq = filas[1]; sp.correrLado = filas[2]; sp.correrArriba = filas[3];
    }

    public static bool Existe(string nombre) { return Cargar(nombre) != null; }

    // Devuelve los sprites del personaje o null si no hay hoja.
    public static SpritesPersonaje Cargar(string nombre)
    {
        SpritesPersonaje sp;
        if (cache.TryGetValue(nombre, out sp)) return sp;
        if (faltan.Contains(nombre)) return null;
        Texture2D t = Resources.Load<Texture2D>("Personajes/" + nombre + "_caminar");
        if (t == null || t.width < AnchoCuadro * 4 || t.height < AltoCuadro * 4) { faltan.Add(nombre); return null; }
        t.filterMode = FilterMode.Point;
        t.wrapMode = TextureWrapMode.Clamp;

        // El pivote deja los pies 0,75 m debajo del centro del objeto (como antes)
        float pivY = (PiesDesdeAbajo + PiesBajoElCentro * PPU) / AltoCuadro;
        Vector2 pivote = new Vector2(0.5f, pivY);
        Sprite[,] c = new Sprite[4, 4];
        for (int f = 0; f < 4; f++)
            for (int col = 0; col < 4; col++)
            {
                // En la textura de Unity la fila 1 (frente) está arriba: y cuenta desde abajo
                Rect r = new Rect(col * AnchoCuadro, t.height - (f + 1) * AltoCuadro, AnchoCuadro, AltoCuadro);
                Sprite s = Sprite.Create(t, r, pivote, PPU, 0, SpriteMeshType.FullRect);
                s.name = "hoja_" + nombre + "_" + f + "_" + col;
                c[f, col] = s;
            }
        sp = new SpritesPersonaje();
        sp.hoja = true;
        // [0] de pie, [1] y [2] pasos (el resto del juego usa estos tres)
        for (int f = 0; f < 4; f++)
        {
            Sprite[] set = new[] { c[f, 1], c[f, 0], c[f, 2] };
            if (f == 0) sp.abajo = set;
            else if (f == 1) sp.izquierda = set;
            else if (f == 2) sp.lado = set;
            else sp.arriba = set;
        }
        // Poses de las persecuciones laterales (mientras no haya hoja propia): cuadros de perfil
        sp.salto = Pose(nombre, "salto") ?? c[2, 0];
        sp.agachada = Pose(nombre, "agachada") ?? c[2, 3];
        sp.ataque = Pose(nombre, "ataque") ?? c[2, 2];
        sp.golpe = Pose(nombre, "golpe") ?? c[2, 0];
        CargarCarrera(nombre, sp);
        // Hojas con un solo dibujo repetido (extras): no tienen pasos, así que se quedan quietos
        sp.animada = !nombre.StartsWith("Extra");
        cache[nombre] = sp;
        return sp;
    }
}
