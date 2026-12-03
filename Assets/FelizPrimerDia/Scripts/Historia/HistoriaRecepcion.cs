using System.Collections;
using UnityEngine;

// Recepción del Ingreso. La recepcionista está detrás del mostrador y entrega la credencial
// de estudiante; sin ella los molinetes no dejan pasar.
// Sus dibujos están en Resources/Personajes/Recepcionista_<Reposo|Gesto>_<Frente|Izquierda|Derecha|Espalda>.png
public partial class Historia
{
    // Coloca a la recepcionista detrás del mostrador, los molinetes y la puerta de vidrio.
    void MontarRecepcion(Mapa m, Transform t)
    {
        Sala ing = m.Salas["ingreso"];
        SpritesPersonaje sp = GestoRecepcion.Cargar();
        if (sp == null) sp = Persona("#1f6f6a", "#a47148", "#2b1d14", "#1d2340", true, Accesorio.Ninguno, "#ffffff");
        Personaje p = Personaje.Crear(t, "Recepcionista", ing.P(3.3f, 2.2f), sp, delegate { Lanzar(HablarRecepcionista()); });
        p.pasea = false;
        p.interaccion.radio = 2.2f;   // se le habla por encima del mostrador
        p.sr.sortingOrder = OrdenPorY.Orden(p.transform.position.y - 0.75f);
        TextMesh nombre = p.GetComponentInChildren<TextMesh>();
        if (nombre != null) nombre.transform.position += new Vector3(0f, -0.35f, 0f);   // detrás del mostrador se ve más baja
        GestoRecepcion g = p.gameObject.AddComponent<GestoRecepcion>();
        g.Iniciar(p, sp, juego);

        Interactuable.Crear(t, ing.P(4.6f, 0.9f), "Mirar el registro de visitantes", delegate { Lanzar(RegistroVisitantes()); }, 1.0f);
        Molinetes.Crear(juego, t, ing);
        PuertaEntrada.Crear(t, ing.P(0f, -4.5f));   // el umbral está en la línea del muro
    }

    // Número escrito en palabras para los diálogos.
    static string Veces(int n)
    {
        string[] v = { "dos", "dos", "tres", "cuatro", "cinco", "seis", "siete", "ocho", "nueve" };
        return n < v.Length ? v[Mathf.Max(0, n)] : n.ToString();
    }

    // Conversación con la recepcionista: entrega la credencial y cambia según el día del bucle.
    IEnumerator HablarRecepcionista()
    {
        const string R = "Recepcionista";
        if (Memoria.Tiene(Molinetes.Credencial))
        {
            yield return D.DecirCo(R, "Tu credencial ya está activada. Pásala por los molinetes.", "Hoy hay Bienvenida en el auditorio.");
            yield break;
        }
        if (Protagonista.EsMateo)
        {
            yield return D.DecirCo(R, "Buenos días. ¿Credencial?");
            yield return D.DecirCo("Mateo", "Soy Mateo Choque. Ayudo al Ing. Vargas con los respaldos.");
            yield return D.DecirCo(R, "Choque... sí, aquí estás. Toma, ya está activada. Sin esto los molinetes no giran.");
        }
        else if (Memoria.Dia <= 1)
        {
            yield return D.DecirCo(R, "Hola, ¿primer día? ¿Me muestras tu horario?");
            yield return D.DecirCo("Valeria", "Sí. Soy Valeria Quispe.");
            yield return D.DecirCo(R, "Aquí estás. Valeria Quispe... ¿ya firmaste? Qué raro. Aparece tu nombre dos veces.");
            yield return D.DecirCo("Valeria", "Acabo de llegar.");
            yield return D.DecirCo(R, "Debe ser un error del registro. Toma tu credencial: pásala por los molinetes.",
                "Sigue por el pasillo. Hoy hay Bienvenida en el auditorio.");
        }
        else if (!Memoria.Tiene("recep_reverso_hoy"))
        {
            // Después de una muerte, la recepcionista la reconoce antes de que diga su nombre
            Memoria.Obtener("recep_reverso_hoy");
            yield return D.DecirCo(R, "(Antes de que saques nada de la mochila, te devuelve TU horario.)", "Esta vez no lo pierdas, Vale.");
            yield return D.DecirCo("Valeria", "...¿Quién le dijo mi nombre?");
            yield return D.DecirCo(R, "Tú. Me pediste que, si volvías a preguntar, te mostrara el reverso.");
            Sonido.Efecto("click", 0.5f, 0.7f);
            yield return D.DecirCo("Valeria", "(Le doy la vuelta a la hoja. Atrás, con MI letra:)",
                "<color=#ffd166>«Si Camila te llama, pregúntale qué le dijiste cuando se conocieron.»</color>");
            Memoria.Aprender("reverso_horario");
            yield return ReversoSusto();
            yield return D.DecirCo(R, "(Como si nada.) Tu credencial, Vale. Sin ella los molinetes no giran.");
            if (!Memoria.Sabe("camila_saludo"))
                yield return D.DecirCo("Valeria", "(¿Qué le dije a Camila cuando la conocí?) ...No me acuerdo. Creo que nunca hablé con ella antes de la Bienvenida.",
                    "(Está en el Patio. Tengo que buscarla temprano.)");
            UI.Toast("Nueva pista: " + Pistas.Catalogo["reverso_horario"].titulo, 3.5f);
        }
        else
        {
            yield return D.DecirCo(R, "Tu credencial, Vale. Y el horario, que no se te pierda otra vez.");
        }
        Memoria.Obtener(Molinetes.Credencial);
        Sonido.Efecto("sello", 0.5f, 1.4f);
        UI.Toast("Obtuviste: CREDENCIAL DE ESTUDIANTE", 3f);
    }

