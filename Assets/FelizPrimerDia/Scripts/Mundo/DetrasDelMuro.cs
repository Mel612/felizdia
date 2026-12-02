using System.Collections.Generic;
using UnityEngine;

// =====================================================================
//  DETRÁS DE LA PARED (vista 3/4)
//  Cada muro con frente visible registra la franja que queda "detrás" de él.
//  Si los pies de un personaje están ahí, se dibuja por debajo de la pared:
//  el muro lo tapa y solo asoma la cabeza (el pelo) por encima.
// =====================================================================
public static class DetrasDelMuro
{
    static readonly List<Rect> zonas = new List<Rect>();
    public const int Orden = -1700;              // debajo de paredes (-1500), placas y afiches (-1480), sobre el piso (-1900)

    public static void Limpiar() { zonas.Clear(); }
    public static void Registrar(Rect r) { if (r.width > 0f && r.height > 0f) zonas.Add(r); }

    public static bool Esta(Vector2 pies)
    {
        for (int i = 0; i < zonas.Count; i++) if (zonas[i].Contains(pies)) return true;
        return false;
    }
}
