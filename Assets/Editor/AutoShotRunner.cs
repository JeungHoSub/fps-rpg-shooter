using UnityEditor;
using UnityEngine;

namespace Hunt.EditorTools
{
    /// <summary>
    /// 자동 스크린샷 실행기.
    ///  - 메뉴 Hunt → 자동 스크린샷 찍기 (역병의 마을 / 괴이의 산)
    ///  - 명령줄: Unity.exe -projectPath "..." -executeMethod Hunt.EditorTools.AutoShotRunner.Run [-autoshot-stage 1]
    ///    → 에디터가 열리고 Play → 사진을 찍고 → 에디터를 닫는다. 사진은 프로젝트 폴더 Screenshots/.
    /// </summary>
    [InitializeOnLoad]
    public static class AutoShotRunner
    {
        static AutoShotRunner()
        {
            EditorApplication.playModeStateChanged += s =>
            {
                if (s == PlayModeStateChange.EnteredEditMode && EditorPrefs.GetInt("hunt.autoshot.exit", 0) > 0)
                {
                    EditorPrefs.SetInt("hunt.autoshot.exit", 0);
                    EditorApplication.Exit(0);
                }
            };
        }

        [MenuItem("Hunt/자동 스크린샷 찍기 (역병의 마을)", priority = 40)]
        static void MenuStage1() => Begin(0, false);

        [MenuItem("Hunt/자동 스크린샷 찍기 (괴이의 산)", priority = 41)]
        static void MenuStage2() => Begin(1, false);

        /// <summary>명령줄용: 찍고 나면 에디터를 닫는다.</summary>
        public static void Run()
        {
            int stage = 0;
            var args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == "-autoshot-stage") int.TryParse(args[i + 1], out stage);
            Begin(stage, true);
        }

        static void Begin(int stage, bool exitAfter)
        {
            EditorPrefs.SetInt("hunt.autoshot", 1);
            EditorPrefs.SetInt("hunt.autoshot.stage", stage);
            EditorPrefs.SetInt("hunt.autoshot.exit", exitAfter ? 1 : 0);
            Debug.Log("[AutoShot] 시작 — 사진은 " + System.IO.Path.GetFullPath("Screenshots"));
            EditorApplication.isPlaying = true;
        }
    }
}
