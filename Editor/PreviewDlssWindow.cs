using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;

namespace GZToon.Preview.Editor
{
    public sealed class PreviewDlssWindow : EditorWindow
    {
        [MenuItem("Tools/GZtoon Preview/Portable DLSS 4.5")]
        static void Open() => GetWindow<PreviewDlssWindow>("Portable DLSS");

        void OnGUI()
        {
            GZToonPortableDlss.Draw(this);
            if (GUILayout.Button("UnityRHI packages and setup"))
                Application.OpenURL("https://github.com/Kuan-Mi/UnityDLSSNR");
        }
    }

#if UNITY_6000_6_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    internal static class GZToonPortableDlss
    {
        static string bundlePath;
        const string PayloadFolder = "Assets/toon/OptionalPackages/PortableDLSS";
        const string PackageFolder = "PortableDLSS";
        const string LanguageKey = "GZToon.PortableDlss.Language";
        const string RestartKey = "GZToon.PortableDlss.NativeRestartRequired";
        const string ToolkitId = "com.portable.dlss-toolkit";
        const string NativeId = "top.kuanmi.unityrhi.native";
        static readonly string[] Languages = { "简体中文", "English" };
        static readonly (string id, Version version)[] Packages =
        {
            (NativeId, new Version(1, 0, 3)),
            ("top.kuanmi.unityrhi", new Version(1, 0, 0)),
            ("top.kuanmi.dlss.urp", new Version(0, 1, 1)),
            (ToolkitId, new Version(1, 1, 1))
        };
        static Request request;
        static EditorWindow owner;
        static string error;
        static bool unpacking;
        static bool embedNative;

        static PackageInfo FindPackage(string id) => PackageInfo.FindForAssetPath("Packages/" + id + "/package.json");
        static bool IsInstalled(string id) => FindPackage(id) != null;
        static bool HasVersion(PackageInfo package, Version required) => package != null &&
            Version.TryParse(package.version.Split('-')[0], out var installed) && installed >= required;

        static bool IsCurrent((string id, Version version) required)
        {
            var package = FindPackage(required.id);
            if (!HasVersion(package, required.version)) return false;

            if (required.id == NativeId) return package.source == PackageSource.Embedded;

            string filePrefix = required.id + "@file:";
            if (!package.packageId.StartsWith(filePrefix, StringComparison.Ordinal)) return true;

            var archive = Path.GetFullPath(Path.Combine(ProjectRoot, "Packages", package.packageId.Substring(filePrefix.Length)));
            var relativePath = Path.GetRelativePath(ProjectRoot, archive);
            var folder = relativePath.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)[0];
            return !new[] { "Assets", "Library", "ProjectSettings", "UserSettings" }.Contains(folder, StringComparer.OrdinalIgnoreCase);
        }
        static string ArchiveName((string id, Version version) package) => $"{package.id}-{package.version}.tgz";
        static string T(string zh, string en) => EditorPrefs.GetInt(LanguageKey, 0) == 1 ? en : zh;
        static string ProjectRoot => Path.GetDirectoryName(Application.dataPath);
        static string InstallFolder => Path.Combine(ProjectRoot, "Packages", PackageFolder);

        internal static void Draw(EditorWindow window)
        {
            using var panel = new EditorGUILayout.VerticalScope(EditorStyles.helpBox);
            EditorGUILayout.LabelField("DLSS 4.5 · URP", EditorStyles.boldLabel);
            int language = EditorPrefs.GetInt(LanguageKey, 0) == 1 ? 1 : 0;
            int selected = EditorGUILayout.Popup(T("插件语言", "Toolkit Language"), language, Languages);
            if (selected != language) EditorPrefs.SetInt(LanguageKey, selected);

            bool installed = Packages.All(IsCurrent);
            bool urp = GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset;
            bool windowsEditor = Application.platform == RuntimePlatform.WindowsEditor;
            if (!windowsEditor)
                EditorGUILayout.HelpBox(T("Portable DLSS 需要 Windows x64 和 Direct3D 12。", "Portable DLSS requires Windows x64 and Direct3D 12."), MessageType.Info);
            if (!urp) EditorGUILayout.HelpBox(T("请先选择 URP 管线。", "Select a URP pipeline first."), MessageType.Warning);
            if (!string.IsNullOrEmpty(error)) EditorGUILayout.HelpBox(error, MessageType.Error);
            if (unpacking || request != null)
            {
                EditorGUILayout.LabelField(unpacking ? T("正在导入资源包…", "Importing the bundle…")
                    : T("正在安装 DLSS 包…", "Installing the DLSS packages…"));
                return;
            }

            using var disabled = new EditorGUI.DisabledScope(!windowsEditor || !urp || EditorApplication.isCompiling ||
                EditorApplication.isPlayingOrWillChangePlaymode);
            if (installed)
            {
                if (SessionState.GetBool(RestartKey, false))
                    EditorGUILayout.HelpBox(T("原生包已嵌入项目。保存场景并重启 Unity，使原生库在 D3D12 设备创建前加载。",
                        "The native package is embedded. Save your scene and restart Unity so it loads before D3D12 device creation."), MessageType.Info);
                if (GUILayout.Button(T("打开 DLSS 面板", "Open DLSS Panel"))) OpenToolkit();
            }
            else
            {
                bool upgrading = IsInstalled(ToolkitId);
                if (GUILayout.Button(upgrading ? T("更新 DLSS 4.5（URP）", "Update DLSS 4.5 (URP)")
                    : T("导入 DLSS 4.5（URP）", "Import DLSS 4.5 (URP)")))
                    Import(window);
            }
        }

