using System.Collections.Generic;
using UnityEngine;

// Mapa de la sede La Paz de la Unifranz (Av. Héroes del Acre esquina Landaeta).
// Cada piso se dibuja como un pasillo central con salas arriba y abajo. La distribución
// es aproximada y se define en Definir(); cada fila de salas suma 48 m de ancho.
// Los pisos están separados 200 m en el eje X, así la posición X indica en qué piso se está.
// Las paredes y los muebles tienen BoxCollider2D en la capa Default, para bloquear el paso
// y la vista del Pepino.
public class Mapa : MonoBehaviour
{
    // Medidas generales en metros: separación entre pisos, largo y ancho del pasillo,
    // fondo de cada sala y grosor de las paredes.
    public const int Pisos = 5;
    public const float SeparacionPisos = 200f;
    public const float LargoPasillo = 48f;
    public const float AnchoPasillo = 6f;
    public const float FondoSala = 9f;
    public const float Grosor = 0.4f;

    public static readonly string[] NombresPiso = { "Planta Baja", "Piso 1", "Piso 2", "Piso 3", "Piso 4" };

    // Definición de una sala: nombre, ancho, si tiene puerta, color y el texto del cartel.
    public class DefSala
    {
        public string id;
        public string nombre;
        public float ancho;
        public bool abierta;   // tiene puerta al pasillo
        public bool especial;   // la puerta la controla la historia (por ejemplo, el auditorio)
        public Color color;
        public string info;   // texto del cartel cuando está cerrada (presenta la carrera)

        public DefSala(string id, string nombre, float ancho, bool abierta, string colorHex, string info)
        {
            this.id = id; this.nombre = nombre; this.ancho = ancho; this.abierta = abierta;
            color = Util.Hex(colorHex); this.info = info;
        }
    }

    // Salas construidas, por id.
    public readonly Dictionary<string, Sala> Salas = new Dictionary<string, Sala>();
    public int piso;   // cada escena construye un solo piso
    public Vector2 PuntoInicio { get; private set; }

    // Salas de arriba y de abajo del pasillo, por piso.
    readonly List<DefSala>[] arriba = new List<DefSala>[Pisos];
    readonly List<DefSala>[] abajo = new List<DefSala>[Pisos];

    // Lista de las salas de cada piso, de izquierda a derecha.
    void Definir()
    {
        for (int i = 0; i < Pisos; i++) { arriba[i] = new List<DefSala>(); abajo[i] = new List<DefSala>(); }

        // Planta Baja
        arriba[0].Add(new DefSala("patio", "Patio", 12, true, "#3f5f36", null));
        arriba[0].Add(new DefSala("cafeteria", "Cafetería", 12, true, "#6b4f3a", null));
        arriba[0].Add(new DefSala("auditorio", "AUDITORIO", 24, false, "#3d2236", null) { especial = true });

        abajo[0].Add(new DefSala("seguridad", "Seguridad", 12, true, "#34404f", null));
        abajo[0].Add(new DefSala("ingreso", "Ingreso", 12, true, "#4d4d5c", null));
        abajo[0].Add(new DefSala("banos0", "Baños", 12, false, "#2e3a3a",
            "Baños.\nAlguien escribió con labial en el espejo:\n<color=#ff4d4d>FELIZ PRIMER DÍA</color>"));
        abajo[0].Add(new DefSala("biblioteca", "Biblioteca", 12, false, "#3a3428",
            "BIBLIOTECA\nLibros, salas de estudio y computadoras para investigar.\nHoy está cerrada por la Inducción."));

        // Piso 1: Derecho, Ciencias Sociales y Empresariales
        arriba[1].Add(new DefSala("derecho", "Sala de Juicios Simulados — DERECHO", 24, true, "#4f3626", null));
        arriba[1].Add(new DefSala("psicologia", "Psicología", 12, false, "#3b3550",
            "PSICOLOGÍA\nEstudia la mente y el comportamiento humano.\nPractican evaluación y entrevistas en la Cámara Gesell:\nuna sala con un espejo que por el otro lado es una ventana."));
        arriba[1].Add(new DefSala("aulas1a", "Aulas", 12, false, "#2f3138",
            "Aulas del Piso 1.\nCerradas por la Semana de Inducción."));

        abajo[1].Add(new DefSala("economia", "Economía", 12, false, "#2f3d33",
            "ECONOMÍA\nAnaliza cómo se producen y reparten los recursos:\nmercados, precios, estadística y políticas económicas."));
        abajo[1].Add(new DefSala("contaduria", "Contaduría Pública", 12, false, "#2f3d33",
            "CONTADURÍA PÚBLICA\nRegistra y analiza las finanzas de empresas e instituciones:\ncontabilidad, auditoría e impuestos."));
        abajo[1].Add(new DefSala("administracion", "Administración de Empresas", 12, false, "#2f3d33",
            "ADMINISTRACIÓN DE EMPRESAS\nAprende a dirigir organizaciones:\nplanificación, talento humano, emprendimiento e innovación."));
        abajo[1].Add(new DefSala("banos1", "Baños", 12, false, "#2e3a3a",
            "Baños.\nUna de las puertas está cerrada por dentro.\nSe escucha a alguien respirando... y después nada."));

        // Piso 2: Comunicación y Diseño
        arriba[2].Add(new DefSala("periodismo", "Set de TV — PERIODISMO", 24, true, "#24242f", null));
        arriba[2].Add(new DefSala("diseno", "Diseño Gráfico", 12, false, "#3d2f45",
            "DISEÑO GRÁFICO Y PRODUCCIÓN CROSSMEDIA\nComunicación visual: ilustración, identidad de marca,\nanimación y contenido para muchos medios a la vez."));
        arriba[2].Add(new DefSala("publicidad", "Publicidad y Marketing", 12, false, "#45302f",
            "PUBLICIDAD Y MARKETING\nCrea campañas y construye marcas:\ncreatividad publicitaria y marketing digital."));

        abajo[2].Add(new DefSala("hoteleria", "Hotelería y Turismo", 12, false, "#2f4045",
            "ADMINISTRACIÓN DE HOTELERÍA Y TURISMO\nGestión de hoteles, servicios turísticos y atención al cliente.\nSalen mucho de viaje de práctica."));
        abajo[2].Add(new DefSala("radio", "Cabina de Radio", 12, false, "#24242f",
            "Cabina de Radio (Periodismo).\nEl micrófono está encendido. Por los parlantes solo se oye\nuna respiración... y una risa."));
        abajo[2].Add(new DefSala("aulas2b", "Aulas", 24, false, "#2f3138",
            "Aulas del Piso 2.\nCerradas por la Semana de Inducción."));

        // Piso 3: Ciencias de la Salud
        arriba[3].Add(new DefSala("medicina", "Sala de Simulación — MEDICINA", 24, true, "#2f4f4f", null));
        arriba[3].Add(new DefSala("odontologia", "Odontología", 12, false, "#2f4a4f",
            "ODONTOLOGÍA\nCuida la salud de la boca y los dientes.\nPractican con simuladores y sillones dentales antes de atender pacientes."));
        arriba[3].Add(new DefSala("bioquimica", "Bioquímica y Farmacia", 12, false, "#2f4f3c",
            "BIOQUÍMICA Y FARMACIA\nEstudia los medicamentos y los análisis clínicos.\nMucho laboratorio: reactivos, microscopios y batas."));

        abajo[3].Add(new DefSala("archivo", "Archivo de la Clínica", 12, false, "#3a3a3a",
            "Archivo de la Clínica.\nSolo personal autorizado.\nLa cerradura está rayada, como si alguien la hubiera forzado."));
        abajo[3].Add(new DefSala("aulas3b", "Aulas", 36, false, "#2f3138",
            "Aulas del Piso 3.\nCerradas por la Semana de Inducción."));

        // Piso 4: Ingenierías
        arriba[4].Add(new DefSala("sistemas", "Laboratorio de Computación — ING. DE SISTEMAS", 24, true, "#1f2a40", null));
        arriba[4].Add(new DefSala("servidores", "Sala de Servidores", 12, false, "#1a2233",
            "Sala de Servidores (Ingeniería de Sistemas).\nSe escucha el zumbido de los equipos... y alguien tecleando."));
        arriba[4].Add(new DefSala("comercial", "Ingeniería Comercial", 12, false, "#2b3a2f",
            "INGENIERÍA COMERCIAL\nNegocios, comercio exterior, finanzas y logística.\nAprenden cómo se mueven los productos y el dinero."));

        abajo[4].Add(new DefSala("aulas4b", "Aulas", 48, false, "#2f3138",
            "Aulas del Piso 4.\nCerradas por la Semana de Inducción."));
    }

