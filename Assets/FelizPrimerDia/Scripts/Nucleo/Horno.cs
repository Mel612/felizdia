using System.Collections.Generic;
using UnityEngine;

// Horno: conecta el código con la escena ya dibujada.
// Cuando se construyen las escenas en el editor, el juego se arma una vez y cada pared,
// mueble, cartel o texto queda guardado en la escena con un identificador fijo
// (componente IdHorneado).
// Al jugar, antes de crear un objeto, el código busca en la escena uno con el mismo
// identificador y, si existe, usa ese. Por eso los cambios hechos a mano en el editor
// (mover una mesa, cambiar un sprite) se respetan.
// Los identificadores tienen la forma "contexto/número", por ejemplo "Mapa/153":
// el número es el orden en que el código crea los objetos dentro de ese contexto.
public static class Horno
{
    // Nombre del objeto raíz que contiene el mundo dibujado.
    public const string NombreRaiz = "Mundo";
    public const string NombreRaizAntiguo = "MUNDO DIBUJADO (escena)";   // nombre usado en escenas más antiguas

    // Versión del arte. Si la escena se construyó con otra versión, los objetos ya no
    // coinciden con el código y el juego arma todo por código en vez de usar la escena.
    // Se aumenta cada vez que cambia el orden o la cantidad de objetos del mapa.
    public const string VersionArte = "arte19";
    public static string NombreVersion { get { return "version_" + VersionArte; } }

    // true mientras el editor está construyendo la escena.
    public static bool Horneando;

    // Objetos de la escena por id, la pila de contextos con su contador y el nivel de suspensión.
    static Dictionary<string, GameObject> existentes;
    static readonly Stack<string> contextos = new Stack<string>();
    static readonly Stack<int> contadores = new Stack<int>();
    static int suspendido;

    // Cuántos objetos se tomaron de la escena y cuántos faltaban (para detectar escenas desactualizadas).
    public static int Reutilizados, Faltantes;

    public static bool HayEscenaDibujada { get { return existentes != null && existentes.Count > 0; } }

    // Reúne todos los objetos con IdHorneado de la escena. Se llama al empezar el juego.
    public static void Cargar(Transform raiz)
    {
        existentes = new Dictionary<string, GameObject>();
        Reutilizados = Faltantes = 0;
        contextos.Clear();
        contadores.Clear();
        suspendido = 0;
        if (raiz == null) return;
        foreach (IdHorneado id in raiz.GetComponentsInChildren<IdHorneado>(true))
            if (!string.IsNullOrEmpty(id.id) && !existentes.ContainsKey(id.id)) existentes[id.id] = id.gameObject;
    }

    // Deja de usar la escena dibujada (todo se creará por código).
    public static void Olvidar()
    {
        existentes = null;
        contextos.Clear();
        contadores.Clear();
        suspendido = 0;
    }

    // Empezar y Terminar abren y cierran un contexto, como "Mapa" o "Historia".
    // Cada contexto numera sus objetos desde cero.
    public static void Empezar(string contexto)
    {
        contextos.Push(contexto);
        contadores.Push(0);
    }

    public static void Terminar()
    {
        if (contextos.Count == 0) return;
        contextos.Pop();
        contadores.Pop();
    }

    // Mientras está suspendido, lo que se crea (personajes, efectos) no se guarda ni se busca en la escena.
    public static void Suspender() { suspendido++; }
    public static void Reanudar() { if (suspendido > 0) suspendido--; }

    static bool Activo { get { return contextos.Count > 0 && suspendido == 0; } }

    // Calcula el id del siguiente objeto y devuelve el de la escena si existe, o null si hay que crearlo.
    public static GameObject Siguiente(out string id)
    {
        id = null;
        if (!Activo) return null;
        int n = contadores.Pop();
        contadores.Push(n + 1);
        id = contextos.Peek() + "/" + n;
        GameObject g;
        if (existentes != null && existentes.TryGetValue(id, out g) && g != null)
        {
            Reutilizados++;
            return g;
        }
        if (HayEscenaDibujada) Faltantes++;
        return null;
    }

    // Igual que Siguiente, pero devuelve directamente el componente que se necesita.
    public static T Reusar<T>(out string id) where T : Component
    {
        GameObject g = Siguiente(out id);
        if (g == null) return null;
        T c = g.GetComponent<T>();
        if (c == null) { Reutilizados--; Faltantes++; }
        return c;
    }

    // Al construir la escena, guarda el id en el objeto recién creado.
    public static void Marcar(GameObject go, string id)
    {
        if (id == null || !Horneando) return;
        IdHorneado m = go.GetComponent<IdHorneado>();
        if (m == null) m = go.AddComponent<IdHorneado>();
        m.id = id;
    }
}
