using System;
using System.Collections;
using UnityEngine;

// Derecho: Sala de Juicios Simulados (Piso 1).
// Prueba según el nivel: derecho o deber, quién lo hace en el juicio, u ¡Objeción!.
// Evento de terror: el juez es el Pepino y cierra las puertas; para salvarse hay que
// esconderse en el estrado de testigos y moverse cuando no mira.
// Si sobrevive, en el archivero está el expediente de la novatada (prueba 2),
// con un post-it que tiene la contraseña del sistema.
public class FacDerecho : Facultad
{
    protected override string SelloId { get { return Ids.SelloDerecho; } }
    protected override string NombreCarrera { get { return "Derecho"; } }

    Personaje guia;
    SpriteRenderer juez;
    bool ventanaAbierta, seEscondio;
    Vector2 posEstrado;

    // Arma la sala: estrado del juez, escudo, mesas, baranda, el guía y el archivero.
    protected override void Montar()
    {
        juez = Figura("Juez", sala.P(0f, 3.55f), (HojasPersonajes.Cargar("Juez") ?? Arte.Personaje(Arte.Ap("#111111", "#c8a27a", "#9e9e9e", "#111111", false, Accesorio.Toga, null))).Frente);
        bool dib = Dib("Derecho/MesaJuez", 5f) != null;
        // Silla del juez detrás de él y la mesa del juez delante (misma huella de 5 x 0,6)
        if (dib) Deco("Derecho/SillaJuez", 1.3f, sala.P(0f, 3.0f), OrdenPorY.Orden(sala.P(0f, 3.6f).y) - 5);
        Obj(Dib("Derecho/MesaJuez", 5f) ?? Arte.MesaLarga("#5a3a22", 80), sala.P(0f, 2.2f), new Vector2(5f, 0.6f));
        if (!dib) Util.Texto("JUEZ", transform, sala.P(0f, 2.55f), 0.7f, Util.Hex("#ffd166"), 0);
        else
        {
            Deco("Derecho/MazoJuez", 0.55f, sala.P(1.4f, 3.05f), OrdenPorY.Orden(sala.P(0f, 2.2f).y) + 5);
            Deco("Derecho/BalanzaJusticia", 0.6f, sala.P(-1.6f, 3.05f), OrdenPorY.Orden(sala.P(0f, 2.2f).y) + 5);
        }
        // Escudo en la pared
        if (Deco("Derecho/EscudoJusticia", 1.1f, sala.P(0f, 3.55f), -1470) == null)
        {
            Util.Rect("Escudo", transform, sala.P(0f, 4.0f), new Vector2(1.2f, 0.7f), Util.Hex("#d4a017"), -1470);
            Util.Rect("Escudo", transform, sala.P(0f, 4.0f), new Vector2(0.9f, 0.45f), Util.Hex("#0b3d91"), -1465);
        }
        Deco("Derecho/BanderaBolivia", 0.6f, sala.P(-3.4f, 2.6f), OrdenPorY.Orden(sala.P(0f, 2.6f).y));
        Deco("Derecho/BanderaBolivia", 0.6f, sala.P(3.4f, 2.6f), OrdenPorY.Orden(sala.P(0f, 2.6f).y));
        // Mesas de fiscalía, defensa y secretaría, dejando libre el pasillo del medio
        if (dib)
        {
            Obj(Dib("Derecho/MesaFiscalia", 2.8f), sala.P(-5.2f, 1.0f), new Vector2(2.6f, 0.5f));
            Obj(Dib("Derecho/MesaDefensa", 2.8f), sala.P(5.2f, 1.0f), new Vector2(2.6f, 0.5f));
            Obj(Dib("Derecho/MesaSecretaria", 2f), sala.P(-4.6f, 2.8f), new Vector2(1.8f, 0.5f));
            Deco("Derecho/LibrosDerecho", 0.6f, sala.P(-4.2f, 3.35f), OrdenPorY.Orden(sala.P(0f, 2.8f).y) + 5);
            // Baranda que separa al público
            for (int k = -1; k <= 1; k += 2)
                Obj(Dib("Derecho/Baranda", 2.6f), sala.P(k * 3.9f, -0.15f), new Vector2(2.6f, 0.25f));
        }
        for (int i = 0; i < 3; i++)
        {
            Sprite banca = Dib("Derecho/BancaPublico", 1.9f);
            if (banca != null)
                for (int k = -1; k <= 1; k += 2)
                {
                    Obj(banca, sala.P(k * 6f - 0.95f, -1.0f - i * 1.4f), new Vector2(1.8f, 0.4f));
                    Obj(banca, sala.P(k * 6f + 0.95f, -1.0f - i * 1.4f), new Vector2(1.8f, 0.4f));
                }
            else
            {
                Obj(Arte.Banca(), sala.P(-6f, -1.0f - i * 1.4f), new Vector2(3.8f, 0.4f));
                Obj(Arte.Banca(), sala.P(6f, -1.0f - i * 1.4f), new Vector2(3.8f, 0.4f));
            }
        }
        posEstrado = sala.P(9f, 2.2f);
        Obj(Dib("Derecho/EstradoTestigos", 1.8f) ?? Arte.MesaLarga("#7a5536", 28), posEstrado + new Vector2(0f, -0.7f));
        if (!dib) Util.Texto("Testigos", transform, posEstrado + new Vector2(0, 1.1f), 0.6f, Util.Hex("#ffd166"), 0);
        Obj(Dib("Derecho/Archivero", 1.1f) ?? Arte.Estante(), sala.P(-10.5f, 2.9f), new Vector2(1.9f, 0.5f));
        if (dib) Obj(Dib("Derecho/EstantePruebas", 1.7f), sala.P(10.8f, 2.9f), new Vector2(1.6f, 0.5f));
        Obj(Arte.Planta(), sala.P(11f, -3.8f));

        guia = Personaje.Crear(transform, "Martín (Derecho)", sala.P(-9f, 0.6f),
            Arte.Personaje(Arte.Ap("#1d3557", "#b07d56", "#1b1b1b", "#2b2d42", false, Accesorio.Ninguno, null)),
            delegate { Lanzar(HablarGuia()); });

        Escondite(posEstrado, "Esconderte en el estrado de testigos", delegate { return ventanaAbierta; },
            delegate { seEscondio = true; });

        // Si en otro bucle el estrado la salvó, el Pepino le dejó una nota ahí
        Interactuable nota = Interactuable.Crear(transform, posEstrado + new Vector2(0.9f, 0f), "Mirar debajo del estrado",
            delegate { Lanzar(NotaEstrado()); }, 1.4f);
        nota.disponible = delegate { return HayNota && !Memoria.Tiene("nota_estrado_hoy") && !enEvento && !ventanaAbierta; };

        Interactuable archivero = Interactuable.Crear(transform, sala.P(-10.5f, 2.1f), "Revisar el archivero",
            delegate { Lanzar(Archivero()); }, 1.5f);
        archivero.disponible = delegate { return !Memoria.Tiene(Ids.PruebaExpediente) && !enEvento; };
    }