    public const float AltoPared = 1.2f;   // alto del frente visible de las paredes (vista 3/4)

    static readonly Color ColorPasillo = new Color(0.66f, 0.66f, 0.6f);   // baldosa gris verdosa y gastada
    static readonly Color PinturaPasillo = new Color(0.72f, 0.72f, 0.64f);

    // En qué piso está una sala (aunque ese piso no esté construido en esta escena). -1 si no existe.
    public int PisoDeSala(string id)
    {
        for (int p = 0; p < Pisos; p++)
        {
            if (arriba[p] != null) foreach (DefSala d in arriba[p]) if (d.id == id) return p;
            if (abajo[p] != null) foreach (DefSala d in abajo[p]) if (d.id == id) return p;
        }
        return -1;
    }

    // Define las salas sin dibujar nada (lo usa el mapa de la escena 10_Pantallas).
    public void PrepararPlano() { if (arriba[0] == null) Definir(); }

    // Plano de cualquier piso (para el mapa grande): salas con su nombre y su área, sin construir nada.
    public List<Sala> PlanoDePiso(int p)
    {
        List<Sala> l = new List<Sala>();
        if (p < 0 || p >= Pisos || arriba[p] == null) return l;
        Vector2 o = Origen(p);
        for (int fila = 0; fila < 2; fila++)
        {
            bool esArriba = fila == 0;
            float x = -LargoPasillo / 2f;
            float yPasillo = esArriba ? AnchoPasillo / 2f : -AnchoPasillo / 2f;
            float yFondo = esArriba ? yPasillo + FondoSala : yPasillo - FondoSala;
            foreach (DefSala d in esArriba ? arriba[p] : abajo[p])
            {
                Sala s = new Sala();
                s.id = d.id; s.nombre = d.nombre; s.piso = p; s.arriba = esArriba; s.ancho = d.ancho;
                s.area = new Rect(o.x + x, o.y + Mathf.Min(yPasillo, yFondo), d.ancho, FondoSala);
                s.Centro = s.area.center;
                l.Add(s);
                x += d.ancho;
            }
        }
        return l;
    }

    // Construye el piso de esta escena dentro del contexto "Mapa" del Horno.
    public void Construir()
    {
        Horno.Empezar("Mapa");
        try { ConstruirInterno(); }
        finally { Horno.Terminar(); }
    }

    // Define las salas, construye el piso y, en la Planta Baja, la vereda y la calle.
    void ConstruirInterno()
    {
        Definir();
        DetrasDelMuro.Limpiar();
        // Las salas de otras carreras que se pueden explorar tienen la puerta abierta
        for (int p = 0; p < Pisos; p++)
        {
            foreach (DefSala d in arriba[p]) if (Exploracion.EsExplorable(d.id)) d.abierta = true;
            foreach (DefSala d in abajo[p]) if (Exploracion.EsExplorable(d.id)) d.abierta = true;
        }
        piso = Mathf.Clamp(piso, 0, Pisos - 1);
        ConstruirPiso(piso);
        if (piso != 0)
        {
            PuntoInicio = LlegadaEscaleras(piso);
            return;
        }
        PuntoInicio = Salas["ingreso"].Centro + new Vector2(0f, -1.5f);

        // Fachada: la calle y la vereda de la Av. Héroes del Acre
        Vector2 o = Origen(0);
        Util.Mosaico("Acera", transform, Arte.SueloDibujado("Pavimento") ?? Arte.Suelo(TipoSuelo.Piedra, Util.Hex("#a8a196")), o + new Vector2(0, -13.5f), new Vector2(60f, 3f), -2000);
        Util.Mosaico("Calle", transform, Arte.Suelo(TipoSuelo.Calle, Util.Hex("#4a4a50")), o + new Vector2(0, -18f), new Vector2(60f, 6f), -2000);
        for (float x = -28f; x < 30f; x += 4f)
            Util.Rect("Línea", transform, o + new Vector2(x, -18f), new Vector2(1.8f, 0.15f), Util.Hex("#e9c46a"), -1990);
        Util.TextoEnPared("Av. Héroes del Acre", transform, o + new Vector2(10f, -18f), 2.2f, new Color(1, 1, 1, 0.55f), -1985);
        Util.Rect("Letrero", transform, o + new Vector2(-17f, -13.2f), new Vector2(7.5f, 1.1f), Util.Hex("#0b3d91"), -1980);
        Util.TextoEnPared("UNIFRANZ  ·  SEDE LA PAZ", transform, o + new Vector2(-17f, -13.2f), 1.5f, Util.Hex("#ffffff"), -1975);
        // Felpudo afuera de la puerta de vidrio
        Util.Plano("Felpudo entrada", transform, Arte.Alfombrilla("#3d405b"), Salas["ingreso"].P(0f, -5.05f), -1950).transform.localScale = new Vector3(0.72f, 0.8f, 1f);
        // Bordes invisibles de la vereda: se puede salir por la puerta, pero no llegar a la calle
        Util.Muro(transform, o + new Vector2(0f, -15.15f), new Vector2(60f, 0.3f), new Color(0f, 0f, 0f, 0f)).name = "Borde vereda";
        Util.Muro(transform, o + new Vector2(-30.15f, -13.5f), new Vector2(0.3f, 3.4f), new Color(0f, 0f, 0f, 0f)).name = "Borde vereda";
        Util.Muro(transform, o + new Vector2(30.15f, -13.5f), new Vector2(0.3f, 3.4f), new Color(0f, 0f, 0f, 0f)).name = "Borde vereda";
        Util.Objeto("Planta", transform, Arte.Planta(), o + new Vector2(-11f, -13.3f));
        Util.Objeto("Planta", transform, Arte.Planta(), o + new Vector2(-1f, -13.3f));
    }

    // Busca o crea una carpeta en la Hierarchy para ordenar los objetos.
    public static Transform Grupo(string nombre, Transform padre)
    {
        string id;
        GameObject ya = Horno.Siguiente(out id);
        if (ya != null) return ya.transform;
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        Horno.Marcar(go, id);
        return go.transform;
    }

    // Origen de cada piso y en qué piso está una posición.
    public static Vector2 Origen(int piso) { return new Vector2(piso * SeparacionPisos, 0f); }

    public static int PisoDe(Vector2 pos)
    {
        return Mathf.Clamp(Mathf.RoundToInt(pos.x / SeparacionPisos), 0, Pisos - 1);
    }

    // Puntos fijos de cada piso: escaleras y ascensor, lado a lado contra la pared de arriba
    // del pasillo, a la izquierda. Estos puntos son donde se usan (frente a cada uno).
    public static Vector2 Escaleras(int piso) { return Origen(piso) + new Vector2(-22.65f, 0.9f); }
    public static Vector2 Ascensor(int piso) { return Origen(piso) + new Vector2(-20.55f, 0.9f); }
    // Al llegar, la protagonista aparece un poco más lejos del radio de uso, para que el menú no se abra solo.
    public static Vector2 LlegadaEscaleras(int piso) { return Origen(piso) + new Vector2(-22.65f, -1.1f); }
    public static Vector2 LlegadaAscensor(int piso) { return Origen(piso) + new Vector2(-20.55f, -1.1f); }
    const float BaseAccesos = 1.35f;   // borde de abajo de los dibujos, justo delante de la pared
    const float AltoAccesos = 1.95f;

