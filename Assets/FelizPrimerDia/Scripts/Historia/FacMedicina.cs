using System.Collections;
using UnityEngine;

// Medicina: Sala de Simulación (Piso 3).
// Prueba según el nivel: sistemas del cuerpo, RCP al ritmo o triaje.
// Evento de terror: aparece un maniquí de más; para salvarse hay que esconderse bajo la sábana
// y contener la respiración. Si sobrevive, en el archivo está la historia clínica (prueba 1).
public class FacMedicina : Facultad
{
    protected override string SelloId { get { return Ids.SelloMedicina; } }
    protected override string NombreCarrera { get { return "Medicina"; } }

    Personaje guia;
    bool ventanaAbierta, seEscondio;
    Vector2 posCamilla;
    // Sprites de los maniquíes acostados en las camillas.
    readonly System.Collections.Generic.List<SpriteRenderer> acostados = new System.Collections.Generic.List<SpriteRenderer>();
    Sprite[] poses;

    // El maniquí de la derecha cambia cada vez que la protagonista sale de la sala:
    // 0 = los tres iguales, 1 = el de la derecha con la mano en el abdomen,
    // 2 = su camilla vacía (y se escucha una grabación de Camila).
    Vector2 camillaDerecha;
    bool estabaDentro, avisoCamila;
    int EstadoManiqui
    {
        get
        {
            string v = Memoria.Valor("med_movido_");   // se guarda como "día:estado" y se reinicia en cada bucle
            if (v == null) return 0;
            string[] p = v.Split(':');
            int d, e;
            if (p.Length == 2 && int.TryParse(p[0], out d) && int.TryParse(p[1], out e) && d == Memoria.Dia) return e;
            return 0;
        }
        set { Memoria.Fijar("med_movido_", Memoria.Dia + ":" + value); }
    }
    // Si hoy encontró la pulsera 1812.
    static bool TienePulsera { get { return Memoria.Tiene("pulsera_1812"); } }

    // Muestra el maniquí de la derecha según su estado.
    void AplicarManiqui()
    {
        if (poses == null || acostados.Count < 3 || acostados[2] == null) return;
        int e = EstadoManiqui;
        acostados[2].enabled = e < 2;
        if (e < 2) acostados[2].sprite = poses[e == 1 ? 1 : 0];
    }

    // Revisa si la protagonista salió de la sala (para mover el maniquí) o si entró con la camilla vacía.
    void Update()
    {
        if (juego == null || J == null || sala == null || poses == null) return;
        bool dentro = sala.Contiene(J.Posicion);
        if (estabaDentro && !dentro && EstadoManiqui < 2 && !ventanaAbierta)
        {
            EstadoManiqui = EstadoManiqui + 1;   // salió: mientras no mira, el maniquí se mueve
            AplicarManiqui();
        }
        if (!estabaDentro && dentro && EstadoManiqui == 2 && !avisoCamila && !juego.Bloqueado)
        {
            avisoCamila = true;
            Lanzar(AudioCamila());
        }
        estabaDentro = dentro;
    }

    // Al ver la camilla vacía suena una grabación de Camila.
    IEnumerator AudioCamila()
    {
        juego.Bloquear(this);
        Sonido.Efecto("susto", 0.4f, 0.7f);
        yield return Decir("Valeria", "(La camilla de la derecha... está vacía.)");
        Sonido.Efecto("blip", 0.6f, 1.5f);
        UI.Toast("AUDIO NUEVO  ·  Camila", 2.5f);
        yield return Esperar(0.6f);
        yield return Decir("Camila (audio)", "Vale, si estás en Medicina, fíjate en la muñeca del maniquí de la derecha.", "Antes de que lo muevan otra vez.");
        if (TienePulsera) yield return Decir("Valeria", "(La pulsera. Ya la tengo... ¿cómo sabía Camila?)");
        else yield return Decir("Valeria", "(Ya no está. Pero algo brilla debajo de la camilla, junto a una rueda.)");
        juego.Desbloquear(this);
    }

