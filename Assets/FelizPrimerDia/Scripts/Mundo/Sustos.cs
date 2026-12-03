using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Sustos al azar, mensajes en las paredes y el espejo de los baños.
// Cada cierto tiempo pasa algo: parpadean las luces, se oyen pasos, la sombra del Pepino
// cruza el pasillo, un casillero se cierra de golpe o llega un mensaje del número desconocido.
// Pasa más seguido en cada bucle. Cuando el Pepino ya está activo aparecen mensajes en rojo
// en las paredes, que cambian según lo ocurrido en los bucles. En los baños, a veces,
// el Pepino aparece en el espejo.
public class Sustos : MonoBehaviour
{
    Juego j;
    int piso;
    float proximo;
    bool pintadasHechas, espejoHecho;
    readonly List<TextMesh> pintadas = new List<TextMesh>();
    Sala banos;
    Vector2 posEspejo;
    float enBano;

    // Agrega los sustos al piso, junto con los espejos de los baños.
    public static void Montar(Transform t, Juego juego, int piso)
    {
        GameObject go = new GameObject("Sustos");
        go.transform.SetParent(t, false);
        Sustos s = go.AddComponent<Sustos>();
        s.j = juego;
        s.piso = piso;
        s.proximo = s.Espera() * 0.6f;
        // Espejos de los baños, si el piso tiene
        Sala b;
        if (juego.mapa != null && juego.mapa.Salas.TryGetValue("banos" + piso, out b))
        {
            s.banos = b;
            s.posEspejo = b.P(0f, 3.6f);
            Horno.Suspender();
            Util.Rect("Espejo", go.transform, s.posEspejo, new Vector2(4.2f, 0.9f), Util.Hex("#a9c6de"), -1470);
            Util.Rect("Marco del espejo", go.transform, s.posEspejo + new Vector2(0f, -0.5f), new Vector2(4.4f, 0.12f), Util.Hex("#4a5560"), -1465);
            Horno.Reanudar();
        }
        s.espejoHecho = Memoria.Tiene("espejo_" + piso);
    }

    // Segundos hasta el próximo susto: entre 35 y 70, cada vez menos según el día
    float Espera() { return Random.Range(35f, 70f) * Mathf.Max(0.45f, 1f - 0.1f * (Memoria.Dia - 1)); }

    // Solo hay sustos si el juego no está bloqueado, no hay cinemática, son más de las 7:15 y ningún Pepino la está persiguiendo.
    bool Libre
    {
        get
        {
            return j != null && j.jugador != null && !j.Bloqueado && !Cine.Activa && !j.ui.PantallaVisible &&
                   !j.RelojDetenido && j.Hora >= 7.25f && Pepino.Cazando == 0;
        }
    }

    // Cuenta el tiempo y lanza un susto al azar cuando toca.
    void Update()
    {
        if (j == null || j.jugador == null) return;

        if (!pintadasHechas && j.Hora >= j.HoraPepino) { pintadasHechas = true; Pintar(); }
        RevisarEspejo();

        if (!Libre) return;
        proximo -= Time.deltaTime;
        if (proximo > 0f) return;
        proximo = Espera();
        switch (Random.Range(0, 5))
        {
            case 0: StartCoroutine(Luces()); break;
            case 1: StartCoroutine(Pasos()); break;
            case 2: StartCoroutine(Sombra()); break;
            case 3: Casillero(); break;
            default: Celular.Forzar("Número desconocido", MensajeDesconocido()); break;
        }
    }

    // Los sustos
    // Las luces parpadean y se apagan un momento.
    IEnumerator Luces()
    {
        Sonido.Efecto("electricidad", 0.5f, 1f);
        Atmosfera.Apagon(1.4f);
        for (int i = 0; i < 4; i++)
        {
            j.ui.OscuridadInstantanea(0.9f);
            yield return new WaitForSeconds(Random.Range(0.05f, 0.12f));
            j.ui.OscuridadInstantanea(0f);
            yield return new WaitForSeconds(Random.Range(0.08f, 0.25f));
        }
    }

