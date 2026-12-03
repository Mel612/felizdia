// Textos de los controles según el dispositivo.
// En la PC los mensajes nombran teclas (ESPACIO, Tab, Shift); en el celular nombran
// los botones de la pantalla (ACCIÓN, CORRER, ESC, el joystick y el menú).
public static class Teclas
{
    // Es true cuando se juega con los controles táctiles.
    public static bool Movil { get { return ControlesTactiles.Activos; } }

    // Devuelve el texto de la PC o el del celular.
    public static string M(string pc, string movil) { return Movil ? movil : pc; }

    // Acción de los minijuegos: ESPACIO en la PC, botón ACCIÓN en el celular.
    public static string Accion { get { return M("ESPACIO", "el botón ACCIÓN"); } }
    public static string AccionCorta { get { return M("ESPACIO", "ACCIÓN"); } }

    // Movimiento: flechas en la PC, joystick en el celular.
    public static string Mover { get { return M("las flechas", "el joystick"); } }

    // Cómo elegir entre varias opciones.
    public static string Opciones(int cuantas)
    {
        return M("flechas y E, o las teclas 1-" + cuantas, "el joystick y el botón E");
    }

    public static string Correr { get { return M("Shift", "el botón CORRER"); } }
    public static string Cuaderno { get { return M("Tab", "MENÚ ▸ CUADERNO"); } }
    public static string Atras { get { return M("Esc", "ESC"); } }

    // Cómo cerrar una pantalla: con su tecla o Esc en la PC, con el botón ESC en el celular.
    public static string Cerrar(string teclaPc) { return M(teclaPc + " / Esc", "ESC"); }
}
