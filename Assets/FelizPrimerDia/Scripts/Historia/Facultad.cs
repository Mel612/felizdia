using System;
using System.Collections;
using UnityEngine;

// Clase base de las cuatro facultades. Define el flujo común:
// el guía explica la carrera, pone una prueba (minijuego), entrega el sello, empieza el
// evento de terror y, si la protagonista sobrevive, consigue la prueba de la historia.
// Cada facultad solo programa su sala (Montar) y su evento de terror (EventoTerror).
public abstract class Facultad : MonoBehaviour
{
    protected Sala sala;
    protected Juego juego;
    protected bool enEvento;   // true mientras dura el evento de terror
    // Si sobrevivió al evento de hoy. Se guarda como objeto del día, así se mantiene al cambiar de piso.
    protected bool sobrevivio
    {
        get { return Memoria.Tiene(SelloId + "_sobrevivio"); }
        set { if (value) Memoria.Obtener(SelloId + "_sobrevivio"); else Memoria.Quitar(SelloId + "_sobrevivio"); }
    }
    bool ocupado;

    // Id del sello y nombre de la carrera de cada facultad.
    protected abstract string SelloId { get; }
    protected abstract string NombreCarrera { get; }

    // Color de la tinta del sello que aparece en pantalla.
    Color ColorSello
    {
        get
        {
            if (SelloId == Ids.SelloMedicina) return Util.Hex("#2a9d8f");
            if (SelloId == Ids.SelloDerecho) return Util.Hex("#c1121f");
            if (SelloId == Ids.SelloPeriodismo) return Util.Hex("#1d4ed8");
            return Util.Hex("#7b2cbf");
        }
    }
    // Lo que programa cada facultad: los muebles y personajes de su sala, y su evento de terror.
    protected abstract void Montar();
    protected abstract IEnumerator EventoTerror();

    // Arma la sala de la facultad dentro de su propio contexto del Horno.
    public void Iniciar(Sala s)
    {
        sala = s;
        juego = Juego.I;
        Horno.Empezar("Facultad_" + GetType().Name);
        try { Montar(); }
        finally { Horno.Terminar(); }
    }

    // Atajos para el diálogo, la interfaz y la protagonista
    protected Dialogo D { get { return juego.dialogo; } }
    protected UIJuego UI { get { return juego.ui; } }
    protected Jugador J { get { return juego.jugador; } }

    protected IEnumerator Decir(string quien, params string[] lineas) { return D.DecirCo(quien, lineas); }

    protected IEnumerator Elegir(string quien, string pregunta, string[] opciones, Resultado<int> r)
    {
        return D.ElegirCo(quien, pregunta, opciones, r);
    }

    // Ejecuta una corrutina evitando que se lance dos veces al mismo tiempo.
    protected void Lanzar(IEnumerator rutina)
    {
        if (ocupado || juego.Terminado) return;
        StartCoroutine(Envolver(rutina));
    }

    IEnumerator Envolver(IEnumerator rutina)
    {
        ocupado = true;
        yield return StartCoroutine(rutina);
        ocupado = false;
    }

    // Título del minijuego con el nivel de reto, por ejemplo "DIAGRAMA DE FLUJO · BÁSICO".
    protected static string TituloReto(string titulo)
    {
        return titulo + "  ·  " + Dificultad.NombreReto;
    }

    // Flujo del guía, igual en todas las facultades:
    // 1. Si ya tiene el sello hoy, solo se lo recuerda.
    // 2. Si no tiene la indumentaria, no la deja entrar.
    // 3. Explica la carrera y pone la prueba. Si ya la pasó en otro bucle, puede saltarla.
    // 4. Si gana, entrega el sello y empieza el evento de terror.
    protected IEnumerator FlujoGuia(string guia, string[] explicacion, Func<Minijuego> crearMinijuego, string idDominio)
    {
        if (enEvento) yield break;
        if (Memoria.Tiene(SelloId))
        {
            yield return Decir(guia, "Ya tienes el sello de " + NombreCarrera + ". ¡Suerte con los demás!");
            yield break;
        }

        // Indumentaria obligatoria para entrar al laboratorio (misiones)
        if (!Misiones.TienePrenda(SelloId))
        {
            yield return Misiones.Rechazo(D, guia, SelloId);
            yield break;
        }

        yield return Decir(guia, explicacion);

        bool saltar = false;
        if (Memoria.Sabe(idDominio))
        {
            Resultado<int> r = new Resultado<int>();
            yield return Elegir("Valeria", "(Siento que ya hice esto antes... muchas veces.)",
                new string[] { "Hacer la prueba otra vez", "\"Ya sé cómo es.\"  (saltar y ahorrar tiempo)" }, r);
            saltar = r.valor == 1;
        }

        if (saltar)
        {
            yield return Decir(guia, "¿Qué? ...Lo hiciste perfecto sin que te explique nada. Qué miedo, jaja. Toma tu sello.");
        }
        else
        {
            Minijuego mj = crearMinijuego();
            Resultado<bool> ok = new Resultado<bool>();
            yield return mj.Jugar(ok);
            if (!ok.valor)
            {
                yield return Decir(guia, "Casi. Respira e inténtalo otra vez cuando quieras.");
                yield break;
            }
            Memoria.Aprender(idDominio);
            yield return Decir(guia, "¡Muy bien! Aquí tienes tu sello de " + NombreCarrera + ".");
        }

        Memoria.Obtener(SelloId);
        int sellosHoy = Memoria.Cuantos(Ids.Sellos);
        UI.SelloGrande(NombreCarrera, sellosHoy, ColorSello);
        UI.Toast(sellosHoy >= 4 ? "¡PASAPORTE COMPLETO! Entra al Auditorio a las 18:00." : "SELLO OBTENIDO: " + NombreCarrera + "  (" + sellosHoy + "/4)", 4f);
        UI.Destello(new Color(1f, 0.82f, 0.4f), 0.3f);

        enEvento = true;
        Sonido.Efecto("apagon", 0.7f, 1f);
        yield return StartCoroutine(EventoTerror());
        enEvento = false;
    }

