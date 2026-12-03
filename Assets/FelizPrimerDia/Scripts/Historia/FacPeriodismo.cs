using System.Collections;
using UnityEngine;

// Periodismo: Set de TV (Piso 2).
// Prueba según el nivel: noticia, falsa u opinión; teleprompter en vivo; o armar la noticia.
// Evento de terror: el teleprompter dice "MIRA ARRIBA" y cae un reflector; para salvarse hay que
// presionar la flecha a tiempo. Si sobrevive, en la cabina de edición se recupera la grabación (prueba 3).
public class FacPeriodismo : Facultad
{
    protected override string SelloId { get { return Ids.SelloPeriodismo; } }
    protected override string NombreCarrera { get { return "Periodismo"; } }

    Personaje guia;
    SpriteRenderer reflector;
    Vector2 marca;

    // Arma el set: la marca en el piso, el reflector, las cámaras, el guía y la cabina.
    protected override void Montar()
    {
        marca = sala.P(0f, 0.6f);
        Util.Rect("Pantalla", transform, sala.P(0f, 3.9f), new Vector2(9f, 0.95f), Util.Hex("#1a1a2e"), -1475);
        Util.Rect("Pantalla luz", transform, sala.P(0f, 3.9f), new Vector2(8.6f, 0.7f), Util.Hex("#3a0ca3"), -1470);
        Util.Texto("NOTICIAS UNIFRANZ", transform, sala.P(0f, 3.9f), 1f, Util.Hex("#ffd166"), 0);
        Obj(Dib("Salas/MesaPresentador", 4.4f) ?? Arte.MesaLarga("#3a0ca3", 72), sala.P(0f, 1.9f), new Vector2(4.4f, 0.6f));
        Util.Texto("X", transform, marca + new Vector2(0f, -0.6f), 1.4f, Util.Hex("#ffd166"), -2990);
        Obj(Arte.CamaraTV(), sala.P(-1.2f, -3.2f), new Vector2(0.8f, 0.4f));
        Obj(Arte.CamaraTV(), sala.P(1.8f, -3.2f), new Vector2(0.8f, 0.4f));
        if (Dib("Salas/Teleprompter", 0.8f) != null) Obj(Dib("Salas/Teleprompter", 0.8f), sala.P(0.3f, -1.6f), new Vector2(0.5f, 0.25f));
        else Util.Rect("Teleprompter", transform, sala.P(0f, -1.6f), new Vector2(1.6f, 0.2f), Util.Hex("#4cc9f0"), -1300);
        reflector = Util.Plano("Reflector", transform, Arte.Reflector(), marca + new Vector2(0, 3.3f), 2500);
        reflector.transform.position = marca + new Vector2(0, 3.3f);   // vuelve a colgarlo por si quedó caído de otro día
        Util.Plano("Reflector", transform, Arte.Reflector(), sala.P(-4f, 3.3f), 2500);
        Util.Plano("Reflector", transform, Arte.Reflector(), sala.P(4f, 3.3f), 2500);
        Obj(Dib("Salas/MesaEdicion", 2f) ?? Arte.Escritorio(true, "#f72585"), sala.P(9.5f, 2.6f), new Vector2(1.8f, 0.6f));
        Obj(Arte.Silla("#f72585"), sala.P(9.5f, 1.85f));
        Util.Texto("Edición", transform, sala.P(9.5f, 4.0f), 0.7f, Util.Hex("#2b2433"), 0);
        Obj(Arte.Microfono(), sala.P(-9.8f, 2.9f));
        Obj(Arte.Planta(), sala.P(-11f, -3.8f));

        guia = Personaje.Crear(transform, "Sofía (Periodismo)", sala.P(-8f, -1f),
            Arte.Personaje(Arte.Ap("#f72585", "#8d5524", "#2b2b2b", "#14213d", true, Accesorio.Ninguno, null)),
            delegate { Lanzar(HablarGuia()); });

        Interactuable cabina = Interactuable.Crear(transform, sala.P(9.5f, 1.6f), "Usar la cabina de edición",
            delegate { Lanzar(Cabina()); }, 1.6f);
        cabina.disponible = delegate { return !Memoria.Tiene(Ids.PruebaGrabacion) && !enEvento; };
    }

