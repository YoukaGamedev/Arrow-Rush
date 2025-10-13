// using UnityEngine;
// #if UNITY_EDITOR
// using UnityEditor;
// #endif
// using System;
// using System.IO;

// namespace Logcat.ArrowRush
// {
//     public class ArrowRushAdsSettings : ScriptableObject
//     {
//         private const string _kAdsSettingsResDir = "Assets/LC/Resources";
//         private const string _kAdsSettingsFile = "LCAdsSettings";
//         private const string _kAdsSettingsFileExtension = ".asset";
//         public const string UNITY_DEFINE_NAME = "USE_UNITYADS";

//         public static ArrowRushAdsSettings LoadInstance()
//         {
//             return Resources.Load<ArrowRushAdsSettings>(_kAdsSettingsFile);
//         }

//         public bool useUnityAds = false;
//         public string unityIOSAppId = "5819924";
//         public string unityAndroidAppId = "5819925";

//         public static string GetUnityAppID()
//         {
//             ArrowRushAdsSettings settings = LoadInstance();
//             if (settings == null)
//                 return string.Empty;

//             if (settings.useUnityAds)
//             {
// #if UNITY_ANDROID
//                 return settings.unityAndroidAppId;
// #elif UNITY_IOS
//                 return settings.unityIOSAppId;
// #endif
//             }

//             return string.Empty;
//         }

// #if UNITY_EDITOR
//         [MenuItem("Window/Logcat.team/AdsSettings")]
//         static void CreateSettings()
//         {
//             // Read from resources.
//             var settings = LoadInstance();

//             if (settings == null)
//             {
//                 Directory.CreateDirectory(_kAdsSettingsResDir);
//                 settings = ScriptableObject.CreateInstance<ArrowRushAdsSettings>();
//                 string assetPath = Path.Combine(_kAdsSettingsResDir, _kAdsSettingsFile + _kAdsSettingsFileExtension);
//                 AssetDatabase.CreateAsset(settings, assetPath);
//                 AssetDatabase.SaveAssets();

//                 if (settings.useUnityAds)
//                     ArrowRushAdsSettingsEditor.AddCompileDefine(UNITY_DEFINE_NAME, ArrowRushAdsSettingsEditor._buildingGroups);
//                 else
//                     ArrowRushAdsSettingsEditor.RemoveCompileDefine(UNITY_DEFINE_NAME, ArrowRushAdsSettingsEditor._buildingGroups);
//             }

//             // Print the path of the created asset
//             Selection.activeObject = settings;
//         }
// #endif
//     }

//     #region EditorHandler
// #if UNITY_EDITOR
//     [CustomEditor(typeof(ArrowRushAdsSettings))]
//     public class ArrowRushAdsSettingsEditor : Editor
//     {
//         private void OnEnable()
//         {
//             ArrowRushAdsSettings settings = (ArrowRushAdsSettings)target;

//             if (settings.useUnityAds)
//                 ArrowRushAdsSettingsEditor.AddCompileDefine(ArrowRushAdsSettings.UNITY_DEFINE_NAME, ArrowRushAdsSettingsEditor._buildingGroups);
//             else
//                 ArrowRushAdsSettingsEditor.RemoveCompileDefine(ArrowRushAdsSettings.UNITY_DEFINE_NAME, ArrowRushAdsSettingsEditor._buildingGroups);
//         }

//         public override void OnInspectorGUI()
//         {
//             ArrowRushAdsSettings settings = (ArrowRushAdsSettings)target;
//             bool useUnityAds = settings.useUnityAds;
//             EditorGUI.BeginChangeCheck();
//             //base.OnInspectorGUI();

//             GUILayout.Label("");
//             GUILayout.Label("Ads Settings");
//             GUILayout.Label("------------------------------------------------------");
//             settings.useUnityAds = EditorGUILayout.Toggle("Enable Unity Ads : ", settings.useUnityAds);
//             if (settings.useUnityAds)
//             {
//                 settings.unityIOSAppId = EditorGUILayout.TextField("Unity App ID iOS : ", settings.unityIOSAppId);
//                 settings.unityAndroidAppId = EditorGUILayout.TextField("Unity App ID Android : ", settings.unityAndroidAppId);
//             }
//             //EditorGUILayout.EndHorizontal();
//             GUILayout.Label("------------------------------------------------------");

//             if (EditorGUI.EndChangeCheck())
//             {
//                 if (useUnityAds != settings.useUnityAds)
//                 {
//                     if (settings.useUnityAds)
//                         ArrowRushAdsSettingsEditor.AddCompileDefine(ArrowRushAdsSettings.UNITY_DEFINE_NAME, ArrowRushAdsSettingsEditor._buildingGroups);
//                     else
//                         ArrowRushAdsSettingsEditor.RemoveCompileDefine(ArrowRushAdsSettings.UNITY_DEFINE_NAME, ArrowRushAdsSettingsEditor._buildingGroups);
//                 }

//                 UnityEditor.EditorUtility.SetDirty(settings);
//             }
//         }

//         public readonly static BuildTargetGroup[] _buildingGroups = new BuildTargetGroup[] { BuildTargetGroup.Android, BuildTargetGroup.iOS, BuildTargetGroup.Standalone };

//         public static void AddCompileDefine(string newDefineCompileConstant, BuildTargetGroup[] targetGroups = null)
//         {
//             if (targetGroups == null)
//                 targetGroups = (BuildTargetGroup[])Enum.GetValues(typeof(BuildTargetGroup));

//             foreach (BuildTargetGroup grp in targetGroups)
//             {
//                 if (grp == BuildTargetGroup.Unknown)        //the unknown group does not have any constants location
//                     continue;

//                 string defines = PlayerSettings.GetScriptingDefineSymbolsForGroup(grp);
//                 if (!defines.Contains(newDefineCompileConstant))
//                 {
//                     if (defines.Length > 0)         //if the list is empty, we don't need to append a semicolon first
//                         defines += ";";

//                     defines += newDefineCompileConstant;
//                     PlayerSettings.SetScriptingDefineSymbolsForGroup(grp, defines);
//                 }
//             }
//         }

//         public static void RemoveCompileDefine(string defineCompileConstant, BuildTargetGroup[] targetGroups = null)
//         {
//             if (targetGroups == null)
//                 targetGroups = (BuildTargetGroup[])Enum.GetValues(typeof(BuildTargetGroup));

//             foreach (BuildTargetGroup grp in targetGroups)
//             {
//                 string defines = PlayerSettings.GetScriptingDefineSymbolsForGroup(grp);
//                 int index = defines.IndexOf(defineCompileConstant);
//                 if (index < 0)
//                     continue;           //this target does not contain the define
//                 else if (index > 0)
//                     index -= 1;         //include the semicolon before the define
//                                         //else we will remove the semicolon after the define

//                 //Remove the word and it's semicolon, or just the word (if listed last in defines)
//                 int lengthToRemove = Math.Min(defineCompileConstant.Length + 1, defines.Length - index);

//                 //remove the constant and it's associated semicolon (if necessary)
//                 defines = defines.Remove(index, lengthToRemove);

//                 PlayerSettings.SetScriptingDefineSymbolsForGroup(grp, defines);
//             }
//         }
//     }
// #endif
//     #endregion EditorHandler
// }