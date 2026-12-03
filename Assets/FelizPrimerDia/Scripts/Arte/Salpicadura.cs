using UnityEngine;

// =====================================================================
//  MANCHAS DE SANGRE DIBUJADAS (Resources/Sangre/Sangre_01..12)
//   1 salpicón chico   2 salpicón grande   3 gotas grandes   4 gotitas
//   5 charco chico     6 charco mediano    7 charco grande   8 rastro
//   9 salpicón diagonal 10 chorreados     11 mano           12 mancha en la pared
//  Si falta el PNG se usa la mancha dibujada por código (Arte.Sangre).
// =====================================================================
public static class Salpicadura
{
    public const int Chico = 1, Grande = 2, Gotas = 3, Gotitas = 4, CharcoChico = 5, Charco = 6,
                     CharcoGrande = 7, Rastro = 8, Diagonal = 9, Chorreados = 10, Mano = 11, Embarrada = 12;

    public static Sprite Sprite(int n, float ancho)
    {
        Sprite s = ArtePng.PorAncho("Sangre/Sangre_" + n.ToString("00"), ancho, new Vector2(0.5f, 0.5f));
        return s ?? Arte.Sangre(n % 4);
    }

    // Pone una mancha de "ancho" unidades. Chorreados y manos cuelgan desde arriba (pivote arriba).
    public static SpriteRenderer Poner(Transform padre, int n, Vector2 pos, float ancho, int orden, float alfa = 1f, bool espejo = false, float giro = 0f)
    {
        SpriteRenderer sr = Util.Plano("Sangre " + n, padre, Sprite(n, ancho), pos, orden);
        if (sr == null) return null;
        sr.color = new Color(1f, 1f, 1f, alfa);
        sr.flipX = espejo;
        if (giro != 0f) sr.transform.rotation = Quaternion.Euler(0f, 0f, giro);
        return sr;
    }

    // Alto en el mundo que tiene la mancha n si mide "ancho" de ancho
    public static float Alto(int n, float ancho)
    {
        Texture2D t = ArtePng.Textura("Sangre/Sangre_" + n.ToString("00"));
        return t == null ? ancho * 0.75f : ancho * t.height / t.width;
    }
}
