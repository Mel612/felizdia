using System.Collections;
using UnityEngine;

// 🏥 MEDICINA — Sala de Simulación (Piso 3)
// Minijuego: RCP al ritmo · Terror: el maniquí de más · Salvarse: esconderse bajo la sábana
// Prueba 1: la historia clínica.
public class FacMedicina : Facultad
{
    protected override string SelloId { get { return Ids.SelloMedicina; } }
    protected override string NombreCarrera { get { return "Medicina"; } }

    Personaje guia;
    bool ventanaAbierta, seEscondio;
    Vector2 posCamilla;
    readonly System.Collections.Generic.List<SpriteRenderer> acostados = new System.Collections.Generic.List<SpriteRenderer>();
    Sprite[] poses;

    // ---------- El maniquí de la derecha se mueve cada vez que Valeria sale de la sala ----------
    // 0: los tres iguales · 1: el de la derecha con la mano en el abdomen · 2: su camilla vacía (+ audio de Camila)
    Vector2 camillaDerecha;
    bool estabaDentro, avisoCamila;
    int EstadoManiqui
    {
        get
        {
            string v = Memoria.Valor("med_movido_");          // "día:estado" (se reinicia en cada bucle)
            if (v == null) return 0;
            string[] p = v.Split(':');
            int d, e;
            if (p.Length == 2 && int.TryParse(p[0], out d) && int.TryParse(p[1], out e) && d == Memoria.Dia) return e;
            return 0;
        }
        set { Memoria.Fijar("med_movido_", Memoria.Dia + ":" + value); }
    }
    static bool TienePulsera { get { return Memoria.Tiene("pulsera_1812"); } }

    void AplicarManiqui()
    {
        if (poses == null || acostados.Count < 3 || acostados[2] == null) return;
        int e = EstadoManiqui;
        acostados[2].enabled = e < 2;
        if (e < 2) acostados[2].sprite = poses[e == 1 ? 1 : 0];
    }

    void Update()
    {
        if (juego == null || J == null || sala == null || poses == null) return;
        bool dentro = sala.Contiene(J.Posicion);
        if (estabaDentro && !dentro && EstadoManiqui < 2 && !ventanaAbierta)
        {
            EstadoManiqui = EstadoManiqui + 1;       // salió: mientras no mira, el de la derecha se mueve
            AplicarManiqui();
        }
        if (!estabaDentro && dentro && EstadoManiqui == 2 && !avisoCamila && !juego.Bloqueado)
        {
            avisoCamila = true;
            Lanzar(AudioCamila());
        }
        estabaDentro = dentro;
    }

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

    // Maniquíes de RCP acostados boca arriba (Resources/Arte/Salas/ManiquiAcostado1..3.png: brazos al costado,
    // mano en el estómago, brazos abiertos). Miden lo que el colchón de la camilla.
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

    IEnumerator HablarGuia()
    {
        string[] explicacion =
        {
            "¡Hola! Bienvenida a la Sala de Simulación de MEDICINA.",
            "Estos maniquíes respiran, tienen pulso y hasta 'sangran'. Así practicamos antes de atender pacientes reales.",
            "En Medicina estudias anatomía, fisiología, farmacología... y haces prácticas en la clínica y en hospitales.",
            Dificultad.SegunReto(
                "En Medicina todo sigue un orden, como un diagrama de flujo. Tu prueba: responde lo básico de la bioseguridad y la atención (teclas 1-4).",
                "Tu prueba: hacer RCP (reanimación). Presiona ESPACIO justo cuando la línea pase por la zona verde. ¡Al ritmo!",
                "Tu prueba: RCP de verdad. Más compresiones, menos margen y casi sin errores. Presiona ESPACIO en la zona verde.")
        };
        yield return FlujoGuia("Lucía", explicacion, delegate
        {
            if (Dificultad.Reto == NivelReto.Basico) return RetoBasico();
            MJRitmo mj = Minijuego.Crear<MJRitmo>(TituloReto("RCP AL RITMO"), "Presiona ESPACIO cuando la línea blanca pase por la zona verde.");
            if (Dificultad.Reto == NivelReto.Avanzado)
            {
                mj.objetivo = 12;
                mj.maxFallos = 2;
                mj.anchoZona = 0.13f;
            }
            else
            {
                mj.objetivo = 8;
                mj.maxFallos = 3;
            }
            return mj;
        }, "dom_medicina");
    }

