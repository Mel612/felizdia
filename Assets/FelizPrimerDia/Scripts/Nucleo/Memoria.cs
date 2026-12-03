using System.Collections.Generic;
using UnityEngine;

// Memoria de la protagonista, dividida en dos partes:
// - Recuerdos: lo que aprende. Se conservan aunque muera y el día vuelva a empezar.
// - Del día: sellos, pruebas y objetos. Se borran cada vez que empieza un día nuevo.
public static class Memoria
{
    // Recuerdos: un conjunto para buscar rápido y una lista para mantener el orden en que se aprendieron.
    static readonly HashSet<string> recuerdos = new HashSet<string>();
    static readonly List<string> ordenRecuerdos = new List<string>();
    // Objetos y logros del día actual.
    static readonly HashSet<string> delDia = new HashSet<string>();

    // Contadores del bucle: número de día, muertes y escapes. El Pepino usa estos datos para volverse más difícil.
    public static int Dia = 1;
    public static int Muertes = 0;
    public static int Escapes = 0;

    // Recuerdos (se conservan entre bucles)
    // Indica si ya se aprendió algo.
    public static bool Sabe(string id) { return recuerdos.Contains(id); }

    // Guarda un recuerdo nuevo. Devuelve true solo si no se sabía antes.
    public static bool Aprender(string id)
    {
        if (string.IsNullOrEmpty(id) || !recuerdos.Add(id)) return false;
        ordenRecuerdos.Add(id);
        return true;
    }

    public static IList<string> Recuerdos { get { return ordenRecuerdos; } }

    // Objetos del día (se pierden al morir)
    // Tiene, Obtener y Quitar revisan, agregan y quitan un objeto del día.
    public static bool Tiene(string id) { return delDia.Contains(id); }
    public static bool Obtener(string id) { return !string.IsNullOrEmpty(id) && delDia.Add(id); }
    public static void Quitar(string id) { delDia.Remove(id); }

    // Cuenta cuántos de estos objetos se tienen hoy (por ejemplo, cuántos sellos).
    public static int Cuantos(params string[] ids)
    {
        int n = 0;
        foreach (string id in ids) if (delDia.Contains(id)) n++;
        return n;
    }

    // Cuenta cuántos de estos recuerdos ya se aprendieron.
    public static int CuantosRecuerdos(params string[] ids)
    {
        int n = 0;
        foreach (string id in ids) if (recuerdos.Contains(id)) n++;
        return n;
    }

    public static IEnumerable<string> DelDia { get { return delDia; } }

    // Reemplaza toda la memoria con los datos de una partida guardada.
    public static void Restaurar(IList<string> listaRecuerdos, IList<string> listaDelDia, int dia, int muertes, int escapes)
    {
        BorrarTodo();
        if (listaRecuerdos != null) foreach (string id in listaRecuerdos) Aprender(id);
        if (listaDelDia != null) foreach (string id in listaDelDia) Obtener(id);
        Dia = Mathf.Max(1, dia);
        Muertes = muertes;
        Escapes = escapes;
    }

    // Guarda un valor que debe recordarse entre bucles, con la forma "prefijo" + valor.
    // Si ya había un valor con el mismo prefijo, lo reemplaza.
    // Ejemplo: Fijar("estrado_min_", "11") y luego Valor("estrado_min_") devuelve "11".
    public static void Fijar(string prefijo, string valor)
    {
        foreach (string id in new List<string>(ordenRecuerdos))
            if (id.StartsWith(prefijo)) Olvidar(id);
        Aprender(prefijo + valor);
    }

    // Devuelve el último valor guardado con ese prefijo, o null si no hay ninguno.
    public static string Valor(string prefijo)
    {
        for (int i = ordenRecuerdos.Count - 1; i >= 0; i--)
            if (ordenRecuerdos[i].StartsWith(prefijo)) return ordenRecuerdos[i].Substring(prefijo.Length);
        return null;
    }

    // Borra un recuerdo u objeto (lo usa, por ejemplo, el tutorial).
    public static void Olvidar(string id)
    {
        recuerdos.Remove(id);
        ordenRecuerdos.Remove(id);
        delDia.Remove(id);
    }

    // Empieza un día nuevo: se pierden los objetos del día y se conservan los recuerdos.
    public static void NuevoDia()
    {
        delDia.Clear();
        Dia++;
    }

    // Borra toda la memoria (partida nueva).
    public static void BorrarTodo()
    {
        recuerdos.Clear();
        ordenRecuerdos.Clear();
        delDia.Clear();
        Dia = 1;
        Muertes = 0;
        Escapes = 0;
    }

    // Limpia la memoria cada vez que se inicia el juego, incluso si en el editor está desactivado "Domain Reload".
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void AlIniciar() { BorrarTodo(); }
}

// Nombres fijos que se usan en todo el juego para guardar sellos, pruebas y objetos.
// Tenerlos aquí evita errores al escribirlos.
public static class Ids
{
    // Los 4 sellos del Pasaporte de Carreras.
    public const string SelloMedicina = "sello_medicina";
    public const string SelloDerecho = "sello_derecho";
    public const string SelloPeriodismo = "sello_periodismo";
    public const string SelloSistemas = "sello_sistemas";
    public static readonly string[] Sellos = { SelloMedicina, SelloDerecho, SelloPeriodismo, SelloSistemas };

    // Las 4 pruebas que se consiguen al sobrevivir a cada facultad.
    public const string PruebaHistoria = "prueba_historia";
    public const string PruebaExpediente = "prueba_expediente";
    public const string PruebaGrabacion = "prueba_grabacion";
    public const string PruebaRegistros = "prueba_registros";
    public static readonly string[] Pruebas = { PruebaHistoria, PruebaExpediente, PruebaGrabacion, PruebaRegistros };

    // Las 4 charlas con Camila (se recuerdan entre bucles).
    public static readonly string[] CharlasCamila = { "camila_1", "camila_2", "camila_3", "camila_4" };

    // Las 8 grabaciones de Camila (se recuerdan entre bucles).
    public static readonly string[] Audios = { "audio_1", "audio_2", "audio_3", "audio_4", "audio_5", "audio_6", "audio_7", "audio_8" };

    // Los objetos de la ofrenda para la ñatita (son del día).
    public static readonly string[] Ofrenda = { "ofrenda_flores", "ofrenda_coca", "ofrenda_vela" };
}
