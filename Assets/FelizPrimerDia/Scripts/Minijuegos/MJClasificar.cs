using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Clasificar tarjetas. Aparece una tarjeta y el jugador la manda a su categoría:
// con dos categorías se usan las flechas izquierda y derecha; con tres, izquierda, arriba y derecha.
// En la PC también sirven los números 1 a 3. Al responder se muestra una explicación corta.
// Se usa en hardware o software, sistemas del cuerpo, triaje, derechos y deberes,
// papeles del juicio y noticias falsas.
public class MJClasificar : Minijuego
{
    public string[] categorias = { "A", "B" };
    public string[] colores;   // opcional: color de cada categoría
    public float tiempoPorTarjeta = 0f;   // segundos por tarjeta (0 = sin límite)
    public int maxErrores = 2;
    public int cuantas = 0;   // cuántas tarjetas se juegan (0 = todas); salen en orden aleatorio
    public string textoExito = "¡MUY BIEN!";
    public string textoFallo = "INTÉNTALO OTRA VEZ";

    // Una tarjeta: su texto, la categoría correcta y la explicación.
    class Tarjeta
    {
        public string texto;
        public int categoria;
        public string porque;   // explicación corta que se muestra al responder
    }

    readonly List<Tarjeta> tarjetas = new List<Tarjeta>();
    readonly List<RectTransform> cajas = new List<RectTransform>();
    readonly List<Image> fondosCaja = new List<Image>();

    int indice, errores;
    float tTarjeta, tPausa, tVuelo;
    bool volando;
    Vector2 destino;
    RectTransform carta;
    Text txtCarta, txtFeedback;
    Barra barraTiempo;

    // Posición de la tarjeta en el centro del panel.
    static readonly Vector2 PosCarta = new Vector2(0f, 70f);

    // Agrega una tarjeta con su categoría correcta (0, 1 o 2) y su explicación.
    public void Agregar(string texto, int categoria, string porque = null)
    {
        Tarjeta t = new Tarjeta();
        t.texto = texto;
        t.categoria = categoria;
        t.porque = porque;
        tarjetas.Add(t);
    }

    // Flecha que corresponde a cada categoría.
    int[] Direcciones
    {
        get
        {
            if (categorias.Length == 2) return new[] { (int)Tecla.Izquierda, (int)Tecla.Derecha };
            return new[] { (int)Tecla.Izquierda, (int)Tecla.Arriba, (int)Tecla.Derecha };
        }
    }

    // Color de una categoría (el elegido o uno por defecto).
    Color ColorCat(int i)
    {
        if (colores != null && i < colores.Length) return Util.Hex(colores[i]);
        string[] porDefecto = { "#4cc9f0", "#ffd166", "#c77dff" };
        return Util.Hex(porDefecto[i % porDefecto.Length]);
    }

    // Mezcla las tarjetas, ajusta el tiempo según la dificultad y dibuja las cajas y la tarjeta.
    protected override void Construir()
    {
        Mezclar(tarjetas);
        if (cuantas > 0 && cuantas < tarjetas.Count) tarjetas.RemoveRange(cuantas, tarjetas.Count - cuantas);
        if (tiempoPorTarjeta > 0f) tiempoPorTarjeta *= Dificultad.FactorTiempo;   // más tiempo en fácil, menos en difícil

        // Cajas de las categorías, abajo
        int n = categorias.Length;
        float ancho = n == 2 ? 520f : 370f;
        float separacion = n == 2 ? 600f : 400f;
        int[] teclas = Direcciones;
        for (int i = 0; i < n; i++)
        {
            Color c = ColorCat(i);
            Vector2 pos = new Vector2((i - (n - 1) / 2f) * separacion, -190f);
            RectTransform caja = Util.PanelArteCentro(area, "Categoría " + categorias[i], new Color(0.08f, 0.07f, 0.11f, 0.95f), c, pos, new Vector2(ancho, 110f));
            cajas.Add(caja);
            fondosCaja.Add(caja.GetComponent<Image>());
            // En la PC también sirven los números; en el celular se usa el joystick
            string atajo = Teclas.M("o tecla " + (i + 1), "joystick " + Entrada.Simbolo(teclas[i]));
            TextoEn(caja, "<b>" + Entrada.Simbolo(teclas[i]) + "  " + categorias[i] + "</b>\n<size=20><color=#9a9a9a>" + atajo + "</color></size>",
                    28, c, Vector2.zero, new Vector2(ancho - 20f, 100f), TextAnchor.MiddleCenter);
        }

        // La tarjeta, al centro
        carta = Util.PanelArteCentro(area, "Tarjeta", new Color(0.96f, 0.93f, 0.86f, 1f), Util.Hex("#6b4a2f"), PosCarta, new Vector2(760f, 190f));
        txtCarta = TextoEn(carta, "", 34, Util.Hex("#2b2118"), Vector2.zero, new Vector2(700f, 170f), TextAnchor.MiddleCenter);
        txtFeedback = TextoEn(area, "", 26, Util.Hex("#ffd166"), new Vector2(0f, -95f), new Vector2(1200f, 60f), TextAnchor.MiddleCenter);
        if (tiempoPorTarjeta > 0f)
            barraTiempo = new Barra(area, new Vector2(0f, 190f), new Vector2(760f, 14f), Util.Hex("#222230"), Util.Hex("#ffd166"));
        Mostrar();
    }

