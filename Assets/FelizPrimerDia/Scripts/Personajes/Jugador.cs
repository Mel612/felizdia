using System.Collections.Generic;
using UnityEngine;

// Protagonista controlada por el jugador (Valeria o Mateo). El juego se ve desde arriba,
// por eso el Rigidbody2D no tiene gravedad y solo se mueve con las teclas o el joystick.
public class Jugador : MonoBehaviour
{
    // Velocidad al caminar y al correr (con Shift), en metros por segundo.
    public float velocidad = 3.6f;
    public float velocidadCorrer = 5.4f;

    // Escondido: está dentro de un casillero. Posicion: dónde están sus pies. Piso: en qué piso está.
    public bool Escondido { get; private set; }
    public Vector2 Posicion { get { return rb != null ? rb.position : (Vector2)transform.position; } }
    public int Piso { get { return Mapa.PisoDe(Posicion); } }

    // Últimas posiciones por donde pasó. El Pepino sigue este rastro cuando la pierde de vista.
    public readonly List<Vector2> Rastro = new List<Vector2>();

    Rigidbody2D rb;
    SpriteRenderer sr;
    Collider2D col;
    Vector2 entrada;
    public Vector2 Mirando { get; private set; } = Vector2.right;   // última dirección en la que se movió (para lanzar botellas y usar el flash)
    public bool Corriendo { get; private set; }
    float tRastro;
    Interactuable cercano;

    // Crea a la protagonista con su sprite, animación y física:
    // Rigidbody2D dinámico sin gravedad, sin rotación, con movimiento suavizado y
    // detección continua de choques, y un círculo de colisión en los pies.
    // Va en la capa que el Pepino no usa para su visión.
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

    // Cada cuadro: lee el movimiento, guarda el rastro, cambia la ropa si hace falta
    // y revisa si hay algo cerca para usar con E.
    void Update()
    {
        Juego juego = Juego.I;
        if (juego == null) return;
        if (anim == null) anim = GetComponent<AnimadorPersonaje>();
        if (anim != null) anim.corriendo = Corriendo;
        Vestir(juego);

        bool puedeMoverse = !juego.Bloqueado && !Escondido;
        entrada = puedeMoverse ? Entrada.Movimiento() : Vector2.zero;

        // Guarda una posición cada 0,25 segundos (máximo 40)
        tRastro += Time.deltaTime;
        if (tRastro > 0.25f && !Escondido)
        {
            tRastro = 0f;
            Rastro.Add(Posicion);
            if (Rastro.Count > 40) Rastro.RemoveAt(0);
        }

        // Busca lo más cercano que se pueda usar y muestra "[E] ..." en pantalla
        cercano = juego.Bloqueado ? null : Interactuable.MasCercano(Posicion);
        juego.ui.Prompt(cercano != null ? "[E] " + cercano.Texto : null);
        // Al llegar a un piso espera medio segundo, para que la E del menú anterior no active nada
        if (cercano != null && juego.PuedeInteractuar && Time.timeSinceLevelLoad > 0.6f && Entrada.Bajada(Tecla.Interactuar))
            cercano.Usar();
    }

    float tPaso;

    // Ropa de las misiones
    // Con la toga o la bata la protagonista se las pone. Si tiene las dos, usa la de la
    // facultad donde está; fuera de ellas, la última que se puso.
    AnimadorPersonaje anim;
    string atuendo = "";
    static string ultimoAtuendo = "";
    static bool teniaToga, teniaBata;   // lo que tenía antes, para saber cuándo recibió una prenda nueva
    float tVestir;

    // Revisa cada 0,25 segundos qué ropa debe llevar y cambia la hoja de sprites si es otra.
    void Vestir(Juego juego)
    {
        if (Protagonista.EsMateo || anim == null) return;
        tVestir -= Time.deltaTime;
        if (tVestir > 0f) return;
        tVestir = 0.25f;
        bool toga = Memoria.Tiene("ind_toga"), bata = Memoria.Tiene("ind_bata");
        // Si acaba de recibir una prenda, se la pone en ese momento aunque ya tuviera la otra.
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

    // Paso de física: asigna la velocidad según la dirección y si corre.
    // Las paredes la detienen solas porque el Rigidbody2D choca con sus colliders.
    void FixedUpdate()
    {
        bool corre = Entrada.Presionada(Tecla.Correr);
        float v = corre ? velocidadCorrer : velocidad;
        if (entrada.sqrMagnitude > 0.01f) Mirando = entrada.normalized;
        Corriendo = corre && entrada.sqrMagnitude > 0.01f && !Escondido;
        rb.linearVelocity = entrada * v;

        // Sonido de pasos, más seguido al correr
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

    // Entra o sale de un casillero: se vuelve semitransparente y se detiene.
    public void Esconder(bool esconder)
    {
        Escondido = esconder;
        sr.color = esconder ? new Color(1f, 1f, 1f, 0.25f) : Color.white;
        if (esconder) rb.linearVelocity = Vector2.zero;
    }

    // Mueve a la protagonista a otro punto de inmediato y borra su rastro.
    public void Teletransportar(Vector2 pos)
    {
        rb.linearVelocity = Vector2.zero;
        rb.position = pos;
        transform.position = pos;
        Rastro.Clear();
    }
}