    // Construye un piso: pasillo, escaleras, ascensor, las dos filas de salas y la decoración del pasillo.
    void ConstruirPiso(int p)
    {
        Vector2 o = Origen(p);
        Transform t = Grupo(NombresPiso[p], transform);

        // Pasillo
        Util.Mosaico("Pasillo", t, Arte.SueloDibujado("Piedra") ?? Arte.SueloDibujado("Linoleo") ?? Arte.Suelo(TipoSuelo.Ceramica, ColorPasillo), o, new Vector2(LargoPasillo, AnchoPasillo), -2000);
        MuroV(t, o + new Vector2(-LargoPasillo / 2f, 0), AnchoPasillo + Grosor);
        MuroV(t, o + new Vector2(LargoPasillo / 2f, 0), AnchoPasillo + Grosor);
        Util.TextoEnPared(NombresPiso[p].ToUpper(), t, o + new Vector2(-13f, 0.2f), 1.6f, new Color(0f, 0f, 0f, 0.18f), -1985);

        // Escaleras y ascensor
        Sprite escDib = PorAlto("Accesos/Escalera", AltoAccesos), ascDib = PorAlto("Accesos/Ascensor", AltoAccesos);
        if (escDib != null && ascDib != null)
        {
            // Dibujos nuevos: apoyados en el piso del pasillo, pegados a la pared
            Util.Objeto("Escaleras", t, escDib, o + new Vector2(Escaleras(p).x - o.x, BaseAccesos));
            Util.Objeto("Ascensor", t, ascDib, o + new Vector2(Ascensor(p).x - o.x, BaseAccesos));
        }
        else
        {
            Util.Objeto("Escaleras", t, Arte.Escaleras(), Escaleras(p) + new Vector2(0f, -1f));
            Util.Texto("Escaleras", t, Escaleras(p) + new Vector2(0f, 1.6f), 0.8f, Color.white, 0);
            Util.Objeto("Ascensor", t, Arte.Ascensor(), Ascensor(p) + new Vector2(0f, -1.1f));
            Util.Texto("Ascensor", t, Ascensor(p) + new Vector2(0f, -1.55f), 0.8f, Color.white, 0);
        }

        FilaSalas(p, t, arriba[p], true);
        FilaSalas(p, t, abajo[p], false);
        DecorarPasillo(p, t);
    }

    // Muros
    // Muro horizontal. Si tiene frente visible, se dibuja la pared con su sombra y el collider
    // queda solo en la base, para que los personajes puedan pasar por detrás.
    void MuroH(Transform t, float x0, float x1, float y, bool conFrente, Color pintura)
    {
        float ancho = x1 - x0;
        if (ancho <= 0.01f) return;
        float cx = (x0 + x1) / 2f;
        GameObject tope = Util.Rect("Muro", t, new Vector2(cx, y), new Vector2(ancho + Grosor, Grosor), Util.Hex("#2a2733"), -1400).gameObject;
        if (conFrente)
        {
            float yFrente = y - Grosor / 2f - AltoPared / 2f;
            Util.Mosaico("Pared", t, Arte.ParedFrente(pintura), new Vector2(cx, yFrente), new Vector2(ancho + Grosor, AltoPared), -1500);
            // Sombra de la pared sobre el piso
            Util.Mosaico("Sombra pared", t, Arte.SombraPared(), new Vector2(cx, yFrente - AltoPared / 2f - 0.45f), new Vector2(ancho + Grosor, 0.9f), -1940);
            BoxCollider2D bc = Util.Colision(tope);
            // El collider ocupa solo una franja de 0,32 m en la base del muro. Del otro lado se puede
            // quedar detrás de la pared: el personaje queda tapado y solo se le ve la cabeza.
            float yBase = y - Grosor / 2f - AltoPared;
            const float altoChoque = 0.32f;
            float centro = yBase + altoChoque / 2f;
            bc.size = new Vector2(1f, altoChoque / Grosor);
            bc.offset = new Vector2(0f, (centro - y) / Grosor);
            // La zona "detrás del muro" empieza en la misma base, para que nunca se vea al personaje
            // parado sobre el frente de la pared.
            DetrasDelMuro.Registrar(new Rect(x0 - Grosor / 2f, yBase + 0.02f, ancho + Grosor, y + Grosor / 2f - (yBase + 0.02f)));
        }
        else Util.Colision(tope);
    }

    // Muro vertical (los costados de las salas), con collider completo.
    void MuroV(Transform t, Vector2 centro, float alto)
    {
        Util.Muro(t, centro, new Vector2(Grosor, alto), Util.Hex("#2a2733")).GetComponent<SpriteRenderer>().sortingOrder = -1400;
    }

