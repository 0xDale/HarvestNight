using UnityEditor;

// Работает только в редакторе: каждую картинку из _Project сразу настраивает под пиксель-арт,
// чтобы не кликать настройки вручную у сотни файлов.
public class PixelArtImporter : AssetPostprocessor
{
    private void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith("Assets/_Project/")) { return; }

        TextureImporter importer = (TextureImporter)assetImporter;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.filterMode = UnityEngine.FilterMode.Point;               // без размытия
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;

        // Эффекты нарисованы крупнее, поэтому у них 64 пикселя на клетку, у остального 32.
        importer.spritePixelsPerUnit = assetPath.Contains("/FX/") ? 64 : 32;

        TextureImporterSettings settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteMeshType = UnityEngine.SpriteMeshType.FullRect;
        importer.SetTextureSettings(settings);
    }
}