    // Susto: suena el celular y en el vidrio de la entrada asoma media máscara del Pepino.
    // Al voltear, la puerta está cerrada.
    IEnumerator ReversoSusto()
    {
        juego.Bloquear("reverso");
        PuertaEntrada pe = PuertaEntrada.I;
        GameObject mascara = null;
        if (pe != null)
        {
            pe.manual = true;
            pe.Abrir();
            Texture2D tx = ArtePng.Textura("Objetos/MascaraPepino") ?? ArtePng.Textura("Objetos/Mascara");
            if (tx != null)
            {
                // media máscara: solo la mitad derecha, asomada por el borde del marco
                Sprite media = Sprite.Create(tx, new Rect(tx.width / 2f, 0, tx.width / 2f, tx.height), new Vector2(0f, 0f), tx.width / 0.55f, 0, SpriteMeshType.FullRect);
                Horno.Suspender();
                mascara = new GameObject("Media máscara en el vidrio");
                Horno.Reanudar();
                mascara.transform.SetParent(pe.transform.parent, false);
                mascara.transform.position = pe.transform.position + new Vector3(0.55f, -0.05f, 0f);
                SpriteRenderer sr = mascara.AddComponent<SpriteRenderer>();
                sr.sprite = media;
                sr.sortingOrder = -1385;                       // encima de la puerta
                sr.color = new Color(0.85f, 0.85f, 0.9f, 0.9f);
                Util.AplicarMaterial(sr);
            }
        }
        Sonido.Efecto("zumbido", 0.45f, 1.6f);
        UI.Toast("LLAMADA ENTRANTE  ·  Camila", 2.2f);
        yield return new WaitForSeconds(0.7f);
        Sonido.Efecto("susto", 0.55f, 0.85f);
        Sonido.Efecto("zumbido", 0.45f, 1.6f);
        yield return D.DecirCo("Valeria", "(El celular. Y en el vidrio de la entrada... media cara. Una sonrisa pintada.)");
        // Se voltea
        if (J != null) { AnimadorPersonaje an = J.GetComponent<AnimadorPersonaje>(); if (an != null) an.Mirar(0, false); }
        if (mascara != null) Object.Destroy(mascara);
        if (pe != null) { pe.Cerrar(); pe.manual = false; }
        Sonido.Efecto("puerta", 0.5f, 0.8f);
        UI.Toast("Llamada perdida  ·  Camila", 2.5f);
        yield return D.DecirCo("Valeria", "(Me volteo. La puerta está cerrada. No hay nadie.)");
        juego.Desbloquear("reverso");
    }