    // Salas
    // Construye una fila de salas: muros, puerta, placa con el nombre, cartel, piso, luz y muebles.
    void FilaSalas(int p, Transform t, List<DefSala> fila, bool esArriba)
    {
        Vector2 o = Origen(p);
        float x = -LargoPasillo / 2f;
        float yPasillo = esArriba ? AnchoPasillo / 2f : -AnchoPasillo / 2f;
        float yFondo = esArriba ? yPasillo + FondoSala : yPasillo - FondoSala;

        foreach (DefSala d in fila)
        {
            float x0 = x, x1 = x + d.ancho;
            x = x1;
            float cx = (x0 + x1) / 2f;
            float cy = (yPasillo + yFondo) / 2f;

            Sala s = new Sala();
            s.id = d.id;
            s.nombre = d.nombre;
            s.piso = p;
            s.ancho = d.ancho;
            s.arriba = esArriba;
            s.area = new Rect(o.x + x0, o.y + Mathf.Min(yPasillo, yFondo), d.ancho, FondoSala);
            s.Centro = o + new Vector2(cx, cy);
            float dentro = esArriba ? 1.2f : -1.6f;
            s.Puerta = o + new Vector2(cx, yPasillo + dentro);
            s.FrentePuerta = o + new Vector2(cx, yPasillo - (esArriba ? 1.9f : -1.0f));
            Salas[d.id] = s;

            TipoSuelo ts; Color cs;
            SueloDe(d, out ts, out cs);
            Util.Mosaico("Suelo " + d.nombre, t, Arte.SueloDibujado(SueloDibujadoDe(d.id)) ?? Arte.Suelo(ts, cs), s.Centro, new Vector2(d.ancho, FondoSala), -2000);

            Color pintura = Col.Claro(d.color, 0.45f);
            float wx0 = o.x + x0, wx1 = o.x + x1;
            // Muros laterales
            MuroV(t, o + new Vector2(x0, cy), FondoSala + Grosor);
            MuroV(t, o + new Vector2(x1, cy), FondoSala + Grosor);
            // En las salas de arriba hay un tope invisible en cada costado, para que nadie pase
            // de una sala a otra caminando detrás de la pared
            if (esArriba)
            {
                float yF = o.y + yPasillo - Grosor / 2f - AltoPared / 2f;
                Util.Muro(t, o + new Vector2(x0, yF - o.y), new Vector2(Grosor, AltoPared), new Color(0f, 0f, 0f, 0f)).name = "Tope detrás del muro";
                Util.Muro(t, o + new Vector2(x1, yF - o.y), new Vector2(Grosor, AltoPared), new Color(0f, 0f, 0f, 0f)).name = "Tope detrás del muro";
            }
            // Muro del fondo (su frente solo se ve en las salas de arriba)
            if (d.id == "ingreso" && p == 0)
            {
                // Hueco para la puerta de vidrio de la entrada; el muro sigue a los costados
                float mitad = PuertaEntrada.AnchoHueco / 2f + Grosor / 2f;   // MuroH suma medio grosor en cada punta
                MuroH(t, wx0, o.x + cx - mitad, o.y + yFondo, esArriba, pintura);
                MuroH(t, o.x + cx + mitad, wx1, o.y + yFondo, esArriba, pintura);
            }
            else MuroH(t, wx0, wx1, o.y + yFondo, esArriba, pintura);

            // Muro hacia el pasillo, con el hueco de la puerta
            bool conHueco = d.abierta || d.especial;
            Color pinturaPasillo = esArriba ? PinturaPasillo : pintura;
            float anchoPuerta = 2.4f;
            if (conHueco)
            {
                float tramo = (d.ancho - anchoPuerta) / 2f;
                MuroH(t, wx0, wx0 + tramo, o.y + yPasillo, true, pinturaPasillo);
                MuroH(t, wx1 - tramo, wx1, o.y + yPasillo, true, pinturaPasillo);
                // Marco de la puerta
                float yMarco = o.y + yPasillo - Grosor / 2f - AltoPared / 2f;
                Util.Rect("Marco", t, new Vector2(o.x + cx - anchoPuerta / 2f, yMarco), new Vector2(0.18f, AltoPared + Grosor), Util.Hex("#6b4a2f"), -1390);
                Util.Rect("Marco", t, new Vector2(o.x + cx + anchoPuerta / 2f, yMarco), new Vector2(0.18f, AltoPared + Grosor), Util.Hex("#6b4a2f"), -1390);
                Util.Plano("Alfombrilla", t, Arte.Alfombrilla(d.especial ? "#9d0208" : "#3d405b"),
                    o + new Vector2(cx, yPasillo - (esArriba ? 0.6f : -0.6f) - (esArriba ? AltoPared : 0f)), -1950);

                // Tapón invisible para que la historia pueda cerrar la puerta
                GameObject tapon = Util.Muro(t, o + new Vector2(cx, yPasillo), new Vector2(anchoPuerta, Grosor), Util.Hex("#6b2b2b"));
                tapon.name = "Puerta " + d.nombre;
                tapon.GetComponent<SpriteRenderer>().sortingOrder = -1390;
                BoxCollider2D bt = tapon.GetComponent<BoxCollider2D>();
                bt.size = new Vector2(1f, (Grosor + AltoPared) / Grosor);
                bt.offset = new Vector2(0f, -(AltoPared / 2f) / Grosor);
                tapon.SetActive(d.especial);
                s.tapon = tapon;

                // Placa con el nombre junto a la puerta. Arriba va en el frente de la pared;
                // abajo va sobre el borde del muro, porque de ese lado no se ve el frente
                string corto = NombreCorto(d);
                Vector2 posCartel = esArriba ? o + new Vector2(cx + 2.5f, yPasillo - Grosor / 2f - AltoPared * 0.55f) : o + new Vector2(cx + 2.5f, yPasillo + Grosor / 2f + 0.26f);
                if (!esArriba)
                {
                    // Abajo, el letrero va parado sobre el muro con dos patas, mirando al pasillo
                    Util.Rect("Pata letrero", t, posCartel + new Vector2(-0.45f, -0.22f), new Vector2(0.06f, 0.2f), Util.Hex("#3b4252"), -1474);
                    Util.Rect("Pata letrero", t, posCartel + new Vector2(0.45f, -0.22f), new Vector2(0.06f, 0.2f), Util.Hex("#3b4252"), -1474);
                }
                float anchoPlaca = Mathf.Max(1.4f, corto.Length * 0.21f + 0.4f);
                Util.Plano("Placa " + corto, t, Placa(anchoPlaca), posCartel, -1472);
                Util.TextoEnPared(corto, t, posCartel + new Vector2(0f, -0.01f), 0.74f, Util.Hex("#e9e4d8"), -1468);
            }
            else
            {
                MuroH(t, wx0, wx1, o.y + yPasillo, true, pinturaPasillo);
            }

            // Nombre de la sala cerca de la pared del fondo
            float yNombre = esArriba ? yFondo - 0.8f : yFondo + 0.8f;
            if (d.id != "ingreso")   // en el Ingreso va la puerta de vidrio, que ya tiene su placa
            Util.TextoEnPared(d.nombre, t, o + new Vector2(cx, yNombre), d.ancho >= 24 ? 1.2f : 0.9f, esArriba ? Util.Hex("#2b2433") : new Color(1, 1, 1, 0.55f), esArriba ? -1460 : -1985);

            // Cartel informativo en la puerta de las salas cerradas
            if (!conHueco && !string.IsNullOrEmpty(d.info))
            {
                Vector2 posCartel = esArriba ? o + new Vector2(cx, yPasillo - 0.9f) : o + new Vector2(cx, yPasillo + 0.5f);
                Util.Rect("Cartel", t, posCartel, new Vector2(1.3f, 0.6f), Util.Hex("#f1e3b5"), -1380);
                Util.Rect("Cartel borde", t, posCartel, new Vector2(1.45f, 0.75f), Util.Hex("#6b4a2f"), -1385);
                string info = d.info, titulo = d.nombre;
                Interactuable.Crear(t, posCartel + new Vector2(0f, esArriba ? -0.6f : 0f), "Leer cartel: " + d.nombre, delegate
                {
                    Juego.I.dialogo.Decir(titulo, new string[] { info });
                }, 1.5f);
            }

            // Luz cálida en las salas
            for (float lx = -s.ancho / 2f + 6f; lx < s.ancho / 2f; lx += 12f)
            {
                SpriteRenderer luz = Util.Plano("Luz", t, Arte.Luz(), s.P(lx, esArriba ? -0.5f : 0.5f), -1945);
                luz.transform.localScale = new Vector3(2.6f, 2.2f, 1f);
            }
            Decorar(s, t);
        }
    }

    // Dibuja una placa metálica oscura con borde claro y dos tornillos, para el nombre de la sala.
    static Sprite Placa(float ancho)
    {
        int w = Mathf.RoundToInt(ancho * 40f), h = 15;
        Sprite s;
        string k = "placa_sala_" + w;
        if (Arte.EnCache(k, out s)) return s;
        Lienzo L = new Lienzo(w, h);
        Color fondo = Util.Hex("#14223a"), borde = Util.Hex("#6c7a91"), luz = Util.Hex("#2a3f63"), sombra = Util.Hex("#0a1120");
        L.R(0, 0, w - 1, h - 1, borde);
        L.R(1, 1, w - 2, h - 2, fondo);
        L.R(1, h - 3, w - 2, h - 2, luz);
        L.R(1, 1, w - 2, 1, sombra);
        L.P(3, h / 2, borde); L.P(w - 4, h / 2, borde);
        return Arte.Crear(k, L, Arte.PivotCentro, 40f, Vector4.zero);
    }

    // Nombre corto de la sala para la placa.
    static string NombreCorto(DefSala d)
    {
        switch (d.id)
        {
            case "derecho": return "DERECHO";
            case "periodismo": return "PERIODISMO";
            case "medicina": return "MEDICINA";
            case "sistemas": return "ING. SISTEMAS";
            case "auditorio": return "AUDITORIO";
        }
        return d.nombre.ToUpper();
    }

    // Piso dibujado de cada sala (Resources/Suelos); null usa el que corresponde a su tipo.
    static string SueloDibujadoDe(string id)
    {
        // según la lista Aulas_por_piso.csv del paquete de arte
        if (id == "ingreso" || id == "seguridad") return "Ceramica";
        if (id == "archivo" || id == "bioquimica" || id == "odontologia") return "Clinico";
        if (id == "cafeteria" || id == "biblioteca") return "Madera";
        if (id == "auditorio") return "Estudio";
        if (id == "patio") return "Terracota";
        if (id.StartsWith("aulas") || id == "economia" || id == "contaduria" || id == "administracion") return "CeramicaBeige";
        if (id == "psicologia" || id == "comercial") return "AlfombraVerde";
        return null;
    }