    // Mini clase y prueba del guía según el nivel de reto.
    IEnumerator HablarGuia()
    {
        string[] explicacion = Dificultad.SegunReto(
            new[]
            {
                "Bienvenida a la Sala de Juicios Simulados de DERECHO.",
                "Aquí practicamos juicios como si fueran reales: hay juez, fiscal, defensa y testigos.",
                "Mini clase: todos tenemos DERECHOS, que son lo que la ley nos garantiza, y DEBERES, que es lo que nos toca cumplir para convivir.",
                "Tu prueba: te leo frases y tú me dices si son un derecho o un deber. Usa " + Teclas.Mover + ": izquierda o derecha."
            },
            new[]
            {
                "Bienvenida a la Sala de Juicios Simulados de DERECHO.",
                "Aquí practicamos juicios como si fueran reales: hay juez, fiscal, defensa y testigos.",
                "Mini clase: en un juicio, el JUEZ dirige y decide; el FISCAL investiga y acusa; y la DEFENSA protege los derechos del acusado.",
                "Tu prueba: te digo lo que hace alguien en el juicio y tú me dices quién es. Usa " + Teclas.Mover + ": izquierda, arriba o derecha."
            },
            new[]
            {
                "Bienvenida a la Sala de Juicios Simulados de DERECHO.",
                "Aquí practicamos juicios como si fueran reales: hay juez, fiscal, defensa y testigos.",
                "Mini clase: si un testigo dice algo que una prueba contradice, el abogado dice ¡OBJECIÓN! y muestra esa prueba.",
                "Tu prueba: un juicio con el reloj corriendo. Cuando un testigo mienta, elige la EVIDENCIA que lo contradice (" + Teclas.Opciones(4) + ")."
            });
        yield return FlujoGuia("Martín", explicacion, delegate
        {
            if (Dificultad.Reto == NivelReto.Basico) return RetoBasico();
            if (Dificultad.Reto == NivelReto.Intermedio) return RetoIntermedio();
            return RetoAvanzado();
        }, "dom_derecho");
    }

