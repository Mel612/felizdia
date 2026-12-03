using System.Collections;
using UnityEngine;

// Reproduce la música, los efectos, el sonido de ambiente y el latido.
// Es un solo objeto que no se destruye al cambiar de escena, así la música no se corta
// al cambiar de piso. Uso:
//   Sonido.Efecto("susto")             reproduce un efecto
//   Sonido.Musica("m_tension")         cambia la música con un fundido
//   Sonido.Ambiente("alarma", 0.5f)    sonido en bucle (null para quitarlo)
//   Sonido.Latido(0 a 1)               latido según el peligro
// La tecla M silencia o activa el sonido.
public class Sonido : MonoBehaviour
{
    // Volúmenes elegidos en Opciones y si el sonido está silenciado.
    public static float VolumenMusica = 0.5f;
    public static float VolumenEfectos = 0.9f;
    public static bool Silencio;

    static Sonido inst;
    AudioSource musA, musB, ambiente, latido;
    AudioSource[] efectos;
    int siguienteEfecto;
    string tema;
    bool usandoA = true;
    float fundido = 1f, velFundido = 1f;
    float latidoObjetivo;
    float volAmbiente;
    float volMusicaExtra = 1f, volMusicaExtraObjetivo = 1f;

    // Devuelve el objeto de sonido y lo crea la primera vez.
    static Sonido I
    {
        get
        {
            if (inst == null)
            {
                GameObject go = new GameObject("Sonido (música y efectos)");
                DontDestroyOnLoad(go);
                inst = go.AddComponent<Sonido>();
                inst.Preparar();
            }
            return inst;
        }
    }

    // Crea las fuentes de audio de la música, el ambiente y el latido.
    void Preparar()
    {
        // La música tiene su propio objeto con un filtro de distorsión, que se usa cuando el Pepino está cerca
        GameObject gm = new GameObject("Música");
        gm.transform.SetParent(transform, false);
        musA = Fuente(true, gm); musB = Fuente(true, gm);
        distorsionador = gm.AddComponent<AudioDistortionFilter>();
        distorsionador.distortionLevel = 0f;
        pasaBajos = gm.AddComponent<AudioLowPassFilter>();
        pasaBajos.cutoffFrequency = 22000f;
        ambiente = Fuente(true);
        latido = Fuente(true);
        efectos = new AudioSource[10];
        for (int i = 0; i < efectos.Length; i++) efectos[i] = Fuente(false);
        StartCoroutine(Precargar());
    }

    // Genera los sonidos de a uno por cuadro, para que el juego no se trabe la primera vez que suenan.
    System.Collections.IEnumerator Precargar()
    {
        foreach (string n in Sintetizador.Temas) { Sintetizador.Clip(n); yield return null; }
        foreach (string n in Sintetizador.Efectos) { Sintetizador.Clip(n); yield return null; }
    }

    AudioDistortionFilter distorsionador;
    AudioLowPassFilter pasaBajos;
    static float pedidoDistorsion;
    float distorsion;

    // Deforma la música (más lenta, temblorosa y sucia) según qué tan cerca está el Pepino (de 0 a 1).
    public static void Distorsion(float v) { pedidoDistorsion = Mathf.Max(pedidoDistorsion, Mathf.Clamp01(v)); }

    // Crea una fuente de audio, en bucle o no.
    AudioSource Fuente(bool bucle) { return Fuente(bucle, gameObject); }

    AudioSource Fuente(bool bucle, GameObject donde)
    {
        AudioSource a = donde.AddComponent<AudioSource>();
        a.playOnAwake = false;
        a.loop = bucle;
        a.spatialBlend = 0f;
        return a;
    }

    // Reproduce un efecto con un volumen y un tono (1 = tono normal).
    public static void Efecto(string nombre) { Efecto(nombre, 1f, 1f); }

    public static void Efecto(string nombre, float vol, float tono)
    {
        if (!Application.isPlaying) return;
        if (string.IsNullOrEmpty(nombre)) return;
        AudioClip c = Sintetizador.Clip(nombre);
        if (c == null) return;
        Sonido s = I;
        AudioSource a = s.efectos[s.siguienteEfecto];
        s.siguienteEfecto = (s.siguienteEfecto + 1) % s.efectos.Length;
        a.pitch = tono;
        a.PlayOneShot(c, Silencio ? 0f : vol * VolumenEfectos);
    }

    // Voces grabadas (Resources/Voces/<nombre>.wav). Suenan al empezar su subtítulo y se cortan
    // al saltarlo. Si falta el archivo, no suena nada.
    AudioSource voz;
    public static bool Voz(string nombre)
    {
        if (!Application.isPlaying || string.IsNullOrEmpty(nombre)) return false;
        AudioClip c = Resources.Load<AudioClip>("Voces/" + nombre);
        if (c == null) return false;
        Sonido s = I;
        if (s.voz == null) { s.voz = s.gameObject.AddComponent<AudioSource>(); s.voz.playOnAwake = false; s.voz.spatialBlend = 0f; }
        s.voz.Stop();
        s.voz.clip = c;
        s.voz.volume = Silencio ? 0f : Mathf.Clamp01(VolumenEfectos * 1.2f);
        s.voz.Play();
        BajarMusica(0.35f);
        return true;
    }