    // Tipo y color de piso de cada sala, cuando no hay piso dibujado.
    static void SueloDe(DefSala d, out TipoSuelo t, out Color c)
    {
        string id = d.id;
        t = TipoSuelo.Ceramica; c = Col.Claro(d.color, 0.55f);
        if (id == "patio") { t = TipoSuelo.Pasto; c = Util.Hex("#4f8f3a"); }
        else if (id == "ingreso" || id == "seguridad") { t = TipoSuelo.Piedra; c = Util.Hex("#cfc4ae"); }
        else if (id == "cafeteria" || id == "hoteleria") { t = TipoSuelo.Terracota; c = Util.Hex("#c46a44"); }
        else if (id == "auditorio") { t = TipoSuelo.Alfombra; c = Util.Hex("#6e1423"); }
        else if (id == "derecho") { t = TipoSuelo.Madera; c = Util.Hex("#9c6a3e"); }
        else if (id.StartsWith("aulas") || id == "diseno" || id == "publicidad") { t = TipoSuelo.Madera; c = Util.Hex("#c2935f"); }
        else if (id.StartsWith("banos")) { t = TipoSuelo.Azulejo; c = Util.Hex("#5f7d86"); }
        else if (id == "biblioteca") { t = TipoSuelo.Alfombra; c = Util.Hex("#2f5d50"); }
        else if (id == "psicologia" || id == "comercial") { t = TipoSuelo.Alfombra; c = Util.Hex("#4a4e69"); }
        else if (id == "economia" || id == "contaduria" || id == "administracion") { t = TipoSuelo.Alfombra; c = Util.Hex("#3d5a80"); }
        else if (id == "periodismo" || id == "radio") { t = TipoSuelo.Estudio; c = Util.Hex("#2b2b33"); }
        else if (id == "medicina" || id == "odontologia" || id == "bioquimica" || id == "archivo") { t = TipoSuelo.Clinico; c = Util.Hex("#e3eeec"); }
        else if (id == "sistemas" || id == "servidores") { t = TipoSuelo.Tecnico; c = Util.Hex("#8f97a3"); }
    }

    // Decoración
    // Atajos para colocar un objeto sin collider (O) o con collider en la base (OS).
    void O(Transform t, Sprite s, Vector2 pos) { Util.Objeto(s.name, t, s, pos); }
    void OS(Transform t, Sprite s, Vector2 pos, Vector2 col) { Util.Objeto(s.name, t, s, pos, col); }

    // Escritorios en filas, con o sin computadora.
    void FilaEscritorios(Transform t, Sala s, int columnas, int filas, float x0, float y0, float dx, float dy, bool pc, string pantalla, string silla)
    {
        for (int f = 0; f < filas; f++)
            for (int c = 0; c < columnas; c++)
            {
                Vector2 pos = s.P(x0 + c * dx, y0 - f * dy);
                OS(t, Arte.Escritorio(pc, pantalla), pos, new Vector2(1.8f, 0.6f));
                O(t, Arte.Silla(silla), pos + new Vector2(0f, -0.75f));
            }
    }

    // Mueble dibujado (Resources/Arte) con un alto en el mundo. Conserva las proporciones del PNG
    // y el pivote queda abajo al centro. Dib hace lo mismo pero con un ancho.
    static Sprite PorAlto(string archivo, float alto)
    {
        Texture2D tx = ArtePng.Textura("Arte/" + archivo);
        return tx == null ? null : ArtePng.PorAncho("Arte/" + archivo, alto * tx.width / tx.height, Arte.PivotPies);
    }

    static Sprite Dib(string archivo, float ancho) { return ArtePng.PorAncho("Arte/" + archivo, ancho, Arte.PivotPies); }

    // Pupitres en filas (aulas).
    void FilaPupitres(Transform t, Sala s, int cols, int filas, float x0, float yTop, float dx, float dy)
    {
        Sprite p = Dib("Pupitre", 0.95f);
        for (int f = 0; f < filas; f++)
            for (int c = 0; c < cols; c++)
                OS(t, p, s.P(x0 + c * dx, yTop - f * dy), new Vector2(0.8f, 0.45f));
    }

    // Muebles dibujados de cada sala. Van contra la pared del fondo y a los costados,
    // lejos de la puerta para no tapar el paso.
    void DecorarDibujos(Sala s, Transform t)
    {
        if (ArtePng.Textura("Arte/Salas/Cafetera") == null) return;
        float fondo = s.arriba ? 2.7f : -3.9f;   // pegado a la pared del fondo
        float bx = s.ancho / 2f - 1.2f;   // costados
        System.Action<string, float, float, float> M = delegate (string n, float ancho, float x, float y)
        {
            Sprite sp = Dib("Salas/" + n, ancho);
            if (sp != null) OS(t, sp, s.P(x, y), new Vector2(ancho * 0.85f, 0.45f));
        };
        System.Action<string, float, float, float> M2 = delegate (string n, float ancho, float x, float y)
        {
            Sprite sp = Dib(n, ancho);
            if (sp != null) OS(t, sp, s.P(x, y), new Vector2(ancho * 0.85f, 0.45f));
        };
        System.Action<string, float, float, float> Pared = delegate (string n, float ancho, float x, float y)
        {
            Sprite sp = ArtePng.PorAncho("Arte/Salas/" + n, ancho, Arte.PivotCentro);
            if (sp != null) Util.Plano(n, t, sp, s.P(x, y), -1480);
        };
        switch (s.id)
        {
            case "patio":
                M("FarolPatio", 0.45f, -5f, -3.6f); M("FarolPatio", 0.45f, 5f, -3.6f);
                M("MesaPatio", 1.8f, 2.6f, -1.2f); M("BasureroPatio", 0.6f, 5.2f, 2.6f);
                break;
            case "cafeteria":
                M("Cafetera", 0.7f, -5.2f, 2.5f);
                break;
            case "auditorio":
                M("EstructuraLuces", 3f, -7.5f, 2.6f); M("EstructuraLuces", 3f, 7.5f, 2.6f);
                break;
            case "seguridad":
                M("ConsolaCCTV", 1.6f, bx - 0.6f, fondo); Pared("CamaraPared", 0.7f, -bx, s.arriba ? 3.8f : 3.2f);
                break;
            case "ingreso":
                // Molinetes en la puerta al pasillo, sin collider propio (la barra la pone Molinetes.cs)
                { Sprite tq = Dib("Salas/Torniquete", 1.15f); if (tq != null) { O(t, tq, s.P(-0.62f, 2.85f)); O(t, tq, s.P(0.62f, 2.85f)); } }
                M("BancaEspera", 2f, -3.6f, -3.6f);
                if (Dib("Recepcion/Directorio", 1.1f) != null) M2("Recepcion/Directorio", 1.1f, -bx, 2.4f);
                else M("Directorio", 1.1f, -bx, 2.4f);
                break;
            case "banos0": case "banos1":
                Pared("Secamanos", 0.55f, bx, 3.2f);
                break;
            case "biblioteca":
                M("MostradorBiblioteca", 2.4f, bx - 1.2f, 2.4f); M("CarroLibros", 0.9f, -bx, 2.4f);
                M("MesaBiblioteca", 2.2f, -3f, -1.6f); M("MesaBiblioteca", 2.2f, 3f, -1.6f);
                break;
            case "psicologia":
                M("SillonPsicologia", 1f, 2.4f, -0.8f); M("MesaPsicologia", 1.2f, 0.2f, 0.2f); M("Separador", 1.8f, bx - 0.5f, fondo);
                break;
            case "economia": case "administracion": case "comercial":
                M(s.id == "comercial" ? "MostradorComercial" : "MesaReuniones", 2.2f, bx - 0.8f, fondo);
                M("Proyector", 0.7f, -bx, fondo);
                break;
            case "contaduria":
                M("MesaContabilidad", 2f, bx - 0.8f, fondo); M("ArchivadorAdministracion", 0.7f, -bx, fondo);
                break;
            case "diseno":
                M("Caballete", 0.8f, -bx, fondo); M("Plotter", 1.8f, bx - 0.7f, fondo); M("Muestrario", 1f, -bx + 1.4f, fondo);
                break;
            case "publicidad":
                M("FondoFotografia", 1.8f, -bx + 0.4f, fondo); M("CajaLuz", 0.7f, -bx + 2.3f, fondo); M("PanelesExposicion", 1.3f, bx - 0.4f, fondo);
                break;
            case "hoteleria":
                M("CarroEquipaje", 1f, -bx, -3.6f); M("CarroLimpieza", 1.1f, bx, 2.4f); M("MesaMontaje", 1.6f, 0.5f, -3.4f);
                break;
            case "radio":
                Pared("PanelAcustico", 1f, -3.5f, 3.6f); Pared("PanelAcustico", 1f, 3.5f, 3.6f);
                break;
            case "odontologia":
                M("BandejaDental", 0.8f, -1.2f, 0.2f); M("LavamanosDental", 1.4f, bx - 0.6f, fondo); M("RayosXDental", 0.9f, -bx + 0.4f, fondo);
                break;
            case "bioquimica":
                M("CampanaExtractora", 1.3f, -bx + 0.5f, fondo); M("RefrigeradorMuestras", 0.8f, 1.4f, fondo);
                break;
            case "archivo":
                M("CajoneraMuestras", 1.2f, bx - 0.5f, 2.4f); M("ArchivadorClinico", 1f, -bx, 2.4f);
                break;
            case "servidores":
                M("PanelRed", 0.9f, -bx, fondo - 2.6f); M("GabineteCableado", 0.9f, bx, fondo - 2.6f);
                break;
        }
        if (s.id.StartsWith("aulas"))
        {
            M("MesaDocente", 1.7f, bx - 1f, s.arriba ? 2.7f : 2.4f);
            M("Proyector", 0.7f, -bx, s.arriba ? 2.7f : 2.4f);
        }
    }

