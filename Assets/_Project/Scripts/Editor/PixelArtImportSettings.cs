using UnityEditor;
using UnityEngine;

// Se ejecuta solo cada vez que Unity importa una imagen dentro de Assets/_Project/Art.
// Aplica las reglas del pixel art del proyecto para que nadie tenga que acordarse:
// Filter Mode = Point, Compression = None y el mismo Pixels Per Unit para todos.
// (Un AssetPostprocessor es un script de editor que "intercepta" la importación de assets.)
public class PixelArtImportSettings : AssetPostprocessor
{
    // Tamaño de la casilla en píxeles: 1 casilla = 1 unidad de Unity.
    public const int PixelsPerUnit = 32;
    private const string ArtFolder = "Assets/_Project/Art/";

    private void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(ArtFolder)) return;

        var importer = (TextureImporter)assetImporter;

        // Solo la primera vez: convertirla en sprite. Después respetamos lo que el equipo
        // elija (por ejemplo Sprite Mode = Multiple para cortar una hoja de sprites).
        if (importer.importSettingsMissing)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
        }

        // Siempre: las reglas del pixel art.
        importer.spritePixelsPerUnit = PixelsPerUnit;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
    }
}
