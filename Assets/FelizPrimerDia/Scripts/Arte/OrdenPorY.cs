using UnityEngine;

// Orden de dibujo según la altura de los pies: lo que está más abajo en la pantalla se dibuja encima.
// Así un personaje tapa a un mueble si está delante y queda tapado si está detrás.
public class OrdenPorY : MonoBehaviour
{
    public bool dinamico;   // true para personajes que se mueven (se recalcula cada cuadro)
    // Ajuste extra del orden.
    public int extra;
    SpriteRenderer sr;
    SpriteRenderer sombra;
    bool buscoSombra;

    // Orden según la altura de los pies (más abajo = número más alto).
    public static int Orden(float yPies) { return Mathf.RoundToInt(-yPies * 20f); }

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        Aplicar();
    }

    void LateUpdate() { if (dinamico) Aplicar(); }

    // Calcula el orden del sprite y de su sombra.
    void Aplicar()
    {
        if (sr == null) return;
        int o = Orden(sr.bounds.min.y) + extra;
        int os = -900;
        // Personajes detrás de una pared: la pared los tapa y solo se ve la cabeza
        if (dinamico && DetrasDelMuro.Esta(new Vector2(transform.position.x, sr.bounds.min.y + 0.04f)))
        {
            o = DetrasDelMuro.Orden + Mathf.Clamp(o / 20, -50, 50);
            os = DetrasDelMuro.Orden - 60;
        }
        sr.sortingOrder = o;
        if (dinamico)
        {
            if (!buscoSombra)
            {
                buscoSombra = true;
                Transform t = transform.Find("Sombra");
                if (t != null) sombra = t.GetComponent<SpriteRenderer>();
            }
            if (sombra != null) sombra.sortingOrder = os;
        }
    }
}