    // Decoración de cada sala según su tipo (aulas, laboratorios, oficinas, baños, etc.).
    void Decorar(Sala s, Transform t)
    {
        // Polvo y suciedad en todas las salas
        int hs = 17; foreach (char ch in s.id) hs = hs * 31 + ch;
        System.Random rs = new System.Random(hs);
        for (int i = 0; i < Mathf.Max(2, (int)(s.ancho / 5f)); i++)
        {
            Vector2 pm = s.P(-s.ancho / 2f + 1.5f + (float)rs.NextDouble() * (s.ancho - 3f), -3.2f + (float)rs.NextDouble() * 6f);
            SpriteRenderer m = Util.Plano("Mancha", t, Arte.ManchaSuelo(i % 4), pm, -1985);
            m.transform.localScale = new Vector3(1.2f + (float)rs.NextDouble(), 1f + (float)rs.NextDouble() * 0.5f, 1f);
        }
        if (s.id != "patio" && rs.Next(2) == 0) Util.Plano("Papeles", t, Arte.Papeles(rs.Next(4)), s.P(-2f + (float)rs.NextDouble() * 4f, -2.8f), -1970);

        // En las salas de arriba la pared del fondo está en y = +4,5 y su frente baja hasta unos 3,3.
        // En las de abajo, la pared con frente es la del pasillo (y = +4,5) y el fondo está en y = -4,5.
        switch (s.id)
        {
            case "patio":
                OS(t, Arte.Arbol(), s.P(-3.6f, 0.6f), new Vector2(0.6f, 0.4f));
                OS(t, Arte.Arbol(), s.P(3.6f, 0.9f), new Vector2(0.6f, 0.4f));
                OS(t, Arte.Banca(), s.P(0f, -2.6f), new Vector2(3.8f, 0.4f));
                O(t, Arte.Planta(), s.P(-5f, 2.8f)); O(t, Arte.Planta(), s.P(5f, 2.8f));
                break;
            case "cafeteria":
                OS(t, Dib("MostradorCafeteria", 3.4f) ?? Arte.Mostrador(), s.P(-2.4f, 2.2f), new Vector2(3f, 0.6f));
                if (Dib("Expendedora", 1.3f) != null) OS(t, Dib("Expendedora", 1.3f), s.P(2.2f, 2.4f), new Vector2(1.2f, 0.5f));
                for (int i = 0; i < 3; i++)
                {
                    Vector2 m = s.P(-3.5f + i * 3.5f, -1.4f);
                    OS(t, Arte.MesaRedonda(), m, new Vector2(1.2f, 0.5f));
                    O(t, Arte.Silla("#e76f51"), m + new Vector2(-1f, -0.3f));
                    O(t, Arte.Silla("#e76f51"), m + new Vector2(1f, -0.3f));
                }
                O(t, Arte.Planta(), s.P(5f, 2.6f));
                O(t, Arte.Basurero(), s.P(-5.2f, -3.8f));
                break;
            case "auditorio":
                Util.Rect("Escenario", t, s.P(0f, 2.1f), new Vector2(15f, 2.6f), Util.Hex("#4a2c2a"), -1950);
                Util.Rect("Borde escenario", t, s.P(0f, 0.75f), new Vector2(15f, 0.15f), Util.Hex("#ffd166"), -1940);
                Util.Mosaico("Telón", t, Arte.Cortina(), s.P(0f, 3.9f), new Vector2(s.ancho - 0.4f, AltoPared), -1490);
                Util.TextoEnPared("BIENVENIDA A LOS CACHIMBOS", t, s.P(0f, 3.9f), 1.1f, Util.Hex("#ffd166"), -1460);
                if (Dib("Atril", 0.9f) != null) O(t, Dib("Atril", 0.9f), s.P(4.5f, 1.6f));
                for (int f = 0; f < 3; f++)
                    for (int x = -9; x <= 9; x++)
                    {
                        if (x == 0 || x == -1 || x == 1) continue;
                        O(t, Arte.Butaca(), s.P(x * 1f, -0.6f - f * 1.25f));
                    }
                break;
            case "seguridad":
                OS(t, Arte.Mostrador(), s.P(0f, -3f), new Vector2(3f, 0.6f));
                OS(t, Arte.Escritorio(true, "#9be15d"), s.P(-3.8f, 2.3f), new Vector2(1.8f, 0.6f));
                OS(t, Arte.Escritorio(true, "#9be15d"), s.P(-1.7f, 2.3f), new Vector2(1.8f, 0.6f));
                if (Dib("MonitoresCCTV", 1.4f) != null) OS(t, Dib("MonitoresCCTV", 1.4f), s.P(1.4f, 2.4f), new Vector2(1.3f, 0.5f));
                O(t, Arte.Planta(), s.P(4.8f, 2.4f));
                break;
            case "ingreso":
                Util.Plano("Alfombra", t, Arte.Alfombrilla("#2b3652"), s.P(0f, -1f), -1950).transform.localScale = new Vector3(3f, 3f, 1f);
                OS(t, Arte.Sofa("#34405e"), s.P(3.2f, -4.2f), new Vector2(2.4f, 0.6f));
                O(t, Arte.Planta(), s.P(-5f, -4f));
                // Recepción (la recepcionista y los molinetes los coloca Historia)
                if (Dib("Recepcion/MostradorFrente", 2.7f) != null)
                {
                    // El mostrador tiene dos capas: la silla detrás de la recepcionista y el frente delante
                    OS(t, Dib("Recepcion/MostradorFrente", 2.7f), s.P(3.3f, 1.05f), new Vector2(2.5f, 0.7f));
                    if (Dib("Recepcion/MostradorSilla", 2.7f) != null)
                        Util.Plano("Silla de recepción", t, Dib("Recepcion/MostradorSilla", 2.7f), s.P(3.3f, 1.05f), OrdenPorY.Orden(s.P(0f, 2.4f).y));
                    if (Dib("Recepcion/Planta", 0.95f) != null) OS(t, Dib("Recepcion/Planta", 0.95f), s.P(5.3f, 1.4f), new Vector2(0.6f, 0.35f));
                    if (Dib("Recepcion/SeparadorFila", 1.4f) != null) OS(t, Dib("Recepcion/SeparadorFila", 1.4f), s.P(1.5f, 0.35f), new Vector2(1.2f, 0.25f));
                    if (Dib("Recepcion/Silla", 0.7f) != null) { O(t, Dib("Recepcion/Silla", 0.7f), s.P(-4.6f, -3.75f)); }
                }
                else { OS(t, Arte.Mostrador(), s.P(3.3f, 1.2f), new Vector2(2.6f, 0.6f)); O(t, Arte.Planta(), s.P(5.2f, 2.3f)); }
                Util.Plano("Directorio", t, Arte.Pizarra(), s.P(-3.4f, 3.9f), -1480);
                // La puerta de vidrio hacia la avenida la coloca Historia (PuertaEntrada.cs)
                if (ArtePng.Textura("Arte/Recepcion/PuertaCerrada") == null)
                {
                    Util.Rect("Puerta de vidrio", t, s.P(0f, -4.5f), new Vector2(3f, 0.42f), Util.Hex("#9ad1e6"), -1380);
                    Util.Rect("Marco vidrio", t, s.P(0f, -4.5f), new Vector2(0.12f, 0.42f), Util.Hex("#4a6572"), -1375);
                }
                break;
            case "banos0": case "banos1":
                for (int i = 0; i < 4; i++) Util.Rect("Cubículo", t, s.P(-4.5f + i * 3f, -2f), new Vector2(0.15f, 4f), Util.Hex("#9aa5b1"), -1300);
                if (Dib("Inodoro", 0.8f) != null)
                    for (int i = 0; i < 3; i++) OS(t, Dib("Inodoro", 0.8f), s.P(-3f + i * 3f, -4.1f), new Vector2(0.6f, 0.4f));
                if (Dib("Lavamanos", 1f) != null)
                    for (int i = 0; i < 3; i++)
                    {
                        OS(t, Dib("Lavamanos", 1f), s.P(-2.5f + i * 2.5f, 2.6f), new Vector2(0.8f, 0.4f));
                        if (Dib("Espejo", 0.8f) != null) Util.Plano("Espejo", t, Dib("Espejo", 0.8f), s.P(-2.5f + i * 2.5f, 3.5f), -1480);
                    }
                break;
            case "biblioteca": case "archivo":
                for (int i = 0; i < (s.ancho > 12 ? 5 : 3); i++) OS(t, Arte.Estante(), s.P(-3.8f + i * 3.8f, -4.3f), new Vector2(1.9f, 0.5f));
                if (s.id == "biblioteca") { OS(t, Arte.MesaLarga("#8d6748", 48), s.P(0f, 0.5f), new Vector2(2.8f, 0.6f)); O(t, Arte.Silla("#2a9d8f"), s.P(-1f, -0.3f)); O(t, Arte.Silla("#2a9d8f"), s.P(1f, -0.3f)); }
                break;
            case "psicologia":
                OS(t, Arte.Sofa("#6a4c93"), s.P(-2f, 1.2f), new Vector2(2.4f, 0.6f));
                O(t, Arte.Silla("#6a4c93"), s.P(2.4f, 0.5f));
                O(t, Arte.Planta(), s.P(4.8f, 2.6f));
                Util.Rect("Espejo Gesell", t, s.P(0f, 3.9f), new Vector2(5f, 0.8f), Util.Hex("#a9c6de"), -1480);
                break;
            case "economia": case "contaduria": case "administracion": case "comercial":
                FilaEscritorios(t, s, 2, 2, -2f, s.arriba ? 1.6f : 1.6f, 4f, 2.8f, true, "#80ed99", "#3d5a80");
                O(t, Arte.Planta(), s.P(5f, s.arriba ? 2.6f : -4f));
                break;
            case "diseno": case "publicidad":
                FilaEscritorios(t, s, 2, 2, -2f, 1.6f, 4f, 2.8f, true, "#ff70a6", "#ff70a6");
                Util.Plano("Afiche", t, Arte.Afiche(2), s.P(-4.5f, 3.9f), -1480);
                Util.Plano("Afiche", t, Arte.Afiche(4), s.P(4.5f, 3.9f), -1480);
                break;
            case "hoteleria":
                OS(t, Arte.Cama(), s.P(3f, -2.5f), new Vector2(1.5f, 2f));
                OS(t, Arte.Mostrador(), s.P(-2.5f, 0.5f), new Vector2(3f, 0.6f));
                O(t, Arte.Planta(), s.P(-5f, -4f));
                break;
            case "radio":
                OS(t, Dib("MezcladoraRadio", 2f) ?? Arte.Escritorio(true, "#ff3b3b"), s.P(0f, 0f), new Vector2(1.8f, 0.6f));
                O(t, Arte.Microfono(), s.P(-1.5f, -1f)); O(t, Arte.Microfono(), s.P(1.5f, -1f));
                break;
            case "odontologia":
                OS(t, Arte.SillonDental(), s.P(-2.5f, 0.3f), new Vector2(1f, 0.6f));
                OS(t, Arte.SillonDental(), s.P(2.5f, 0.3f), new Vector2(1f, 0.6f));
                if (Dib("VitrinaClinica", 1.3f) != null) OS(t, Dib("VitrinaClinica", 1.3f), s.P(-4.8f, 2.4f), new Vector2(1.2f, 0.5f));
                break;
            case "bioquimica":
                OS(t, Arte.MesaLab(), s.P(-2.5f, 0.8f), new Vector2(2.4f, 0.6f));
                OS(t, Arte.MesaLab(), s.P(2.5f, -1.8f), new Vector2(2.4f, 0.6f));
                if (Dib("VitrinaClinica", 1.3f) != null) OS(t, Dib("VitrinaClinica", 1.3f), s.P(4.8f, 2.4f), new Vector2(1.2f, 0.5f));
                if (Dib("Microscopio", 0.6f) != null) O(t, Dib("Microscopio", 0.6f), s.P(-0.4f, -1.6f));
                break;
            case "servidores":
                for (int i = 0; i < 4; i++) OS(t, Arte.Rack(), s.P(-4f + i * 2.6f, 1.2f), new Vector2(1.4f, 0.6f));
                break;
            default:
                if (s.id.StartsWith("aulas"))
                {
                    int cols = Mathf.Max(2, Mathf.FloorToInt(s.ancho / 3.2f) - 1);
                    float x0 = -(cols - 1) * 1.6f;
                    float yTop = s.arriba ? 1.4f : 2.0f;
                    if (Dib("Pupitre", 0.95f) != null) FilaPupitres(t, s, cols * 2, 3, x0 - 0.8f, yTop, 1.6f, 2.3f);
                    else FilaEscritorios(t, s, cols, 3, x0, yTop, 3.2f, 2.3f, false, "#000000", "#457b9d");
                    if (!s.arriba) Util.Plano("Pizarra", t, Arte.Pizarra(), s.P(0f, 3.9f), -1480);
                }
                break;
        }
        DecorarDibujos(s, t);
    }

