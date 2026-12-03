using System;
using UnityEngine;

// Personajes no jugables (NPC): tienen sprite, su nombre encima y se puede hablar con ellos.
// Los que tienen animación caminan un poco alrededor de su lugar.
public class Personaje : MonoBehaviour
{
    public string nombre;
    public SpriteRenderer sr;
    public Interactuable interaccion;
    public AnimadorPersonaje animador;
    TextMesh etiqueta;

    // Crea un NPC con su sprite (el dibujo propio si existe), animación, un círculo de colisión,
    // su nombre encima y la opción de hablar con E.
    public static Personaje Crear(Transform padre, string nombre, Vector2 pos, SpritesPersonaje sprites, Action alHablar)
    {
        Horno.Suspender();
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        go.transform.position = pos;
        go.layer = Util.CapaSinVision;

        // Busca su hoja dibujada en Resources/Personajes/<Nombre>_caminar.png (por ejemplo, "Joaquín (Radio)" usa Joaquin)
        if (sprites == null || !sprites.hoja)
        {
            SpritesPersonaje dib = HojasPersonajes.Cargar(ArtePng.Clave(nombre));
            if (dib != null) sprites = dib;
        }

        Personaje p = go.AddComponent<Personaje>();
        p.nombre = nombre;
        p.sr = go.AddComponent<SpriteRenderer>();
        Util.AplicarMaterial(p.sr);
        p.animador = Util.Animar(go, p.sr, sprites);

        CircleCollider2D c = go.AddComponent<CircleCollider2D>();
        c.radius = 0.35f;
        c.offset = new Vector2(0f, -0.35f);

        p.etiqueta = Util.Texto(nombre, go.transform, pos + new Vector2(0f, sprites != null && sprites.hoja ? 1.45f : 1.05f), 0.8f, Util.Hex("#ffe8a3"), 9);

        p.interaccion = go.AddComponent<Interactuable>();
        p.interaccion.accion = "Hablar con " + nombre;
        p.interaccion.alInteractuar = alHablar;
        p.interaccion.radio = 1.5f;
        string n = nombre.ToLower();
        if (n.Contains("maniqu") || n.Contains("juez") || n.Contains("pepino")) p.pasea = false;
        Horno.Reanudar();
        return p;
    }

    // Muestra u oculta al personaje.
    public void Mostrar(bool visible)
    {
        gameObject.SetActive(visible);
    }

    // Lo cambia de lugar y ese pasa a ser su nuevo punto de paseo.
    public void MoverA(Vector2 pos) { transform.position = pos; origen = pos; destino = pos; espera = 2f; }

    // Paseo alrededor de su lugar
    public bool pasea = true;   // false para que se quede quieto (juez, maniquí, Pepinos)
    Vector2 origen, destino;
    bool conOrigen, conArea;
    Rect area;
    float espera = 1.5f;
    const float Velocidad = 1.05f;

    // Elige cada tanto un punto cercano dentro de su sala y camina hacia él.
    void Update()
    {
        // Solo pasean los que tienen animación de caminar
        if (animador == null || animador.sprites == null || !animador.sprites.hoja || !animador.sprites.animada || !pasea) return;
        if (!conOrigen) { origen = destino = transform.position; conOrigen = true; espera = UnityEngine.Random.Range(0.5f, 3f); }
        Juego j = Juego.I;
        if (j == null || j.Bloqueado || Cine.Activa || Time.timeScale == 0f) return;
        // Si la protagonista está cerca, se queda quieto y la mira para poder hablar
        if (j.jugador != null)
        {
            Vector2 d = (Vector2)j.jugador.transform.position - (Vector2)transform.position;
            if (d.magnitude < 2.4f)
            {
                destino = transform.position;
                if (Mathf.Abs(d.x) > Mathf.Abs(d.y)) animador.Mirar(2, d.x < 0f); else animador.Mirar(d.y > 0f ? 1 : 0, false);
                return;
            }
        }
        Vector2 p = transform.position;
        if ((destino - p).sqrMagnitude > 0.0004f)
        {
            transform.position = Vector2.MoveTowards(p, destino, Velocidad * Time.deltaTime);
            return;
        }
        espera -= Time.deltaTime;
        if (espera > 0f) return;
        espera = UnityEngine.Random.Range(2.5f, 6f);
        // Busca un punto cerca de su lugar, dentro de la sala y lejos de las paredes,
        // que esté libre de muebles
        if (!conArea)
        {
            conArea = true;
            area = new Rect(origen.x - 1.5f, origen.y - 0.7f, 3f, 1.4f);
            if (j.mapa != null)
                foreach (Sala s in j.mapa.Salas.Values)
                    if (s.area.Contains(origen)) { area = Rect.MinMaxRect(s.area.xMin + 1.2f, s.area.yMin + 1.2f, s.area.xMax - 1.2f, s.area.yMax - 1.6f); break; }
        }
        for (int i = 0; i < 8; i++)
        {
            Vector2 q = origen + new Vector2(UnityEngine.Random.Range(-3.5f, 3.5f), UnityEngine.Random.Range(-1.6f, 1.6f));
            q = new Vector2(Mathf.Clamp(q.x, area.xMin, area.xMax), Mathf.Clamp(q.y, area.yMin, area.yMax));
            if (Libre(q) && CaminoLibre(transform.position, q)) { destino = q; break; }
        }
    }

    // Revisa varios puntos de la línea entre a y b para no atravesar muebles.
    bool CaminoLibre(Vector2 a, Vector2 b)
    {
        for (int k = 1; k <= 4; k++) if (!Libre(Vector2.Lerp(a, b, k / 4f))) return false;
        return true;
    }

    // Un punto está libre si ahí no hay ningún collider sólido.
    bool Libre(Vector2 q)
    {
        foreach (Collider2D c in Physics2D.OverlapCircleAll(q + new Vector2(0f, -0.35f), 0.32f))
        {
            if (c == null || c.isTrigger || c.transform == transform || c.transform.IsChildOf(transform)) continue;
            return false;
        }
        return true;
    }

    // Cambia el nombre que se muestra sobre el personaje.
    public void CambiarNombre(string nuevo)
    {
        nombre = nuevo;
        if (etiqueta != null) etiqueta.text = nuevo;
    }
}