    // Pasos que se acercan por detrás.
    IEnumerator Pasos()
    {
        for (int i = 0; i < 6; i++)
        {
            Sonido.Efecto("paso_pepino", 0.15f + i * 0.07f, Random.Range(0.85f, 0.92f));
            yield return new WaitForSeconds(0.42f);
        }
        Sonido.Latido(0.5f);
        j.ui.Toast("...¿pasos? Detrás de ti.", 2.5f);
        yield return new WaitForSeconds(1.5f);
        Sonido.Latido(0f);
    }

    IEnumerator Sombra()
    {
        // La silueta del Pepino cruza el fondo del pasillo y desaparece
        Vector2 o = Mapa.Origen(piso);
        float lado = Random.value < 0.5f ? -1f : 1f;
        float x = Mathf.Clamp(j.jugador.Posicion.x - o.x + lado * 9f, -Mapa.LargoPasillo / 2f + 2f, Mapa.LargoPasillo / 2f - 2f);
        Vector2 desde = o + new Vector2(x, 0.4f), hasta = desde + new Vector2(3.2f, 0f);
        Horno.Suspender();
        GameObject go = new GameObject("Sombra del Pepino");
        go.transform.SetParent(transform, false);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        Util.AplicarMaterial(sr);
        Horno.Reanudar();
        SpritesPersonaje sp = Arte.Pepino();
        sr.sortingOrder = OrdenPorY.Orden(desde.y);
        Sonido.Efecto("respiracion", 0.4f, 0.8f);
        float t = 0f, dur = 1.3f;
        while (t < dur)
        {
            t += Time.deltaTime;
            float k = t / dur;
            go.transform.position = Vector2.Lerp(desde, hasta, k);
            bool fl; sr.sprite = sp.Paso(sp.Lado(hasta.x < desde.x, out fl), t * 9f); sr.flipX = fl;
            sr.color = new Color(0f, 0f, 0f, 0.8f * Mathf.Sin(k * Mathf.PI));
            yield return null;
        }
        Destroy(go);
    }

    // Un casillero se cierra de golpe.
    void Casillero()
    {
        Interactuable mejor = null; float d = 9f;
        foreach (Interactuable i in Interactuable.Todos)
        {
            if (i == null || !i.Texto.StartsWith("Esconderte")) continue;
            float di = Vector2.Distance(i.transform.position, j.jugador.Posicion);
            if (di < d) { d = di; mejor = i; }
        }
        Sonido.Efecto("puerta", 0.8f, 0.7f);
        j.ui.Golpe(0.15f);
        j.ui.Toast(mejor != null ? "¡CLAC! Un casillero se cerró de golpe... y no hay nadie." : "¡CLAC! Una puerta se cerró de golpe.", 2.5f);
    }

    // Mensaje al azar del número desconocido (distinto para Mateo).
    string MensajeDesconocido()
    {
        string[] m = Protagonista.EsMateo
            ? new[] { "Sé dónde estás, Mateo.", "Las cámaras también te graban a ti.", "Borra todo y nadie sale herido." }
            : new[] { "Te estoy mirando.", "Bonita mochila.", "¿Ya elegiste carrera?", "No corras. Es peor.", "Estoy más cerca de lo que crees." };
        return m[Random.Range(0, m.Length)];
    }

