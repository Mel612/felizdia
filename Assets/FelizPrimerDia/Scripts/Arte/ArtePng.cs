using System.Collections.Generic;
using UnityEngine;

// Arte dibujado (PNG). Si existe un PNG en Resources para un sprite, el juego usa ese dibujo
// en vez del pixel art generado por código. El tamaño en el mundo se ajusta al del sprite
// original (por ancho o por alto) y se conserva el pivote, así las colisiones y la posición
// de los muebles no cambian.
// Carpetas: Arte (muebles), Objetos (objetos e íconos), Suelos (pisos y paredes),
// Fondos (ilustraciones), Retratos (caras de los diálogos) y Personajes (hojas de animación).
public static class ArtePng
{
    // Regla de reemplazo: archivo, cómo se ajusta ('w' por ancho, 'h' por alto) y un factor de tamaño.
    struct Regla { public string ruta; public char modo; public float factor; public Regla(string r, char m, float f) { ruta = r; modo = m; factor = f; } }

    // Reemplazos por nombre exacto del sprite original.
    static readonly Dictionary<string, Regla> exactas = new Dictionary<string, Regla>
    {
        { "planta", new Regla("Arte/Planta", 'w', 1.4f) },
        { "arbol", new Regla("Arte/Arbol", 'w', 0.9f) },
        { "mesa_redonda", new Regla("Arte/Salas/MesaCafeteria", 'w', 0.8f) },
        { "camilla", new Regla("Arte/Salas/CamillaSimulacion", 'w', 1.3f) },
        { "estante", new Regla("Arte/Salas/EstanteBiblioteca", 'w', 0.85f) },
        { "casillero", new Regla("Arte/Casillero", 'h', 1f) },
        { "rack", new Regla("Arte/Salas/RackServidor", 'h', 1f) },
        { "ups", new Regla("Arte/Salas/UPS", 'h', 1.1f) },
        { "camaratv", new Regla("Arte/Salas/CamaraTV", 'h', 1.1f) },
        { "reflector", new Regla("Arte/Salas/Reflector", 'h', 1.8f) },
        { "banca", new Regla("Arte/Banca", 'w', 0.75f) },
        { "butaca", new Regla("Arte/Butaca", 'w', 1f) },
        { "butaca_lado", new Regla("Arte/ButacaLado", 'h', 1f) },
        { "mostrador", new Regla("Arte/Salas/MostradorIngreso", 'w', 1f) },
        { "pizarra", new Regla("Arte/Salas/Pizarra", 'w', 1f) },
        { "basurero", new Regla("Arte/Basurero", 'h', 1.4f) },
        { "sillon_dental", new Regla("Arte/Salas/SillonDental", 'w', 1.2f) },
        { "mesa_lab", new Regla("Arte/Salas/MesaLaboratorio", 'w', 1f) },
        { "mesa_lado", new Regla("Arte/MesaLado", 'h', 1f) },
        { "cama", new Regla("Arte/Cama", 'w', 1f) },
        { "cama_lado", new Regla("Arte/CamaLado", 'w', 1f) },
        { "microfono", new Regla("Arte/Salas/MicrofonoBrazo", 'h', 1f) },
        { "escaleras", new Regla("Arte/Salas/Escaleras", 'w', 1f) },
        { "ascensor", new Regla("Arte/Salas/Ascensor", 'w', 1f) },
        { "afiche2_4", new Regla("Arte/Afiche", 'w', 1.8f) },
        { "caja", new Regla("Arte/Caja", 'w', 1f) },
        { "carrito", new Regla("Arte/Carrito", 'h', 1f) },
        { "ducto", new Regla("Arte/DuctoTecho", 'w', 1f) },
        { "lampara", new Regla("Arte/LamparaTecho", 'w', 1f) },
        { "persiana", new Regla("Arte/Persiana", 'w', 1f) },
        { "salida", new Regla("Arte/LetreroSalida", 'w', 1f) },
        { "silla_lado", new Regla("Arte/SillaLado", 'h', 1f) },
        { "cuchillo", new Regla("Arte/Cuchillo", 'w', 1.1f) },
        { "bisturi", new Regla("Arte/Bisturi", 'w', 1f) },
        { "mazo", new Regla("Arte/Mazo", 'w', 1f) },
        { "maquina_escribir", new Regla("Objetos/MaquinaEscribir", 'w', 1f) },
        { "botella", new Regla("Objetos/Botella", 'h', 1f) },
        { "vidrios", new Regla("Objetos/Vidrios", 'w', 1f) },
        { "celular", new Regla("Objetos/Celular", 'h', 1f) },
        { "natita", new Regla("Objetos/Natita", 'w', 1f) },
        { "vela", new Regla("Objetos/Vela", 'h', 1f) },
        { "mascara", new Regla("Objetos/Mascara", 'w', 1f) },
        { "mochila", new Regla("Objetos/Mochila", 'w', 1f) },
        { "ramo", new Regla("Objetos/Ramo", 'h', 1f) },
        { "laptop", new Regla("Objetos/Laptop", 'w', 1f) },
    };

