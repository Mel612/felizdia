using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Preguntas de opción múltiple por rondas. Se responde con flechas y E, o con las teclas 1-4.
// Se usa en "¡Objeción!" (Derecho), el hackeo (Sistemas) y "¿Quién es?" (final).
// Cada ronda guarda el índice de la respuesta correcta y se compara con la elegida.
public class MJPreguntas : Minijuego
{
    public int maxErrores = 1;   // errores permitidos; si se supera este número, se pierde
    public float tiempoPorRonda = 0f;   // segundos por ronda (0 = sin límite)
    public string textoExito = "¡CORRECTO!";
    public string textoFallo = "FALLASTE";
    public string etiquetaRonda = "Ronda";

    // Una ronda: enunciado, opciones, índice de la correcta y mensaje al acertar.
    class Ronda
    {
        public string enunciado;
        public string[] opciones;
        public int correcta;
        public string siAcierta;
    }

    readonly List<Ronda> rondas = new List<Ronda>();
    int ronda, errores;
    float tRonda;
    Text txtEnunciado, txtOpciones, txtFeedback;
    Barra barraTiempo;

    // Agrega una ronda. "correcta" es el índice de la respuesta correcta, empezando en 0.
    public void AgregarRonda(string enunciado, int correcta, params string[] opciones)
    {
        Ronda r = new Ronda();
        r.enunciado = enunciado;
        r.correcta = correcta;
        r.opciones = opciones;
        rondas.Add(r);
    }

    // Igual que AgregarRonda, pero con un mensaje propio al acertar.
    public void AgregarRondaConRespuesta(string enunciado, string siAcierta, int correcta, params string[] opciones)
    {
        AgregarRonda(enunciado, correcta, opciones);
        rondas[rondas.Count - 1].siAcierta = siAcierta;
    }

    // Dibuja el enunciado, las opciones, el mensaje de respuesta y la barra de tiempo.
    protected override void Construir()
    {
        txtEnunciado = TextoEn(area, "", 32, Color.white, new Vector2(0, 150), new Vector2(1180, 200), TextAnchor.MiddleCenter);
        txtOpciones = TextoEn(area, "", 30, Util.Hex("#e8e8e8"), new Vector2(0, -60), new Vector2(1100, 240), TextAnchor.UpperLeft);
        txtFeedback = TextoEn(area, "", 28, Util.Hex("#ffd166"), new Vector2(0, -210), new Vector2(1180, 50), TextAnchor.MiddleCenter);
        if (tiempoPorRonda > 0f)
            barraTiempo = new Barra(area, new Vector2(0, 260), new Vector2(900, 14), Util.Hex("#222230"), Util.Hex("#ffd166"));
        Mostrar();
    }

    // Muestra la ronda actual y reinicia su tiempo.
    void Mostrar()
    {
        Ronda r = rondas[ronda];
        txtEnunciado.text = r.enunciado;
        sel = 0;
        DibujarOpciones();
        txtEstado.text = (rondas.Count > 1 ? etiquetaRonda + " " + (ronda + 1) + "/" + rondas.Count + "     " : "") +
                         "Errores: " + errores + "/" + maxErrores;
        tRonda = 0f;
    }

    int sel;   // opción marcada con las flechas

    // Dibuja las opciones con la marcada resaltada.
    void DibujarOpciones()
    {
        Ronda r = rondas[ronda];
        string ops = "";
        for (int i = 0; i < r.opciones.Length; i++)
            ops += i == sel
                ? "<color=#ff4d4d><b>>  " + r.opciones[i] + "</b></color>\n"
                : "<color=#888888>" + (i + 1) + ")</color>  " + r.opciones[i] + "\n";
        txtOpciones.text = ops + "\n<size=22><color=#888888>↑ ↓ elegir  ·  E aceptar</color></size>";
    }

    // Cada cuadro: descuenta el tiempo, mueve la selección y compara la respuesta con la correcta.
    // Si acierta pasa a la siguiente ronda; al terminar todas, gana.
    protected override void Tick(float dt)
    {
        Ronda r = rondas[ronda];
        if (tiempoPorRonda > 0f)
        {
            tRonda += dt;
            barraTiempo.Valor(1f - tRonda / tiempoPorRonda);
            if (tRonda >= tiempoPorRonda) { Error("¡Se acabó el tiempo!"); return; }
        }

        if (Entrada.Bajada(Tecla.Arriba)) { sel = (sel + r.opciones.Length - 1) % r.opciones.Length; Sonido.Efecto("click", 0.4f, 1.1f); DibujarOpciones(); }
        if (Entrada.Bajada(Tecla.Abajo)) { sel = (sel + 1) % r.opciones.Length; Sonido.Efecto("click", 0.4f, 1.1f); DibujarOpciones(); }
        int n = Entrada.NumeroBajado();
        if (n < 1 && Entrada.Avanzar()) n = sel + 1;
        if (n < 1 || n > r.opciones.Length) return;

        if (n - 1 == r.correcta)
        {
            txtFeedback.text = string.IsNullOrEmpty(r.siAcierta) ? "¡Bien!" : r.siAcierta;
            ronda++;
            if (ronda >= rondas.Count) Terminar(true, textoExito);
            else Mostrar();
        }
        else Error("No era eso...");
    }

    // Suma un error (respuesta incorrecta o tiempo agotado). Si supera el máximo, pierde.
    void Error(string msg)
    {
        errores++;
        Juego.I.ui.Golpe(0.25f);
        txtFeedback.text = msg;
        tRonda = 0f;
        if (errores > maxErrores) Terminar(false, textoFallo);
        else Mostrar();
    }
}
