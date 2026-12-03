using UnityEngine;

// Identificador de un objeto guardado en la escena. El código lo usa para encontrar
// ese objeto y reutilizarlo en vez de crear uno nuevo. Si se cambia el id, el juego
// crea un objeto duplicado.
[DisallowMultipleComponent]
public class IdHorneado : MonoBehaviour
{
    public string id;
}
