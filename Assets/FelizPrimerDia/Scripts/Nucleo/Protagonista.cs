using UnityEngine;

// Personaje con el que se juega: Valeria (historia principal) o Mateo (nivel extra).
// Mateo se desbloquea cuando Valeria llega a un final que rompe el bucle, y ese
// desbloqueo queda guardado en PlayerPrefs.
public enum Quien { Valeria, Mateo }

public static class Protagonista
{
    // Personaje elegido en la partida actual.
    public static Quien Actual = Quien.Valeria;
    public static bool EsMateo { get { return Actual == Quien.Mateo; } }
    public static string Nombre { get { return EsMateo ? "Mateo" : "Valeria"; } }
    public static SpritesPersonaje Sprites { get { return EsMateo ? Arte.Mateo() : Arte.Valeria(); } }

    // Indica si Mateo ya fue desbloqueado en esta computadora.
    public static bool MateoDesbloqueado
    {
        get { try { return PlayerPrefs.GetInt("fpd_mateo", 0) == 1; } catch { return false; } }
    }

    // Desbloquea a Mateo. Devuelve true solo la primera vez.
    public static bool DesbloquearMateo()
    {
        if (MateoDesbloqueado) return false;
        try { PlayerPrefs.SetInt("fpd_mateo", 1); PlayerPrefs.Save(); } catch { }
        return true;
    }

    // Al iniciar el juego, siempre se empieza con Valeria.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void AlIniciar() { Actual = Quien.Valeria; }
}