    // Básico: derecho o deber (educación cívica del colegio).
    Minijuego RetoBasico()
    {
        MJClasificar mj = Minijuego.Crear<MJClasificar>(TituloReto("¿DERECHO O DEBER?"),
            "Con " + Teclas.Mover + ": izquierda = derecho, derecha = deber.");
        mj.categorias = new[] { "DERECHO", "DEBER" };
        mj.colores = new[] { "#8ecae6", "#ffd166" };
        mj.maxErrores = 2;
        mj.cuantas = 8;
        mj.textoExito = "¡CONOCES TUS DERECHOS Y DEBERES!";
        mj.textoFallo = "REPASA: ¿TE LO DAN O TE TOCA CUMPLIRLO?";
        mj.Agregar("Recibir educación", 0, "La ley te lo garantiza: es un derecho.");
        mj.Agregar("Expresar tu opinión", 0, "Es la libertad de expresión: un derecho.");
        mj.Agregar("Recibir atención médica", 0, "Es el derecho a la salud.");
        mj.Agregar("Ser tratado con igualdad", 0, "Nadie puede discriminarte: es un derecho.");
        mj.Agregar("Tener un nombre y una nacionalidad", 0, "Es un derecho desde que naces.");
        mj.Agregar("Respetar las leyes", 1, "Te toca cumplirlo: es un deber.");
        mj.Agregar("Cuidar el medio ambiente", 1, "Es responsabilidad de todos: un deber.");
        mj.Agregar("Pagar impuestos", 1, "Es un deber de los ciudadanos.");
        mj.Agregar("Respetar a los demás", 1, "Para convivir: es un deber.");
        return mj;
    }

    // Intermedio: quién lo hace en el juicio (el guía lo explica antes).
    Minijuego RetoIntermedio()
    {
        MJClasificar mj = Minijuego.Crear<MJClasificar>(TituloReto("¿QUIÉN LO HACE EN EL JUICIO?"),
            "Con " + Teclas.Mover + ": izquierda = juez, arriba = fiscal, derecha = defensa.");
        mj.categorias = new[] { "JUEZ", "FISCAL", "DEFENSA" };
        mj.colores = new[] { "#ffd166", "#ff4d4d", "#7bd389" };
        mj.tiempoPorTarjeta = 8f;
        mj.maxErrores = 2;
        mj.cuantas = 8;
        mj.textoExito = "¡YA CONOCES LA SALA DE JUICIOS!";
        mj.textoFallo = "REPASA QUIÉN HACE QUÉ";
        mj.Agregar("Dicta la sentencia", 0, "El juez decide al final.");
        mj.Agregar("Dirige la audiencia y da la palabra", 0, "El juez ordena el juicio.");
        mj.Agregar("Decide si una prueba se acepta", 0, "Eso lo resuelve el juez.");
        mj.Agregar("Acusa en nombre de la sociedad", 1, "El fiscal representa a la sociedad.");
        mj.Agregar("Investiga el delito", 1, "El fiscal dirige la investigación.");
        mj.Agregar("Presenta pruebas contra el acusado", 1, "El fiscal busca demostrar la culpa.");
        mj.Agregar("Defiende al acusado", 2, "Esa es la tarea de la defensa.");
        mj.Agregar("Cuida que se respeten los derechos del acusado", 2, "La defensa protege sus derechos.");
        mj.Agregar("Busca demostrar la inocencia del acusado", 2, "Es el trabajo de la defensa.");
        return mj;
    }