    // Ayudas para los eventos de terror

    // Espera los segundos indicados (sin contar el tiempo en pausa) o hasta que listo() sea true.
    protected IEnumerator Ventana(float segundos, Func<bool> listo)
    {
        float t = 0f;
        segundos *= Dificultad.FactorTiempo;
        while (t < segundos && !listo())
        {
            if (juego.Terminado) yield break;
            if (!juego.Bloqueado) t += Time.deltaTime;
            yield return null;
        }
    }

    // Figura que se mueve durante un evento (con sombra y orden por profundidad), sin guardarse en la escena.
    protected SpriteRenderer Figura(string nombre, Vector2 pos, Sprite sprite)
    {
        Horno.Suspender();
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(transform, false);
        go.transform.position = pos;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        Util.AplicarMaterial(sr);
        go.AddComponent<OrdenPorY>().dinamico = true;
        Util.Plano("Sombra", go.transform, Arte.Sombra(), pos + new Vector2(0f, -0.72f), -900);
        Horno.Reanudar();
        return sr;
    }

    // Coloca un objeto de la sala, con collider en la base si se indica.
    protected SpriteRenderer Obj(Sprite sprite, Vector2 base_, Vector2 colision)
    {
        return Util.Objeto(sprite.name, transform, sprite, base_, colision);
    }

    protected SpriteRenderer Obj(Sprite sprite, Vector2 base_) { return Obj(sprite, base_, Vector2.zero); }

    // Mueble dibujado (Resources/Arte/<ruta>.png) con su ancho en el mundo; null si no existe.
    protected static Sprite Dib(string ruta, float ancho) { return ArtePng.PorAncho("Arte/" + ruta, ancho, Arte.PivotPies); }

    // Decoración dibujada sin colisión (en la pared o encima de los muebles).
    protected SpriteRenderer Deco(string ruta, float ancho, Vector2 pos, int orden)
    {
        Sprite sp = Dib(ruta, ancho);
        return sp != null ? Util.Plano(ruta, transform, sp, pos, orden) : null;
    }

    // La figura se lanza hacia la protagonista y la pantalla se pone roja (el ataque).
    protected IEnumerator Abalanzarse(SpriteRenderer figura)
    {
        juego.Bloquear(this);
        Vector3 a = figura.transform.position;
        Vector3 b = J.transform.position;
        float t = 0f;
        while (t < 0.35f)
        {
            t += Time.deltaTime;
            figura.transform.position = Vector3.Lerp(a, b, t / 0.35f);
            yield return null;
        }
        UI.Sangre();
        yield return new WaitForSeconds(0.3f);
    }

    protected IEnumerator Esperar(float s) { yield return new WaitForSeconds(s); }

    // Desbloquea el juego y mata a la protagonista.
    protected void Morir(string motivo, string recuerdo, TipoMuerte tipo)
    {
        juego.Desbloquear(this);
        juego.Morir(motivo, recuerdo, tipo);
    }

    // Lugar para esconderse durante un evento; solo se puede usar mientras abierto() sea true.
    protected Interactuable Escondite(Vector2 pos, string accion, Func<bool> abierto, Action alUsar)
    {
        Interactuable i = Interactuable.Crear(transform, pos, accion, alUsar, 1.6f);
        i.disponible = abierto;
        return i;
    }

    // Rectángulo de color sin colisión (Mueble) o con colisión (Solido).
    protected void Mueble(string nombre, Vector2 centro, Vector2 tam, string colorHex)
    {
        Util.Rect(nombre, transform, centro, tam, Util.Hex(colorHex), -6);
    }

    protected void Solido(string nombre, Vector2 centro, Vector2 tam, string colorHex)
    {
        GameObject go = Util.Rect(nombre, transform, centro, tam, Util.Hex(colorHex), -6).gameObject;
        Util.Colision(go);
    }
}
