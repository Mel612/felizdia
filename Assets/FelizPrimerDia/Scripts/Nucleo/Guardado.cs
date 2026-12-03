using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Guardado de la partida. En cada piso hay una máquina expendedora (o una máquina de
// escribir) donde se elige uno de los 3 espacios. Se guarda el día, la hora, la posición,
// los recuerdos, los objetos del día, la dificultad y el personaje.
// Desde el menú de inicio se puede continuar o cargar una partida.
// Cada espacio es un archivo JSON en Application.persistentDataPath.
public static class Guardado
{
    public const int Espacios = 3;

    // Todo lo que se escribe en el archivo de guardado.
    [Serializable]
    public class Datos
    {
        public int version = 1;
        public long ticks;   // fecha y hora en ticks, para saber cuál es el más reciente
        public string fecha;
        public int prota;
        public int nivel;
        public bool contrarreloj;
        public float tiempo;
        public int dia, muertes, escapes;
        public List<string> recuerdos = new List<string>();
        public List<string> delDia = new List<string>();
        public float hora;
        public int piso;
        public float x, y;
        public string evento = "";
        public int pisoApagon;
        public float horaSimulacro;
        public int simulacroEstado;
        public float simulacroLimite;
        public bool vistaHoy;
        public int lanzables;
        public float bateria = 100f;
    }

    // Ruta del archivo de cada espacio. El nombre incluye la versión del juego
    // (Project Settings > Player > Version), así que al cambiar la versión las partidas
    // anteriores dejan de aparecer.
    static string Ruta(int espacio)
    {
        string v = Application.version;
        if (string.IsNullOrEmpty(v)) v = "0";
        foreach (char c in Path.GetInvalidFileNameChars()) v = v.Replace(c, '_');
        return Path.Combine(Application.persistentDataPath, "feliz_primer_dia_v" + v + "_" + espacio + ".json");
    }

    // Indica si el espacio tiene una partida guardada.
    public static bool Existe(int espacio)
    {
        try { return File.Exists(Ruta(espacio)); } catch { return false; }
    }

    // Borra las partidas de todos los espacios (al empezar una partida nueva).
    public static int BorrarTodo()
    {
        int n = 0;
        for (int i = 1; i <= Espacios; i++)
        {
            try { if (File.Exists(Ruta(i))) { File.Delete(Ruta(i)); n++; } }
            catch (Exception e) { Debug.LogWarning("[Feliz Primer Día] No se pudo borrar la partida " + i + ": " + e.Message); }
        }
        return n;
    }

    // Indica si hay al menos una partida guardada.
    public static bool HayAlguno
    {
        get { for (int i = 1; i <= Espacios; i++) if (Existe(i)) return true; return false; }
    }

    // Lee el archivo de un espacio. Devuelve null si no existe o está dañado.
    public static Datos Leer(int espacio)
    {
        try
        {
            if (!Existe(espacio)) return null;
            return JsonUtility.FromJson<Datos>(File.ReadAllText(Ruta(espacio)));
        }
        catch (Exception e)
        {
            Debug.LogWarning("[Feliz Primer Día] No se pudo leer la partida " + espacio + ": " + e.Message);
            return null;
        }
    }

    // Espacio con la partida más reciente (0 si no hay ninguna).
    public static int Ultimo()
    {
        int mejor = 0; long t = -1;
        for (int i = 1; i <= Espacios; i++)
        {
            Datos d = Leer(i);
            if (d != null && d.ticks > t) { t = d.ticks; mejor = i; }
        }
        return mejor;
    }

    // Texto corto de una partida para mostrar en la lista de espacios.
    public static string Resumen(Datos d)
    {
        if (d == null) return "<color=#777777>— vacío —</color>";
        string quien = d.prota == (int)Quien.Mateo ? "<color=#4cc9f0>Mateo</color>" : "<color=#c77dff>Valeria</color>";
        int h = Mathf.FloorToInt(d.hora), m = Mathf.FloorToInt((d.hora - h) * 60f);
        int nivel = Mathf.Clamp(d.nivel, 0, Dificultad.Nombres.Length - 1);
        return quien + "  ·  Día " + d.dia + "  ·  " + h.ToString("00") + ":" + m.ToString("00") + "  ·  " +
               Mapa.NombresPiso[Mathf.Clamp(d.piso, 0, Mapa.NombresPiso.Length - 1)] + "  ·  <color=" + Dificultad.Colores[nivel] + ">" +
               Dificultad.Nombres[nivel] + "</color>\n<size=20><color=#888888>      guardado el " + d.fecha + "</color></size>";
    }

    // Copia el estado actual del juego a un archivo JSON.
    public static bool Guardar(int espacio)
    {
        Juego j = Juego.I;
        if (j == null) return false;
        Datos d = new Datos();
        d.ticks = DateTime.Now.Ticks;
        d.fecha = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
        d.prota = (int)Protagonista.Actual;
        d.nivel = (int)Dificultad.Actual;
        d.contrarreloj = Dificultad.Contrarreloj;
        d.tiempo = Dificultad.TiempoTotal;
        d.dia = Memoria.Dia; d.muertes = Memoria.Muertes; d.escapes = Memoria.Escapes;
        d.recuerdos.AddRange(Memoria.Recuerdos);
        d.delDia.AddRange(Memoria.DelDia);
        d.hora = j.Hora;
        d.piso = j.piso;
        Vector2 p = j.jugador != null ? (Vector2)j.jugador.transform.position : Mapa.LlegadaEscaleras(j.piso);
        d.x = p.x; d.y = p.y;
        d.evento = Partida.Evento;
        d.pisoApagon = Partida.PisoApagon;
        d.horaSimulacro = Partida.HoraSimulacro;
        d.simulacroEstado = Partida.SimulacroEstado;
        d.simulacroLimite = Partida.SimulacroLimite;
        d.vistaHoy = Partida.VistaHoy;
        d.lanzables = Partida.Lanzables;
        d.bateria = Partida.Bateria;
        try
        {
            File.WriteAllText(Ruta(espacio), JsonUtility.ToJson(d, true));
            return true;
        }
        catch (Exception e)
        {
            Debug.LogWarning("[Feliz Primer Día] No se pudo guardar: " + e.Message);
            return false;
        }
    }

    // Carga una partida: restaura la memoria, la dificultad y los datos del día,
    // y abre el piso donde se guardó.
    public static bool Cargar(int espacio)
    {
        Datos d = Leer(espacio);
        if (d == null) return false;
        Memoria.Restaurar(d.recuerdos, d.delDia, d.dia, d.muertes, d.escapes);
        Protagonista.Actual = d.prota == (int)Quien.Mateo ? Quien.Mateo : Quien.Valeria;
        Dificultad.Actual = (Nivel)Mathf.Clamp(d.nivel, 0, 3);
        Dificultad.Contrarreloj = d.contrarreloj;
        Dificultad.TiempoTotal = d.tiempo;
        Dificultad.Elegida = true;

        Partida.Hora = Mathf.Max(d.hora, 0f);
        Partida.Evento = d.evento ?? "";
        Partida.PisoApagon = d.pisoApagon;
        Partida.HoraSimulacro = d.horaSimulacro;
        Partida.SimulacroEstado = d.simulacroEstado;
        Partida.SimulacroLimite = d.simulacroLimite;
        Partida.VistaHoy = d.vistaHoy;
        Partida.Lanzables = d.lanzables;
        Partida.Bateria = d.bateria;
        Celular.NuevoDia();
        Partida.PepinoAturdido = false;
        Partida.IntroPendiente = false;
        Partida.CuartoDesdeMenu = false;
        Partida.ResultadoCuarto = 0;
        Partida.PosGuardada = new Vector2(d.x, d.y);
        Partida.Llegada = "guardado";
        Partida.Cargar(Partida.EscenasPiso[Mathf.Clamp(d.piso, 0, Partida.EscenasPiso.Length - 1)]);
        return true;
    }

    // Máquina para guardar: una por piso, contra la pared de arriba del pasillo
    // Posición de respaldo si el mapa no tiene un lugar definido para la máquina.
    public static Vector2 PosVieja(int piso) { return Mapa.Origen(piso) + new Vector2(-10.7f, -2.75f); }
    public static Vector2 PosMaquina(int piso)
    {
        Vector2 v;
        return Mapa.LugarGuardado.TryGetValue(piso, out v) ? v : PosVieja(piso);
    }
    const float AnchoMaquina = 1.5f;

    // Coloca la máquina en el piso (expendedora si existe su dibujo, si no la máquina de escribir)
    // y le agrega la interacción para guardar.
    public static void Montar(Transform t, int piso)
    {
        Horno.Empezar("Guardado");
        try
        {
            Vector2 pos = PosMaquina(piso);
            Sprite exp = ArtePng.PorAncho("Arte/Expendedora", AnchoMaquina, Arte.PivotPies);
            bool expendedora = exp != null && Mapa.LugarGuardado.ContainsKey(piso);
            if (expendedora)
            {
                Util.Objeto("Máquina expendedora (guardar partida)", t, exp, pos, new Vector2(AnchoMaquina * 0.9f, 0.45f));
                // luz de la máquina reflejada en el piso
                SpriteRenderer luz = Util.Plano("Luz de la expendedora", t, Arte.Luz(), pos + new Vector2(0f, -0.55f), -1944);
                luz.color = new Color(1f, 0.55f, 0.5f, 0.22f);
                luz.transform.localScale = new Vector3(1.6f, 0.9f, 1f);
            }
            else Util.Objeto("Máquina de escribir (guardar partida)", t, Arte.MaquinaEscribir(), pos, new Vector2(1.4f, 0.4f));
            if (Horno.Horneando) return;
            Interactuable it = Interactuable.Crear(t, pos + new Vector2(0f, expendedora ? -0.55f : 0.9f),
                expendedora ? "Usar la máquina expendedora (guardar)" : "Usar la máquina de escribir (guardar)", delegate
            {
                Juego j = Juego.I;
                if (j != null && !escribiendo) j.StartCoroutine(Escribir(j));
            }, 1.3f);
            it.disponible = delegate { return !escribiendo; };
        }
        finally { Horno.Terminar(); }
    }

    // Evita abrir dos veces el menú de guardar al mismo tiempo.
    static bool escribiendo;

    // Muestra los espacios, guarda en el elegido y avisa el resultado.
    // El juego queda bloqueado (y el reloj detenido) mientras tanto.
    static IEnumerator Escribir(Juego j)
    {
        escribiendo = true;
        j.Bloquear("guardar");
        try
        {
            string[] ops = new string[Espacios + 1];
            for (int i = 1; i <= Espacios; i++)
            {
                Datos d = Leer(i);
                ops[i - 1] = "Espacio " + i + ":  " + (d == null ? "vacío" : (d.prota == (int)Quien.Mateo ? "Mateo" : "Valeria") + " · Día " + d.dia + " · " + d.fecha);
            }
            ops[Espacios] = "No guardar";
            Resultado<int> r = new Resultado<int>();
            yield return j.dialogo.ElegirCo("Máquina expendedora",
                "La máquina zumba. En la pantallita parpadea: ¿GUARDAR PROGRESO? Le metes una moneda...", ops, r);
            if (r.valor >= Espacios) yield break;
            int espacio = r.valor + 1;
            // sonidos de la moneda, los botones y la lata que cae
            Sonido.Efecto("blip", 0.6f, 1.6f);
            for (int k = 0; k < 3; k++)
            {
                Sonido.Efecto("click", 0.7f, UnityEngine.Random.Range(1.1f, 1.4f));
                yield return new WaitForSeconds(0.12f);
            }
            Sonido.Efecto("golpe", 0.35f, 1.6f);
            if (Guardar(espacio))
            {
                try { PlayerPrefs.SetInt("fpd_ultimo_espacio", espacio); } catch { }
                j.ui.Toast("PARTIDA GUARDADA en el espacio " + espacio + "  ·  Día " + Memoria.Dia + "  ·  " + j.HoraTexto, 4f);
            }
            else j.ui.Toast("No se pudo guardar la partida.", 4f);
        }
        finally
        {
            j.Desbloquear("guardar");
            escribiendo = false;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void AlIniciar() { escribiendo = false; }
}