    // Decoración del pasillo: afiches, máquina de guardar, casilleros, luces, suciedad, plantas y basureros.
    void DecorarPasillo(int p, Transform t)
    {
        Vector2 o = Origen(p);
        // Afiches en la pared de arriba del pasillo, sin tapar puertas
        float yAfiche = AnchoPasillo / 2f - Grosor / 2f - AltoPared / 2f;
        int v = p;
        // La máquina para guardar va contra la pared de arriba, en el primer lugar libre de afiches,
        // lejos de puertas y placas, en el mismo orden en todos los pisos
        float xMaq = 0f; bool hayMaq = false;
        for (float x = -14f; x < 24f && !hayMaq; x += 7f)
            if (!HayPuertaArriba(p, x) && !HayPlacaArriba(p, x, 1.5f) && !(p == 0 && Mathf.Abs(x - 6f) < 4.5f)) { xMaq = x; hayMaq = true; }
        LugarGuardado[p] = hayMaq ? o + new Vector2(xMaq, AnchoPasillo / 2f - Grosor / 2f - AltoPared - 0.08f) : Guardado.PosVieja(p);
        // Casilleros contra la pared de arriba, en lugares libres: el primero, el del medio
        // y el último de los lugares libres del pasillo
        List<float> libres = new List<float>();
        for (float x = -14f; x <= 21.1f; x += 3.5f)
        {
            if (HayPuertaArriba(p, x) || HayPlacaArriba(p, x, 0.8f)) continue;
            if (hayMaq && Mathf.Abs(x - xMaq) < 1.8f) continue;
            if (p == 0 && Mathf.Abs(x - 6f) < 4.5f) continue;
            libres.Add(x);
        }
        List<float> cas = new List<float>();
        if (libres.Count > 0) cas.Add(libres[0]);
        if (libres.Count > 2) cas.Add(libres[libres.Count / 2]);
        if (libres.Count > 1) cas.Add(libres[libres.Count - 1]);
        List<Vector2> lugaresCas = new List<Vector2>();
        foreach (float x in cas) lugaresCas.Add(o + new Vector2(x, AnchoPasillo / 2f - Grosor / 2f - AltoPared - 0.05f));
        LugaresCasilleros[p] = lugaresCas;
        for (float x = -14f; x < 24f; x += 7f)
        {
            if (HayPuertaArriba(p, x)) continue;
            if (hayMaq && Mathf.Abs(x - xMaq) < 0.1f) continue;
            bool tapa = false;
            foreach (float xc in cas) if (Mathf.Abs(x - xc) < 1.4f) tapa = true;
            if (tapa) continue;
            Util.Plano("Afiche", t, Arte.Afiche(v++), o + new Vector2(x, yAfiche), -1480);
        }
        // Luces del techo sobre el pasillo
        for (float x = -18f; x < 24f; x += 8f)
        {
            SpriteRenderer luz = Util.Plano("Luz", t, Arte.Luz(), o + new Vector2(x, -0.3f), -1945);
            luz.transform.localScale = new Vector3(2.2f, 1.4f, 1f);
        }
        // Suciedad, papeles y charcos para que el edificio se vea viejo
        System.Random r = new System.Random(p * 101 + 7);
        for (int i = 0; i < 9; i++)
        {
            Vector2 pos = o + new Vector2(-21f + i * 5.1f + (float)r.NextDouble() * 2f, -2.2f + (float)r.NextDouble() * 4f);
            SpriteRenderer m = Util.Plano("Mancha", t, Arte.ManchaSuelo(i % 4), pos, -1985);
            m.transform.localScale = new Vector3(1f + (float)r.NextDouble(), 1f + (float)r.NextDouble() * 0.6f, 1f);
        }
        for (int i = 0; i < 4; i++)
            Util.Plano("Papeles", t, Arte.Papeles(i), o + new Vector2(-17f + i * 11f + (float)r.NextDouble() * 3f, -2.5f + (float)r.NextDouble() * 1.5f), -1970);
        for (int i = 0; i < 2; i++)
            Util.Plano("Charco", t, Arte.Charco(i), o + new Vector2(-6f + i * 17f + (float)r.NextDouble() * 3f, -1.2f + (float)r.NextDouble() * 1.6f), -1975);

        // Plantas y basureros en el borde de abajo
        Util.Objeto("Planta", t, Arte.Planta(), o + new Vector2(-9f, -2.6f));
        Util.Objeto("Basurero", t, Arte.Basurero(), o + new Vector2(9f, -2.7f));
        Util.Objeto("Planta", t, Arte.Planta(), o + new Vector2(22.5f, -2.6f));
        if (p == 0)
        {
            Util.Rect("Banner", t, o + new Vector2(6f, yAfiche), new Vector2(7f, 0.7f), Util.Hex("#a8832e"), -1470);
            Util.TextoEnPared("SEMANA DE INDUCCIÓN", t, o + new Vector2(6f, yAfiche), 0.9f, Util.Hex("#3d0e0e"), -1460);
        }
    }