    // BÁSICO: lógica de la atención y bioseguridad, con pasos y decisiones como en un diagrama de flujo.
    Minijuego RetoBasico()
    {
        MJPreguntas mj = Minijuego.Crear<MJPreguntas>(TituloReto("PRIMEROS PASOS"), "Elige la respuesta correcta (teclas 1-4).");
        mj.maxErrores = 2;
        mj.textoExito = "¡LISTA PARA LA SIMULACIÓN!";
        mj.textoFallo = "REPASA LO BÁSICO";
        mj.etiquetaRonda = "Pregunta";
        mj.AgregarRondaConRespuesta("Flujo del lavado de manos: ¿cuál es el PRIMER paso?", "Primero se mojan las manos; luego jabón, frotar, enjuagar y secar.", 2,
            "Secarse con la toalla",
            "Frotar entre los dedos",
            "Mojarse las manos con agua",
            "Ponerse los guantes");
        mj.AgregarRondaConRespuesta("DECISIÓN: ¿El paciente respira?  → NO.  ¿Qué sigue en el diagrama?", "Correcto: pedir ayuda y empezar la RCP.", 0,
            "Pedir ayuda e iniciar la RCP",
            "Esperar a que despierte solo",
            "Darle agua",
            "Ir a buscar su historia clínica");
        mj.AgregarRondaConRespuesta("¿Para qué sirven la BATA y el BARBIJO?", "Así es: protegen al paciente y a ti de contagios.", 1,
            "Para verse elegante en la clínica",
            "Para protegerse a uno mismo y al paciente de contagios",
            "Para que no haga frío",
            "Para saber quién es el docente");
        mj.AgregarRondaConRespuesta("SIGNOS VITALES: ¿cuál es una temperatura corporal normal?", "Bien: alrededor de 36,5 °C es lo normal.", 3,
            "30 °C",
            "40 °C",
            "42 °C",
            "Alrededor de 36,5 °C");
        return mj;
    }

    protected override IEnumerator EventoTerror()
    {
        juego.Bloquear(this);
        yield return Decir("Lucía", "Voy a traer el desfibrilador de práctica. No toques nada, ¿ya?");
        guia.Mostrar(false);
        yield return Esperar(0.8f);

        UI.Oscuridad(0.92f);
        UI.Toast("Se cortó la luz...", 2f);
        yield return Esperar(1.6f);
        // Aparece un "maniquí" de más
        SpriteRenderer pepino = Figura("¿Maniquí?", sala.P(-6.8f, 1.6f), Util.SpritePepino());
        // ...y los maniquíes de las camillas ya no están como antes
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
            "El Pepino camina entre las camillas buscándote. Mantén ESPACIO cuando esté al lado.");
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

// Si encontró la pulsera y anda sin rumbo un rato, Valeria hace la conexión UNA vez.
// Si va al auditorio por su cuenta antes, no dice nada.
public class RecordatorioPulsera : MonoBehaviour
{
    const float Espera = 0.6f;            // horas del juego después de encontrar la pulsera
    void Update()
    {
        Juego j = Juego.I;
        if (j == null || j.jugador == null || Time.frameCount % 15 != 0) return;
        if (!Memoria.Tiene("pulsera_1812") || Memoria.Tiene("pulsera_aviso")) return;
        // ¿Ya está en el auditorio? Hizo la conexión sola: no hace falta decir nada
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
