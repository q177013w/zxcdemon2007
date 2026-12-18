using UnityEngine;
using UnityEditor;

class SteppeRecordingImport:AssetPostprocessor {
    void OnPreprocessAudio(){
        if(assetPath!="Assets/Resources/Sound/Jangar.mp3" && assetPath!="Assets/Resources/Sound/Gallop.wav")return;
        if(!assetImporter.importSettingsMissing)return;
        var importer=(AudioImporter)assetImporter;
        var settings=importer.defaultSampleSettings;
        bool music=assetPath.EndsWith(".mp3");
        settings.loadType=music?AudioClipLoadType.Streaming:AudioClipLoadType.DecompressOnLoad;
        settings.compressionFormat=music?AudioCompressionFormat.Vorbis:AudioCompressionFormat.PCM;
        settings.quality=.82f;
        importer.defaultSampleSettings=settings;
    }
}