    // Lugar de la máquina para guardar en cada piso (lo calcula DecorarPasillo).
    public static readonly System.Collections.Generic.Dictionary<int, Vector2> LugarGuardado = new System.Collections.Generic.Dictionary<int, Vector2>();
    // Lugares de los casilleros en cada piso (la base de cada uno, contra la pared de arriba).
    public static readonly System.Collections.Generic.Dictionary<int, List<Vector2>> LugaresCasilleros = new System.Collections.Generic.Dictionary<int, List<Vector2>>();

    // Busca tramos libres en la pared de arriba del pasillo (sin puertas, placas, casilleros ni la máquina
    // de guardar) donde quepa algo de "medio" de ancho a cada lado. Devuelve sus centros (x local), separados entre sí.
    public List<float> ParedLibre(int p, float medio)
    {
        List<float> r = new List<float>();
        if (p < 0 || p >= arriba.Length) return r;
        Vector2 o = Origen(p);
        for (float x = -LargoPasillo / 2f + medio + 0.6f; x <= LargoPasillo / 2f - medio - 0.6f; x += 0.5f)
        {
            bool libre = true;
            for (float k = x - medio; k <= x + medio + 0.01f && libre; k += 0.25f)
            {
                if (HayPuertaArriba(p, k) || HayPlacaArriba(p, k, 1.0f)) libre = false;
                if (k < Ascensor(p).x - o.x + 1.2f) libre = false;                 // escaleras y ascensor
                if (p == 0 && Mathf.Abs(k - 6f) < 4.5f) libre = false;
                List<Vector2> cas;
                if (LugaresCasilleros.TryGetValue(p, out cas)) foreach (Vector2 c in cas) if (Mathf.Abs(k - (c.x - o.x)) < 0.85f) libre = false;
                Vector2 m;
                if (LugarGuardado.TryGetValue(p, out m) && Mathf.Abs(k - (m.x - o.x)) < 0.75f) libre = false;
            }
            if (!libre) continue;
            if (r.Count > 0 && x - r[r.Count - 1] < medio * 2f + 1.5f) continue;
            r.Add(x);
        }
        return r;
    }

    // Indica si hay una placa de sala en la pared de arriba cerca de x (las placas van a cx + 2,5).
    bool HayPlacaArriba(int p, float xLocal, float margen)
    {
        float x = -LargoPasillo / 2f;
        foreach (DefSala d in arriba[p])
        {
            float cx = x + d.ancho / 2f;
            if (Mathf.Abs(xLocal - (cx + 2.5f)) < margen + 0.9f) return true;
            if (Mathf.Abs(xLocal - x) < 0.9f) return true;   // borde entre dos salas
            x += d.ancho;
        }
        return false;
    }

    // Indica si hay una puerta en la pared de arriba cerca de x.
    bool HayPuertaArriba(int p, float xLocal)
    {
        float x = -LargoPasillo / 2f;
        foreach (DefSala d in arriba[p])
        {
            float cx = x + d.ancho / 2f;
            if ((d.abierta || d.especial) && Mathf.Abs(xLocal - cx) < 3.6f) return true;
            if (!d.abierta && !d.especial && !string.IsNullOrEmpty(d.info) && Mathf.Abs(xLocal - cx) < 1.6f) return true;
            x += d.ancho;
        }
        return false;
    }
}

// Una sala ya construida en el mundo, con su área, centro y puerta.
public class Sala
{
    public string id;
    public string nombre;
    public int piso;
    public float ancho;
    public bool arriba;
    public Rect area;
    public Vector2 Centro;
    public Vector2 Puerta;
    public Vector2 FrentePuerta;
    public GameObject tapon;

    // Contiene: si un punto está dentro. CerrarPuerta y AbrirPuerta activan o quitan el tapón de la puerta.
    public bool Contiene(Vector2 p) { return area.Contains(p); }

    public void CerrarPuerta() { if (tapon != null) tapon.SetActive(true); }
    public void AbrirPuerta() { if (tapon != null) tapon.SetActive(false); }

    // Punto relativo al centro de la sala (x de -12 a 12 en salas grandes, y de -4,5 a 4,5).
    public Vector2 P(float x, float y) { return Centro + new Vector2(x, y); }
}