        static void OpenToolkit()
        {
            error = null;
            var type = Type.GetType("SuperResolution.Editor.DlssToolkitWindow, Portable.Dlss.Editor");
            if (type == null)
            {
                error = T("DLSS 面板尚未加载，请查看 Unity 编译状态。", "The DLSS panel is unavailable. Check Unity compilation.");
                return;
            }
            type.GetMethod("Open", Type.EmptyTypes)?.Invoke(null, null);
        }

        static bool PayloadIsReady() => Packages.All(package =>
            IsCurrent(package) || File.Exists(Path.Combine(InstallFolder, ArchiveName(package))) ||
            File.Exists(Path.Combine(ProjectRoot, PayloadFolder, ArchiveName(package))));

        static void Import(EditorWindow window)
        {
            error = null;
            owner = window;
            if (PayloadIsReady())
            {
                InstallPackages();
                return;
            }
            string source = EditorUtility.OpenFilePanel(
                T("选择 Portable DLSS 离线包", "Select the Portable DLSS bundle"),
                ProjectRoot, "unitypackage");
            if (string.IsNullOrEmpty(source)) { Finish(null); return; }

            bundlePath = source;
            unpacking = true;
            AssetDatabase.importPackageCompleted += OnImportCompleted;
            AssetDatabase.importPackageFailed += OnImportFailed;
            AssetDatabase.importPackageCancelled += OnImportCancelled;
            try
            {
#if UNITY_6000_6_OR_NEWER
                UnityEditor.AssetPackage.Package.Import(source, false);
#else
                AssetDatabase.ImportPackage(source, false);
#endif
                if (unpacking && PayloadIsReady()) OnImportCompleted(bundlePath);
            }
            catch (Exception exception) { Finish(exception.Message); }
        }

        static bool IsBundle(string name) => string.Equals(Path.GetFileNameWithoutExtension(name),
            Path.GetFileNameWithoutExtension(bundlePath), StringComparison.OrdinalIgnoreCase);

        static void OnImportCompleted(string name)
        {
            if (!IsBundle(name) && !PayloadIsReady()) return;
            StopImportCallbacks();
            if (!PayloadIsReady())
            {
                Finish(T("资源包缺少 DLSS 安装档案。", "The bundle is missing DLSS package archives."));
                return;
            }
            EditorApplication.delayCall += InstallPackages;
        }

        static void OnImportFailed(string name, string message) { if (IsBundle(name)) Finish(message); }
        static void OnImportCancelled(string name) { if (IsBundle(name)) Finish(null); }

        static void StopImportCallbacks()
        {
            unpacking = false;
            AssetDatabase.importPackageCompleted -= OnImportCompleted;
            AssetDatabase.importPackageFailed -= OnImportFailed;
            AssetDatabase.importPackageCancelled -= OnImportCancelled;
        }

        static void InstallPackages()
        {
            if (request != null) return;
            var pending = Packages.Where(package => !IsCurrent(package)).ToArray();
            if (pending.Length == 0) { Finish(null); return; }
            try
            {
                var native = FindPackage(NativeId);
                embedNative = pending.Any(package => package.id == NativeId);
                // An existing current tarball can be embedded without re-resolving dependencies first.
                var toAdd = pending.Where(package => package.id != NativeId ||
                    native?.source != PackageSource.LocalTarball || !HasVersion(native, package.version)).ToArray();
                Directory.CreateDirectory(InstallFolder);
                foreach (var package in toAdd)
                {
                    string archive = ArchiveName(package);
                    string destination = Path.Combine(InstallFolder, archive);
                    if (File.Exists(destination)) continue;

                    string temporaryCopy = destination + ".tmp";
                    try
                    {
                        File.Copy(Path.Combine(ProjectRoot, PayloadFolder, archive), temporaryCopy, true);
                        File.Move(temporaryCopy, destination);
                    }
                    finally
                    {
                        if (File.Exists(temporaryCopy)) File.Delete(temporaryCopy);
                    }
                }

                var add = toAdd.Select(package => "file:" + PackageFolder + "/" + ArchiveName(package)).ToArray();
                request = add.Length == 0 ? Client.Embed(NativeId) : Client.AddAndRemove(add, Array.Empty<string>());
                EditorApplication.update += Poll;
            }
            catch (Exception exception) { Finish(exception.Message); }
        }

        static void Poll()
        {
            if (!request.IsCompleted) return;
            if (request.Status != StatusCode.Success)
            {
                Finish(request.Error?.message ?? T("安装 DLSS 失败。", "DLSS installation failed."));
                return;
            }
            if (request is EmbedRequest embedded)
            {
                if (embedded.Result?.source != PackageSource.Embedded)
                {
                    Finish(T("UnityRHI 原生包未能嵌入。", "UnityRHI Native was not embedded."));
                    return;
                }
                SessionState.SetBool(RestartKey, true);
            }
            else if (embedNative)
            {
                try { request = Client.Embed(NativeId); }
                catch (Exception exception) { Finish(exception.Message); }
                return;
            }
            Finish(null);
        }

        static void Finish(string message)
        {
            StopImportCallbacks();
            EditorApplication.update -= Poll;
            request = null;
            embedNative = false;
            error = message;
            if (owner) owner.Repaint();
            owner = null;
        }
    }
}
