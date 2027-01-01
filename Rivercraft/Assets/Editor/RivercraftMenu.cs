using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class RivercraftMenu
{
    const string ScenePath = "Assets/Scenes/Mapocho.unity";

    [MenuItem("Rivercraft/Crear escena")]
    public static void CreateScene()
    {
        if (!File.Exists(ScenePath))
        {
            Directory.CreateDirectory("Assets/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, ScenePath);
        }
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        EditorSceneManager.OpenScene(ScenePath);
    }

    [MenuItem("Rivercraft/Compilar para Windows")]
    public static void BuildWindows()
    {
        CreateScene();
        PlayerSettings.productName = "Rivercraft";
        BuildReport report = BuildPipeline.BuildPlayer(new[] { ScenePath }, "Build/Windows/Rivercraft.exe",
            BuildTarget.StandaloneWindows64, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.Exception("La compilación falló: " + report.summary.totalErrors + " errores");
        Debug.Log("Rivercraft compilado en Build/Windows");
    }
}