    // Reemplazos por comienzo del nombre (para familias de sprites).
    static readonly Dictionary<string, Regla> prefijos = new Dictionary<string, Regla>
    {
        { "escritorio_True", new Regla("Arte/EscritorioPC", 'w', 1f) },
        { "escritorio_False", new Regla("Arte/Escritorio", 'w', 1f) },
        { "silla_", new Regla("Arte/Silla", 'w', 1f) },
        { "mesalarga_", new Regla("Arte/MesaLarga", 'w', 1f) },
        { "sofa_", new Regla("Arte/Salas/SofaPsicologia", 'w', 1f) },
        { "alfombrilla_", new Regla("Arte/Alfombrilla", 'w', 1f) },
        { "puerta_", new Regla("Arte/Puerta", 'h', 1f) },
        { "ventana_", new Regla("Arte/VentanaIllimani", 'w', 1f) },
        { "silueta_", new Regla("Arte/Silueta", 'h', 1f) },
    };

    // Texturas ya cargadas y archivos que no existen (para no buscarlos otra vez).
    static readonly Dictionary<string, Texture2D> texturas = new Dictionary<string, Texture2D>();
    static readonly HashSet<string> faltan = new HashSet<string>();

    // Carga una textura de Resources, o null si no existe.
    public static Texture2D Textura(string ruta)
    {
        Texture2D t;
        if (texturas.TryGetValue(ruta, out t) && t != null) return t;
        if (faltan.Contains(ruta)) return null;
        t = Resources.Load<Texture2D>(ruta);
        if (t == null) { faltan.Add(ruta); return null; }
        t.filterMode = FilterMode.Point;
        texturas[ruta] = t;
        return t;
    }

    // Busca un PNG que reemplace al sprite "clave" (de ancho x alto unidades). Devuelve null si no hay.
    public static Sprite Reemplazo(string clave, float ancho, float alto, Vector2 pivote)
    {
        if (string.IsNullOrEmpty(clave)) return null;
        Regla r;
        // Computadoras de Sistemas: un dibujo por color de pantalla (cian normal, rojo con el Pepino, verde)
        if (clave.StartsWith("escritorio_True"))
        {
            string col = clave.Substring(15).ToUpper();
            string pc = col.Contains("D00000") || col.Contains("FF3B3B") ? "PC_Rojo" : col.Contains("7BD389") || col.Contains("9BE15D") || col.Contains("80ED99") ? "PC_Verde" : "PC_Cian";
            Texture2D tpc = Textura("Arte/Salas/" + pc);
            if (tpc != null)
            {
                Sprite spc = Sprite.Create(tpc, new Rect(0, 0, tpc.width, tpc.height), pivote, tpc.width / ancho, 0, SpriteMeshType.FullRect);
                spc.name = clave;
                return spc;
            }
        }
        bool hay = exactas.TryGetValue(clave, out r);
        if (!hay)
            foreach (KeyValuePair<string, Regla> kv in prefijos)
                if (clave.StartsWith(kv.Key)) { r = kv.Value; hay = true; break; }
        if (!hay) return null;
        Texture2D t = Textura(r.ruta);
        if (t == null) return null;
        float ppu = r.modo == 'h' ? t.height / (alto * r.factor) : t.width / (ancho * r.factor);
        Sprite s = Sprite.Create(t, new Rect(0, 0, t.width, t.height), pivote, ppu, 0, SpriteMeshType.FullRect);
        s.name = clave;
        return s;
    }

