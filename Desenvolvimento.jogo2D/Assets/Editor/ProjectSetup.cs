#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Preparacao automatica do projeto na primeira abertura:
/// cria a cena, coloca em Build Settings e ajusta nome/resolucao do jogo.
/// </summary>
[InitializeOnLoad]
public static class ProjectSetup
{
    const string ScenePath = "Assets/Scenes/Game.unity";

    static ProjectSetup()
    {
        EditorApplication.delayCall += Prepare;
    }

    static void Prepare()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (File.Exists(ScenePath))
        {
            EnsureBuildSettings();
            return;
        }

        CreateScene();
    }

    [MenuItem("Jogo/Criar cena do jogo")]
    public static void CreateScene()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        EditorSceneManager.SaveScene(scene, ScenePath);

        PlayerSettings.productName = "Salto do Boto";
        PlayerSettings.companyName = "Game Development";
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.resizableWindow = true;

        EnsureBuildSettings();
        AssetDatabase.Refresh();

        Debug.Log("[Jogo] Cena criada em " + ScenePath + ". Aperte Play para jogar.");
    }

    [MenuItem("Jogo/Abrir cena do jogo")]
    public static void OpenScene()
    {
        if (!File.Exists(ScenePath))
        {
            CreateScene();
            return;
        }
        EditorSceneManager.OpenScene(ScenePath);
    }

    static void EnsureBuildSettings()
    {
        var scenes = EditorBuildSettings.scenes;
        for (int i = 0; i < scenes.Length; i++)
        {
            if (scenes[i].path == ScenePath) return;
        }

        var list = new System.Collections.Generic.List<EditorBuildSettingsScene>(scenes);
        list.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
        EditorBuildSettings.scenes = list.ToArray();
    }
}
#endif