    // Mensajes en las paredes
    // Escribe en rojo en las paredes mensajes que dependen de lo que pasó en los bucles.
    void Pintar()
    {
        List<string> mensajes = new List<string>();
        float xCasillero = float.NaN;
        string prefijo = "casillero_" + piso + "_";
        foreach (string id in Memoria.Recuerdos)
            if (id.StartsWith(prefijo)) { float x; if (float.TryParse(id.Substring(prefijo.Length), out x)) xCasillero = x; }

        if (Protagonista.EsMateo) { mensajes.Add("DEJA LOS VIDEOS"); mensajes.Add("TE ESTOY VIENDO, MATEO"); }
        else
        {
            if (Memoria.Muertes >= 1) mensajes.Add("TE VI MORIR " + Memoria.Muertes + (Memoria.Muertes == 1 ? " VEZ" : " VECES"));
            if (Memoria.Dia >= 2) mensajes.Add("¿OTRA VEZ?");
            if (Memoria.Escapes >= 1) mensajes.Add("NO VAS A ESCAPAR");
            if (Memoria.Dia >= 4) mensajes.Add("¿YA SABES QUIÉN SOY?");
            mensajes.Add("FELIZ PRIMER DÍA");
        }
        Vector2 o = Mapa.Origen(piso);
        float yPared = Mapa.AnchoPasillo / 2f - 0.7f;
        int cuantos = Mathf.Min(2, mensajes.Count);
        // La pared del pasillo está llena (puertas, letreros, casilleros): los mensajes van escritos
        // en grande en el piso del pasillo, donde se leen de lejos. En la pared quedan manos y chorreados.
        float[] lugares = { -9f, 5f, 15f };
        Horno.Suspender();
        for (int i = 0; i < cuantos; i++)
        {
            string txt = mensajes[(i + piso + Memoria.Dia) % mensajes.Count];
            PintarUno(txt, o + new Vector2(lugares[(i + piso) % lugares.Length], 0.25f));
        }
        if (!float.IsNaN(xCasillero) && !Protagonista.EsMateo)
            PintarUno("TE VI EN ESTE CASILLERO", new Vector2(xCasillero, o.y + yPared - 2.0f));
        PintarParedes(o);
        PintarPuertas();
        Horno.Reanudar();

        // Si aparecen mientras la protagonista está en el piso, suena un golpe
        if (Libre && !j.RelojDetenido)
        {
            Sonido.Efecto("susto", 0.35f, 0.7f);
            j.ui.Toast("Alguien escribió algo en las paredes...", 3f);
        }
    }

    // Posición del último mensaje, tamaño de las letras y ancho aproximado de un mensaje.
    float ultimoX;
    const float TamLetra = 2.6f;
    static float AnchoMensaje(string txt) { return txt.Length * 0.3f; }

    // Escribe un mensaje con charcos y chorreados de pintura debajo.
    void PintarUno(string txt, Vector2 pos)
    {
        float ancho = AnchoMensaje(txt);
        System.Random r = new System.Random(txt.GetHashCode() ^ (piso * 31 + Memoria.Dia));
        // Charcos y salpicones debajo de las letras: así el mensaje se ve desde lejos
        Salpicadura.Poner(transform, Salpicadura.Charco, pos + new Vector2(-ancho / 2f + 0.2f, -0.35f), 1.5f, -1936, 0.9f, r.Next(2) == 0);
        Salpicadura.Poner(transform, Salpicadura.Grande, pos + new Vector2(ancho / 2f + 0.5f, 0.15f), 1.2f, -1936, 0.95f, r.Next(2) == 0);
        Salpicadura.Poner(transform, Salpicadura.Rastro, pos + new Vector2(ancho / 2f - 0.6f, -0.75f), 1.8f, -1936, 0.85f, r.Next(2) == 0, r.Next(-15, 15));
        Salpicadura.Poner(transform, Salpicadura.Gotas, pos + new Vector2((float)r.NextDouble() * ancho - ancho / 2f, 0.65f), 0.9f, -1936, 0.85f);
        Salpicadura.Poner(transform, Salpicadura.Gotitas, pos + new Vector2(-ancho / 2f - 0.6f, 0.4f), 0.7f, -1936, 0.85f);
        // Sombra y letras (rojo vivo, grandes)
        Util.Texto(txt, transform, pos + new Vector2(0.05f, -0.05f), TamLetra, new Color(0.08f, 0f, 0f, 0.8f), -1934);
        TextMesh tm = Util.Texto(txt, transform, pos, TamLetra, new Color(0.8f, 0.04f, 0.06f, 1f), -1933);
        pintadas.Add(tm);
    }