    // Mini clase y prueba del guía según el nivel de reto. El nivel intermedio es el teleprompter.
    IEnumerator HablarGuia()
    {
        string[] explicacion = Dificultad.SegunReto(
            new[]
            {
                "¡Hola! Este es el set de TV de PERIODISMO. También tenemos cabina de radio y sala de edición.",
                "En Periodismo aprendes a investigar, entrevistar, redactar noticias, presentar en cámara y producir contenido digital.",
                "Mini clase: una NOTICIA cuenta hechos y dice de dónde sale la información. Una OPINIÓN es lo que alguien piensa. Y una noticia FALSA busca engañarte.",
                "Tu prueba: te muestro titulares, como los que ves en redes, y tú decides qué son. Usa " + Teclas.Mover + ": izquierda, arriba o derecha."
            },
            new[]
            {
                "¡Hola! Este es el set de TV de PERIODISMO. También tenemos cabina de radio y sala de edición.",
                "En Periodismo aprendes a investigar, entrevistar, redactar noticias, presentar en cámara y producir contenido digital.",
                "Mini clase: quien presenta las noticias lee un TELEPROMPTER, una pantalla con el texto, sin trabarse y mirando a la cámara.",
                "Tu prueba: presentar una noticia EN VIVO. Párate en la X y sigue el teleprompter: " + Teclas.M("presiona cada flecha a tiempo", "mueve el joystick hacia cada flecha a tiempo") + "."
            },
            new[]
            {
                "¡Hola! Este es el set de TV de PERIODISMO. También tenemos cabina de radio y sala de edición.",
                "En Periodismo aprendes a investigar, entrevistar, redactar noticias, presentar en cámara y producir contenido digital.",
                "Mini clase: una noticia tiene un orden. Primero el TITULAR, luego la ENTRADA con lo más importante, después el CUERPO con los detalles y al final el CIERRE.",
                "Tu prueba: la noticia de hoy llegó desordenada. Ordena sus partes (" + Teclas.Opciones(5) + ") antes de salir al aire."
            });
        yield return FlujoGuia("Sofía", explicacion, delegate
        {
            if (Dificultad.Reto == NivelReto.Basico) return RetoBasico();
            if (Dificultad.Reto == NivelReto.Avanzado) return RetoAvanzado();
            J.Teletransportar(marca);
            MJSecuencia mj = Minijuego.Crear<MJSecuencia>(TituloReto("¡AL AIRE!"), "Lee el teleprompter sin trabarte: presiona la flecha de cada palabra.");
            mj.palabras = new string[] { "Buenos", "días,", "La", "Paz.", "Hoy", "comienza", "la", "Semana", "de", "Inducción", "en", "Unifranz." };
            mj.ventana = 1.5f;
            mj.maxErrores = 2;
            mj.textoExito = "¡QUÉ BUENA TOMA!";
            mj.textoFallo = "TE TRABASTE...";
            return mj;
        }, "dom_periodismo");
    }

    // Básico: noticia, falsa u opinión (lo que se ve a diario en redes).
    Minijuego RetoBasico()
    {
        MJClasificar mj = Minijuego.Crear<MJClasificar>(TituloReto("¿NOTICIA, FALSA U OPINIÓN?"),
            "Con " + Teclas.Mover + ": izquierda = noticia, arriba = falsa, derecha = opinión.");
        mj.categorias = new[] { "NOTICIA", "FALSA", "OPINIÓN" };
        mj.colores = new[] { "#7bd389", "#ff4d4d", "#8ecae6" };
        mj.maxErrores = 2;
        mj.cuantas = 8;
        mj.textoExito = "¡NO TE ENGAÑAN FÁCILMENTE!";
        mj.textoFallo = "CUIDADO CON LO QUE COMPARTES";
        mj.Agregar("Pronostican lluvias en La Paz este fin de semana, según el SENAMHI", 0, "Cuenta un hecho y dice la fuente.");
        mj.Agregar("La Unifranz inicia su Semana de Inducción este lunes", 0, "Es un hecho que se puede comprobar.");
        mj.Agregar("El teleférico amplía su horario durante las fiestas, informó la empresa", 0, "Dice quién dio la información.");
        mj.Agregar("¡Comer chocolate todos los días te hace bajar 10 kilos!", 1, "Promete algo increíble y no tiene fuente.");
        mj.Agregar("Comparte este mensaje y recibirás saldo gratis", 1, "Es un engaño para que lo compartas.");
        mj.Agregar("Científicos confirman que el celular se carga en el microondas", 1, "Es falso y peligroso.");
        mj.Agregar("El api con pastel es el mejor desayuno del mundo", 2, "Es lo que alguien piensa: una opinión.");
        mj.Agregar("Creo que las películas de terror son las más divertidas", 2, "\"Creo que...\" indica una opinión.");
        mj.Agregar("Para mí, el mejor lugar de La Paz es el Mirador Killi Killi", 2, "\"Para mí\" es una opinión personal.");
        return mj;
    }

    // Avanzado: ordenar las partes de una noticia, con tiempo.
    Minijuego RetoAvanzado()
    {
        MJOrdenar mj = Minijuego.Crear<MJOrdenar>(TituloReto("ARMA LA NOTICIA"), "Ordena las partes de la noticia antes de salir al aire.");
        mj.ordenCorrecto.Add("TITULAR: Llegan los cachimbos");
        mj.ordenCorrecto.Add("ENTRADA: Mil nuevos estudiantes hoy");
        mj.ordenCorrecto.Add("CUERPO: Visitaron las facultades");
        mj.ordenCorrecto.Add("DETALLES: Charlas toda la semana");
        mj.ordenCorrecto.Add("CIERRE: Fiesta a las 18:00");
        mj.pista = "Pista: va de lo más importante a los detalles, y al final el cierre.";
        mj.tiempoLimite = 35f;
        mj.maxErrores = 1;
        mj.textoExito = "¡NOTICIA LISTA PARA SALIR!";
        mj.textoFallo = "ESA NOTICIA NO SALE AL AIRE";
        mj.tituloIzquierda = "PARTES";
        mj.tituloDerecha = "MI NOTICIA";
        return mj;
    }

