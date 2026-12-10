using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace RubysGameStudio.MonsterAtelier.Setup
{
    public static class MonsterDemoSetup
    {
        [MenuItem("Tools/Rubys Studio/Configure Demos")]
        public static void Configure()
        {
            const string root="Assets/RubysGameStudio/Monster Atelier/Demo";
            var pipeline=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(root+"/Shared/Rendering/MonsterURP.asset");
            GraphicsSettings.defaultRenderPipeline=pipeline;
            int quality=UnityEngine.QualitySettings.GetQualityLevel();
            for(int i=0;i<UnityEngine.QualitySettings.names.Length;i++) {UnityEngine.QualitySettings.SetQualityLevel(i,false);UnityEngine.QualitySettings.renderPipeline=pipeline;}
            UnityEngine.QualitySettings.SetQualityLevel(quality,false);
            var settings=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
            settings.FindProperty("activeInputHandler").intValue=1;settings.ApplyModifiedPropertiesWithoutUndo();
            string[] scenes={root+"/Shared/Demo Menu.unity",root+"/Monster Atelier/Monster Atelier.unity",root+"/Mini Survivor/Mini Survivor.unity"};
            EditorBuildSettings.scenes=scenes.Select(p=>new EditorBuildSettingsScene(p,true)).ToArray();
            AssetDatabase.SaveAssets();EditorSceneManager.OpenScene(scenes[0]);
            UnityEngine.Debug.Log("Little Monsters demos configured for URP and the new Input System. If Unity requests an editor restart, restart before playing.");
        }
    }
}
