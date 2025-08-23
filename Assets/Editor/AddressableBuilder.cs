using UnityEditor;
using UnityEngine;
using System.IO;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;

public class AddressablesFolderBuilder : EditorWindow
{
    private string selectedFolderPath = "Assets";
    private string outputFolderPath = "Assets/AddressableBundles";
    private bool buildWindows = true;
    private bool buildAndroid = false;
    private bool buildIOS = false;

    [MenuItem("Addressables/Build From Selected Folder")]
    public static void ShowWindow()
    {
        GetWindow<AddressablesFolderBuilder>("Build Addressables").Show();
    }

    private void OnGUI()
    {
        GUILayout.Label("Build Addressables From Selected Folder", EditorStyles.boldLabel);

        // Auto detect folder user clicked in Project
        if (Selection.activeObject != null)
        {
            string assetPath = AssetDatabase.GetAssetPath(Selection.activeObject);
            if (AssetDatabase.IsValidFolder(assetPath))
                selectedFolderPath = assetPath;
        }

        GUILayout.Label("Source folder (auto-selected): " + selectedFolderPath, EditorStyles.label);

        // Output folder
        GUILayout.Space(10);
        GUILayout.Label("Output folder for .bundle files:", EditorStyles.label);
        outputFolderPath = EditorGUILayout.TextField(outputFolderPath);

        // Platform selection
        GUILayout.Space(10);
        GUILayout.Label("Target Platforms:", EditorStyles.label);
        buildWindows = EditorGUILayout.Toggle("Windows (StandaloneWindows64)", buildWindows);
        buildAndroid = EditorGUILayout.Toggle("Android", buildAndroid);
        buildIOS = EditorGUILayout.Toggle("iOS", buildIOS);

        GUILayout.Space(20);
        if (GUILayout.Button("Build Addressables"))
        {
            if (!buildWindows && !buildAndroid && !buildIOS)
            {
                Debug.LogError("You must select at least one platform.");
                return;
            }

            if (buildWindows) BuildAddressables(selectedFolderPath, outputFolderPath, BuildTarget.StandaloneWindows64);
            if (buildAndroid) BuildAddressables(selectedFolderPath, outputFolderPath, BuildTarget.Android);
            if (buildIOS) BuildAddressables(selectedFolderPath, outputFolderPath, BuildTarget.iOS);
        }
    }

    private void BuildAddressables(string folderPath, string outputPath, BuildTarget target)
    {
        if (!AssetDatabase.IsValidFolder(folderPath))
        {
            Debug.LogError("Please select a valid folder inside Assets.");
            return;
        }

        AddressableAssetSettings settings = AddressableAssetSettingsDefaultObject.Settings;
        if (settings == null)
        {
            Debug.LogError("No Addressables Settings found. Create one via Window > Asset Management > Addressables > Groups.");
            return;
        }

        // Create group based on folder name + platform
        string groupName = Path.GetFileName(folderPath) + "_" + target.ToString();
        AddressableAssetGroup group = settings.FindGroup(groupName);
        if (group == null)
        {
            group = settings.CreateGroup(groupName, false, false, false, null,
                typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema));
            Debug.Log("Created new Addressables group: " + groupName);
        }

        // Update BuildPath / LoadPath
        var schema = group.GetSchema<BundledAssetGroupSchema>();
        if (schema != null)
        {
            schema.BuildPath.SetVariableByName(settings, "CustomBuildPath");
            schema.LoadPath.SetVariableByName(settings, "CustomLoadPath");

            string platformOut = Path.Combine(outputPath, target.ToString());
            settings.profileSettings.SetValue(settings.activeProfileId, "CustomBuildPath", platformOut);
            settings.profileSettings.SetValue(settings.activeProfileId, "CustomLoadPath", platformOut);

            if (!Directory.Exists(platformOut))
                Directory.CreateDirectory(platformOut);
        }

        // Add assets from folder (only .txt, .json, .xml + mọi file asset hợp lệ khác)
        string[] assetGUIDs = AssetDatabase.FindAssets("", new[] { folderPath });
        foreach (string guid in assetGUIDs)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            if (Directory.Exists(assetPath)) continue;

            // Lọc file cần thiết
            if (assetPath.EndsWith(".txt") || assetPath.EndsWith(".json") || assetPath.EndsWith(".xml") || assetPath.EndsWith(".asset") || assetPath.EndsWith(".prefab") || assetPath.EndsWith(".png") || assetPath.EndsWith(".jpg") || assetPath.EndsWith(".mat"))
            {
                var entry = settings.CreateOrMoveEntry(guid, group);
                entry.SetAddress(Path.GetFileNameWithoutExtension(assetPath));
            }
        }

        // Build for the selected platform
        AddressableAssetSettings.BuildPlayerContent();
        Debug.Log($"✅ Built Addressables for {target}, bundles located at: {outputPath}/{target}");
    }
}