    // Registro de visitantes: muestra cuántas veces aparece el nombre de la protagonista ese día.
    IEnumerator RegistroVisitantes()
    {
        string yo = Protagonista.EsMateo ? "Mateo Choque" : "Valeria Quispe";
        int veces = Protagonista.EsMateo ? 1 : Mathf.Max(2, Memoria.Dia + 1);
        System.Text.StringBuilder sb = new System.Text.StringBuilder("REGISTRO DE INGRESO — Semana de Inducción\n");
        sb.Append("06:48  Andrea Mamani\n06:51  Diego Condori\n");
        for (int i = 0; i < Mathf.Min(veces, 5); i++) sb.Append(i == 0 ? "06:52  " : "<color=#ff4d4d>06:52  </color>").Append(i == 0 ? yo : "<color=#ff4d4d>" + yo + "</color>").Append('\n');
        if (veces > 5) sb.Append("<color=#ff4d4d>... y " + (veces - 5) + " firmas más, todas a las 06:52</color>\n");
        yield return D.DecirCo("Registro de visitantes", sb.ToString().TrimEnd('\n'));
        if (!Protagonista.EsMateo)
            yield return D.DecirCo(yo.Split(' ')[0], veces > 2 ? "La misma hora. La misma letra. La mía." : "Es mi letra... pero yo recién llego.");
    }
}

// La recepcionista alterna entre reposo y gesto mientras habla, y mira hacia quien se acerca.
public class GestoRecepcion : MonoBehaviour
{
    SpritesPersonaje sp;
    Personaje p;
    Juego j;
    Sprite[] reposo = new Sprite[4], gesto = new Sprite[4];
    float t;

    static readonly string[] Dirs = { "Frente", "Espalda", "Derecha", "Izquierda" };   // abajo, arriba, lado e izquierda

    // Carga los dibujos de la recepcionista.
    public static SpritesPersonaje Cargar()
    {
        Sprite[] r = new Sprite[4], g = new Sprite[4];
        for (int i = 0; i < 4; i++)
        {
            r[i] = Cuadro("Reposo_" + Dirs[i]);
            g[i] = Cuadro("Gesto_" + Dirs[i]) ?? r[i];
            if (r[i] == null) return null;
        }
        SpritesPersonaje s = new SpritesPersonaje();
        s.hoja = true;
        s.animada = false;
        s.abajo = new[] { r[0], r[0], r[0] };
        s.arriba = new[] { r[1], r[1], r[1] };
        s.lado = new[] { r[2], r[2], r[2] };
        s.izquierda = new[] { r[3], r[3], r[3] };
        s.salto = s.agachada = s.ataque = s.golpe = r[0];
        return s;
    }

    // Cuadros de 128 x 232 px con los pies a 4 px del borde (como las hojas de personajes)
    static Sprite Cuadro(string pose)
    {
        Texture2D tx = ArtePng.Textura("Personajes/Recepcionista_" + pose);
        if (tx == null) return null;
        tx.wrapMode = TextureWrapMode.Clamp;
        const float ppu = 133f;   // 224 px de alto equivalen a 1,68 m
        Vector2 piv = new Vector2(0.5f, (4f + 0.75f * ppu) / tx.height);
        Sprite s = Sprite.Create(tx, new Rect(0, 0, tx.width, tx.height), piv, ppu, 0, SpriteMeshType.FullRect);
        s.name = "recepcionista_" + pose;
        return s;
    }

    // Conecta el gesto con el personaje y su conversación.
    public void Iniciar(Personaje per, SpritesPersonaje s, Juego juego)
    {
        p = per; sp = s; j = juego;
        if (s == null || s.abajo == null) return;
        Sprite[][] sets = { s.abajo, s.arriba, s.lado, s.izquierda };
        for (int i = 0; i < 4; i++)
        {
            reposo[i] = sets[i][0];
            gesto[i] = Cuadro("Gesto_" + Dirs[i]) ?? reposo[i];
        }
    }

    // Cambia de pose mientras habla y gira hacia la protagonista.
    void Update()
    {
        if (sp == null || p == null || j == null || p.animador == null) return;
        bool habla = j.dialogo != null && j.dialogo.Abierto && j.dialogo.Quien == "Recepcionista";
        t = habla ? t + Time.deltaTime : 0f;
        bool g = habla && ((int)(t / 0.45f)) % 2 == 1;
        Sprite[][] sets = { sp.abajo, sp.arriba, sp.lado, sp.izquierda };
        for (int i = 0; i < 4; i++) { Sprite x = g ? gesto[i] : reposo[i]; sets[i][0] = sets[i][1] = sets[i][2] = x; }

        // Mira a quien se acerca (desde detrás del mostrador: de frente o de costado)
        if (j.jugador == null) return;
        Vector2 d = j.jugador.Posicion - (Vector2)transform.position;
        if (d.magnitude > 4f) p.animador.Mirar(0, false);
        else if (d.y < -0.4f && Mathf.Abs(d.x) < 1.6f) p.animador.Mirar(0, false);
        else p.animador.Mirar(2, d.x < 0f);
    }
}
