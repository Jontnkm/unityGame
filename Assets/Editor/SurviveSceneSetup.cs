using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Survive.EditorTools
{
    /// <summary>
    /// 프로젝트 폴더 맨 위에 "Survive_OpenGame.trigger" 파일이 있으면
    /// 유니티가 정지 상태일 때 Game 씬을 만들고(또는 열고) 그림과 데이터를 연결한다.
    /// 재생 중이면 정지될 때까지 기다렸다가 실행한다.
    /// 결과는 프로젝트 폴더 맨 위 "SurviveSetupLog.txt"에 남긴다.
    /// </summary>
    [InitializeOnLoad]
    public static class SurviveSceneSetup
    {
        static string ProjectRoot => Directory.GetParent(Application.dataPath).FullName;
        static string TriggerPath => Path.Combine(ProjectRoot, "Survive_OpenGame.trigger");
        static string LogPath => Path.Combine(ProjectRoot, "SurviveSetupLog.txt");

        static SurviveSceneSetup()
        {
            EditorApplication.delayCall += TryRun;
            EditorApplication.playModeStateChanged += state =>
            {
                if (state == PlayModeStateChange.EnteredEditMode) EditorApplication.delayCall += TryRun;
            };
        }

        static void TryRun()
        {
            if (!File.Exists(TriggerPath)) return;
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                Log("대기: 재생 중이거나 컴파일 중이라 정지된 뒤에 실행해요.");
                return;
            }
            try { File.Delete(TriggerPath); } catch { }

            try
            {
                Chapter1DataBuilder.SetupGameSceneSilently();
                Log("완료: Game 씬을 만들고 열었어요. ▶ 재생을 누르면 타이틀부터 시작해요.");
                Debug.Log("[Survive] Game 씬 준비 완료. ▶ 재생을 눌러보세요.");
            }
            catch (Exception e)
            {
                Log($"오류: {e.GetType().Name}: {e.Message}\n{e.StackTrace}");
                Debug.LogError($"[Survive] Game 씬 준비 중 오류: {e.Message}");
            }
        }

        static void Log(string message)
        {
            File.WriteAllText(LogPath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}  {message}\n");
        }
    }
}
