// =====================================================================
//  NOMBRES DE LOS CONTROLES (PC o celular)
//  En la PC los textos hablan de teclas (ESPACIO, Tab, Shift...).
//  En el celular hablan de los botones que se ven en pantalla
//  (ACCIÓN, CORRER, ESC, el joystick y el menú desplegable).
//  Así un mismo mensaje no confunde en ninguno de los dos.
// =====================================================================
public static class Teclas
{
    public static bool Movil { get { return ControlesTactiles.Activos; } }

    // Devuelve el texto de la PC o el del celular
    public static string M(string pc, string movil) { return Movil ? movil : pc; }

    // ESPACIO en la PC = botón ACCIÓN en el celular (RCP, contener la respiración...)
    public static string Accion { get { return M("ESPACIO", "el botón ACCIÓN"); } }
    public static string AccionCorta { get { return M("ESPACIO", "ACCIÓN"); } }

    // Flechas en la PC = joystick en el celular
    public static string Mover { get { return M("las flechas", "el joystick"); } }

    // Elegir opciones de una lista
    public static string Opciones(int cuantas)
    {
        return M("flechas y E, o las teclas 1-" + cuantas, "el joystick y el botón E");
    }

    public static string Correr { get { return M("Shift", "el botón CORRER"); } }
    public static string Cuaderno { get { return M("Tab", "MENÚ ▸ CUADERNO"); } }
    public static string Atras { get { return M("Esc", "ESC"); } }

    // Para cerrar una pantalla: en la PC su tecla (o Esc); en el celular, el botón ESC
    public static string Cerrar(string teclaPc) { return M(teclaPc + " / Esc", "ESC"); }
}
