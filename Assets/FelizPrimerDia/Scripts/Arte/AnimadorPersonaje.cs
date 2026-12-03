using UnityEngine;

// Animación de caminar en 4 direcciones: abajo, arriba y de lado (izquierda con espejo o con su propia fila).
// Detecta el movimiento comparando la posición con la del cuadro anterior.
public class AnimadorPersonaje : MonoBehaviour
{
    public SpritesPersonaje sprites;
    public float velocidadPasos = 8f;
    public bool corriendo;   // lo activa Jugador: usa la hoja de carrera si existe
    float tCorrer;

    SpriteRenderer sr;
    Vector2 ultima;
    float t;
    int dir;   // 0 abajo, 1 arriba, 2 de lado
    bool izq;
    bool primero = true;

    // Asigna los sprites y el SpriteRenderer que se animan.
    public void Iniciar(SpritesPersonaje s, SpriteRenderer r)
    {
        sprites = s;
        sr = r;
        sr.sprite = s.Frente;
    }

    // Cambia la hoja de sprites (por ejemplo, al ponerse la bata).
    public void CambiarSprites(SpritesPersonaje s)
    {
        sprites = s;
        if (sr != null) sr.sprite = s.Frente;
    }

    // Hace que el personaje mire en una dirección sin caminar.
    public void Mirar(int direccion, bool izquierda)
    {
        dir = direccion;
        izq = direccion == 2 && izquierda;
        if (sr == null || sprites == null) return;
        bool usarIzq = izq && sprites.izquierda != null;
        sr.flipX = izq && !usarIzq;
        Sprite[] set = dir == 0 ? sprites.abajo : dir == 1 ? sprites.arriba : usarIzq ? sprites.izquierda : sprites.lado;
        sr.sprite = set[0];
    }

    // Calcula la velocidad, elige la dirección y el cuadro de la animación.
    void LateUpdate()
    {
        if (sr == null || sprites == null) return;
        Vector2 pos = transform.position;
        if (primero) { ultima = pos; primero = false; }
        Vector2 d = pos - ultima;
        ultima = pos;
        float dt = Mathf.Max(Time.deltaTime, 0.0001f);
        Vector2 v = d / dt;
        bool camina = v.sqrMagnitude > 0.2f && v.sqrMagnitude < 400f;   // ignora los saltos grandes (teletransportes)

        if (camina)
        {
            if (Mathf.Abs(v.x) > Mathf.Abs(v.y) * 0.9f) { dir = 2; izq = v.x < 0f; }
            else { dir = v.y > 0f ? 1 : 0; izq = false; }
            // hojas dibujadas: ciclo de 4 cuadros (paso, de pie, paso, de pie)
            t += dt * velocidadPasos * (sprites.hoja ? 1.5f : 1f) * Mathf.Clamp(v.magnitude / 3.6f, 0.6f, 1.6f);
        }
        else t = 0f;

        // Carrera: 4 cuadros en bucle a unos 13 por segundo
        if (camina && corriendo && sprites.correrAbajo != null)
        {
            tCorrer += dt * 13f;
            int fc = ((int)tCorrer) % 4;
            bool izqC = dir == 2 && izq;
            sr.flipX = false;
            Sprite[] sc = dir == 0 ? sprites.correrAbajo : dir == 1 ? sprites.correrArriba : izqC ? sprites.correrIzq : sprites.correrLado;
            sr.sprite = sc[fc];
            return;
        }
        if (!camina) tCorrer = 0f;

        int frame;
        if (!camina) frame = 0;
        else if (sprites.hoja) { int k = ((int)t) % 4; frame = k == 0 ? 1 : k == 2 ? 2 : 0; }
        else frame = 1 + ((int)t) % 2;
        bool usarIzq = dir == 2 && izq && sprites.izquierda != null;
        sr.flipX = dir == 2 && izq && !usarIzq;
        Sprite[] set = dir == 0 ? sprites.abajo : dir == 1 ? sprites.arriba : usarIzq ? sprites.izquierda : sprites.lado;
        sr.sprite = set[frame];
    }
}
