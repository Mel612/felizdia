using UnityEngine;
using UnityEngine.SceneManagement;

public enum TipoEscena { Piso, Persecucion, Bienvenida, Cuarto, Galeria, Menu, Pantallas }

// Datos que se conservan al cambiar de escena durante el mismo día: la hora,
// por dónde se llega al piso, la persecución pendiente y el evento del día.
// Lo que se recuerda entre días está en Memoria.
// También tiene los nombres de las escenas y los métodos para cambiar de escena.
public static class Partida
{
    // Una escena por piso, en orden: Planta Baja y Pisos 1 a 4.
    public static readonly string[] EscenasPiso =
    {
        "0_PlantaBaja", "1_Piso1_Derecho", "2_Piso2_Periodismo", "3_Piso3_Medicina", "4_Piso4_Sistemas"
    };
    public const string EscenaPersecuciones = "5_Persecuciones";
    public const string EscenaBienvenida = "6_Bienvenida";
    public const string EscenaCuarto = "7_CuartoSecreto";
    public const string EscenaCinematicas = "8_Cinematicas";   // galería para ver las cinemáticas
    public const string EscenaRecuerdos = "9_Recuerdos";   // galería para ver los recuerdos
    public const string EscenaMenu = "00_Menu";   // pantalla de inicio
    public const string EscenaPantallas = "10_Pantallas";   // galería con todas las pantallas del juego

    // Lista de todas las escenas (la usa el editor para agregarlas a Build Settings).
    public static string[] TodasLasEscenas
    {
        get
        {
            string[] t = new string[EscenasPiso.Length + 7];
            EscenasPiso.CopyTo(t, 0);
            t[EscenasPiso.Length] = EscenaPersecuciones;
            t[EscenasPiso.Length + 1] = EscenaBienvenida;
            t[EscenasPiso.Length + 2] = EscenaCuarto;
            t[EscenasPiso.Length + 3] = EscenaCinematicas;
            t[EscenasPiso.Length + 4] = EscenaRecuerdos;
            t[EscenasPiso.Length + 5] = EscenaMenu;
            t[EscenasPiso.Length + 6] = EscenaPantallas;
            return t;
        }
    }

    public static float Hora = -1f;   // -1 significa que el día recién empieza
    public static string Llegada = "inicio";   // por dónde entra: inicio, escaleras, ascensor, escape, cuarto o guardado
    public static Vector2 PosGuardada;   // posición guardada (cuando Llegada = "guardado")
    public static int PisoPersecucion = 1;       // piso de la persecución pendiente
    public static bool PepinoAturdido;   // true si la protagonista acaba de escapar: el Pepino tarda más en volver

    // Evento al azar del día (uno por día, desde el día 2):
    // "apagon" deja un piso sin luz, "simulacro" obliga a bajar a la Planta Baja,
    // "ascensor" deja el ascensor sin funcionar y "" es un día normal.
    public static string Evento = "";
    public static int PisoApagon = 1;
    public static float HoraSimulacro = 11f;
    public static int SimulacroEstado;   // 0 esperando, 1 sonando, 2 ya evacuó
    public static float SimulacroLimite;   // hora del juego en que termina el simulacro
    public static bool VistaHoy;   // el Pepino la vio hoy (para el logro "Fantasma")

    // Cuarto secreto
    public static bool IntroPendiente;   // al cargar la Planta Baja, mostrar la cinemática de inicio
    public static int NocheCuarto = 1;
    public static bool CuartoDesdeMenu;   // se entró desde el menú; al salir se vuelve al menú
    public static int ResultadoCuarto;   // 0 sin resultado, 1 ganó, 2 perdió (se muestra al volver a la Planta Baja)

    // true cuando todavía no empezó el día.
    public static bool DiaNuevo { get { return Hora < 0f; } }

    // Al iniciar el juego se prepara un día nuevo.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void AlIniciar() { NuevoDia(); }

    public static int Lanzables;   // botellas que lleva la protagonista para distraer al Pepino
    public static float Bateria = 100f;   // batería del celular (el flash la gasta)