    // Corta la voz que esté sonando.
    public static void PararVoz()
    {
        if (!Application.isPlaying) return;
        Sonido s = I;
        if (s.voz != null && s.voz.isPlaying) s.voz.Stop();
        BajarMusica(1f);
    }

    // Muestra un subtítulo mientras suena su voz.
    public static IEnumerator ConVoz(string nombre, IEnumerator subtitulo)
    {
        Voz(nombre);
        yield return subtitulo;
        PararVoz();
    }

    // Cambia la música con un fundido de los segundos indicados.
    public static void Musica(string nombre) { Musica(nombre, 1.5f); }

    public static void Musica(string nombre, float segundosFundido)
    {
        if (!Application.isPlaying) return;
        Sonido s = I;
        if (s.tema == nombre) return;
        s.tema = nombre;
        AudioSource nueva = s.usandoA ? s.musB : s.musA;
        s.usandoA = !s.usandoA;
        nueva.clip = string.IsNullOrEmpty(nombre) ? null : Sintetizador.Clip(nombre);
        nueva.volume = 0f;
        if (nueva.clip != null) nueva.Play(); else nueva.Stop();
        s.fundido = 0f;
        s.velFundido = 1f / Mathf.Max(0.05f, segundosFundido);
    }

    // Nombre de la música que está sonando.
    public static string TemaActual { get { return inst != null ? inst.tema : null; } }

    // Baja la música por un momento (durante un susto o un diálogo importante).
    public static void BajarMusica(float factor) { if (!Application.isPlaying) return; I.volMusicaExtraObjetivo = Mathf.Clamp01(factor); }

    // Sonido de fondo en bucle (por ejemplo, la alarma o el zumbido de los fluorescentes).
    public static void Ambiente(string nombre, float vol)
    {
        if (!Application.isPlaying) return;
        Sonido s = I;
        AudioClip c = string.IsNullOrEmpty(nombre) ? null : Sintetizador.Clip(nombre);
        if (c == null) { s.ambiente.Stop(); s.ambiente.clip = null; return; }
        if (s.ambiente.clip != c) { s.ambiente.clip = c; s.ambiente.Play(); }
        s.volAmbiente = vol;
    }

    // Intensidad del latido de 0 (nada) a 1 (el peligro está encima).
    public static void Latido(float intensidad)
    {
        if (!Application.isPlaying) return;
        Sonido s = I;
        s.latidoObjetivo = Mathf.Clamp01(intensidad);
        if (s.latidoObjetivo > 0f && !s.latido.isPlaying)
        {
            s.latido.clip = Sintetizador.Clip("latido");
            s.latido.Play();
        }
    }

    // Detiene todo el sonido (por ejemplo, al empezar una cinemática en silencio).
    public static void Callar()
    {
        Musica(null, 0.6f);
        Ambiente(null, 0f);
        Latido(0f);
    }

    // Cada cuadro: tecla M, fundidos de la música, distorsión y latido.
    void Update()
    {
        if (Entrada.Bajada(Tecla.Silencio))
        {
            Silencio = !Silencio;
            if (Juego.I != null && Juego.I.ui != null) Juego.I.ui.Toast(Silencio ? "Sonido desactivado (M)" : "Sonido activado (M)", 2f);
        }

        fundido = Mathf.MoveTowards(fundido, 1f, velFundido * Time.unscaledDeltaTime);
        volMusicaExtra = Mathf.MoveTowards(volMusicaExtra, volMusicaExtraObjetivo, Time.unscaledDeltaTime * 1.5f);
        float vm = Silencio ? 0f : VolumenMusica * volMusicaExtra;
        AudioSource actual = usandoA ? musA : musB, vieja = usandoA ? musB : musA;
        actual.volume = fundido * vm;
        vieja.volume = (1f - fundido) * vm;
        if (fundido >= 1f && vieja.isPlaying) vieja.Stop();

        // Distorsión de la música según la cercanía del Pepino
        distorsion = Mathf.MoveTowards(distorsion, pedidoDistorsion, Time.unscaledDeltaTime * 1.2f);
        pedidoDistorsion = 0f;
        float tiembla = Mathf.Sin(Time.unscaledTime * 6.3f) * 0.035f + Mathf.Sin(Time.unscaledTime * 1.7f) * 0.02f;
        float p = 1f - 0.2f * distorsion + tiembla * distorsion;
        musA.pitch = p; musB.pitch = p;
        if (distorsionador != null) distorsionador.distortionLevel = distorsion * 0.75f;
        if (pasaBajos != null) pasaBajos.cutoffFrequency = Mathf.Lerp(22000f, 1800f, distorsion);

        // Latido: más fuerte y rápido mientras más cerca está el peligro
        float lv = Silencio ? 0f : latidoObjetivo;
        latido.volume = Mathf.MoveTowards(latido.volume, lv * VolumenEfectos, Time.unscaledDeltaTime * 2f);
        latido.pitch = 0.85f + latidoObjetivo * 0.6f;
        if (latido.volume <= 0.001f && latidoObjetivo <= 0f && latido.isPlaying) latido.Stop();
        ambiente.volume = Silencio ? 0f : volAmbiente * VolumenEfectos;
    }
}
