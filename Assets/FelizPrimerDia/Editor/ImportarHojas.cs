#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

// Configura la importación de los dibujos PNG del juego (carpetas de Resources: Personajes, Arte,
// Objetos, Suelos, Fondos, Retratos y Muertes) como pixel art: sin filtro, sin compresión
// y sin mipmaps, para que no se vean borrosos. Los suelos se repiten; el resto no.
public class ImportarHojas : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        string ruta = assetPath.Replace('\\', '/');
        if (!(ruta.Contains("/FelizPrimerDia/Resources/Personajes/") || ruta.Contains("/FelizPrimerDia/Resources/Arte/") || ruta.Contains("/FelizPrimerDia/Resources/Objetos/") ||
              ruta.Contains("/FelizPrimerDia/Resources/Suelos/") || ruta.Contains("/FelizPrimerDia/Resources/Fondos/") || ruta.Contains("/FelizPrimerDia/Resources/Retratos/") || ruta.Contains("/FelizPrimerDia/Resources/Muertes/") || ruta.Contains("/FelizPrimerDia/Resources/Sangre/") || ruta.Contains("/FelizPrimerDia/Resources/Recuerdos/"))) return;
        TextureImporter ti = (TextureImporter)assetImporter;
        ti.textureType = TextureImporterType.Default;
        ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        ti.npotScale = TextureImporterNPOTScale.None;
        ti.wrapMode = ruta.Contains("/Suelos/") ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
        ti.maxTextureSize = 2048;
    }
}
#endif
