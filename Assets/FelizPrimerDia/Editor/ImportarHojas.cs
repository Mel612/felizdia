#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

// Configura la importación de los dibujos PNG del juego (carpetas de Resources: Personajes, Arte,
// Objetos, Suelos, Fondos, Retratos, Muertes, Sangre y Recuerdos) como pixel art: sin filtro
// y sin mipmaps, para que no se vean borrosos. Los suelos se repiten; el resto no.
//
// Peso del juego: sin compresión cada píxel ocupa 4 bytes y el build pasaba los 200 MB.
// Las imágenes GRANDES (fondos, muertes, recuerdos, arte de escenario) ahora se comprimen
// en alta calidad: el filtro sigue en Point, así que el pixel art se sigue viendo nítido.
// Las chicas (personajes, objetos, retratos, sangre) quedan sin comprimir, exactas.
public class ImportarHojas : AssetPostprocessor
{
    static readonly string[] Carpetas = { "Personajes", "Arte", "Objetos", "Suelos", "Fondos", "Retratos", "Muertes", "Sangre", "Recuerdos" };
    static readonly string[] Comprimir = { "Fondos", "Muertes", "Recuerdos", "Arte" };

    // Al cambiar este número, Unity vuelve a importar todos los PNG con la configuración nueva
    public override uint GetVersion() { return 2; }

    static bool En(string ruta, string[] carpetas)
    {
        foreach (string c in carpetas)
            if (ruta.Contains("/FelizPrimerDia/Resources/" + c + "/")) return true;
        return false;
    }

    void OnPreprocessTexture()
    {
        string ruta = assetPath.Replace('\\', '/');
        if (!En(ruta, Carpetas)) return;
        TextureImporter ti = (TextureImporter)assetImporter;
        ti.textureType = TextureImporterType.Default;
        ti.filterMode = FilterMode.Point;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        ti.npotScale = TextureImporterNPOTScale.None;
        ti.wrapMode = ruta.Contains("/Suelos/") ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
        ti.maxTextureSize = 2048;
        if (En(ruta, Comprimir))
        {
            ti.textureCompression = TextureImporterCompression.CompressedHQ;
            ti.crunchedCompression = false;
        }
        else ti.textureCompression = TextureImporterCompression.Uncompressed;
    }
}
#endif
