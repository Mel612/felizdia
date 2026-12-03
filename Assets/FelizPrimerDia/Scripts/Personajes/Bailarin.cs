using UnityEngine;

// Anima una figura como si bailara: rebota y se da vuelta siguiendo un ritmo.
// Se usa en el público de la fiesta.
public class Bailarin : MonoBehaviour
{
    public float ritmo = 2.2f;   // rebotes por segundo
    // Desfase al azar para que no todos bailen al mismo tiempo.
    public float fase;
    Vector3 escala;
    SpriteRenderer sr;

    void Start()
    {
        escala = transform.localScale;
        sr = GetComponent<SpriteRenderer>();
        if (fase == 0f) fase = Random.Range(0f, 10f);
    }

    // Estira la figura con una onda seno y la voltea cada cierto tiempo.
    void Update()
    {
        float t = Time.time * ritmo * Mathf.PI + fase;
        float rebote = Mathf.Abs(Mathf.Sin(t));
        transform.localScale = new Vector3(escala.x, escala.y * (0.94f + rebote * 0.08f), escala.z);
        if (sr != null) sr.flipX = Mathf.Sin(t * 0.25f) > 0f;
    }
}
