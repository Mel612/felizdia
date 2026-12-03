using System;
using System.Collections.Generic;
using UnityEngine;

// Todo lo que se puede usar con E: personas, carteles, casilleros, escaleras y objetos.
// Cada uno tiene un texto, un radio de alcance y la acción que ejecuta.
public class Interactuable : MonoBehaviour
{
    // Lista de todos los interactuables activos (se agregan y se quitan solos).
    public static readonly List<Interactuable> Todos = new List<Interactuable>();

    public string accion = "Interactuar";
    public float radio = 1.3f;
    public Func<bool> disponible;   // si devuelve false, no se puede usar ni se muestra
    public Func<string> textoDinamico;   // texto que cambia según la situación (por ejemplo, "Esconderte" o "Salir")
    public Action alInteractuar;

    public bool Disponible { get { return isActiveAndEnabled && (disponible == null || disponible()); } }
    public string Texto { get { return textoDinamico != null ? textoDinamico() : accion; } }

    void OnEnable() { if (!Todos.Contains(this)) Todos.Add(this); }
    void OnDisable() { Todos.Remove(this); }

    public static event Action<Interactuable> AlUsarCualquiera;   // aviso que escucha el tutorial cuando se usa cualquier cosa
    public void Usar() { if (AlUsarCualquiera != null) AlUsarCualquiera(this); if (alInteractuar != null) alInteractuar(); }

    // Crea un interactuable en una posición, con su texto, su acción y su radio.
    public static Interactuable Crear(Transform padre, Vector2 pos, string accion, Action alInteractuar, float radio)
    {
        GameObject go = new GameObject("Interactuable: " + accion);
        go.transform.SetParent(padre, false);
        go.transform.position = pos;
        Interactuable i = go.AddComponent<Interactuable>();
        i.accion = accion;
        i.alInteractuar = alInteractuar;
        i.radio = radio;
        return i;
    }

    public static Interactuable Crear(Transform padre, Vector2 pos, string accion, Action alInteractuar)
    {
        return Crear(padre, pos, accion, alInteractuar, 1.3f);
    }

    // Devuelve el interactuable disponible más cercano que esté dentro de su radio, o null.
    public static Interactuable MasCercano(Vector2 pos)
    {
        Interactuable mejor = null;
        float mejorD = float.MaxValue;
        for (int i = 0; i < Todos.Count; i++)
        {
            Interactuable it = Todos[i];
            if (it == null || !it.Disponible) continue;
            float d = Vector2.Distance(pos, it.transform.position);
            if (d <= it.radio && d < mejorD) { mejor = it; mejorD = d; }
        }
        return mejor;
    }
}
