using UnityEngine;

// Puerta de vidrio de la entrada, en la pared de abajo del Ingreso (hacia la calle).
// Usa dos dibujos en el mismo SpriteRenderer: Resources/Arte/Recepcion/PuertaCerrada.png
// y PuertaAbierta.png (vidrio corredizo visto desde arriba, del grosor del muro).
public class PuertaEntrada : MonoBehaviour
{
    public static PuertaEntrada I;
    const float Ancho = 140f / 64f;   // PNG de 140 x 28 a 64 px por metro: mide lo mismo que el grosor del muro
    public const float AnchoHueco = 1.8f;   // hueco en el muro de abajo del Ingreso
    BoxCollider2D bloqueo;
    Juego j;
    SpriteRenderer sr;
    Sprite cerrada, abierta;
    public bool Abierta { get; private set; }
    public bool manual;   // una escena la controla y no se abre ni se cierra sola

    // Crea la puerta en el hueco del muro con un collider que bloquea el paso cuando está cerrada.
    public static PuertaEntrada Crear(Transform padre, Vector2 umbral)
    {
        Sprite c = Dibujo("PuertaCerrada"), a = Dibujo("PuertaAbierta");
        if (c == null) return null;
        Horno.Suspender();
        GameObject go = new GameObject("Puerta de entrada (vidrio)");
        go.transform.SetParent(padre, false);
        go.transform.position = umbral;
        PuertaEntrada p = go.AddComponent<PuertaEntrada>();
        p.sr = go.AddComponent<SpriteRenderer>();
        Util.AplicarMaterial(p.sr);
        p.cerrada = c; p.abierta = a ?? c;
        p.sr.sprite = c;
        // Va dentro del muro, vista desde arriba: los personajes pasan por encima
        p.sr.sortingOrder = -1390;
        // Cerrada bloquea el hueco; abierta se desactiva el collider y se puede cruzar
        p.bloqueo = go.AddComponent<BoxCollider2D>();
        p.bloqueo.size = new Vector2(AnchoHueco + 0.1f, Mapa.Grosor);
        p.j = Juego.I;
        Horno.Reanudar();
        I = p;
        return p;
    }

    // Carga uno de los dos dibujos de la puerta.
    static Sprite Dibujo(string n)
    {
        Texture2D t = ArtePng.Textura("Arte/Recepcion/" + n);
        if (t == null) return null;
        t.wrapMode = TextureWrapMode.Clamp;
        Sprite s = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), t.width / Ancho, 0, SpriteMeshType.FullRect);
        s.name = "puerta_entrada_" + n;
        return s;
    }

    // Abrir y Cerrar cambian el dibujo, el collider y hacen sonar la puerta.
    public void Abrir() { if (Abierta) return; Abierta = true; sr.sprite = abierta; bloqueo.enabled = false; Sonido.Efecto("puerta", 0.5f, 1.2f); }
    public void Cerrar() { if (!Abierta) return; Abierta = false; sr.sprite = cerrada; bloqueo.enabled = true; Sonido.Efecto("puerta", 0.45f, 0.9f); }

    // Puerta automática: se abre cuando la protagonista se acerca y se cierra cuando se aleja.
    // Durante las cinemáticas la controla la cinemática.
    void Update()
    {
        if (manual || Cine.Activa || j == null || j.jugador == null) return;
        Vector2 d = j.jugador.Posicion - (Vector2)transform.position;
        d.y -= 0.75f;   // se mide desde los pies (0,75 m debajo del centro)
        bool cerca = Mathf.Abs(d.x) < AnchoHueco / 2f + 0.6f && Mathf.Abs(d.y) < 1.5f;
        bool lejos = Mathf.Abs(d.x) > AnchoHueco / 2f + 1.2f || Mathf.Abs(d.y) > 1.9f;
        if (cerca && !Abierta) Abrir();
        else if (lejos && Abierta) Cerrar();
    }

    void OnDestroy() { if (I == this) I = null; }
}