    // Avanzado: ¡Objeción!, detectar cuándo un testigo se contradice usando la lógica.
    Minijuego RetoAvanzado()
    {
        MJPreguntas mj = Minijuego.Crear<MJPreguntas>(TituloReto("¡OBJECIÓN!"), "Escucha al testigo y presenta la evidencia que lo contradice.");
        mj.maxErrores = 1;
        mj.tiempoPorRonda = 20f;
        mj.textoExito = "¡OBJECIÓN ACEPTADA!";
        mj.textoFallo = "OBJECIÓN DENEGADA";
        mj.AgregarRondaConRespuesta("TESTIGO: \"A las 10:00 vi al acusado en la cafetería.\"", "La foto lo pone en otro lugar. ¡Bien!", 1,
            "El carnet universitario del acusado",
            "Foto con hora: el acusado en la BIBLIOTECA a las 10:00",
            "Un recibo de fotocopias de las 15:00",
            "El horario de clases del testigo");
        mj.AgregarRondaConRespuesta("TESTIGO: \"El acusado nunca tuvo la llave del laboratorio.\"", "El registro tiene su firma. ¡Exacto!", 2,
            "Una lista de compras",
            "Una mochila vacía",
            "Registro de préstamo de llaves FIRMADO por el acusado",
            "Una foto del laboratorio cerrado");
        mj.AgregarRondaConRespuesta("TESTIGO: \"Jamás hablé con la víctima.\"", "Los mensajes lo desmienten. ¡Caso cerrado!", 0,
            "Capturas de MENSAJES entre el testigo y la víctima",
            "El certificado de nacimiento del testigo",
            "Un mapa de La Paz",
            "Una nota de la materia de Historia");
        mj.AgregarRondaConRespuesta("TESTIGO: \"Ese día no fui a la universidad, estuve enfermo en casa.\"", "Su propio registro de asistencia lo contradice.", 3,
            "Una receta médica de hace un año",
            "La lista de materias del semestre",
            "Una foto del patio vacío",
            "El registro de ASISTENCIA con su ingreso a las 8:05 ese día");
        mj.AgregarRondaConRespuesta("TESTIGO: \"No conozco el laboratorio; nunca entré ahí.\"", "La cámara lo muestra entrando. ¡Objeción aceptada!", 1,
            "Un plano de la universidad",
            "Video de la CÁMARA de seguridad: el testigo entrando al laboratorio",
            "El reglamento del laboratorio",
            "Un afiche de la Semana de Inducción");
        return mj;
    }

    // Evento de terror: el juez resulta ser el Pepino, cierra las puertas y hay que esconderse bajo el estrado.
    protected override IEnumerator EventoTerror()
    {
        juego.Bloquear(this);
        yield return Decir("Martín", "Ahora el juez da la sentencia. Es parte del ejercicio... voy por los expedientes, ya vuelvo.");
        guia.Mostrar(false);
        yield return Esperar(0.6f);
        yield return Decir("Valeria", "El \"juez\" no se quita la toga. Ni se mueve.", "Despacio... gira la cabeza hacia mí.");
        juez.sprite = Util.SpritePepino();
        UI.Golpe(0.4f);
        UI.Oscuridad(0.55f);
        yield return Decir("Juez", "La acusada... VALERIA QUISPE...", "...es CULPABLE.");
        sala.CerrarPuerta();
        UI.Toast("¡Las puertas se cerraron!", 2f);
        yield return Esperar(0.5f);
        juego.Desbloquear(this);

        UI.Toast(Memoria.Sabe("der_estrado")
            ? "¡El estrado de testigos (derecha)! Escóndete (E) y muévete cuando no mire."
            : "El juez baja del estrado con el mazo en la mano...", 5f);

        seEscondio = false;
        ventanaAbierta = true;
        yield return Ventana(4.5f, delegate { return seEscondio; });
        ventanaAbierta = false;
        if (juego.Terminado) yield break;

        if (!seEscondio)
        {
            yield return Abalanzarse(juez);
            Morir("El mazo cayó. Una y otra vez.\nEl eco en la sala de juicios duró más que tú.", "der_estrado", TipoMuerte.Mazo);
            yield break;
        }

        J.Teletransportar(posEstrado);
        J.Esconder(true);
        float horaEscondida = juego.Hora;
        juez.transform.position = sala.P(3f, 1f);

        // El Pepino aprende: si el estrado ya la salvó en otro bucle, viene directo hacia aquí
        bool loSabe = Memoria.Sabe("der_estrado");
        if (loSabe)
        {
            juez.transform.position = posEstrado + new Vector2(-2.2f, -0.3f);
            yield return Decir("Valeria", "No duda. Camina directo hacia el estrado.", "Sabe que me escondo aquí.");
        }

        // Llamadas de Camila mientras está escondida
        bool contesto = false;
        yield return Llamadas(delegate (bool c) { contesto = c; });

        MJSecuencia mj = Minijuego.Crear<MJSecuencia>("BAJO EL ESTRADO",
            loSabe ? "Esta vez te busca justo aquí. Muévete cuando no mire: ¡presiona la flecha a tiempo!"
                   : "Ves sus pies caminando. Muévete de escondite en escondite justo cuando no mira: ¡presiona la flecha a tiempo!");
        mj.largo = loSabe ? 9 : 7;
        mj.ventana = (loSabe ? 0.85f : 1.0f) - (contesto ? 0.15f : 0f);   // si contestó la llamada, el Pepino la oyó y hay menos tiempo
        mj.maxErrores = 1;
        mj.textoExito = "SALIÓ DE LA SALA...";
        mj.textoFallo = "TE VIO";
        Resultado<bool> ok = new Resultado<bool>();
        yield return mj.Jugar(ok);

        if (!ok.valor)
        {
            juez.transform.position = posEstrado + new Vector2(-1.2f, 0f);
            yield return Abalanzarse(juez);
            Morir("Te encontró debajo del estrado.\n\"Sentencia ejecutada\", dijo, antes de que el mazo cayera.", "der_estrado", TipoMuerte.Mazo);
            yield break;
        }

        juez.gameObject.SetActive(false);
        J.Esconder(false);
        sala.AbrirPuerta();
        UI.Oscuridad(0f);
        sobrevivio = true;
        Memoria.Aprender("der_estrado");
        // Lo que el Pepino recordará mañana: cuánto tiempo estuvo ahí
        int minutos = Mathf.Clamp(Mathf.RoundToInt((juego.Hora - horaEscondida) * 60f), 4, 59);
        if (minutos < 7) minutos += 6;
        Memoria.Fijar("estrado_min_", minutos.ToString());
        yield return Decir("Valeria", "Se fue. Las puertas se abrieron solas.", "El archivero del fondo quedó abierto...");
    }