    // Un PNG completo con un ancho dado en el mundo (fondos y objetos sueltos).
    public static Sprite PorAncho(string ruta, float ancho, Vector2 pivote)
    {
        Texture2D t = Textura(ruta);
        if (t == null) return null;
        Sprite s = Sprite.Create(t, new Rect(0, 0, t.width, t.height), pivote, t.width / ancho, 0, SpriteMeshType.FullRect);
        s.name = ruta.Replace('/', '_');
        return s;
    }

    // Textura de piso o pared para repetir (tam es lo que mide un cuadro en el mundo).
    public static Sprite Mosaico(string nombre, float tam) { return Mosaico(nombre, tam, new Vector2(0.5f, 0.5f)); }

    public static Sprite Mosaico(string nombre, float tam, Vector2 pivote)
    {
        Texture2D t = Textura("Suelos/" + nombre);
        if (t == null) return null;
        t.wrapMode = TextureWrapMode.Repeat;
        Sprite s = Sprite.Create(t, new Rect(0, 0, t.width, t.height), pivote, t.height / tam, 0, SpriteMeshType.FullRect);
        s.name = "png_" + nombre;
        return s;
    }

    // Retrato para los diálogos (Resources/Retratos/<Nombre>.png).
    static readonly Dictionary<string, Sprite> retratos = new Dictionary<string, Sprite>();
    public static Sprite Retrato(string nombre)
    {
        Sprite ya;
        if (retratos.TryGetValue(nombre, out ya) && ya != null) return ya;
        Texture2D t = Textura("Retratos/" + nombre);
        if (t == null) return null;
        t.filterMode = FilterMode.Point;
        Sprite s = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        s.name = "retrato_" + nombre;
        retratos[nombre] = s;
        return s;
    }

    // Nombre de archivo a partir de un nombre con tildes o con la carrera entre paréntesis:
    // "Joaquín (Radio)" da "Joaquin", "Don Teodoro" da "Teodoro" e "Ing. Vargas" da "IngVargas".
    public static string Clave(string nombre)
    {
        if (string.IsNullOrEmpty(nombre)) return "";
        string n = nombre;
        int par = n.IndexOf('(');
        if (par > 0) n = n.Substring(0, par);
        n = n.Trim();
        if (n.StartsWith("Don ")) n = n.Substring(4);
        if (n.StartsWith("Doña ")) n = n.Substring(5);
        if (n.StartsWith("Ing. ")) n = "Ing" + n.Substring(5);
        int esp = n.IndexOf(' ');
        if (esp > 0 && !n.StartsWith("Ing")) n = n.Substring(0, esp);
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        foreach (char ch in n)
        {
            switch (ch)
            {
                case 'á': sb.Append('a'); break; case 'é': sb.Append('e'); break; case 'í': sb.Append('i'); break;
                case 'ó': sb.Append('o'); break; case 'ú': sb.Append('u'); break; case 'ñ': sb.Append('n'); break;
                case 'Á': sb.Append('A'); break; case 'É': sb.Append('E'); break; case 'Í': sb.Append('I'); break;
                case 'Ó': sb.Append('O'); break; case 'Ú': sb.Append('U'); break;
                default: if (char.IsLetterOrDigit(ch)) sb.Append(ch); break;
            }
        }
        return sb.ToString();
    }
}