    // Encontrar la pulsera 1812 (pista que lleva al auditorio).
    IEnumerator Pulsera(bool bajoLaRueda)
    {
        juego.Bloquear(this);
        Sonido.Efecto("click", 0.5f, 1.2f);
        if (bajoLaRueda)
            yield return Decir("Valeria", "(Me agacho. Atrapada bajo una rueda hay una pulsera de paciente, de plástico.)");
        else
            yield return Decir("Valeria", "(Le levanto el brazo al maniquí. Es pesado... y está tibio.)", "(En la muñeca tiene una pulsera de paciente.)");
        yield return Decir("Pulsera", "<color=#ffd166>VALERIA QUISPE</color>  ·  Ingreso: <color=#ff6b6b>18:12</color>");
        yield return Decir("Valeria", "Mi nombre... y una hora de ingreso.");
        Memoria.Obtener("pulsera_1812");
        Memoria.Fijar("pulsera_hora_", Memoria.Dia + ":" + Partida.Hora.ToString(System.Globalization.CultureInfo.InvariantCulture));
        Memoria.Aprender("pulsera_1812");
        UI.Toast("Nueva pista: " + Pistas.Catalogo["pulsera_1812"].titulo, 3.5f);
        juego.Desbloquear(this);
    }

    // Maniquíes acostados (Resources/Arte/Salas/ManiquiAcostado1 a 3: brazos al costado,
    // mano en el estómago y brazos abiertos), del tamaño del colchón de la camilla.
    Sprite[] PosesAcostado()
    {
        Sprite[] p = new Sprite[3];
        for (int i = 0; i < 3; i++)
        {
            Texture2D t = ArtePng.Textura("Arte/Salas/ManiquiAcostado" + (i + 1));
            if (t == null) return null;
            const float largo = 1.12f;
            p[i] = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), t.height / largo, 0, SpriteMeshType.FullRect);
            p[i].name = "maniqui_acostado_" + (i + 1);
        }
        return p;
    }

    // Arma la sala: camillas con maniquíes, equipo clínico, el guía y el archivo.
    protected override void Montar()
    {
        // Camillas con maniquíes acostados
        Sprite maniqui = Arte.Maniqui().Frente;
        poses = PosesAcostado();
        for (int i = 0; i < 3; i++)
        {
            Vector2 b = sala.P(-4f + i * 3.5f, 0.6f);
            Obj(Arte.Camilla(), b, new Vector2(1.4f, 1f));
            if (poses != null)
            {
                // acostado sobre el colchón, la cabeza en la almohada (los tres igual: brazos al costado)
                SpriteRenderer m = Util.Plano("Maniquí acostado", transform, poses[0], b + new Vector2(0f, 1.46f), OrdenPorY.Orden(b.y - 0.3f) + 5);
                acostados.Add(m);
                if (i == 2) camillaDerecha = b;
            }
            else
            {
                SpriteRenderer m = Figura("Maniquí", b + new Vector2(0f, 1.25f), maniqui);
                m.GetComponent<OrdenPorY>().extra = 120;
            }
            Obj(Arte.UPS(), b + new Vector2(1.1f, 2.3f));
        }
        if (poses != null)
        {
            AplicarManiqui();
            Interactuable mu = Interactuable.Crear(transform, camillaDerecha + new Vector2(0.9f, 1.1f), "Revisar la muñeca del maniquí", delegate { Lanzar(Pulsera(false)); }, 1.1f);
            mu.disponible = delegate { return EstadoManiqui < 2 && !TienePulsera && !ventanaAbierta; };
            Interactuable ru = Interactuable.Crear(transform, camillaDerecha + new Vector2(0.6f, -0.1f), "Mirar debajo de la camilla", delegate { Lanzar(Pulsera(true)); }, 1.1f);
            ru.disponible = delegate { return EstadoManiqui == 2 && !TienePulsera && !ventanaAbierta; };
        }
        posCamilla = sala.P(8.5f, 0.5f);
        Obj(Arte.Camilla(), posCamilla + new Vector2(0f, -1.1f));
        Obj(Arte.Estante(), sala.P(10.5f, 2.9f), new Vector2(1.9f, 0.5f));
        Obj(Arte.MesaLab(), sala.P(-9.5f, 2.9f), new Vector2(2.4f, 0.5f));
        Obj(Arte.Planta(), sala.P(-11f, -3.8f));
        // Equipo clínico dibujado
        if (Dib("Salas/MonitorSignos", 0.7f) != null)
        {
            Obj(Dib("Salas/MonitorSignos", 0.7f), sala.P(-5.3f, 1.0f), new Vector2(0.5f, 0.3f));
            Obj(Dib("Salas/CilindroOxigeno", 0.5f), sala.P(5.8f, 1.0f), new Vector2(0.4f, 0.3f));
            Obj(Dib("Salas/VitrinaClinica", 1.4f), sala.P(7.5f, 2.9f), new Vector2(1.3f, 0.5f));
            Obj(Dib("Salas/CarroEmergencia", 1f), sala.P(-7.2f, 2.9f), new Vector2(0.9f, 0.5f));
            Obj(Dib("Salas/BiomboClinico", 1.6f), sala.P(10.5f, -1.6f), new Vector2(1.5f, 0.3f));
        }
        Util.Rect("Cruz", transform, sala.P(-5.5f, 3.9f), new Vector2(0.7f, 0.22f), Util.Hex("#e63946"), -1470);
        Util.Rect("Cruz", transform, sala.P(-5.5f, 3.9f), new Vector2(0.22f, 0.7f), Util.Hex("#e63946"), -1470);

        guia = Personaje.Crear(transform, "Lucía (5to año)", sala.P(-8f, -1f),
            Arte.Personaje(Arte.Ap("#4a6fa5", "#a47148", "#3d2b1f", "#4a6fa5", true, Accesorio.Bata, null)),
            delegate { Lanzar(HablarGuia()); });

        Escondite(posCamilla, "Esconderte bajo la sábana", delegate { return ventanaAbierta; },
            delegate { seEscondio = true; });

        Interactuable archivo = Interactuable.Crear(transform, sala.P(10.5f, 2.1f), "Revisar el archivo de la clínica",
            delegate { Lanzar(Archivo()); }, 1.5f);
        archivo.disponible = delegate { return !Memoria.Tiene(Ids.PruebaHistoria) && !enEvento; };
    }

    // Mini clase y prueba del guía según el nivel de reto. El nivel intermedio es la RCP al ritmo.
    IEnumerator HablarGuia()
    {
        string[] explicacion = Dificultad.SegunReto(
            new[]
            {
                "¡Hola! Bienvenida a la Sala de Simulación de MEDICINA.",
                "Estos maniquíes respiran, tienen pulso y hasta 'sangran'. Así practicamos antes de atender pacientes reales.",
                "Mini clase: el cuerpo funciona por SISTEMAS. El CIRCULATORIO mueve la sangre, el RESPIRATORIO nos da oxígeno y el DIGESTIVO procesa los alimentos.",
                "Tu prueba: te muestro órganos y tú me dices a qué sistema pertenecen. Usa " + Teclas.Mover + ": izquierda, arriba o derecha."
            },
            new[]
            {
                "¡Hola! Bienvenida a la Sala de Simulación de MEDICINA.",
                "Estos maniquíes respiran, tienen pulso y hasta 'sangran'. Así practicamos antes de atender pacientes reales.",
                "Mini clase: si alguien no respira y no tiene pulso, se hace RCP: presionar el centro del pecho, fuerte y a un ritmo constante.",
                "Tu prueba: haz RCP al maniquí. Presiona " + Teclas.Accion + " justo cuando la línea pase por la zona verde. ¡Al ritmo!"
            },
            new[]
            {
                "¡Hola! Bienvenida a la Sala de Simulación de MEDICINA.",
                "Estos maniquíes respiran, tienen pulso y hasta 'sangran'. Así practicamos antes de atender pacientes reales.",
                "Mini clase: en emergencias se hace TRIAJE, que es decidir a quién atender primero. Primero va lo que pone en riesgo la vida.",
                "Tu prueba: llegan pacientes a emergencias. Clasifícalos como URGENTE, PUEDE ESPERAR o LEVE antes de que se acabe el tiempo."
            });
        yield return FlujoGuia("Lucía", explicacion, delegate
        {
            if (Dificultad.Reto == NivelReto.Basico) return RetoBasico();
            if (Dificultad.Reto == NivelReto.Avanzado) return RetoAvanzado();
            MJRitmo mj = Minijuego.Crear<MJRitmo>(TituloReto("RCP AL RITMO"), "Presiona " + Teclas.Accion + " cuando la línea blanca pase por la zona verde.");
            mj.objetivo = 8;
            mj.maxFallos = 3;
            return mj;
        }, "dom_medicina");
    }

    // Básico: a qué sistema del cuerpo pertenece cada órgano (biología del colegio).
    Minijuego RetoBasico()
    {
        MJClasificar mj = Minijuego.Crear<MJClasificar>(TituloReto("¿A QUÉ SISTEMA PERTENECE?"),
            "Con " + Teclas.Mover + ": izquierda = circulatorio, arriba = respiratorio, derecha = digestivo.");
        mj.categorias = new[] { "CIRCULATORIO", "RESPIRATORIO", "DIGESTIVO" };
        mj.colores = new[] { "#ff4d6d", "#8ecae6", "#ffd166" };
        mj.maxErrores = 2;
        mj.cuantas = 8;
        mj.textoExito = "¡CONOCES EL CUERPO HUMANO!";
        mj.textoFallo = "REPASA LOS SISTEMAS DEL CUERPO";
        mj.Agregar("Corazón", 0, "Bombea la sangre a todo el cuerpo.");
        mj.Agregar("Venas y arterias", 0, "Llevan la sangre por el cuerpo.");
        mj.Agregar("Sangre", 0, "Transporta el oxígeno y los nutrientes.");
        mj.Agregar("Pulmones", 1, "Toman el oxígeno del aire.");
        mj.Agregar("Tráquea", 1, "Lleva el aire hacia los pulmones.");
        mj.Agregar("Nariz", 1, "Por aquí entra el aire.");
        mj.Agregar("Estómago", 2, "Deshace los alimentos.");
        mj.Agregar("Intestino delgado", 2, "Absorbe los nutrientes de la comida.");
        mj.Agregar("Esófago", 2, "Lleva la comida de la boca al estómago.");
        return mj;
    }

    // Avanzado: triaje con síntomas cotidianos, con tiempo por tarjeta.
    Minijuego RetoAvanzado()
    {
        MJClasificar mj = Minijuego.Crear<MJClasificar>(TituloReto("TRIAJE DE EMERGENCIAS"),
            "¿Quién va primero? Con " + Teclas.Mover + ": izquierda = urgente, arriba = puede esperar, derecha = leve.");
        mj.categorias = new[] { "URGENTE", "PUEDE ESPERAR", "LEVE" };
        mj.colores = new[] { "#ff4d4d", "#ffd166", "#7bd389" };
        mj.tiempoPorTarjeta = 6f;
        mj.maxErrores = 2;
        mj.cuantas = 8;
        mj.textoExito = "¡SALVASTE VIDAS!";
        mj.textoFallo = "EMERGENCIAS COLAPSÓ";
        mj.Agregar("No respira", 0, "Sin respirar, cada segundo cuenta.");
        mj.Agregar("Sangra mucho de una herida profunda", 0, "Puede perder demasiada sangre.");
        mj.Agregar("Dolor fuerte en el pecho", 0, "Puede ser un problema del corazón.");
        mj.Agregar("Se desmayó y no despierta", 0, "Necesita atención inmediata.");
        mj.Agregar("Fiebre de 38 °C desde ayer", 1, "Necesita atención, pero no es de vida o muerte.");
        mj.Agregar("Se torció el tobillo, pero puede caminar", 1, "Duele, pero puede esperar un poco.");
        mj.Agregar("Un raspón en la rodilla", 2, "Se limpia y se cubre: es leve.");
        mj.Agregar("Tos y resfrío", 2, "Es leve: reposo y líquidos.");
        mj.Agregar("Un corte pequeño en el dedo", 2, "Con una curita basta.");
        return mj;
    }

    // Evento de terror: un maniquí de más se levanta y hay que esconderse bajo la sábana
    // y contener la respiración mientras pasa.
    protected override IEnumerator EventoTerror()
    {
        juego.Bloquear(this);
        yield return Decir("Lucía", "Voy a traer el desfibrilador de práctica. No toques nada, ¿ya?");
        guia.Mostrar(false);
        yield return Esperar(0.8f);

        UI.Oscuridad(0.92f);
        UI.Toast("Se cortó la luz...", 2f);
        yield return Esperar(1.6f);
        // Aparece un maniquí de más
        SpriteRenderer pepino = Figura("¿Maniquí?", sala.P(-6.8f, 1.6f), Util.SpritePepino());
        // y los maniquíes de las camillas ya no están como antes
        if (poses != null)
            for (int i = 0; i < acostados.Count; i++)
                if (acostados[i] != null && acostados[i].enabled) acostados[i].sprite = poses[(i + 1) % poses.Length];
        UI.Oscuridad(0.7f);
        yield return Esperar(0.8f);
        yield return Decir("Valeria", "La luz vuelve a medias... y hay UN MANIQUÍ MÁS.", "Ese no tiene cables.", "...Y está respirando.");
        if (poses != null) yield return Decir("Valeria", "(Y los de las camillas... tenían los brazos de otra forma.)");
        juego.Desbloquear(this);

        UI.Toast(Memoria.Sabe("med_maniqui")
            ? "¡La camilla con sábana de la derecha! Escóndete (E) y contén la respiración."
            : "Algo no está bien... ¿dónde podrías esconderte?", 5f);

        seEscondio = false;
        ventanaAbierta = true;
        yield return Ventana(5f, delegate { return seEscondio; });
        ventanaAbierta = false;
        if (juego.Terminado) yield break;

        if (!seEscondio)
        {
            yield return Abalanzarse(pepino);
            Morir("El maniquí se levantó. Bata quirúrgica, máscara sonriente... y un bisturí.\nEl monitor marcó línea plana. La tuya.", "med_maniqui", TipoMuerte.Bisturi);
            yield break;
        }

        J.Teletransportar(posCamilla);
        J.Esconder(true);
        pepino.transform.position = sala.P(0f, 0f);

        MJRespiracion mj = Minijuego.Crear<MJRespiracion>("BAJO LA SÁBANA",
            "El Pepino camina entre las camillas. Cuando esté AL LADO, mantén " + Teclas.Accion + " para contener la respiración; cuando se aleje, suéltalo.");
        Resultado<bool> ok = new Resultado<bool>();
        yield return mj.Jugar(ok);

        if (!ok.valor)
        {
            pepino.transform.position = posCamilla + new Vector2(-1f, 0f);
            yield return Abalanzarse(pepino);
            Morir("La sábana se levantó despacio. Una máscara sonriente te miraba desde arriba.\nBisturí.", "med_maniqui", TipoMuerte.Bisturi);
            yield break;
        }

        Destroy(pepino.gameObject);
        J.Esconder(false);
        UI.Oscuridad(0f);
        sobrevivio = true;
        yield return Decir("Valeria", "Se fue... Lucía no volvió.", "Dejó sus llaves tiradas junto al ARCHIVO de la clínica.");
        Memoria.Aprender("med_maniqui");
    }

    // El archivo: si sobrevivió al evento, ahí está la historia clínica.
    IEnumerator Archivo()
    {
        if (!sobrevivio)
        {
            yield return Decir("Archivo", "Está cerrado con llave. \"Solo personal autorizado\".");
            yield break;
        }
        yield return Decir("Valeria", "Abro el archivo con las llaves de Lucía. Una historia clínica de la Bienvenida del año pasado...");
        yield return Recuerdos.Reproducir("quemaduras");
        yield return Decir("Valeria", "El nombre está tachado con marcador.");
        Memoria.Obtener(Ids.PruebaHistoria);
        Memoria.Aprender("quemaduras");
        UI.Toast("PRUEBA OBTENIDA: Historia clínica  (" + Memoria.Cuantos(Ids.Pruebas) + "/4)", 4f);
    }
}