    // Manos, embarrados y chorreados en los tramos libres de la pared de arriba
    void PintarParedes(Vector2 o)
    {
        if (j.mapa == null) return;
        List<float> libres = j.mapa.ParedLibre(piso, 0.55f);
        if (libres.Count == 0) return;
        float yFrente = o.y + Mapa.AnchoPasillo / 2f - Mapa.Grosor / 2f - Mapa.AltoPared / 2f;
        int cuantos = Mathf.Min(libres.Count, 2 + Mathf.Min(2, Memoria.Dia - 1));
        for (int i = 0; i < cuantos; i++)
        {
            float x = o.x + libres[(i * Mathf.Max(1, libres.Count / cuantos) + piso + Memoria.Dia) % libres.Count];
            System.Random r = new System.Random((int)(x * 10f) ^ Memoria.Dia);
            bool espejo = r.Next(2) == 0;
            switch (r.Next(3))
            {
                case 0:   // una mano que se arrastró
                    Salpicadura.Poner(transform, Salpicadura.Mano, new Vector2(x, yFrente + 0.1f), 0.55f, -1444, 1f, espejo, r.Next(-15, 15));
                    Salpicadura.Poner(transform, Salpicadura.Chorreados, new Vector2(x + 0.35f, yFrente - 0.2f), 0.35f, -1445, 0.9f);
                    break;
                case 1:   // embarrado con chorreados
                    Salpicadura.Poner(transform, Salpicadura.Embarrada, new Vector2(x, yFrente), 0.8f, -1446, 0.9f, espejo);
                    Salpicadura.Poner(transform, Salpicadura.Chorreados, new Vector2(x + 0.15f, yFrente + 0.25f), 0.5f, -1445, 0.95f, espejo);
                    break;
                default:  // salpicón
                    Salpicadura.Poner(transform, Salpicadura.Diagonal, new Vector2(x, yFrente + 0.1f), 0.8f, -1445, 0.95f, espejo);
                    Salpicadura.Poner(transform, Salpicadura.Chorreados, new Vector2(x - 0.1f, yFrente - 0.15f), 0.38f, -1444, 0.9f);
                    break;
            }
            Salpicadura.Poner(transform, Salpicadura.CharcoChico, new Vector2(x + 0.2f, yFrente - 1.0f), 0.8f, -1936, 0.9f, espejo);
        }
    }

