using UnityEngine;

// Marca las figuras de muestra que solo sirven para ver la escena en el editor.
// Al empezar el juego se eliminan, y el código crea los personajes reales.
public class SoloEnEditor : MonoBehaviour
{
    void Awake()
    {
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
