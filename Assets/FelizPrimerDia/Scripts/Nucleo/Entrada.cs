using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
#endif

// Lectura de teclas del juego. Funciona con el Input System nuevo de Unity 6
// y también con el Input Manager antiguo, según cuál esté activo en el proyecto.
public enum Tecla
{
    Arriba, Abajo, Izquierda, Derecha,
    Interactuar,   // E
    Accion,        // Espacio
    Cuaderno,      // Tab
    Confirmar,     // Enter
    Correr,        // Shift
    N1, N2, N3, N4, N5, N6,
    Reiniciar,     // R
    Silencio,   // M (silenciar el sonido)
    Saltar,   // Esc (saltar cinemáticas y volver)
    Pausa,   // P (pausa)
    Mapa,   // Q (mapa)
    Lanzar,   // F (lanzar una botella para distraer al Pepino)
    Celular,   // C (celular)
    Flash,   // X (flash del celular)
    Inventario     // I (inventario)
}

public static class Entrada
{
    // Presionada: la tecla está apretada. Bajada: se apretó justo en este cuadro.
    // Ambas revisan el teclado y los botones táctiles del celular.
    public static bool Presionada(Tecla t) { return Revisar(t, false) || Tactil.Revisar(t, false); }
    public static bool Bajada(Tecla t) { return Revisar(t, true) || Tactil.Revisar(t, true); }

    // Dirección de movimiento a partir de WASD, flechas o joystick.
    // En diagonal se normaliza para no ir más rápido.
    public static Vector2 Movimiento()
    {
        float x = 0f, y = 0f;
        if (Presionada(Tecla.Derecha)) x += 1f;
        if (Presionada(Tecla.Izquierda)) x -= 1f;
        if (Presionada(Tecla.Arriba)) y += 1f;
        if (Presionada(Tecla.Abajo)) y -= 1f;
        Vector2 v = new Vector2(x, y);
        if (Tactil.Joystick.sqrMagnitude > 0.04f) v = Tactil.Joystick;   // el joystick da un movimiento gradual
        return v.sqrMagnitude > 1f ? v.normalized : v;
    }

    // Devuelve 1 a 6 si se presionó una tecla numérica en este cuadro, o 0 si no.
    public static int NumeroBajado()
    {
        if (Bajada(Tecla.N1)) return 1;
        if (Bajada(Tecla.N2)) return 2;
        if (Bajada(Tecla.N3)) return 3;
        if (Bajada(Tecla.N4)) return 4;
        if (Bajada(Tecla.N5)) return 5;
        if (Bajada(Tecla.N6)) return 6;
        return 0;
    }

    // Devuelve la flecha (o WASD) presionada en este cuadro, o -1 si no hubo ninguna.
    public static int DireccionBajada()
    {
        if (Bajada(Tecla.Arriba)) return (int)Tecla.Arriba;
        if (Bajada(Tecla.Abajo)) return (int)Tecla.Abajo;
        if (Bajada(Tecla.Izquierda)) return (int)Tecla.Izquierda;
        if (Bajada(Tecla.Derecha)) return (int)Tecla.Derecha;
        return -1;
    }

    // Teclas para avanzar en diálogos y pantallas: E, Espacio o Enter.
    public static bool Avanzar()
    {
        return Bajada(Tecla.Interactuar) || Bajada(Tecla.Accion) || Bajada(Tecla.Confirmar);
    }

// Versión con el Input System nuevo.
#if ENABLE_INPUT_SYSTEM
    static bool B(KeyControl c, bool bajada)
    {
        if (c == null) return false;
        return bajada ? c.wasPressedThisFrame : c.isPressed;
    }

