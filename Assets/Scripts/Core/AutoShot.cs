using System.Collections;
using System.IO;
using UnityEngine;

namespace Hunt.Core
{
    /// <summary>
    /// 자동 스크린샷 (AI 셀프 피드백용). 켜는 법:
    ///  - 유니티 메뉴 Hunt → 자동 스크린샷 찍기 (에디터)
    ///  - 실행 인자 -autoshot (빌드)  /  -autoshot-stage 1 이면 괴이의 산
    /// 시작 화면 각 단계와 게임 장면을 찍어 프로젝트 폴더의 Screenshots/ 에 저장하고 끝낸다.
    /// </summary>
    public class AutoShot : MonoBehaviour
    {
        public static string Folder => Path.Combine(Path.GetDirectoryName(Application.dataPath) ?? ".", "Screenshots");

        static bool Requested(out int stage)
        {
            stage = 0;
            bool on = false;
            var args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "-autoshot") on = true;
                if (args[i] == "-autoshot-stage" && i + 1 < args.Length) { on = true; int.TryParse(args[i + 1], out stage); }
            }
#if UNITY_EDITOR
            if (UnityEditor.EditorPrefs.GetInt("hunt.autoshot", 0) > 0)
            {
                on = true;
                stage = UnityEditor.EditorPrefs.GetInt("hunt.autoshot.stage", 0);
                UnityEditor.EditorPrefs.SetInt("hunt.autoshot", 0); // 한 번만
            }
#endif
            return on;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (!Requested(out int stage)) return;
            var go = new GameObject("AutoShot");
            DontDestroyOnLoad(go);
            go.AddComponent<AutoShot>().stage = stage;
        }

        int stage;

        IEnumerator Start()
        {
            Directory.CreateDirectory(Folder);
            string tag = stage == 1 ? "s2_" : "s1_";
            yield return new WaitForSecondsRealtime(4f);
            yield return Shot(tag + "00_title");
            var gm = GameManager.Instance;
            if (gm == null) { Finish(); yield break; }
            if (gm.StartPointsLeft > 0) gm.ApplyStartPreset(Hunt.UI.GameText.Presets[0].alloc);
            Hunt.UI.StartScreen.SelectedStage = stage;
            string[] names = { "01_stats", "02_traits", "03_weapons", "04_deploy" };
            for (int i = 0; i < 4; i++)
            {
                Hunt.UI.StartScreen.ForceStep = i;
                yield return new WaitForSecondsRealtime(1.2f);
                yield return Shot(tag + names[i]);
            }
            Hunt.UI.StartScreen.ForceStep = -1;
            gm.StartGame();
            // 게임 장면: 시작 직후 · 망자가 다가올 무렵 · 조금 더 뒤 (조준·총 모습 포함)
            float[] at = { 4f, 14f, 26f };
            float last = 0f;
            for (int i = 0; i < at.Length; i++)
            {
                yield return new WaitForSecondsRealtime(at[i] - last);
                last = at[i];
                yield return Shot(tag + "1" + i + "_game");
            }
            File.WriteAllText(Path.Combine(Folder, tag + "done.txt"), System.DateTime.Now.ToString("s"));
            Finish();
        }

        IEnumerator Shot(string name)
        {
            yield return new WaitForEndOfFrame();
            string path = Path.Combine(Folder, name + ".png");
            ScreenCapture.CaptureScreenshot(path);
            yield return null;
            yield return null;
            Debug.Log("[AutoShot] " + path);
        }

        void Finish()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
