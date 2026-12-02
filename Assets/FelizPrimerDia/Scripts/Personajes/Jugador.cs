using System.Collections.Generic;
using UnityEngine;

// Valeria. Movimiento 2D visto desde arriba (top-down).
public class Jugador : MonoBehaviour
{
    public float velocidad = 3.6f;
    public float velocidadCorrer = 5.4f;

    public bool Escondido { get; private set; }
    public Vector2 Posicion { get { return rb != null ? rb.position : (Vector2)transform.position; } }
    public int Piso { get { return Mapa.PisoDe(Posicion); } }

    // Rastro de posiciones recientes: el Pepino lo sigue cuando te pierde de vista.
    public readonly List<Vector2> Rastro = new List<Vector2>();

    Rigidbody2D rb;
    SpriteRenderer sr;
    Collider2D col;
    Vector2 entrada;
    public Vector2 Mirando { get; private set; } = Vector2.right;     // última dirección en que se movió
    public bool Corriendo { get; private set; }
    float tRastro;
    Interactuable cercano;

    public static Jugador Crear(Transform padre, Vector2 pos)
    {
        Horno.Suspender();
        GameObject go = new GameObject(Protagonista.Nombre + " (Jugador)");
        go.transform.SetParent(padre, false);
        go.transform.position = pos;
        go.layer = Util.CapaSinVision;
        go.tag = "Player";

        Jugador j = go.AddComponent<Jugador>();
        j.sr = go.AddComponent<SpriteRenderer>();
        Util.AplicarMaterial(j.sr);
        Util.Animar(go, j.sr, Protagonista.Sprites);

        j.rb = go.AddComponent<Rigidbody2D>();
        j.rb.bodyType = RigidbodyType2D.Dynamic;
        j.rb.gravityScale = 0f;
        j.rb.freezeRotation = true;
        j.rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        j.rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        CircleCollider2D c = go.AddComponent<CircleCollider2D>();
        c.radius = 0.32f;
        c.offset = new Vector2(0f, -0.4f);
        j.col = c;
        Horno.Reanudar();
        return j;
    }

    public Collider2D Colisionador { get { return col; } }

    void Update()
    {
        Juego juego = Juego.I;
        if (juego == null) return;
        if (anim == null) anim = GetComponent<AnimadorPersonaje>();
        if (anim != null) anim.corriendo = Corriendo;
        Vestir(juego);

        bool puedeMoverse = !juego.Bloqueado && !Escondido;
        entrada = puedeMoverse ? Entrada.Movimiento() : Vector2.zero;

        // Rastro
        tRastro += Time.deltaTime;
        if (tRastro > 0.25f && !Escondido)
        {
            tRastro = 0f;
            Rastro.Add(Posicion);
            if (Rastro.Count > 40) Rastro.RemoveAt(0);
        }

        // Interacción
        cercano = juego.Bloqueado ? null : Interactuable.MasCercano(Posicion);
        juego.ui.Prompt(cercano != null ? "[E] " + cercano.Texto : null);
        // recién llegado a un piso: medio segundo sin usar cosas (que el E del menú anterior no se repita)
        if (cercano != null && juego.PuedeInteractuar && Time.timeSinceLevelLoad > 0.6f && Entrada.Bajada(Tecla.Interactuar))
            cercano.Usar();
    }

    float tPaso;

    // ---------- Ropa de las misiones ----------
    // Con la toga (ind_toga) o la bata (ind_bata) Valeria se las pone. Si tiene las dos,
    // usa la de la facultad donde está; afuera sigue con la última que usó.
    AnimadorPersonaje anim;
    string atuendo = "";
    static string ultimoAtuendo = "";
    static bool teniaToga, teniaBata;   // para saber cuándo acaba de recibir una prenda nueva
    float tVestir;

    void Vestir(Juego juego)
    {
        if (Protagonista.EsMateo || anim == null) return;
        tVestir -= Time.deltaTime;
        if (tVestir > 0f) return;
        tVestir = 0.25f;
        bool toga = Memoria.Tiene("ind_toga"), bata = Memoria.Tiene("ind_bata");
        // Si acaba de recibir una prenda, se la pone al instante, aunque ya tuviera la otra
        // (antes, con la toga puesta, la bata solo se veía al entrar a Medicina)
        if (bata && !teniaBata) ultimoAtuendo = "ValeriaMedicina";
        if (toga && !teniaToga) ultimoAtuendo = "ValeriaDerecho";
        teniaToga = toga;
        teniaBata = bata;
        string sala = null;
        if (juego.mapa != null)
            foreach (Sala s in juego.mapa.Salas.Values)
                if (s.area.Contains(transform.position)) { sala = s.id; break; }
        string quiere;
        if (sala == "medicina" && bata) quiere = "ValeriaMedicina";
        else if (sala == "derecho" && toga) quiere = "ValeriaDerecho";
        else if (toga && bata) quiere = ultimoAtuendo != "" ? ultimoAtuendo : "ValeriaMedicina";
        else if (bata) quiere = "ValeriaMedicina";
        else if (toga) quiere = "ValeriaDerecho";
        else quiere = "Valeria";
        if (quiere == "ValeriaMedicina" && !bata || quiere == "ValeriaDerecho" && !toga) quiere = "Valeria";
        if (quiere == atuendo) return;
        SpritesPersonaje sp = HojasPersonajes.Cargar(quiere);
        if (sp == null) { atuendo = quiere; return; }
        atuendo = quiere;
        if (quiere != "Valeria") ultimoAtuendo = quiere;
        anim.CambiarSprites(sp);
    }

    void FixedUpdate()
    {
        bool corre = Entrada.Presionada(Tecla.Correr);
        float v = corre ? velocidadCorrer : velocidad;
        if (entrada.sqrMagnitude > 0.01f) Mirando = entrada.normalized;
        Corriendo = corre && entrada.sqrMagnitude > 0.01f && !Escondido;
        rb.linearVelocity = entrada * v;

        // Pasos
        if (entrada.sqrMagnitude > 0.01f)
        {
            tPaso -= Time.fixedDeltaTime;
            if (tPaso <= 0f)
            {
                tPaso = corre ? 0.26f : 0.38f;
                Sonido.Efecto("paso", corre ? 0.35f : 0.22f, Random.Range(0.9f, 1.1f));
            }
        }
        else tPaso = 0f;
    }

    public void Esconder(bool esconder)
    {
        Escondido = esconder;
        sr.color = esconder ? new Color(1f, 1f, 1f, 0.25f) : Color.white;
        if (esconder) rb.linearVelocity = Vector2.zero;
    }

    public void Teletransportar(Vector2 pos)
    {
        rb.linearVelocity = Vector2.zero;
        rb.position = pos;
        transform.position = pos;
        Rastro.Clear();
    }
}
