using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Caja de diálogo con retrato, nombre y opciones. Mientras está abierta, el juego
// y el reloj se detienen. Los mensajes se ponen en una cola y se muestran en orden.
public class Dialogo : MonoBehaviour
{
    // Un mensaje de la cola: quién habla, sus líneas y, si es una pregunta, sus opciones.
    class Paso
    {
        public string quien;
        public string texto;
        public string[] opciones;
        public Action<int> alElegir;
        public Action alTerminar;
    }

    RectTransform panel, pestana;
    Image retrato;
    Text txtNombre, txtCuerpo, txtPie;
    readonly Queue<Paso> cola = new Queue<Paso>();
    Paso actual;
    int frameMostrado;

    public bool Abierto { get { return actual != null || cola.Count > 0; } }
    public string Quien { get { return actual != null ? actual.quien : null; } }   // quién está hablando ahora

    // Crea la caja de diálogo dentro de la interfaz.
    public static Dialogo Crear(UIJuego ui)
    {
        Dialogo d = ui.gameObject.AddComponent<Dialogo>();
        // Caja oscura con borde rojo
        d.panel = Util.PanelArte(ui.transform, "Dialogo", Util.Tema.Fondo, Util.Tema.Borde,
                             new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(-640, 24), new Vector2(640, 254));
        // Retrato de quien habla, a la izquierda
        RectTransform marco = Util.PanelArte(d.panel, "Retrato", new Color(0.09f, 0.07f, 0.09f, 1f), Util.Hex("#3a2a30"),
                             new Vector2(0, 1), new Vector2(0, 1), new Vector2(22, -202), new Vector2(186, -30));
        d.retrato = Util.Imagen(marco, "Cara", null, Vector2.zero, Vector2.one, new Vector2(10, 10), new Vector2(-10, -10));
        d.retrato.preserveAspect = true;
        // Pestaña con el nombre, sobresaliendo arriba
        d.pestana = Util.PanelArte(d.panel, "Nombre", new Color(0.06f, 0.03f, 0.04f, 0.97f), Util.Tema.Borde,
                             new Vector2(0, 1), new Vector2(0, 1), new Vector2(24, -14), new Vector2(384, 46));
        d.txtNombre = Util.Titulo(Util.TextoUI(d.pestana, "", 38, Util.Tema.Rojo, TextAnchor.MiddleLeft, Vector2.zero, Vector2.one, new Vector2(20, 0), new Vector2(-12, 0)));
        d.txtCuerpo = Util.TextoUI(d.panel, "", 29, Util.Tema.Hueso, TextAnchor.UpperLeft, Vector2.zero, Vector2.one, new Vector2(206, 40), new Vector2(-34, -40));
        d.txtCuerpo.lineSpacing = 1.12f;
        d.txtPie = Util.TextoUI(d.panel, "", 22, new Color(0.55f, 0.5f, 0.56f, 0.85f), TextAnchor.LowerRight, Vector2.zero, Vector2.one, new Vector2(30, 12), new Vector2(-24, -12));
        d.panel.gameObject.SetActive(false);
        return d;
    }

    // Cómo se usa
    // Agrega líneas de diálogo a la cola. alTerminar se llama al cerrar la última.
    public void Decir(string quien, string[] lineas, Action alTerminar)
    {
        for (int i = 0; i < lineas.Length; i++)
        {
            Paso p = new Paso();
            p.quien = quien;
            p.texto = lineas[i];
            if (i == lineas.Length - 1) p.alTerminar = alTerminar;
            cola.Enqueue(p);
        }
        if (lineas.Length == 0 && alTerminar != null) alTerminar();
    }

    public void Decir(string quien, string[] lineas) { Decir(quien, lineas, null); }

    // Agrega una pregunta con opciones. alElegir recibe el índice elegido (desde 0).
    public void Elegir(string quien, string pregunta, string[] opciones, Action<int> alElegir)
    {
        Paso p = new Paso();
        p.quien = quien;
        p.texto = pregunta;
        p.opciones = opciones;
        p.alElegir = alElegir;
        cola.Enqueue(p);
    }

    // Versiones para usar dentro de corrutinas: yield return dialogo.DecirCo(...)
    public IEnumerator DecirCo(string quien, params string[] lineas)
    {
        bool listo = false;
        Decir(quien, lineas, delegate { listo = true; });
        while (!listo) yield return null;
    }

    // Cantidad de opciones en pantalla (para los botones del celular).
    public int OpcionesEnPantalla { get { return actual != null && actual.opciones != null ? actual.opciones.Length : 0; } }

    public IEnumerator ElegirCo(string quien, string pregunta, string[] opciones, Resultado<int> resultado)
    {
        bool listo = false;
        Elegir(quien, pregunta, opciones, delegate (int i) { resultado.valor = i; listo = true; });
        while (!listo) yield return null;
    }

    // Funcionamiento
    // Cada cuadro: avanza las líneas con E, mueve la selección de opciones y cierra al terminar.
    void Update()
    {
        if (actual == null)
        {
            if (cola.Count > 0) Mostrar(cola.Dequeue());
            return;
        }
        if (Time.frameCount <= frameMostrado + 1) return;

        if (actual.opciones != null)
        {
            // Flechas o joystick para moverse por las opciones y E para elegir; los números sirven de atajo
            int total = actual.opciones.Length;
            if (Entrada.Bajada(Tecla.Arriba)) { opcion = (opcion + total - 1) % total; Sonido.Efecto("click", 0.4f, 1.1f); DibujarCuerpo(); }
            if (Entrada.Bajada(Tecla.Abajo)) { opcion = (opcion + 1) % total; Sonido.Efecto("click", 0.4f, 1.1f); DibujarCuerpo(); }
            int n = Entrada.NumeroBajado();
            if (n < 1 && Entrada.Avanzar()) n = opcion + 1;
            if (n >= 1 && n <= total)
            {
                Paso p = actual;
                Sonido.Efecto("click", 0.5f, 1f);
                Cerrar();
                if (p.alElegir != null) p.alElegir(n - 1);
            }
        }
        else if (Entrada.Avanzar())
        {
            Paso p = actual;
            Cerrar();
            if (p.alTerminar != null) p.alTerminar();
        }
    }