    // Llamadas de Camila mientras está bajo el estrado
    static readonly string[] Frases =
    {
        "Estoy en Derecho, debajo del estrado.",
        "Ahora no puedo, Camila.",
        "¿Dónde estás tú?"
    };

    // Suenan las llamadas de Camila; contestar o colgar cambia lo que pasa después.
    IEnumerator Llamadas(Action<bool> alTerminar)
    {
        Sonido.Efecto("zumbido", 0.35f, 1.6f);
        UI.Toast("LLAMADA ENTRANTE  ·  Camila", 2.5f);
        Resultado<int> r = new Resultado<int>();
        yield return Elegir("Valeria", "El celular vibra en mi bolsillo. Es Camila. El juez está a unos pasos...",
            new[] { "Dejarlo sonar", "Contestar en susurros" }, r);
        if (r.valor == 0)
        {
            Sonido.Efecto("zumbido", 0.3f, 1.6f);
            yield return Decir("Valeria", "Lo dejo sonar. Una vez. Dos. Tres.", "Tres llamadas perdidas de Camila.");
            Memoria.Fijar("llamada_camila_", "ignoro");
            alTerminar(false);
            yield break;
        }
        Resultado<int> f = new Resultado<int>();
        yield return Elegir("Valeria", "(Camila, en susurros:) \"Vale... ¿dónde estás?\"",
            new[] { "«" + Frases[0] + "»", "«" + Frases[1] + "»", "«" + Frases[2] + "»" }, f);
        yield return Decir("Camila", "...", "(Cuelga.)");
        yield return Decir("Valeria", "El juez se detuvo. Creo que me escuchó.");
        Memoria.Fijar("llamada_camila_", "frase" + f.valor);
        alTerminar(true);
    }

    // Si hay una nota para leer en el estrado (después de haberse salvado ahí en otro bucle).
    bool HayNota { get { return Memoria.Sabe("der_estrado") && Memoria.Valor("llamada_camila_") != null; } }

