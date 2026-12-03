using System.Collections.Generic;
using UnityEngine;

// Personajes detrás de una pared (vista 3/4).
// Cada pared con frente visible registra la franja que queda detrás de ella.
// Si los pies de un personaje están en esa franja, se dibuja por debajo de la pared:
// la pared lo tapa y solo se ve su cabeza por encima.
public static class DetrasDelMuro
{
    // Franjas registradas en el piso actual.
    static readonly List<Rect> zonas = new List<Rect>();
    public const int Orden = -1700;   // debajo de las paredes (-1500) y los afiches (-1480), encima del piso (-1900)

    public static void Limpiar() { zonas.Clear(); }
    public static void Registrar(Rect r) { if (r.width > 0f && r.height > 0f) zonas.Add(r); }

    // Indica si unos pies están detrás de alguna pared.
    public static bool Esta(Vector2 pies)
    {
        for (int i = 0; i < zonas.Count; i++) if (zonas[i].Contains(pies)) return true;
        return false;
    }
}