    // Muestra un mensaje: retrato, nombre y texto.
    void Mostrar(Paso p)
    {
        actual = p;
        Sonido.Efecto("blip", 0.25f, UnityEngine.Random.Range(0.95f, 1.1f));
        frameMostrado = Time.frameCount;
        Juego.I.Bloquear(this);
        txtNombre.text = p.quien ?? "";
        pestana.gameObject.SetActive(!string.IsNullOrEmpty(p.quien));
        Sprite cara = Retrato(p.quien);
        retrato.transform.parent.gameObject.SetActive(cara != null);
        retrato.sprite = cara;
        txtCuerpo.rectTransform.offsetMin = new Vector2(cara != null ? 206 : 34, 40);
        opcion = 0;
        DibujarCuerpo();
        panel.gameObject.SetActive(true);
        AjustarAlto();
        panel.SetAsLastSibling();
    }

    int opcion;   // opción marcada con la flecha

    // Dibuja la línea actual o la lista de opciones con la marcada resaltada.
    void DibujarCuerpo()
    {
        Paso p = actual;
        if (p == null) return;
        string cuerpo = p.texto;
        if (p.opciones != null)
        {
            cuerpo += "\n";
            for (int i = 0; i < p.opciones.Length; i++)
                cuerpo += i == opcion
                    ? "\n<color=" + Util.Tema.RojoHex + ">▸  " + p.opciones[i] + "</color>"
                    : "\n<color=" + Util.Tema.GrisHex + ">    " + p.opciones[i] + "</color>";
            txtPie.text = "↑ ↓ elegir   ·   E aceptar";
        }
        else txtPie.text = Teclas.M("E / Espacio ►", "toca E ►");
        txtCuerpo.text = cuerpo;
        if (panel.gameObject.activeSelf) AjustarAlto();
    }

    // La caja crece según el texto (por ejemplo, cuando hay muchas opciones).
    void AjustarAlto()
    {
        const float minimo = 230f, maximo = 640f;
        float ancho = 1280f - txtCuerpo.rectTransform.offsetMin.x - 34f;
        TextGenerationSettings g = txtCuerpo.GetGenerationSettings(new Vector2(ancho, 0f));
        float alto = txtCuerpo.cachedTextGeneratorForLayout.GetPreferredHeight(txtCuerpo.text, g) / txtCuerpo.pixelsPerUnit;
        float total = Mathf.Clamp(alto + 40f + 48f, minimo, maximo);   // margen arriba y el pie con la ayuda
        panel.offsetMax = new Vector2(panel.offsetMax.x, 24f + total);
    }

    // Retrato de quien habla, o null si no tiene.
    static Sprite Retrato(string quien)
    {
        if (string.IsNullOrEmpty(quien)) return null;
        string q = quien.ToLower();
        // Retrato dibujado (Resources/Retratos/<Nombre>.png)
        string clave = ArtePng.Clave(quien);
        if (q.Contains("voz de camila")) clave = "Camila";
        if (clave == "Pepino" && Protagonista.EsMateo) clave = "PepinoDorado";
        Sprite dibujado = ArtePng.Retrato(clave);
        if (dibujado != null) return dibujado;
        Sprite cuerpo = RetratoCuerpo(q);
        return cuerpo != null ? Arte.Busto(cuerpo) : null;
    }

    // Si no hay retrato dibujado, usa la cara del sprite del personaje.
    static Sprite RetratoCuerpo(string q)
    {
        if (q.StartsWith("valeria")) return Arte.Valeria().Frente;
        if (q.StartsWith("mateo")) return Arte.Mateo().Frente;
        if (q.StartsWith("camila") || q.Contains("voz de camila")) return Arte.Camila().Frente;
        if (q.StartsWith("don teodoro")) return Arte.Teodoro().Frente;
        if (q.StartsWith("andrea")) return Arte.Andrea().Frente;
        if (q.StartsWith("diego")) return Arte.Diego().Frente;
        if (q.StartsWith("sebasti")) return Arte.Sebastian().Frente;
        if (q.StartsWith("ing. vargas")) return Arte.IngVargas().Frente;
        if (q.StartsWith("pepino")) return Arte.Pepino().Frente;
        if (q.Contains("ñatita")) return Arte.Natita();
        foreach (Exploracion.Sala ex in Exploracion.Salas)
        {
            string g = ex.guia.ToLower();
            int par = g.IndexOf('(');
            if (par > 0) g = g.Substring(0, par).Trim();
            if (g.Length > 0 && q.StartsWith(g)) return Arte.Personaje(ex.apariencia).Frente;
        }
        return null;
    }

    // Cierra la caja y desbloquea el juego.
    void Cerrar()
    {
        actual = null;
        if (cola.Count > 0) { Mostrar(cola.Dequeue()); return; }
        panel.gameObject.SetActive(false);
        Juego.I.Desbloquear(this);
    }
}

// Contenedor simple para devolver un valor desde una corrutina.
public class Resultado<T>
{
    public T valor;
}