    static bool Revisar(Tecla t, bool bajada)
    {
        Keyboard k = Keyboard.current;
        if (k == null) return false;
        switch (t)
        {
            case Tecla.Arriba: return B(k.wKey, bajada) || B(k.upArrowKey, bajada);
            case Tecla.Abajo: return B(k.sKey, bajada) || B(k.downArrowKey, bajada);
            case Tecla.Izquierda: return B(k.aKey, bajada) || B(k.leftArrowKey, bajada);
            case Tecla.Derecha: return B(k.dKey, bajada) || B(k.rightArrowKey, bajada);
            case Tecla.Interactuar: return B(k.eKey, bajada);
            case Tecla.Accion: return B(k.spaceKey, bajada);
            case Tecla.Cuaderno: return B(k.tabKey, bajada);
            case Tecla.Confirmar: return B(k.enterKey, bajada) || B(k.numpadEnterKey, bajada);
            case Tecla.Correr: return B(k.leftShiftKey, bajada) || B(k.rightShiftKey, bajada);
            case Tecla.N1: return B(k.digit1Key, bajada) || B(k.numpad1Key, bajada);
            case Tecla.N2: return B(k.digit2Key, bajada) || B(k.numpad2Key, bajada);
            case Tecla.N3: return B(k.digit3Key, bajada) || B(k.numpad3Key, bajada);
            case Tecla.N4: return B(k.digit4Key, bajada) || B(k.numpad4Key, bajada);
            case Tecla.N5: return B(k.digit5Key, bajada) || B(k.numpad5Key, bajada);
            case Tecla.N6: return B(k.digit6Key, bajada) || B(k.numpad6Key, bajada);
            case Tecla.Reiniciar: return B(k.rKey, bajada);
            case Tecla.Silencio: return B(k.mKey, bajada);
            case Tecla.Saltar: return B(k.escapeKey, bajada);
            case Tecla.Pausa: return B(k.pKey, bajada);
            case Tecla.Mapa: return B(k.qKey, bajada);
            case Tecla.Lanzar: return B(k.fKey, bajada);
            case Tecla.Celular: return B(k.cKey, bajada);
            case Tecla.Flash: return B(k.xKey, bajada);
            case Tecla.Inventario: return B(k.iKey, bajada);
        }
        return false;
    }
#else
    // Versión con el Input Manager antiguo.
    static bool K(KeyCode c, bool bajada)
    {
        return bajada ? Input.GetKeyDown(c) : Input.GetKey(c);
    }

    static bool Revisar(Tecla t, bool bajada)
    {
        switch (t)
        {
            case Tecla.Arriba: return K(KeyCode.W, bajada) || K(KeyCode.UpArrow, bajada);
            case Tecla.Abajo: return K(KeyCode.S, bajada) || K(KeyCode.DownArrow, bajada);
            case Tecla.Izquierda: return K(KeyCode.A, bajada) || K(KeyCode.LeftArrow, bajada);
            case Tecla.Derecha: return K(KeyCode.D, bajada) || K(KeyCode.RightArrow, bajada);
            case Tecla.Interactuar: return K(KeyCode.E, bajada);
            case Tecla.Accion: return K(KeyCode.Space, bajada);
            case Tecla.Cuaderno: return K(KeyCode.Tab, bajada);
            case Tecla.Confirmar: return K(KeyCode.Return, bajada) || K(KeyCode.KeypadEnter, bajada);
            case Tecla.Correr: return K(KeyCode.LeftShift, bajada) || K(KeyCode.RightShift, bajada);
            case Tecla.N1: return K(KeyCode.Alpha1, bajada) || K(KeyCode.Keypad1, bajada);
            case Tecla.N2: return K(KeyCode.Alpha2, bajada) || K(KeyCode.Keypad2, bajada);
            case Tecla.N3: return K(KeyCode.Alpha3, bajada) || K(KeyCode.Keypad3, bajada);
            case Tecla.N4: return K(KeyCode.Alpha4, bajada) || K(KeyCode.Keypad4, bajada);
            case Tecla.N5: return K(KeyCode.Alpha5, bajada) || K(KeyCode.Keypad5, bajada);
            case Tecla.N6: return K(KeyCode.Alpha6, bajada) || K(KeyCode.Keypad6, bajada);
            case Tecla.Reiniciar: return K(KeyCode.R, bajada);
            case Tecla.Silencio: return K(KeyCode.M, bajada);
            case Tecla.Saltar: return K(KeyCode.Escape, bajada);
            case Tecla.Pausa: return K(KeyCode.P, bajada);
            case Tecla.Mapa: return K(KeyCode.Q, bajada);
            case Tecla.Lanzar: return K(KeyCode.F, bajada);
            case Tecla.Celular: return K(KeyCode.C, bajada);
            case Tecla.Flash: return K(KeyCode.X, bajada);
            case Tecla.Inventario: return K(KeyCode.I, bajada);
        }
        return false;
    }
#endif

    // Símbolo de flecha para mostrar en pantalla.
    public static string Simbolo(int direccion)
    {
        switch ((Tecla)direccion)
        {
            case Tecla.Arriba: return "↑";
            case Tecla.Abajo: return "↓";
            case Tecla.Izquierda: return "←";
            case Tecla.Derecha: return "→";
        }
        return "?";
    }
}