    // ---------- Sangre en las puertas ----------
    void PintarPuertas()
    {
        if (j.mapa == null) return;
        List<Sala> puertas = new List<Sala>();
        foreach (Sala s in j.mapa.Salas.Values)
            if (s.piso == piso && s.id != "ingreso" && s.tapon != null) puertas.Add(s);
        if (puertas.Count == 0) return;
        puertas.Sort((a, b) => a.Puerta.x.CompareTo(b.Puerta.x));
        int cuantas = Mathf.Min(puertas.Count, Memoria.Dia >= 3 ? 3 : 2);
        Vector2 o = Mapa.Origen(piso);
        for (int i = 0; i < cuantas; i++)
        {
            Sala s = puertas[(i * 2 + piso + Memoria.Dia) % puertas.Count];
            System.Random r = new System.Random(s.id.GetHashCode() ^ Memoria.Dia);
            float cx = s.Puerta.x;
            bool espejo = r.Next(2) == 0;
            if (s.arriba)
            {
                float yPared = o.y + Mapa.AnchoPasillo / 2f;
                float yFrente = yPared - Mapa.Grosor / 2f - Mapa.AltoPared / 2f;
                // Mano y embarrado en la pared, junto al marco (del lado contrario al letrero)
                Salpicadura.Poner(transform, Salpicadura.Mano, new Vector2(cx - 1.75f, yFrente + 0.05f), 0.55f, -1444, 1f, espejo, r.Next(-12, 12));
                Salpicadura.Poner(transform, Salpicadura.Embarrada, new Vector2(cx - 2.55f, yFrente), 0.75f, -1446, 0.85f);
                Salpicadura.Poner(transform, Salpicadura.Chorreados, new Vector2(cx - 1.35f, yFrente + 0.3f), 0.35f, -1385);   // sobre el marco
                // Salpicón sobre el letrero
                Salpicadura.Poner(transform, Salpicadura.Chico, new Vector2(cx + 3.1f, yFrente + 0.05f), 0.4f, -1466, 0.95f);
                // Charco y rastro que salen de la sala hacia el pasillo
                Salpicadura.Poner(transform, Salpicadura.Charco, new Vector2(cx + 0.2f, yPared - Mapa.Grosor / 2f - Mapa.AltoPared - 0.4f), 1.3f, -1938, 0.95f, espejo);
                Salpicadura.Poner(transform, Salpicadura.Rastro, new Vector2(cx + (espejo ? -1.3f : 1.3f), yPared - 2.3f), 1.4f, -1937, 0.9f, !espejo, espejo ? 14f : -14f);
            }
            else
            {
                float yPared = o.y - Mapa.AnchoPasillo / 2f;
                // Del lado de abajo solo se ve el borde del muro: la sangre queda en el piso del pasillo
                Salpicadura.Poner(transform, Salpicadura.CharcoGrande, new Vector2(cx, yPared + 1.0f), 1.6f, -1938, 0.95f, espejo);
                Salpicadura.Poner(transform, Salpicadura.Rastro, new Vector2(cx + (espejo ? 1.5f : -1.5f), yPared + 1.6f), 1.4f, -1937, 0.9f, espejo, espejo ? -10f : 10f);
                Salpicadura.Poner(transform, Salpicadura.Diagonal, new Vector2(cx - 0.9f, yPared + 0.55f), 0.7f, -1937, 0.9f);
                Salpicadura.Poner(transform, Salpicadura.Chico, new Vector2(cx + 2.9f, yPared + 0.5f), 0.4f, -1466, 0.95f);   // el letrero
            }
        }
    }

    // Espejo del baño
    // Si la protagonista pasa 1,5 segundos en el baño, el Pepino aparece en el espejo (una vez por día en cada piso).
    void RevisarEspejo()
    {
        if (banos == null || espejoHecho || !Libre) { enBano = 0f; return; }
        if (!banos.area.Contains(j.jugador.Posicion)) { enBano = 0f; return; }
        enBano += Time.deltaTime;
        if (enBano < 1.5f) return;
        espejoHecho = true;
        Memoria.Obtener("espejo_" + piso);
        StartCoroutine(Espejo());
    }

    // El Pepino aparece en el espejo un instante, con golpe y sonido.
    IEnumerator Espejo()
    {
        Horno.Suspender();
        GameObject go = new GameObject("Reflejo del Pepino");
        go.transform.SetParent(transform, false);
        go.transform.position = posEspejo + new Vector2(0f, -0.25f);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        Util.AplicarMaterial(sr);
        Horno.Reanudar();
        sr.sprite = Arte.Pepino().abajo[0];
        sr.sortingOrder = -1460;
        sr.color = new Color(1f, 1f, 1f, 0.85f);
        Sonido.Efecto("susto", 0.9f, 1f);
        Atmosfera.Susto(1f);
        j.ui.Golpe(0.35f);
        j.ui.Destello(new Color(0.8f, 0f, 0f), 0.25f);
        yield return new WaitForSeconds(0.45f);
        Destroy(go);
        j.ui.Toast("...en el espejo. Detrás de ti. Pero cuando te das vuelta, no hay nadie.", 3.5f);
    }
}