    // Al día siguiente: la nota pegada debajo del estrado y la llamada de Camila.
    IEnumerator NotaEstrado()
    {
        juego.Bloquear(this);
        Memoria.Obtener("nota_estrado_hoy");
        string min = Memoria.Valor("estrado_min_") ?? "once";
        string ll = Memoria.Valor("llamada_camila_");
        string texto;
        if (ll == "ignoro")
            texto = "«Ayer te quedaste aquí " + min + " minutos. Camila te llamó tres veces.»";
        else
        {
            int i = 0;
            int.TryParse(ll.Replace("frase", ""), out i);
            texto = "«Ayer le dijiste a Camila: \"" + Frases[Mathf.Clamp(i, 0, Frases.Length - 1)] + "\". Ella también lo recuerda.»";
        }
        Sonido.Efecto("susto", 0.4f, 0.8f);
        yield return Decir("Valeria", "Hay un papel pegado debajo del estrado. Con cinta.", texto);
        yield return Decir("Valeria", "Nadie más sabe eso. Solo yo... y quien estaba buscándome.");
        Memoria.Aprender("nota_estrado");

        // Suena el celular
        yield return Esperar(0.6f);
        Sonido.Efecto("zumbido", 0.4f, 1.6f);
        UI.Toast("LLAMADA ENTRANTE  ·  Camila", 2.5f);
        yield return Esperar(0.8f);
        yield return Decir("Camila", "Vale... hay alguien afuera de la cabina.");
        if (Memoria.Sabe("reverso_horario"))
        {
            // La pista del reverso del horario sirve para comprobar quién está en la llamada
            Resultado<int> q = new Resultado<int>();
            yield return Elegir("Valeria", "(El reverso del horario: «pregúntale qué le dijiste cuando se conocieron».)",
                new[] { "«¿Qué te dije cuando nos conocimos?»", "No preguntar nada" }, q);
            if (q.valor == 0)
            {
                yield return Decir("Camila", "...", "Que te gustaba mi sonrisa, cachimba.");
                if (Memoria.Sabe("camila_saludo"))
                {
                    Sonido.Efecto("susto", 0.5f, 0.8f);
                    yield return Decir("Valeria", "(No. Le dije que tenía linda bufanda roja.)", "...¿Quién eres?");
                    yield return Decir("Camila", "(Una risa que no es de Camila. Larga. Pintada.)", "(Cuelga.)");
                    yield return Decir("Valeria", "Esa no era Camila. Alguien usa su voz... como usaron la mía.");
                    Memoria.Aprender("llamada_falsa");
                    Memoria.Aprender("camila_llamo_cabina");
                    UI.Toast("Nueva pista: " + Pistas.Catalogo["llamada_falsa"].titulo, 3.5f);
                    juego.Desbloquear(this);
                    yield break;
                }
                yield return Decir("Valeria", "(¿Es verdad? No sé qué le dije... nunca hablé con ella antes de la Bienvenida.)",
                    "(Tengo que encontrarla temprano. Está en el Patio.)");
                UI.Toast("En el próximo bucle, habla con Camila en el Patio antes de la Bienvenida.", 4.5f);
            }
        }
        yield return Decir("Valeria", "Estoy en Derecho. Voy para allá.");
        yield return Decir("Camila", "No. Quédate ahí.", "Esta vez ya sé lo que pasa si vienes.");
        yield return Decir("Valeria", "(Colgó.)", "¿Esta vez? ...La cabina de luces del auditorio. En la Bienvenida.");
        Memoria.Aprender("camila_llamo_cabina");
        UI.Toast("Nuevas pistas en el cuaderno (" + Teclas.Cuaderno + ")", 3f);
        juego.Desbloquear(this);
    }

    // El archivero: si sobrevivió al evento, ahí está el expediente.
    IEnumerator Archivero()
    {
        if (!sobrevivio)
        {
            yield return Decir("Archivero", "Expedientes de juicios simulados. Está cerrado con llave.");
            yield break;
        }
        yield return Decir("Valeria",
            "Uno de los expedientes no es simulado. Es una denuncia REAL.");
        yield return Recuerdos.Reproducir("motivo");
        yield return Decir("Valeria", "...Sebastián. Mi hermano.",
            "Pegado en la tapa hay un post-it: \"Sistema U — clave: cachimbo2025\".");
        Memoria.Obtener(Ids.PruebaExpediente);
        Memoria.Aprender("motivo");
        Memoria.Aprender("password");
        UI.Toast("PRUEBA OBTENIDA: El expediente  (" + Memoria.Cuantos(Ids.Pruebas) + "/4)", 4f);
    }
}
