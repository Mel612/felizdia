using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Formas en que mata el Pepino; cada una tiene su propia animación.
public enum TipoMuerte { Cuchillo, Empujon, Bisturi, Mazo, Reflector, Electrocucion }

// Animación de muerte. Se abre una franja horizontal en el centro de la pantalla, el Pepino
// y la protagonista aparecen en grande y se ve el ataque. En el instante del golpe sale la
// sangre: gotas con gravedad, manchas, chorros desde arriba, tinte rojo y un charco.
// Todo se dibuja en la interfaz con imágenes y se anima con corrutinas.
public class CinematicaMuerte : MonoBehaviour
{
    const float Escala = 9f;   // 1 píxel del sprite equivale a 9 píxeles de pantalla (en 1080p)
    // Alto de la franja en píxeles de pantalla.
    const float AltoFranja = 600f;

    UIJuego ui;
    TipoMuerte tipo;
    string escenaDib;   // dibujo del desenlace (Resources/Muertes/<escena>_01 y _02), o "Caida" (captura y caída)
    float alto = AltoFranja;
    Image imgDib;

    RectTransform raiz, franja, escena, bordeArriba, bordeAbajo;
    Image fondo, flash, imgPepino, imgValeria, imgArma, imgCharco;
    RectTransform rtPepino, rtValeria, rtArma, rtCharco;
    Text txtFrase;
    SpritesPersonaje sPepino, sValeria;
    Vector2 temblor;
    float tTemblor;

    // Gota de sangre: su imagen, velocidad, tiempo de vida y giro.
    class Particula { public RectTransform rt; public Vector2 v; public float vida; public float giro; }
    readonly List<Particula> particulas = new List<Particula>();

    public static IEnumerator Reproducir(UIJuego ui, TipoMuerte tipo) { return Reproducir(ui, tipo, null); }

    // Dibujo del desenlace para cada muerte: primero según lo que se aprendió, y si no, según el tipo.
    public static string EscenaPara(string recuerdo, TipoMuerte tipo, bool enBienvenida)
    {
        switch (recuerdo)
        {
            case "med_maniqui": return "Medicina";
            case "der_estrado": return "Derecho";
            case "per_reflector": return "Periodismo";
            case "sis_ups": return "Sistemas";
            case "escaleras": return "Escaleras";
            case "quien_es": return "Bienvenida";
            case "pepino_aprende": return "Casillero";
        }
        switch (tipo)
        {
            case TipoMuerte.Empujon: return "Escaleras";
            case TipoMuerte.Bisturi: return "Medicina";
            case TipoMuerte.Mazo: return "Derecho";
            case TipoMuerte.Reflector: return "Periodismo";
            case TipoMuerte.Electrocucion: return "Sistemas";
        }
        return enBienvenida ? "Bienvenida" : "Pasillo";
    }

    // Indica si existen los dibujos de un desenlace.
    public static bool HayDibujo(string escena)
    {
        if (string.IsNullOrEmpty(escena)) return false;
        return ArtePng.Textura("Muertes/" + (escena == "Caida" ? "Captura_01" : escena + "_01")) != null;
    }

    // Carga un cuadro de Resources/Muertes.
    public static Sprite Cuadro(string nombre)
    {
        Texture2D t = ArtePng.Textura("Muertes/" + nombre);
        if (t == null) return null;
        t.wrapMode = TextureWrapMode.Clamp;
        Sprite s = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        s.name = "muerte_" + nombre;
        return s;
    }

    // Crea la cinemática encima de la interfaz y espera a que termine.
    public static IEnumerator Reproducir(UIJuego ui, TipoMuerte tipo, string escena)
    {
        Sonido.Musica(null, 0.2f);
        Sonido.Latido(0f);
        Sonido.Efecto("susto", 0.8f, 1f);
        GameObject go = new GameObject("Cinemática de muerte", typeof(RectTransform));
        go.transform.SetParent(ui.transform, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        CinematicaMuerte c = go.AddComponent<CinematicaMuerte>();
        c.ui = ui;
        c.tipo = tipo;
        if (HayDibujo(escena)) { c.escenaDib = escena; c.alto = 840f; }
        c.Construir();
        bool listo = false;
        c.StartCoroutine(c.Envolver(delegate { listo = true; }));
        while (!listo) yield return null;
        Destroy(go);
    }

    IEnumerator Envolver(System.Action fin)
    {
        yield return StartCoroutine(Animar());
        fin();
    }

    // Crea una imagen en la interfaz con tamaño y posición.
    static Image Img(Transform padre, string nombre, Sprite sprite, Vector2 tam, Vector2 pos)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = tam;
        rt.anchoredPosition = pos;
        Image img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.raycastTarget = false;
        return img;
    }