    // Reinicia los datos del día y sortea el evento.
    public static void NuevoDia()
    {
        Hora = -1f;
        Lanzables = 0;
        Bateria = 100f;
        Celular.NuevoDia();
        Llegada = "inicio";
        PisoPersecucion = 1;
        PepinoAturdido = false;
        SimulacroEstado = 0;
        VistaHoy = false;
        Evento = "";
        if (Memoria.Dia >= 2)
        {
            int e = Random.Range(0, 5);   // 0 y 4 son días normales
            if (e == 1) { Evento = "apagon"; PisoApagon = Random.Range(1, EscenasPiso.Length); }
            else if (e == 2) { Evento = "simulacro"; HoraSimulacro = Random.Range(10f, 15.5f); }
            else if (e == 3) Evento = "ascensor";
        }
    }

    // Texto que describe el evento del día.
    public static string TextoEvento()
    {
        if (Evento == "apagon") return "Hoy hay un CORTE DE LUZ en el " + Mapa.NombresPiso[PisoApagon] + ".";
        if (Evento == "simulacro") return "Hoy hay SIMULACRO DE EVACUACIÓN. Cuando suene la alarma, baja a la Planta Baja.";
        if (Evento == "ascensor") return "Hoy el ASCENSOR está en mantenimiento.";
        return "";
    }

    // Revisa si una escena está agregada en Build Settings.
    public static bool PuedeCargar(string escena) { return Application.CanStreamedLevelBeLoaded(escena); }

    // Carga una escena. Si no está en Build Settings, muestra un aviso en vez de fallar.
    public static void Cargar(string escena)
    {
        if (!PuedeCargar(escena))
        {
            Debug.LogError("[Feliz Primer Día] No encuentro la escena \"" + escena + "\". " +
                           "Usa el menú Feliz Primer Día ▸ Construir escenas (las agrega a Build Settings).");
            if (Juego.I != null && Juego.I.ui != null)
                Juego.I.ui.Toast("Falta la escena " + escena + ". Usa el menú Feliz Primer Día ▸ Construir escenas.", 6f);
            return;
        }
        Horno.Olvidar();
        SceneManager.LoadScene(escena);
    }

    // Guarda la hora actual y carga otro piso.
    public static void IrAPiso(int piso, string llegada)
    {
        if (Juego.I != null) Hora = Juego.I.Hora;
        Llegada = llegada;
        Cargar(EscenasPiso[Mathf.Clamp(piso, 0, EscenasPiso.Length - 1)]);
    }

    // Guarda la hora y carga la escena de la persecución de lado.
    public static void IrAPersecucion(int piso)
    {
        if (Juego.I != null) Hora = Juego.I.Hora;
        PisoPersecucion = piso;
        Cargar(EscenaPersecuciones);
    }

    // Carga el cuarto secreto, desde el juego o desde el menú.
    public static void IrACuarto(int noche, bool desdeMenu)
    {
        if (Juego.I != null && !desdeMenu) Hora = Juego.I.Hora;
        NocheCuarto = noche;
        CuartoDesdeMenu = desdeMenu;
        ResultadoCuarto = 0;
        Cargar(EscenaCuarto);
    }

    // Guarda la hora y carga la fiesta de Bienvenida.
    public static void IrABienvenida()
    {
        if (Juego.I != null) Hora = Juego.I.Hora;
        Cargar(EscenaBienvenida);
    }

    // Vuelve a la pantalla de inicio (o a la Planta Baja si no existe la escena del menú).
    public static void IrAlMenu()
    {
        NuevoDia();
        Cargar(PuedeCargar(EscenaMenu) ? EscenaMenu : EscenasPiso[0]);
    }

    // true cuando hay que mostrar el menú: partida nueva que todavía no empezó.
    public static bool EnMenu { get { return Memoria.Dia == 1 && !Dificultad.Elegida; } }

    // Empieza el día otra vez desde la Planta Baja.
    public static void ReiniciarDia()
    {
        NuevoDia();
        Cargar(EscenasPiso[0]);
    }
}
