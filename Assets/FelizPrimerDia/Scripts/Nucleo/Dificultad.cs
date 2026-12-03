using UnityEngine;

// Dificultades que se pueden elegir al empezar.
public enum Nivel { Cachimbo, Universitario, Titulacion, Pesadilla }

// Nivel de las pruebas académicas que piden los guías de cada facultad.
public enum NivelReto { Basico, Intermedio, Avanzado }

// Dificultad y modo de juego, que se eligen al empezar la partida:
// - Cachimbo: Pepino lento que no aprende, más tiempo, pistas extra y objetivo marcado.
// - Universitario: dificultad normal.
// - Titulación: Pepino más rápido, ve más lejos y hay menos tiempo.
// - Pesadilla: solo 5 bucles y 6 Pepinos en la fiesta.
// El modo Contrarreloj mide el tiempo real de toda la partida y guarda el récord.
public static class Dificultad
{
    public static Nivel Actual = Nivel.Universitario;
    public static bool Contrarreloj;
    public static bool Elegida;   // true cuando ya se eligió la dificultad en esta partida
    public static float TiempoTotal;   // segundos reales jugados (modo contrarreloj)

    // Nombre, color y descripción de cada dificultad, en el mismo orden del enum Nivel.
    public static readonly string[] Nombres = { "CACHIMBO", "UNIVERSITARIO", "TITULACIÓN", "PESADILLA" };
    public static readonly string[] Colores = { "#7bd389", "#ffd166", "#f4a261", "#ff4d4d" };
    public static readonly string[] Descripciones =
    {
        "Fácil. El Pepino es lento y no aprende. Más tiempo en los minijuegos.\nUna pista extra cada vez que mueres y el pasaporte te dice a dónde ir.",
        "Normal. Como fue pensado el juego. El Pepino aprende de tus muertes.",
        "Difícil. El Pepino es más rápido, ve más lejos y aprende más rápido.\nMenos tiempo en los minijuegos.",
        "Solo tienes 5 BUCLES para romper el día. En la fiesta hay 6 Pepinos.\nEl Pepino es rapidísimo. Si se acaban los bucles... final especial."
    };

    public static string Nombre { get { return Nombres[(int)Actual]; } }
    public static string ColorHex { get { return Colores[(int)Actual]; } }

    // Nivel de reto de las pruebas de cada carrera:
    // Cachimbo = básico, Universitario = intermedio, Titulación y Pesadilla = avanzado.
    public static NivelReto Reto { get { return RetoDe(Actual); } }

    // Convierte una dificultad en su nivel de reto.
    public static NivelReto RetoDe(Nivel n)
    {
        if (n == Nivel.Cachimbo) return NivelReto.Basico;
        if (n == Nivel.Universitario) return NivelReto.Intermedio;
        return NivelReto.Avanzado;
    }

    // Nombre y color de cada nivel de reto, para mostrarlos en pantalla.
    public static readonly string[] NombresReto = { "BÁSICO", "INTERMEDIO", "AVANZADO" };
    public static readonly string[] ColoresReto = { "#7bd389", "#ffd166", "#ff4d4d" };
    public static string NombreReto { get { return NombresReto[(int)Reto]; } }
    public static string ColorReto { get { return ColoresReto[(int)Reto]; } }

    // Devuelve el valor que corresponde al nivel de reto actual.
    // Así cada facultad escribe sus tres versiones en una sola línea.
    public static T SegunReto<T>(T basico, T intermedio, T avanzado)
    {
        switch (Reto)
        {
            case NivelReto.Basico: return basico;
            case NivelReto.Intermedio: return intermedio;
            default: return avanzado;
        }
    }

    // Multiplicadores según la dificultad (Cachimbo, Universitario, Titulación, Pesadilla)
    // Velocidad, alcance de visión del Pepino y velocidad en la persecución de lado.
    public static float VelPepino { get { return new[] { 0.8f, 1f, 1.15f, 1.25f }[(int)Actual]; } }
    public static float VisionPepino { get { return new[] { 0.8f, 1f, 1.2f, 1.25f }[(int)Actual]; } }
    public static float VelPersecucion { get { return new[] { 0.88f, 1f, 1.07f, 1.1f }[(int)Actual]; } }
    // Tiempo para reaccionar en minijuegos y eventos: más de 1 da más tiempo, menos de 1 da menos.
    public static float FactorTiempo { get { return new[] { 1.4f, 1f, 0.8f, 0.75f }[(int)Actual]; } }
    // Cantidad de Pepinos en la fiesta final.
    public static int PepinosFiesta { get { return Actual == Nivel.Pesadilla ? 6 : 4; } }
    public static int BuclesMax { get { return Actual == Nivel.Pesadilla ? 5 : 0; } }   // 0 significa bucles ilimitados
    // En Cachimbo: una pista extra al morir y el objetivo marcado en el pasaporte.
    public static bool PistaExtra { get { return Actual == Nivel.Cachimbo; } }
    public static bool MarcarObjetivo { get { return Actual == Nivel.Cachimbo; } }
    // Cuánto aprende el Pepino con cada muerte (0 = no aprende).
    public static float Escalada { get { return new[] { 0f, 1f, 1.5f, 2f }[(int)Actual]; } }

    // Al iniciar el juego se borra la elección anterior.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void AlIniciar() { Reiniciar(); }

    public static void Reiniciar()
    {
        Elegida = false;
        Contrarreloj = false;
        TiempoTotal = 0f;
    }

    // Ajusta el tiempo de un minijuego según la dificultad. Se llama al empezar cada uno.
    // En el de ritmo también cambia la velocidad y el tamaño de la zona verde.
    public static void Ajustar(Minijuego mj)
    {
        float f = FactorTiempo;
        if (Mathf.Approximately(f, 1f)) return;
        MJOrdenar o = mj as MJOrdenar;
        if (o != null && o.tiempoLimite > 0f) o.tiempoLimite *= f;
        MJPreguntas p = mj as MJPreguntas;
        if (p != null && p.tiempoPorRonda > 0f) p.tiempoPorRonda *= f;
        MJSecuencia s = mj as MJSecuencia;
        if (s != null) s.ventana *= f;
        MJRitmo r = mj as MJRitmo;
        if (r != null) { r.velocidad /= Mathf.Sqrt(f); r.anchoZona = Mathf.Clamp(r.anchoZona * f, 0.08f, 0.3f); }
        MJRespiracion b = mj as MJRespiracion;
        if (b != null) b.aireMaximo *= f;
    }

    // Contrarreloj
    // Convierte segundos al formato mm:ss.
    public static string Formato(float segundos)
    {
        int s = Mathf.FloorToInt(segundos);
        return (s / 60).ToString("00") + ":" + (s % 60).ToString("00");
    }

    // Cada dificultad guarda su propio récord en PlayerPrefs.
    static string ClaveRecord { get { return "fpd_record_" + (int)Actual; } }

    public static float Record
    {
        get { try { return PlayerPrefs.GetFloat(ClaveRecord, 0f); } catch { return 0f; } }
    }

    // Guarda el tiempo si es un récord nuevo y devuelve true en ese caso.
    public static bool GuardarRecord()
    {
        float r = Record;
        if (r > 0f && r <= TiempoTotal) return false;
        try { PlayerPrefs.SetFloat(ClaveRecord, TiempoTotal); PlayerPrefs.Save(); } catch { }
        return true;
    }
}