    // Tamaño en pantalla según lo que mide el sprite en el mundo (sirve para el pixel art y para los dibujos).
    static Vector2 TamSprite(Sprite s) { return TamSprite(s, Escala); }
    static Vector2 TamSprite(Sprite s, float esc)
    {
        float k = Mathf.Approximately(s.pixelsPerUnit, HojasPersonajes.PPU) ? 0.85f : 1f;   // los personajes dibujados se achican un poco para que entren en la franja
        return new Vector2(s.rect.width / s.pixelsPerUnit * 32f * esc * k, s.rect.height / s.pixelsPerUnit * 32f * esc * k);
    }

    // Arma la franja, el fondo según el tipo de muerte, los personajes, el arma, el charco y el destello.
    void Construir()
    {
        sPepino = Arte.Pepino();
        sValeria = Protagonista.Sprites;
        Vector2 cero = Vector2.zero, uno = Vector2.one;

        raiz = Util.Panel(transform, "Raíz", new Color(0, 0, 0, 0), cero, uno, cero, cero);
        fondo = raiz.GetComponent<Image>();

        string colorFranja = "#3d0a12";
        if (tipo == TipoMuerte.Electrocucion) colorFranja = "#0d1b3d";
        else if (tipo == TipoMuerte.Bisturi) colorFranja = "#0f3a35";
        else if (tipo == TipoMuerte.Mazo) colorFranja = "#3a2410";
        else if (tipo == TipoMuerte.Reflector) colorFranja = "#24123a";
        else if (tipo == TipoMuerte.Empujon) colorFranja = "#2a2a35";

        franja = Util.Panel(raiz, "Franja", Color.white, new Vector2(0, 0.5f), new Vector2(1, 0.5f), cero, cero);
        franja.sizeDelta = new Vector2(0, 0);
        Image imgFranja = franja.GetComponent<Image>();
        imgFranja.sprite = Arte.FondoMuerte(colorFranja);
        imgFranja.type = Image.Type.Tiled;
        imgFranja.pixelsPerUnitMultiplier = 0.25f;

        bordeArriba = Util.Imagen(franja, "Borde", Arte.BordeFranja(), new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -14), new Vector2(0, 14)).rectTransform;
        bordeArriba.GetComponent<Image>().type = Image.Type.Tiled;
        bordeAbajo = Util.Imagen(franja, "Borde", Arte.BordeFranja(), new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, -14), new Vector2(0, 14)).rectTransform;
        bordeAbajo.GetComponent<Image>().type = Image.Type.Tiled;

        GameObject goEsc = new GameObject("Escena");
        goEsc.transform.SetParent(franja, false);
        escena = goEsc.AddComponent<RectTransform>();
        escena.anchorMin = escena.anchorMax = new Vector2(0.5f, 0.5f);
        escena.sizeDelta = new Vector2(1920, alto);

        // Charco de sangre (crece al final)
        imgCharco = Img(escena, "Charco", Arte.Sangre(2), new Vector2(0, 0), new Vector2(330, -240));
        rtCharco = imgCharco.rectTransform;

        imgPepino = Img(escena, "Pepino", sPepino.lado[0], TamSprite(sPepino.lado[0]), new Vector2(-1300, -40));
        rtPepino = imgPepino.rectTransform;
        imgValeria = Img(escena, "Valeria", sValeria.lado[0], TamSprite(sValeria.lado[0]), new Vector2(1300, -40));
        rtValeria = imgValeria.rectTransform;
        rtValeria.localScale = new Vector3(-1f, 1f, 1f);   // mira hacia el Pepino

        Sprite arma = null;
        if (tipo == TipoMuerte.Cuchillo) arma = Arte.Cuchillo();
        else if (tipo == TipoMuerte.Bisturi) arma = Arte.Bisturi();
        else if (tipo == TipoMuerte.Mazo) arma = Arte.Mazo();
        else if (tipo == TipoMuerte.Reflector) arma = Arte.Reflector();
        if (arma != null)
        {
            float esc = tipo == TipoMuerte.Reflector ? Escala * 2f : Escala;
            // El arma conserva el tamaño que tenía en el mundo
            imgArma = Img(escena, "Arma", arma, TamSprite(arma, esc), new Vector2(-2000, 0));
            imgArma.preserveAspect = true;
            rtArma = imgArma.rectTransform;
            rtArma.pivot = new Vector2(arma.pivot.x / arma.rect.width, arma.pivot.y / arma.rect.height);
        }

        txtFrase = Util.TextoUI(franja, "", 64, Util.Hex("#ff4d4d"), TextAnchor.MiddleCenter, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -120), new Vector2(0, -20));
        txtFrase.fontStyle = FontStyle.Bold;
        txtFrase.gameObject.AddComponent<Outline>().effectColor = Color.black;

        if (escenaDib != null)
        {
            // Desenlace dibujado: un solo cuadro grande en el centro
            rtPepino.gameObject.SetActive(false);
            rtValeria.gameObject.SetActive(false);
            if (rtArma != null) rtArma.gameObject.SetActive(false);
            float lado = escenaDib == "Caida" ? 768f : 768f;
            imgDib = Img(escena, "Desenlace", null, new Vector2(lado, lado), new Vector2(0f, 0f));
            imgDib.preserveAspect = true;
            imgDib.color = new Color(1f, 1f, 1f, 0f);
        }

        flash = Util.Panel(raiz, "Destello", new Color(1, 1, 1, 0), cero, uno, cero, cero).GetComponent<Image>();
        raiz.SetAsLastSibling();
    }

    // Cada cuadro: temblor de pantalla, movimiento de las gotas y desvanecer el destello.
    void Update()
    {
        // Temblor: mueve toda la cinemática unos píxeles al azar, cada vez menos
        if (tTemblor > 0f)
        {
            tTemblor -= Time.deltaTime;
            float f = Mathf.Clamp01(tTemblor * 3f) * 28f;
            temblor = new Vector2(Random.Range(-f, f), Random.Range(-f, f));
        }
        else temblor = Vector2.zero;
        if (raiz != null) raiz.anchoredPosition = temblor;

        // Gotas de sangre: caen con gravedad, giran y se detienen al tocar el piso
        for (int i = particulas.Count - 1; i >= 0; i--)
        {
            Particula p = particulas[i];
            p.vida -= Time.deltaTime;
            p.v.y -= 2600f * Time.deltaTime;
            p.rt.anchoredPosition += p.v * Time.deltaTime;
            p.rt.localRotation = Quaternion.Euler(0, 0, p.rt.localRotation.eulerAngles.z + p.giro * Time.deltaTime);
            if (p.rt.anchoredPosition.y < -AltoFranja / 2f + 30f) { p.v = Vector2.zero; p.giro = 0f; }
            if (p.vida <= 0f) { Destroy(p.rt.gameObject); particulas.RemoveAt(i); }
        }

        if (flash != null && flash.color.a > 0f)
            flash.color = new Color(flash.color.r, flash.color.g, flash.color.b, Mathf.MoveTowards(flash.color.a, 0f, Time.deltaTime * 3f));
    }

    // Temblar inicia un temblor; Destello pone la pantalla de un color que se desvanece.
    void Temblar(float s) { tTemblor = Mathf.Max(tTemblor, s); }

    void Destello(Color c) { flash.color = new Color(c.r, c.g, c.b, 0.85f); }

    // Lanza gotas de sangre desde un punto, con velocidad y tamaño al azar.
    void Salpicar(Vector2 origen, int cantidad, float fuerza)
    {
        cantidad = Mathf.RoundToInt(cantidad * 3f);   // el triple de gotas en cada golpe
        for (int i = 0; i < cantidad; i++)
        {
            float tam = Random.Range(14f, 44f);
            Image img = Img(escena, "Gota", Arte.Pixel(), new Vector2(tam, tam), origen + new Vector2(Random.Range(-20f, 20f), Random.Range(-20f, 20f)));
            img.color = Random.value < 0.7f ? Util.Hex("#a4161a") : Util.Hex("#6a040f");
            Particula p = new Particula();
            p.rt = img.rectTransform;
            p.v = new Vector2(Random.Range(-0.3f, 1f) * fuerza, Random.Range(0.3f, 1.2f) * fuerza);
            p.vida = Random.Range(2.8f, 4.5f);   // las gotas quedan un rato en el suelo
            p.giro = Random.Range(-500f, 500f);
            particulas.Add(p);
        }
    }

    // Manchas grandes de sangre por toda la pantalla. Aparecen casi de golpe, crecen un poco
    // y se quedan hasta que se cierra la franja.
    IEnumerator Manchas(int cantidad)
    {
        float mitadAlto = alto / 2f;
        for (int i = 0; i < cantidad; i++)
        {
            float tam = Random.Range(170f, 440f);
            float mitadAncho = AnchoVisible / 2f - 80f;
            Vector2 pos = new Vector2(Random.Range(-mitadAncho, mitadAncho), Random.Range(-mitadAlto + 60f, mitadAlto - 60f));
            Image img = Img(escena, "Mancha", Arte.Sangre(Random.Range(0, 6)), new Vector2(tam, tam * 0.75f), pos);
            // El dibujo ya es rojo: solo varía un poco el tono y la transparencia
            float tono = Random.Range(0.75f, 1f);
            img.color = new Color(tono, tono, tono, Random.Range(0.85f, 1f));
            img.rectTransform.localRotation = Quaternion.Euler(0, 0, Random.Range(0f, 360f));
            StartCoroutine(Crecer(img.rectTransform, 0.12f));
            if (i % 2 == 0) Sonido.Efecto("golpe", 0.25f, Random.Range(1.4f, 1.8f));
            yield return new WaitForSeconds(0.03f);   // salen casi todas de golpe
        }
    }

    // Agranda una imagen desde el 30 % hasta su tamaño final.
    IEnumerator Crecer(RectTransform rt, float dur)
    {
        Vector3 final = rt.localScale;
        float t = 0f;
        while (t < dur && rt != null)
        {
            t += Time.deltaTime;
            rt.localScale = final * Mathf.Lerp(0.3f, 1f, Suave(t / dur));
            yield return null;
        }
        if (rt != null) rt.localScale = final;
    }

    // Curva suave de 0 a 1 (empieza y termina despacio).
    static float Suave(float t) { t = Mathf.Clamp01(t); return t * t * (3f - 2f * t); }

    // Mueve una imagen de un punto a otro con movimiento suave.
    IEnumerator Mover(RectTransform rt, Vector2 desde, Vector2 hasta, float dur)
    {
        float t = 0f;
        while (t < dur)
        {
            t += Time.deltaTime;
            rt.anchoredPosition = Vector2.Lerp(desde, hasta, Suave(t / dur));
            yield return null;
        }
        rt.anchoredPosition = hasta;
    }

    // Abre la franja y hace entrar a los personajes desde los costados.
    IEnumerator Abrir()
    {
        float t = 0f;
        Vector2 pIni = new Vector2(-1300, -40), pFin = new Vector2(-330, -40);
        Vector2 vIni = new Vector2(1300, -40), vFin = new Vector2(330, -40);
        while (t < 0.35f)
        {
            t += Time.deltaTime;
            float k = Suave(t / 0.35f);
            franja.sizeDelta = new Vector2(0, alto * k);
            fondo.color = new Color(0, 0, 0, 0.75f * k);
            rtPepino.anchoredPosition = Vector2.Lerp(pIni, pFin, k);
            rtValeria.anchoredPosition = Vector2.Lerp(vIni, vFin, k);
            yield return null;
        }
        Temblar(0.15f);
    }

    // Espera unos segundos con la escena ensangrentada y cierra la franja.
    IEnumerator Cerrar()
    {
        yield return new WaitForSeconds(2.2f);   // deja ver la escena ensangrentada
        float t = 0f;
        while (t < 0.3f)
        {
            t += Time.deltaTime;
            float k = 1f - Suave(t / 0.3f);
            franja.sizeDelta = new Vector2(0, alto * k);
            yield return null;
        }
        franja.gameObject.SetActive(false);
        fondo.color = new Color(0.16f, 0f, 0.02f, 1f);
    }

    // La protagonista cae hacia atrás y aparece el charco.
    IEnumerator Caer(float dur)
    {
        float t = 0f;
        Vector2 p0 = rtValeria.anchoredPosition, p1 = new Vector2(p0.x + 90f, -AltoFranja / 2f + 90f);
        imgValeria.sprite = sValeria.golpe;
        while (t < dur)
        {
            t += Time.deltaTime;
            float k = Suave(t / dur);
            rtValeria.localRotation = Quaternion.Euler(0, 0, -90f * k);
            rtValeria.anchoredPosition = Vector2.Lerp(p0, p1, k);
            yield return null;
        }
        Temblar(0.2f);
        yield return StartCoroutine(Charco(new Vector2(p1.x + 40f, -AltoFranja / 2f + 50f)));
    }

    // El charco crece debajo de la protagonista.
    IEnumerator Charco(Vector2 pos)
    {
        rtCharco.anchoredPosition = pos;
        float t = 0f;
        while (t < 1.0f)
        {
            t += Time.deltaTime;
            float k = Suave(t / 1.0f);
            rtCharco.sizeDelta = new Vector2(820f * k, 250f * k);   // charco grande
            yield return null;
        }
    }

    // El Pepino mira a la cámara y aparece "FELIZ PRIMER DÍA".
    IEnumerator Mirar()
    {
        // El Pepino gira despacio hacia la cámara.
        yield return new WaitForSeconds(0.35f);
        imgPepino.sprite = sPepino.abajo[0];
        if (imgArma != null && tipo != TipoMuerte.Reflector) imgArma.gameObject.SetActive(false);
        txtFrase.text = "FELIZ PRIMER DÍA";
        float t = 0f;
        Vector3 e0 = rtPepino.localScale;
        while (t < 0.5f)
        {
            t += Time.deltaTime;
            rtPepino.localScale = Vector3.Lerp(e0, new Vector3(1.08f, 1.08f, 1f), t / 0.5f);
            yield return null;
        }
    }

    // Coloca el arma en la mano del Pepino (la mano está en el píxel hx, hy del sprite).
    void ArmaEnMano(float hx, float hy, float angulo)
    {
        if (rtArma == null) return;
        rtArma.anchoredPosition = rtPepino.anchoredPosition + new Vector2((hx - 16f) * Escala, (hy - 24f) * Escala);
        rtArma.localRotation = Quaternion.Euler(0, 0, angulo);
    }

    // Secuencia completa: abrir, animación del tipo de muerte, baño de sangre y cerrar.
    IEnumerator Animar()
    {
        yield return StartCoroutine(Abrir());
        if (escenaDib != null)
        {
            yield return StartCoroutine(AnimDibujada());
            if (!banado) { banado = true; yield return StartCoroutine(BanoDeSangre()); }
            yield return StartCoroutine(Cerrar());
            yield break;
        }
        switch (tipo)
        {
            case TipoMuerte.Empujon: yield return StartCoroutine(AnimEmpujon()); break;
            case TipoMuerte.Mazo: yield return StartCoroutine(AnimMazo()); break;
            case TipoMuerte.Reflector: yield return StartCoroutine(AnimReflector()); break;
            case TipoMuerte.Electrocucion: yield return StartCoroutine(AnimElectro()); break;
            case TipoMuerte.Bisturi: yield return StartCoroutine(AnimCorte(true)); break;
            default: yield return StartCoroutine(AnimCorte(false)); break;
        }
        // Todas las muertes tienen su baño de sangre; si el golpe no lo lanzó antes, sale aquí
        if (!banado) { banado = true; yield return StartCoroutine(BanoDeSangre()); }
        yield return StartCoroutine(Cerrar());
    }

    // Se llama en el instante del golpe, para que la sangre salga apenas muere.
    // La variable banado evita que se lance dos veces.
    bool banado;
    void Herida()
    {
        if (banado) return;
        banado = true;
        StartCoroutine(BanoDeSangre());
    }

    // Ancho que realmente se ve: la franja ocupa todo el ancho de la pantalla, que puede ser más de 1920.
    float AnchoVisible { get { return Mathf.Max(1920f, franja.rect.width); } }

    // Destello rojo, temblor, tinte rojo por toda la franja, salpicones, chorros desde arriba y manchas.
    IEnumerator BanoDeSangre()
    {
        ui.Sangre();
        Temblar(0.45f);
        float mitadAlto = alto / 2f, mitadAncho = AnchoVisible / 2f;
        // Tinte rojo del ancho de toda la franja. Va dentro de la escena: encima de los personajes
        // y debajo de la sangre que sale después
        float extra = (AnchoVisible - 1920f) / 2f + 20f;
        RectTransform rtTinte = Util.Panel(escena, "Tinte", new Color(0.45f, 0f, 0.02f, 0f), Vector2.zero, Vector2.one, new Vector2(-extra, 0f), new Vector2(extra, 0f));
        StartCoroutine(Tenir(rtTinte.GetComponent<Image>(), 0.42f, 0.9f));
        for (int i = 0; i < 6; i++)
            Salpicar(new Vector2(Random.Range(-mitadAncho + 150f, mitadAncho - 150f), Random.Range(-60f, mitadAlto - 80f)), 24, 1000f);
        StartCoroutine(Chorrear(escena, 26, AnchoVisible, alto, 2.2f));
        yield return StartCoroutine(Manchas(28));
        ui.Golpe(0.8f);
        Salpicar(new Vector2(Random.Range(-300f, 300f), 0f), 40, 1200f);
    }

    // Sube la transparencia de una imagen hasta alfa en dur segundos.
    static IEnumerator Tenir(Image img, float alfa, float dur)
    {
        float t = 0f;
        while (t < dur && img != null)
        {
            t += Time.deltaTime;
            Color c = img.color; c.a = Mathf.Lerp(0f, alfa, Suave(t / dur)); img.color = c;
            yield return null;
        }
    }

    // Chorros de sangre que bajan desde el borde de arriba, con una gota en la punta.
    static IEnumerator Chorrear(Transform padre, int cuantos, float ancho, float altoCuadro, float dur)
    {
        RectTransform[] chorro = new RectTransform[cuantos];
        RectTransform[] gota = new RectTransform[cuantos];
        float[] largo = new float[cuantos], retraso = new float[cuantos];
        float arriba = altoCuadro / 2f;
        for (int i = 0; i < cuantos; i++)
        {
            float x = Random.Range(-ancho / 2f + 30f, ancho / 2f - 30f);
            float w = Random.Range(10f, 30f);
            Color c = Random.value < 0.6f ? Util.Hex("#8a0b12") : Util.Hex("#5c040b");
            Image ch = Img(padre, "Chorro", Arte.Pixel(), new Vector2(w, 0f), new Vector2(x, arriba));
            ch.color = c;
            ch.rectTransform.pivot = new Vector2(0.5f, 1f);
            ch.rectTransform.anchoredPosition = new Vector2(x, arriba);
            chorro[i] = ch.rectTransform;
            Image g = Img(padre, "GotaChorro", Arte.Pixel(), new Vector2(w * 1.6f, w * 1.6f), new Vector2(x, arriba));
            g.color = c;
            gota[i] = g.rectTransform;
            largo[i] = Random.Range(altoCuadro * 0.2f, altoCuadro * 0.85f);
            retraso[i] = Random.Range(0f, dur * 0.4f);
        }
        float t = 0f;
        while (t < dur)
        {
            t += Time.deltaTime;
            for (int i = 0; i < cuantos; i++)
            {
                if (chorro[i] == null) continue;
                float k = Suave((t - retraso[i]) / (dur - retraso[i]));
                float h = largo[i] * k;
                chorro[i].sizeDelta = new Vector2(chorro[i].sizeDelta.x, h);
                gota[i].anchoredPosition = new Vector2(chorro[i].anchoredPosition.x, arriba - h);
            }
            yield return null;
        }
    }

    // Desenlaces dibujados
    // Muestra el cuadro 01 (el susto), un corte con destello y el cuadro 02 (la consecuencia).
    // "Caida" usa la captura (4 cuadros) y la caída (4 cuadros).
    IEnumerator AnimDibujada()
    {
        RectTransform rt = imgDib.rectTransform;
        imgDib.color = Color.white;
        if (escenaDib == "Caida")
        {
            for (int i = 1; i <= 4; i++)
            {
                imgDib.sprite = Cuadro("Captura_0" + i) ?? imgDib.sprite;
                if (i == 2) { Sonido.Efecto("grito", 0.6f, 1.2f); Temblar(0.15f); }
                yield return new WaitForSeconds(i == 4 ? 0.35f : 0.13f);
            }
            Destello(new Color(0.6f, 0f, 0f));
            Sonido.Efecto("cuchillo", 0.9f, 1f);
            Temblar(0.35f);
            for (int i = 1; i <= 4; i++)
            {
                imgDib.sprite = Cuadro("Caida_0" + i) ?? imgDib.sprite;
                if (i == 4) { Sonido.Efecto("golpe", 0.6f, 0.7f); Temblar(0.2f); Salpicar(new Vector2(-40f, -240f), 30, 800f); Herida(); }
                yield return new WaitForSeconds(i == 4 ? 0.1f : 0.15f);
            }
            yield return StartCoroutine(Charco(new Vector2(-40f, -280f)));
            yield return new WaitForSeconds(0.9f);
            yield break;
        }

        // 01: el susto, con un acercamiento lento
        imgDib.sprite = Cuadro(escenaDib + "_01");
        Sonido.Efecto("susto", 0.7f, 0.9f);
        float t = 0f;
        while (t < 0.9f)
        {
            t += Time.deltaTime;
            float s = Mathf.Lerp(1f, 1.05f, t / 0.9f);
            rt.localScale = new Vector3(s, s, 1f);
            yield return null;
        }
        // Corte: destello y el desenlace
        rt.localScale = Vector3.one;
        Destello(escenaDib == "Sistemas" ? new Color(0.6f, 0.8f, 1f) : escenaDib == "Escaleras" ? Color.black : new Color(0.7f, 0f, 0f));
        Sonido.Efecto(SonidoGolpe(), 0.9f, 1f);
        Temblar(0.35f);
        imgDib.sprite = Cuadro(escenaDib + "_02") ?? imgDib.sprite;
        // Todos los desenlaces dibujados salpican sangre y dejan un charco
        Salpicar(new Vector2(-60f, -200f), 26, 700f); Herida();
        StartCoroutine(Charco(new Vector2(-20f, -300f)));
        yield return new WaitForSeconds(1.7f);
    }

    // Sonido del golpe según el desenlace.
    string SonidoGolpe()
    {
        switch (escenaDib)
        {
            case "Sistemas": return "electricidad";
            case "Periodismo": return "cristal";
            case "Derecho": return "golpe";
            case "Escaleras": return "golpe";
            case "Cuarto_Secreto": return "estatica";
            default: return "cuchillo";
        }
    }

    // Desenlace a pantalla completa (cuarto secreto y otros lugares sin franja), con tinte, manchas y chorros.
    public static IEnumerator DesenlaceSimple(Transform padre, string escena)
    {
        if (!HayDibujo(escena)) yield break;
        GameObject go = new GameObject("Desenlace " + escena, typeof(RectTransform));
        go.transform.SetParent(padre, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
        Util.Panel(go.transform, "Oscuro", new Color(0.03f, 0f, 0.01f, 0.96f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        Image im = Img(go.transform, "Cuadro", Cuadro(escena + "_01"), new Vector2(820, 820), Vector2.zero);
        im.preserveAspect = true;
        Sonido.Efecto("susto", 0.8f, 0.9f);
        yield return new WaitForSeconds(0.9f);
        Sonido.Efecto(escena == "Cuarto_Secreto" ? "estatica" : "cuchillo", 0.9f, 1f);
        if (Juego.I != null && Juego.I.ui != null) Juego.I.ui.Golpe(0.5f);
        im.sprite = Cuadro(escena + "_02") ?? im.sprite;
        if (Juego.I != null && Juego.I.ui != null) Juego.I.ui.Sangre();
        // Manchas de sangre sobre el cuadro
        Util.Panel(go.transform, "Tinte", new Color(0.45f, 0f, 0.02f, 0.35f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        for (int i = 0; i < 26; i++)
        {
            float tam = Random.Range(160f, 380f);
            Image m = Img(go.transform, "Mancha", Arte.Sangre(Random.Range(0, 6)), new Vector2(tam, tam * 0.75f),
                          new Vector2(Random.Range(-700f, 700f), Random.Range(-380f, 380f)));
            float tono = Random.Range(0.75f, 1f);
            m.color = new Color(tono, tono, tono, Random.Range(0.85f, 1f));
            m.rectTransform.localRotation = Quaternion.Euler(0, 0, Random.Range(0f, 360f));
            yield return new WaitForSeconds(0.06f);
        }
        if (Juego.I != null && Juego.I.ui != null) Juego.I.ui.Golpe(0.7f);
        yield return Chorrear(go.transform, 24, 1900f, 1080f, 2.4f);
        Destroy(go);
    }

    // Cuchillo y bisturí: amenaza, embestida, corte y caída.
    IEnumerator AnimCorte(bool bisturi)
    {
        imgPepino.sprite = sPepino.ataque;
        float t = 0f;
        while (t < 0.55f)
        {
            t += Time.deltaTime;
            rtPepino.anchoredPosition = new Vector2(-330f + Mathf.Sin(t * 60f) * 3f, -40f);
            ArmaEnMano(25.5f, 20.5f, 80f);
            yield return null;
        }
        imgPepino.sprite = sPepino.golpe;
        Vector2 a = rtPepino.anchoredPosition, b = new Vector2(70f, -40f);
        t = 0f;
        while (t < 0.12f)
        {
            t += Time.deltaTime;
            rtPepino.anchoredPosition = Vector2.Lerp(a, b, t / 0.12f);
            ArmaEnMano(28f, 19f, 0f);
            yield return null;
        }
        Destello(Color.white);
        Temblar(0.45f);
        Sonido.Efecto("cuchillo");
        Sonido.Efecto("grito", 0.7f, 1.05f);
        Vector2 pecho = rtValeria.anchoredPosition + new Vector2(-20f, 30f);
        Salpicar(pecho, 40, 900f); Herida();
        if (bisturi)
        {
            Image estela = Img(escena, "Corte", Arte.Estela(), new Vector2(48 * Escala, 16 * Escala), pecho);
            estela.rectTransform.localRotation = Quaternion.Euler(0, 0, -25f);
            yield return new WaitForSeconds(0.18f);
            Image estela2 = Img(escena, "Corte", Arte.Estela(), new Vector2(48 * Escala, 16 * Escala), pecho + new Vector2(0, -50f));
            estela2.rectTransform.localRotation = Quaternion.Euler(0, 0, 25f);
            Salpicar(pecho + new Vector2(0, -40f), 30, 800f);
            Destello(Util.Hex("#ff4d4d"));
            Temblar(0.3f);
            Sonido.Efecto("cuchillo", 0.8f, 1.2f);
            yield return new WaitForSeconds(0.2f);
            Destroy(estela.gameObject);
            Destroy(estela2.gameObject);
        }
        imgValeria.color = Util.Hex("#ffb3b3");
        yield return StartCoroutine(Caer(0.45f));
        yield return StartCoroutine(Mirar());
    }

    // Escaleras: el Pepino la empuja y ella cae fuera de la franja.
    IEnumerator AnimEmpujon()
    {
        yield return new WaitForSeconds(0.35f);
        imgPepino.sprite = sPepino.golpe;
        yield return StartCoroutine(Mover(rtPepino, rtPepino.anchoredPosition, new Vector2(80f, -40f), 0.14f));
        Temblar(0.3f);
        Destello(Color.white);
        Sonido.Efecto("grito", 0.8f, 1f);
        Sonido.Efecto("caida", 0.9f, 1f);
        imgValeria.sprite = sValeria.salto;
        float t = 0f;
        Vector2 p0 = rtValeria.anchoredPosition;
        while (t < 0.75f)
        {
            t += Time.deltaTime;
            rtValeria.anchoredPosition = p0 + new Vector2(t * 900f, 300f * t - 2200f * t * t);
            rtValeria.localRotation = Quaternion.Euler(0, 0, -t * 600f);
            yield return null;
        }
        imgValeria.gameObject.SetActive(false);
        yield return new WaitForSeconds(0.25f);
        Temblar(0.6f);
        Destello(Util.Hex("#a4161a"));
        Salpicar(new Vector2(780f, -AltoFranja / 2f + 40f), 45, 1000f); Herida();
        yield return StartCoroutine(Charco(new Vector2(760f, -AltoFranja / 2f + 50f)));
        yield return StartCoroutine(Mirar());
    }

    // Derecho: el mazo cae tres veces.
    IEnumerator AnimMazo()
    {
        imgPepino.sprite = sPepino.ataque;
        yield return StartCoroutine(Mover(rtPepino, rtPepino.anchoredPosition, new Vector2(60f, -40f), 0.3f));
        for (int golpe = 0; golpe < 3; golpe++)
        {
            float t = 0f;
            while (t < 0.18f)
            {
                t += Time.deltaTime;
                ArmaEnMano(25.5f, 20.5f, Mathf.Lerp(30f, 0f, t / 0.18f));
                yield return null;
            }
            t = 0f;
            while (t < 0.08f)
            {
                t += Time.deltaTime;
                ArmaEnMano(25.5f, 20.5f, Mathf.Lerp(0f, -100f, t / 0.08f));
                yield return null;
            }
            Temblar(0.35f);
            Destello(golpe == 2 ? Util.Hex("#a4161a") : Color.white);
            Sonido.Efecto("golpe", 1f, 1f - golpe * 0.1f);
            if (golpe == 0) Sonido.Efecto("grito", 0.7f, 0.95f);
            Salpicar(rtValeria.anchoredPosition + new Vector2(0, 120f), 18 + golpe * 10, 700f); Herida();
            rtValeria.localScale = new Vector3(-1f, 1f - 0.12f * (golpe + 1), 1f);
            rtValeria.anchoredPosition += new Vector2(0, -24f);
            yield return new WaitForSeconds(0.12f);
        }
        imgValeria.color = Util.Hex("#ffb3b3");
        yield return StartCoroutine(Caer(0.35f));
        yield return StartCoroutine(Mirar());
    }

    // Periodismo: el reflector cae desde arriba mientras el Pepino mira desde las vigas.
    IEnumerator AnimReflector()
    {
        imgPepino.sprite = sPepino.abajo[0];
        rtPepino.anchoredPosition = new Vector2(-560f, 150f);
        rtPepino.localScale = new Vector3(0.6f, 0.6f, 1f);
        imgPepino.color = new Color(0.7f, 0.7f, 0.7f, 1f);
        ArmaEnMano(16f, 60f, 0f);
        rtArma.anchoredPosition = new Vector2(330f, 520f);
        yield return new WaitForSeconds(0.25f);
        imgValeria.sprite = sValeria.abajo[0];
        rtValeria.localScale = Vector3.one;
        txtFrase.text = "M I R A    A R R I B A";
        yield return new WaitForSeconds(0.35f);
        yield return StartCoroutine(Mover(rtArma, rtArma.anchoredPosition, rtValeria.anchoredPosition + new Vector2(0, 60f), 0.16f));
        Temblar(0.7f);
        Destello(Color.white);
        Sonido.Efecto("cristal");
        Sonido.Efecto("golpe", 0.8f, 0.8f);
        Salpicar(rtValeria.anchoredPosition + new Vector2(0, 40f), 55, 1100f); Herida();
        float t = 0f;
        while (t < 0.15f)
        {
            t += Time.deltaTime;
            rtValeria.localScale = new Vector3(1.2f, Mathf.Lerp(1f, 0.3f, t / 0.15f), 1f);
            yield return null;
        }
        txtFrase.text = "";
        yield return StartCoroutine(Charco(new Vector2(330f, -AltoFranja / 2f + 50f)));
        yield return StartCoroutine(Mirar());
    }

    // Sistemas: empujón contra el rack, rayos y humo.
    IEnumerator AnimElectro()
    {
        yield return new WaitForSeconds(0.3f);
        imgPepino.sprite = sPepino.golpe;
        yield return StartCoroutine(Mover(rtPepino, rtPepino.anchoredPosition, new Vector2(60f, -40f), 0.14f));
        Sonido.Efecto("electricidad");
        Sonido.Efecto("grito", 0.6f, 1.15f);
        List<Image> rayos = new List<Image>();
        for (int i = 0; i < 5; i++)
        {
            Image r = Img(escena, "Rayo", Arte.Rayo(i), new Vector2(16 * Escala, 32 * Escala), rtValeria.anchoredPosition + new Vector2(Random.Range(-120f, 120f), Random.Range(-80f, 120f)));
            rayos.Add(r);
        }
        float t = 0f;
        int n = 0;
        while (t < 1.1f)
        {
            t += Time.deltaTime;
            n++;
            bool par = (n / 3) % 2 == 0;
            imgValeria.color = par ? Color.white : new Color(0.15f, 0.15f, 0.2f, 1f);
            rtValeria.anchoredPosition = new Vector2(330f + Random.Range(-10f, 10f), -40f + Random.Range(-6f, 6f));
            foreach (Image r in rayos)
            {
                r.gameObject.SetActive(Random.value < 0.6f);
                r.rectTransform.anchoredPosition = rtValeria.anchoredPosition + new Vector2(Random.Range(-140f, 140f), Random.Range(-100f, 140f));
                r.rectTransform.localRotation = Quaternion.Euler(0, 0, Random.Range(-40f, 40f));
            }
            if (n % 8 == 0) { Destello(par ? Util.Hex("#bde0fe") : Color.white); Temblar(0.15f); }
            yield return null;
        }
        foreach (Image r in rayos) Destroy(r.gameObject);
        imgValeria.color = Util.Hex("#3a3a42");
        // También sangra por las heridas de la descarga
        Destello(Util.Hex("#a4161a"));
        Salpicar(rtValeria.anchoredPosition + new Vector2(0, 60f), 30, 800f); Herida();
        for (int i = 0; i < 6; i++)
        {
            Image h = Img(escena, "Humo", Arte.Humo(), new Vector2(160, 160), rtValeria.anchoredPosition + new Vector2(Random.Range(-90f, 90f), Random.Range(60f, 200f)));
            h.color = new Color(1, 1, 1, 0.8f);
        }
        yield return StartCoroutine(Caer(0.5f));
        yield return StartCoroutine(Mirar());
    }
}
