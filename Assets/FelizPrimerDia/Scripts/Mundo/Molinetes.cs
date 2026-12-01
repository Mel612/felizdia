using UnityEngine;

// =====================================================================
//  MOLINETES DEL INGRESO
//  Sin la credencial de estudiante (te la da la Recepcionista) no giran:
//  una barra invisible tapa el paso del Ingreso al pasillo. Con la
//  credencial se abren y suenan al pasar. La credencial es del día
//  (Memoria.Obtener), así que en cada vuelta del bucle hay que pedirla.
// =====================================================================
public class Molinetes : MonoBehaviour
{
    public const string Credencial = "credencial";

    Juego j;
    Sala sala;
    BoxCollider2D barra;
    bool listo, libre;          // libre: llegaste por otro lado (escaleras), no te encierra
    float aviso;
    int lado;                    // -1 del lado del Ingreso, 1 del lado del pasillo

    public static bool Abiertos { get { return Memoria.Tiene(Credencial); } }

    public static Molinetes Crear(Juego j, Transform padre, Sala ingreso)
    {
        Horno.Suspender();
        GameObject go = new GameObject("Molinetes (credencial)");
        go.transform.SetParent(padre, false);
        go.transform.position = ingreso.P(0f, 3.05f);
        Molinetes m = go.AddComponent<Molinetes>();
        m.j = j;
        m.sala = ingreso;
        m.barra = go.AddComponent<BoxCollider2D>();
        m.barra.size = new Vector2(2.8f, 0.35f);

        Interactuable i = Interactuable.Crear(padre, ingreso.P(0f, 2.45f), "Pasar los molinetes", m.Usar, 1.1f);
        i.textoDinamico = delegate { return Abiertos ? "Molinetes (credencial activada)" : "Molinetes (necesitas tu credencial)"; };
        i.disponible = delegate { return !m.Pasa; };
        Horno.Reanudar();
        return m;
    }

    bool Pasa { get { return libre || Abiertos; } }

    void Usar()
    {
        if (Pasa) { Sonido.Efecto("blip", 0.5f, 1.5f); return; }
        Sonido.Efecto("blip", 0.5f, 0.6f);
        j.dialogo.Decir(Protagonista.Nombre, new[]
        {
            "El molinete no gira. La pantallita dice: <color=#ff4d4d>ACERQUE SU CREDENCIAL</color>.",
            "La recepcionista debe tenerla."
        });
    }

    void Update()
    {
        if (j == null || j.jugador == null) return;
        Vector2 pj = j.jugador.Posicion;
        if (!listo)
        {
            listo = true;
            libre = !sala.Contiene(pj);          // empezaste fuera del Ingreso
        }
        barra.enabled = !Pasa;

        float dy = pj.y - transform.position.y;
        bool cerca = Mathf.Abs(pj.x - transform.position.x) < 1.6f;
        int nuevo = dy > 0.15f ? 1 : dy < -0.15f ? -1 : lado;
        if (lado != 0 && nuevo != lado && cerca && Pasa)
        {
            // El molinete gira: bip y clac
            Sonido.Efecto("blip", 0.55f, 1.7f);
            Sonido.Efecto("puerta", 0.35f, 1.9f);
        }
        lado = nuevo;

        aviso -= Time.deltaTime;
        if (!Pasa && cerca && dy < 0f && dy > -1.1f && aviso <= 0f && !j.Bloqueado)
        {
            aviso = 7f;
            j.ui.Toast("Los molinetes no giran sin credencial. Pídela en RECEPCIÓN.", 3.5f);
        }
    }
}