    // Evento de terror: toma en vivo; el teleprompter avisa y hay una flecha para moverse
    // antes de que caiga el reflector (más tiempo si ya murió así en otro bucle).
    protected override IEnumerator EventoTerror()
    {
        juego.Bloquear(this);
        J.Teletransportar(marca);
        yield return Decir("Sofía", "¡Perfecto! Hagamos una toma más, en vivo de verdad.", "¡Al aire en 3... 2... 1...!");
        guia.Mostrar(false);
        UI.Oscuridad(0.35f);
        yield return Decir("Teleprompter", "<color=#ff4d4d>V  A  L  E  R  I  A</color>", "<color=#ff4d4d>M  I  R  A . . .</color>");

        MJSecuencia mj = Minijuego.Crear<MJSecuencia>("¡MUÉVETE!", "");
        mj.textoArriba = "M  I  R  A     A  R  R  I  B  A";
        mj.largo = 1;
        mj.ventana = Memoria.Sabe("per_reflector") ? 1.6f : 0.75f;
        mj.maxErrores = 0;
        mj.textoExito = "¡TE MOVISTE!";
        mj.textoFallo = "";
        Resultado<bool> ok = new Resultado<bool>();
        yield return mj.Jugar(ok);

        if (!ok.valor)
        {
            yield return CaeReflector(marca);
            Morir("Un reflector de 40 kilos. En vivo.\nLa transmisión se llenó de estática... y de rojo.", "per_reflector", TipoMuerte.Reflector);
            yield break;
        }

        J.Teletransportar(marca + new Vector2(1.6f, -0.4f));
        yield return CaeReflector(marca);
        UI.Oscuridad(0f);
        juego.Desbloquear(this);
        sobrevivio = true;
        Memoria.Aprender("per_reflector");
        yield return Decir("Valeria", "Cayó justo donde yo estaba parada.", "Sofía desapareció... pero la cámara sigue grabando.", "¡La cabina de edición! Ahí debe estar el video.");
    }

    // Animación del reflector cayendo sobre la marca.
    IEnumerator CaeReflector(Vector2 destino)
    {
        Vector3 a = reflector.transform.position;
        Vector3 b = destino;
        float t = 0f;
        while (t < 0.25f)
        {
            t += Time.deltaTime;
            reflector.transform.position = Vector3.Lerp(a, b, t / 0.25f);
            yield return null;
        }
        UI.Golpe(0.7f);
        yield return new WaitForSeconds(0.4f);
    }

    // Cabina de edición: si sobrevivió, se ordenan los clips para recuperar la grabación.
    IEnumerator Cabina()
    {
        if (!sobrevivio)
        {
            yield return Decir("Cabina de edición", "Computadoras de edición. Están bloqueadas mientras graban en el set.");
            yield break;
        }
        MJOrdenar mj = Minijuego.Crear<MJOrdenar>("RESCATAR LA GRABACIÓN", "Ordena los clips de la cámara por tiempo antes de que el archivo se corrompa.");
        mj.ordenCorrecto.Add("00:00 — Set vacío, luces encendidas");
        mj.ordenCorrecto.Add("00:12 — Valeria se para en la X");
        mj.ordenCorrecto.Add("00:19 — Algo se mueve en las vigas");
        mj.ordenCorrecto.Add("00:23 — El reflector cae");
        mj.ordenCorrecto.Add("00:27 — El Pepino se quita un guante");
        mj.tiempoLimite = 30f;
        mj.maxErrores = 2;
        mj.textoExito = "VIDEO RECUPERADO";
        mj.textoFallo = "ARCHIVO CORRUPTO";
        mj.tituloIzquierda = "CLIPS";
        mj.tituloDerecha = "LÍNEA DE TIEMPO";
        Resultado<bool> ok = new Resultado<bool>();
        yield return mj.Jugar(ok);
        if (!ok.valor)
        {
            yield return Decir("Valeria", "Se trabó... Todavía queda una copia. Lo intento otra vez.");
            yield break;
        }
        yield return Decir("Valeria", "Ahí está. La grabación del set...");
        yield return Recuerdos.Reproducir("cicatriz");
        Memoria.Obtener(Ids.PruebaGrabacion);
        Memoria.Aprender("cicatriz");
        UI.Toast("PRUEBA OBTENIDA: La grabación  (" + Memoria.Cuantos(Ids.Pruebas) + "/4)", 4f);
    }
}