    // Muestra la tarjeta actual.
    void Mostrar()
    {
        txtCarta.text = tarjetas[indice].texto;
        carta.anchoredPosition = PosCarta;
        carta.localScale = Vector3.one;
        tTarjeta = 0f;
        Estado();
    }

    // Texto con el número de tarjeta y los errores.
    void Estado()
    {
        txtEstado.text = "Tarjeta " + Mathf.Min(indice + 1, tarjetas.Count) + "/" + tarjetas.Count + "     Errores: " + errores + "/" + maxErrores;
    }

    // Cada cuadro: anima la tarjeta, descuenta el tiempo y lee la respuesta.
    protected override void Tick(float dt)
    {
        // La tarjeta vuela hacia la caja elegida
        if (volando)
        {
            tVuelo += dt;
            float k = Mathf.Clamp01(tVuelo / 0.22f);
            carta.anchoredPosition = Vector2.Lerp(PosCarta, destino, k);
            carta.localScale = Vector3.one * Mathf.Lerp(1f, 0.35f, k);
            if (k >= 1f) volando = false;
            return;
        }
        // Pausa corta para leer la explicación
        if (tPausa > 0f)
        {
            tPausa -= dt;
            if (tPausa <= 0f) Siguiente();
            return;
        }

        if (tiempoPorTarjeta > 0f)
        {
            tTarjeta += dt;
            barraTiempo.Valor(1f - tTarjeta / tiempoPorTarjeta);
            if (tTarjeta >= tiempoPorTarjeta) { Responder(-1); return; }
        }

        int elegida = -1;
        int num = Entrada.NumeroBajado();
        if (num >= 1 && num <= categorias.Length) elegida = num - 1;
        else
        {
            int dir = Entrada.DireccionBajada();
            int[] teclas = Direcciones;
            for (int i = 0; i < teclas.Length; i++)
                if (teclas[i] == dir) elegida = i;
        }
        if (elegida >= 0) Responder(elegida);
    }

    // Compara la categoría elegida con la correcta, cuenta el error si falla y muestra la explicación.
    // elegida vale -1 cuando se acabó el tiempo.
    void Responder(int elegida)
    {
        Tarjeta t = tarjetas[indice];
        bool ok = elegida == t.categoria;
        string porque = string.IsNullOrEmpty(t.porque) ? "" : "  " + t.porque;
        if (ok)
        {
            Sonido.Efecto("click", 0.6f, 1.3f);
            txtFeedback.text = "<color=#7bd389>¡Correcto!</color>" + porque;
            Iluminar(elegida, new Color(0.6f, 1f, 0.6f));
            tPausa = 0.6f;
        }
        else
        {
            errores++;
            Juego.I.ui.Golpe(0.25f);
            Sonido.Efecto("golpe", 0.5f, 1.2f);
            txtFeedback.text = (elegida < 0 ? "<color=#ff4d4d>¡Se acabó el tiempo!</color>  " : "<color=#ff4d4d>No era eso.</color>  ") +
                               "Era <b>" + categorias[t.categoria] + "</b>." + porque;
            if (elegida >= 0) Iluminar(elegida, new Color(1f, 0.55f, 0.55f));
            Iluminar(t.categoria, new Color(0.6f, 1f, 0.6f));
            tPausa = 1.5f;     // un poco más de tiempo para leer por qué
        }
        destino = cajas[ok ? elegida : t.categoria].anchoredPosition;
        tVuelo = 0f;
        volando = true;
        Estado();
    }

    // Pinta el fondo de una caja (verde si acertó, rojo si falló).
    void Iluminar(int i, Color c)
    {
        if (i >= 0 && i < fondosCaja.Count) fondosCaja[i].color = c;
    }

    // Pasa a la siguiente tarjeta o termina el minijuego.
    void Siguiente()
    {
        foreach (Image f in fondosCaja) f.color = Color.white;
        if (errores > maxErrores) { Terminar(false, textoFallo); return; }
        indice++;
        if (indice >= tarjetas.Count) { Terminar(true, textoExito); return; }
        Mostrar();
    }
}