// Si encontró la pulsera y pasa un rato sin ir al auditorio, la protagonista hace la conexión
// una sola vez. Si va al auditorio antes, no dice nada.
public class RecordatorioPulsera : MonoBehaviour
{
    const float Espera = 0.6f;   // horas del juego después de encontrar la pulsera
    void Update()
    {
        Juego j = Juego.I;
        if (j == null || j.jugador == null || Time.frameCount % 15 != 0) return;
        if (!Memoria.Tiene("pulsera_1812") || Memoria.Tiene("pulsera_aviso")) return;
        // Si ya está en el auditorio, no hace falta decir nada
        if (j.tipoEscena == TipoEscena.Bienvenida || (j.mapa != null && j.mapa.Salas.ContainsKey("auditorio") && j.mapa.Salas["auditorio"].Contiene(j.jugador.Posicion)))
        { Memoria.Obtener("pulsera_aviso"); return; }
        string v = Memoria.Valor("pulsera_hora_");
        if (v == null) return;
        string[] p = v.Split(':');
        int d; float h;
        if (p.Length != 2 || !int.TryParse(p[0], out d) || d != Memoria.Dia) return;
        if (!float.TryParse(p[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out h)) return;
        if (Partida.Hora < h + Espera || j.Bloqueado || j.dialogo.Abierto) return;
        Memoria.Obtener("pulsera_aviso");
        j.dialogo.Decir("Valeria", new[] { "Las seis y doce… A esa hora empieza la Bienvenida. Tengo que ir al auditorio." });
    }
}
