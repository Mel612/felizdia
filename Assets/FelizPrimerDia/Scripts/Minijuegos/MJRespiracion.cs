using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Esconderse bajo la sábana en Medicina. Hay fases: pasos lejanos, se acerca y al lado.
// Mientras se mantiene ESPACIO (o ACCIÓN en el celular) no se respira y baja el aire;
// al soltar, el aire se recupera. Se pierde si respira cuando el Pepino está al lado
// (con 0,4 segundos de margen) o si se queda sin aire.
public class MJRespiracion : Minijuego
{
    public float aireMaximo = 4f;
    public float recuperacion = 1.5f;   // aire que se recupera por segundo al respirar
    public string textoExito = "LOS PASOS SE ALEJAN...";

    // Una fase del paso del Pepino: su tipo y cuánto dura.
    struct Fase
    {
        public int tipo;   // 0 lejos, 1 se acerca, 2 al lado
        public float dur;
        public Fase(int t, float d) { tipo = t; dur = d; }
    }

    readonly List<Fase> fases = new List<Fase>();
    int indice;
    float tFase, duracionTotal, transcurrido;
    float aire;
    float sinContener;   // tiempo que lleva sin contener la respiración durante "al lado"
    const float Reaccion = 0.4f;
    Barra barraAire, barraTiempo;
    Text txtPeligro, txtValeria;

    // Arma la secuencia de fases y dibuja los textos y las barras de aire y de tiempo.
    protected override void Construir()
    {
        // La fase "se acerca" dura lo suficiente para leer el aviso y presionar a tiempo
        fases.Add(new Fase(0, 2.5f)); fases.Add(new Fase(1, 1.6f)); fases.Add(new Fase(2, 2.6f));
        fases.Add(new Fase(0, 1.8f)); fases.Add(new Fase(1, 1.4f)); fases.Add(new Fase(2, 3.0f));
        fases.Add(new Fase(0, 1.5f)); fases.Add(new Fase(1, 1.2f)); fases.Add(new Fase(2, 3.3f));
        fases.Add(new Fase(0, 1.0f));
        foreach (Fase f in fases) duracionTotal += f.dur;

        aire = aireMaximo;
        txtPeligro = TextoEn(area, "", 54, Color.white, new Vector2(0, 160), new Vector2(1200, 120), TextAnchor.MiddleCenter);
        txtValeria = TextoEn(area, "", 30, Util.Hex("#cfcfcf"), new Vector2(0, 60), new Vector2(1100, 60), TextAnchor.MiddleCenter);
        TextoEn(area, "AIRE", 26, Color.white, new Vector2(-520, -40), new Vector2(120, 40), TextAnchor.MiddleLeft);
        barraAire = new Barra(area, new Vector2(60, -40), new Vector2(900, 40), Util.Hex("#222230"), Util.Hex("#4cc9f0"));
        TextoEn(area, "AGUANTA", 26, Color.white, new Vector2(-520, -110), new Vector2(160, 40), TextAnchor.MiddleLeft);
        barraTiempo = new Barra(area, new Vector2(60, -110), new Vector2(900, 24), Util.Hex("#222230"), Util.Hex("#ffd166"));
    }

    // Cada cuadro: actualiza el aire, avanza las fases, muestra qué hacer y revisa si la descubren.
    protected override void Tick(float dt)
    {
        bool conteniendo = Entrada.Presionada(Tecla.Accion);
        aire += conteniendo ? -dt : dt * recuperacion;
        aire = Mathf.Clamp(aire, 0f, aireMaximo);
        transcurrido += dt;

        tFase += dt;
        if (tFase >= fases[indice].dur)
        {
            tFase = 0f;
            indice++;
            if (indice >= fases.Count) { Terminar(true, textoExito); return; }
        }

        int tipo = fases[indice].tipo;
        // Mensaje de cada fase con el control que corresponde (PC o celular)
        if (tipo == 0) { txtPeligro.text = "Pasos lejanos...  SUELTA " + Teclas.AccionCorta + " y respira"; txtPeligro.color = Util.Hex("#9a9a9a"); }
        else if (tipo == 1) { txtPeligro.text = "Se acerca...  ¡prepárate!"; txtPeligro.color = Util.Hex("#ffd166"); }
        else { txtPeligro.text = "¡ESTÁ AL LADO!  MANTÉN " + Teclas.AccionCorta; txtPeligro.color = Util.Hex("#ff4d4d"); }

        txtValeria.text = conteniendo ? "(conteniendo la respiración...)" : "(respirando bajito)";
        barraAire.Valor(aire / aireMaximo);
        barraAire.Pintar(aire < aireMaximo * 0.25f ? Util.Hex("#ff4d4d") : Util.Hex("#4cc9f0"));
        barraTiempo.Valor(transcurrido / duracionTotal);
        txtEstado.text = "Cuando esté AL LADO, mantén " + Teclas.Accion + " (no respiras). Cuando se aleje, suéltalo para recuperar aire.";

        // Al lado: si no contiene la respiración, tiene un instante para reaccionar antes de que la escuche
        sinContener = (tipo == 2 && !conteniendo) ? sinContener + dt : 0f;
        if (sinContener > Reaccion) { Terminar(false, "TE ESCUCHÓ RESPIRAR"); return; }
        if (aire <= 0f) Terminar(false, "TE QUEDASTE SIN AIRE Y JADEASTE");
    }
}
