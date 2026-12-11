using System; // 프롤로그 컷 추가 반영
using System.Collections.Generic;
using System.IO;
using System.Text;
using Survive.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Survive.EditorTools
{
    /// <summary>
    /// 게임 화면을 플레이하지 않고 PNG로 찍어서 점검하는 도구.
    /// - 메뉴: Survive → 화면 스냅샷 찍기
    /// - 또는 프로젝트 폴더 맨 위에 "Survive_Snapshot.trigger" 파일이 있으면 유니티가 코드를 다시 읽을 때 한 번 실행.
    /// 결과: 프로젝트 폴더 맨 위 "SurviveSnapshots" 폴더 (1080 x 1920 PNG).
    /// 별도의 미리보기 씬에서 찍기 때문에 열려 있는 씬과 저장 데이터는 건드리지 않는다.
    /// (그림 v2: 명암과 외곽선을 넣은 고도화 그림)
    /// </summary>
    [InitializeOnLoad]
    public static class SurviveSnapshot
    {
        static string ProjectRoot => Directory.GetParent(Application.dataPath).FullName;
        static string TriggerPath => Path.Combine(ProjectRoot, "Survive_Snapshot.trigger");
        static string OutDir => Path.Combine(ProjectRoot, "SurviveSnapshots");

        static SurviveSnapshot()
        {
            EditorApplication.delayCall += TryRun;
            // 재생 중에는 연출 코루틴이 돌아 화면이 어긋나므로, 재생을 멈춘 뒤에 찍는다
            EditorApplication.playModeStateChanged += st => { if (st == PlayModeStateChange.EnteredEditMode) EditorApplication.delayCall += TryRun; };
        }

        static void TryRun()
        {
            if (!File.Exists(TriggerPath) || EditorApplication.isPlayingOrWillChangePlaymode) return;
            try { File.Delete(TriggerPath); } catch { }
            Capture();
        }

        static Camera cam;
        static RenderTexture rt;
        static readonly StringBuilder log = new StringBuilder();
        static Dictionary<string, ItemData> items;

        [MenuItem("Survive/화면 스냅샷 찍기")]
        public static void Capture()
        {
            log.Clear();
            log.AppendLine($"Survive 화면 스냅샷  {DateTime.Now:yyyy-MM-dd HH:mm:ss}");

            // 데이터는 코드로 만드는 것이므로 매번 최신 설계로 다시 만든다
            Chapter1DataBuilder.BuildSilently();
            var content = AssetDatabase.LoadAssetAtPath<GameContent>("Assets/Data/GameContent.asset");
            if (content == null)
            {
                log.AppendLine("[오류] GameContent를 만들 수 없음");
                WriteLog();
                return;
            }
            log.AppendLine($"폰트: {(content.regularFont ? content.regularFont.name : "없음")} / 스테이지 {content.stages.Count}개");

            LoadItems();
            Directory.CreateDirectory(OutDir);

            bool prevMemory = Progress.InMemory;
            Progress.InMemory = true;
            Progress.ResetMemory();

            Scene preview = EditorSceneManager.NewPreviewScene();
            GameObject camGo = null, uiGo = null;
            try
            {
                camGo = new GameObject("SnapshotCamera");
                SceneManager.MoveGameObjectToScene(camGo, preview);
                cam = camGo.AddComponent<Camera>();
                cam.scene = preview;
                cam.orthographic = true;
                cam.orthographicSize = 960;
                cam.transform.position = new Vector3(0, 0, -100);
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = Color.black;
                cam.cullingMask = 1 << 5;
                cam.nearClipPlane = 0.1f;
                cam.farClipPlane = 1000f;
                cam.enabled = false;
                rt = new RenderTexture(1080, 1920, 24, RenderTextureFormat.ARGB32);
                cam.targetTexture = rt;

                uiGo = new GameObject("SnapshotUI");
                SceneManager.MoveGameObjectToScene(uiGo, preview);
                var ui = uiGo.AddComponent<GameUI>();
                ui.Init(content, cam);

                Step("01_title", () => ui.ShowTitle());
                Step("02_prologue", () => ui.PlayCutscene(content.prologue, null, 1));
                Step("03_stage_1-1_start", () => ui.StartStage(0));

                // 탐색 오브젝트를 이름으로 찾아 탭 (파기는 물건이 나올 때까지)
                void Tap(string spotId, int finds = 1, string tool = null)
                {
                    var sp = ui.Session.Stage.spots.Find(x => x.id == spotId);
                    if (sp == null) { log.AppendLine($"  [경고] 탐색 장소 없음: {spotId}"); return; }
                    for (int i = 0; i < finds; i++)
                    {
                        int before = ui.Session.FoundCount(sp);
                        for (int g = 0; g < 10 && ui.Session.FoundCount(sp) == before; g++)
                        {
                            if (tool != null) ui.UseItemOnSpot(I(tool), sp); else ui.OnSpotTap(sp);
                            if (ui.Session.FoundCount(sp) == before && sp.action != SpotAction.Dig) break;
                        }
                    }
                }

                Step("04_stage_1-1_locked_palm", () =>
                {
                    ui.StartStage(0);
                    Tap("twig");
                    Tap("nest");
                    Tap("boot");
                    Tap("palm"); // 도구 없이 → 손이 안 닿는다
                });

                Step("05_stage_1-1_craft_ready", () =>
                {
                    Tap("crab");
                    Tap("wreck");
                    Tap("palm", 1, "long_stick");
                    ui.PlaceInCraftSlot(I("stone"), 0);
                    ui.PlaceInCraftSlot(I("stone"), 1);
                });

                Step("06_clear_popup", () =>
                {
                    ui.DoCraft(); // 부싯돌
                    ui.PlaceInCraftSlot(I("branch"), 0);
                    ui.PlaceInCraftSlot(I("branch"), 1);
                    ui.DoCraft(); // 장작
                    ui.PlaceInCraftSlot(I("dry_leaf"), 0);
                    ui.PlaceInCraftSlot(I("flint"), 1);
                    ui.DoCraft(); // 불씨
                    ui.PlaceInCraftSlot(I("ember"), 0);
                    ui.PlaceInCraftSlot(I("firewood"), 1);
                    ui.DoCraft(); // 모닥불
                    if (ui.Session == null || !ui.Session.IsCleared) log.AppendLine("  [경고] 해결 상태가 아님");
                });

                Step("07_life_lost", () =>
                {
                    ui.StartStage(1);
                    Tap("boat");
                    ui.PlaceInCraftSlot(I("wet_sail"), 0);
                    ui.PlaceInCraftSlot(I("campfire"), 1);
                    ui.DoCraft(); // 탄 돛 → 목숨 -1, 되돌림
                    if (ui.Session == null || ui.Session.LivesLeft != StageSession.MaxLives - 1) log.AppendLine("  [경고] 목숨이 줄지 않음");
                });

                Step("07b_fail_popup", () =>
                {
                    for (int n = 0; n < StageSession.MaxLives; n++)
                    {
                        ui.PlaceInCraftSlot(I("wet_sail"), 0);
                        ui.PlaceInCraftSlot(I("campfire"), 1);
                        ui.DoCraft();
                    }
                    if (ui.Session == null || !ui.Session.IsStuck) log.AppendLine("  [경고] 실패 상태가 아님");
                });

                Step("08_item_info", () =>
                {
                    ui.StartStage(0);
                    Tap("wreck");
                    ui.ShowItemInfo(I("long_stick"));
                });

                Step("09_stage_1-4_bag_full", () =>
                {
                    ui.StartStage(3);
                    Tap("flag");
                    Tap("toyboat");
                    Tap("hammock");
                    Tap("palm", 3, "long_stick"); // 세 번째(코코넛)는 가방이 꽉 차서 안 들어감
                });

                Step("10_ending", () => ui.PlayCutscene(content.ending, null, content.ending.Count - 1));

                Step("11_stage_select_first", () => { Progress.ResetMemory(); ui.ShowStageSelect(); });

                Step("12_stage_select_after_clear", () =>
                {
                    Progress.SetRating("1-1", 3);
                    Progress.MarkCleared(0, content.stages.Count);
                    Progress.PendingUnlock = -1;
                    ui.ShowStageSelect();
                });

                Step("13_hint_popup", () =>
                {
                    ui.StartStage(0);
                    Tap("twig"); Tap("nest");
                    ui.ShowHintPopup();
                });

                Step("14_hint_answer", () =>
                {
                    ui.BuyHint(1, true);
                    ui.BuyHint(2, true);
                });

                Step("15_collection", () =>
                {
                    ui.ClosePopup();
                    ui.ShowCollection();
                });

                Step("17_chapter_select", () => ui.ShowChapterSelect());

                Step("18_stage_1-3_filter", () =>
                {
                    ui.StartStage(2);
                    Tap("cooler"); Tap("chair"); Tap("scarecrow"); Tap("hourglass");
                    ui.UseItemOnSpot(I("empty_bottle"), ui.Session.Stage.spots.Find(x => x.id == "tire"));
                    ui.CraftWithStructure(I("branch"), I("campfire"));
                    ui.PlaceInCraftSlot(I("fine_sand"), 0); ui.PlaceInCraftSlot(I("charcoal"), 1); ui.DoCraft();
                    ui.PlaceInCraftSlot(I("filter_layer"), 0); ui.PlaceInCraftSlot(I("cloth_scrap"), 1); ui.DoCraft();
                    if (ui.Session.Inventory.Count(I("water_filter")) == 0) log.AppendLine("  [경고] 여과기가 만들어지지 않음");
                });

                Step("19_bag_expand", () => ui.ShowBagExpand());

                Step("20_stage_1-6_seagull", () => { ui.ClosePopup(); ui.StartStage(5); });

                Step("21_stage_1-10_raft", () => ui.StartStage(9));

                Step("22_stage_select_scroll", () =>
                {
                    Progress.MarkCleared(4, content.stages.Count);
                    Progress.PendingUnlock = -1;
                    ui.ShowStageSelect();
                });

                Step("23a_craft_success_popup", () =>
                {
                    ui.StartStage(4);
                    Tap("ladder"); Tap("anchor"); Tap("sneaker"); Tap("bucket"); Tap("net");
                    ui.PlaceInCraftSlot(I("long_stick"), 0);
                    ui.PlaceInCraftSlot(I("rope"), 1);
                    ui.DoCraft(); // 낚싯대
                    if (ui.Session.Inventory.Count(I("fishing_rod")) != 1) log.AppendLine("  [경고] 낚싯대가 안 만들어짐");
                    if (ui.Session.LivesLost != 0) log.AppendLine("  [경고] 낚싯대를 만들었는데 목숨이 줄었음");
                    if (ui.Session.NextHintStep() == null) log.AppendLine("  [경고] 1-5 힌트가 없음");
                });

                Step("23b_stage_1-5_rod_hint", () =>
                {
                    ui.ShowHintPopup();
                });

                Step("24_stage_1-5_fish_caught", () =>
                {
                    ui.ClosePopup();
                    ui.PlaceInCraftSlot(I("shell"), 0); ui.PlaceInCraftSlot(I("stone"), 1); ui.DoCraft();
                    ui.PlaceInCraftSlot(I("fishing_rod"), 0); ui.PlaceInCraftSlot(I("shell_hook"), 1); ui.DoCraft();
                    ui.PlaceInCraftSlot(I("hook_rod"), 0); ui.PlaceInCraftSlot(I("bait"), 1); ui.DoCraft();
                    ui.ClosePopup();
                    Tap("sea", 1, "bait_rod");
                    if (ui.Session.Inventory.Count(I("fish")) != 1) log.AppendLine("  [경고] 물고기를 못 잡음");
                    if (!ui.Session.IsSpotEmpty(ui.Session.Stage.spots.Find(x => x.id == "sea"))) log.AppendLine("  [경고] 바다가 비지 않음");
                });

                Step("25_stage_1-9_so_placed", () =>
                {
                    ui.ClosePopup();
                    ui.StartStage(8);
                    Tap("stepping", 2); Tap("clam", 2); Tap("hut"); Tap("buoy");
                    ui.PlaceInCraftSlot(I("pebble"), 0); ui.PlaceInCraftSlot(I("pebble"), 1); ui.DoCraft();
                    ui.PlaceInCraftSlot(I("log"), 0); ui.PlaceInCraftSlot(I("rope"), 1); ui.DoCraft();
                    ui.ClosePopup();
                    if (ui.Session.IsCleared) log.AppendLine("  [경고] S·O만으로 해결됨");
                });

                Step("26_stage_1-9_sos_done", () =>
                {
                    ui.PlaceInCraftSlot(I("pebble"), 0); ui.PlaceInCraftSlot(I("pebble"), 1); ui.DoCraft();
                    if (!ui.Session.IsCleared) log.AppendLine("  [경고] SOS가 완성되지 않음");
                });

                Step("27_stage_1-1_zoomed", () =>
                {
                    ui.ClosePopup();
                    ui.StartStage(0);
                    ui.DebugZoom(new Vector2(0.33f, 0.45f), 2.2f);
                    Tap("fishbone"); // 꽝: 한마디만
                });

                Step("28_stage_select_unlocked", () =>
                {
                    Progress.ResetMemory();
                    Progress.SetRating("1-1", 3);
                    Progress.MarkCleared(0, content.stages.Count);
                    Progress.PendingUnlock = 1;
                    ui.ShowStageSelect();
                });

                Step("29_chapter_poster", () => ui.ShowChapterSelect());

                Step("30_chapter_next_locked", () =>
                {
                    ui.ShowChapterSelect();
                    ui.DebugChapterPage(1);
                });

                Step("31_chapter2_unlocked", () =>
                {
                    Progress.ResetMemory();
                    foreach (var st in content.stages) Progress.SetRating(st.stageId, 3);
                    ui.ShowChapterSelect(); // 편집 모드에서는 연출 없이 열린 상태
                    ui.DebugChapterPage(1);
                });

                Step("32_stage_select_ch2", () =>
                {
                    ui.SelectChapter(1);
                    ui.ShowStageSelect();
                });

                foreach (var id in new[] { 0, 2, 5, 8, 10 })
                {
                    int idx = id;
                    Step($"33_stage_2-{idx + 1}", () =>
                    {
                        ui.SelectChapter(1);
                        ui.StartStage(idx);
                        ui.ClosePopup();
                    });
                }

                Step("34_stage_2-5_shirt_gone", () =>
                {
                    ui.SelectChapter(1);
                    ui.StartStage(4);
                    ui.ClosePopup();
                    Tap("broom"); Tap("hangers");
                    ui.PlaceInCraftSlot(I("broom"), 0); ui.PlaceInCraftSlot(I("wire_hanger"), 1); ui.DoCraft();
                    Tap("shirt", 1, "hook_pole");
                });

                Step("16_floating_menu", () =>
                {
                    ui.SelectChapter(0);
                    ui.StartStage(0);
                    ui.ClosePopup();
                    UnityEngine.UI.Button menu = null;
                    foreach (var b in uiGo.GetComponentsInChildren<UnityEngine.UI.Button>(true)) if (b.name == "MenuButton") menu = b;
                    if (menu != null) menu.onClick.Invoke();
                    else log.AppendLine("  [경고] 메뉴 버튼 없음");
                });
            }
            catch (Exception e)
            {
                log.AppendLine($"[오류] {e.GetType().Name}: {e.Message}");
                log.AppendLine(e.StackTrace);
            }
            finally
            {
                if (cam != null) cam.targetTexture = null;
                if (rt != null) { rt.Release(); UnityEngine.Object.DestroyImmediate(rt); }
                if (uiGo != null) UnityEngine.Object.DestroyImmediate(uiGo);
                if (camGo != null) UnityEngine.Object.DestroyImmediate(camGo);
                EditorSceneManager.ClosePreviewScene(preview);
                Progress.InMemory = prevMemory;
            }

            WriteLog();
            Debug.Log($"[Survive] 화면 스냅샷 완료: {OutDir}");
        }

        static void Step(string name, Action setup)
        {
            try
            {
                setup();
                var tex = Render();
                var c = tex.GetPixel(540, 960);
                File.WriteAllBytes(Path.Combine(OutDir, name + ".png"), tex.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(tex);
                log.AppendLine($"[찍음] {name}   (가운데 색 {c.r:0.00},{c.g:0.00},{c.b:0.00})");
            }
            catch (Exception e)
            {
                log.AppendLine($"[오류] {name}: {e.GetType().Name}: {e.Message}");
                log.AppendLine(e.StackTrace);
            }
        }

        static Texture2D Render()
        {
            Canvas.ForceUpdateCanvases();
            var request = new RenderPipeline.StandardRequest();
            if (RenderPipeline.SupportsRenderRequest(cam, request))
            {
                request.destination = rt;
                RenderPipeline.SubmitRenderRequest(cam, request);
            }
            else
            {
                cam.Render();
            }

            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            tex.Apply();
            RenderTexture.active = prev;
            return tex;
        }

        static void LoadItems()
        {
            items = new Dictionary<string, ItemData>();
            foreach (var guid in AssetDatabase.FindAssets("t:ItemData", new[] { "Assets/Data" }))
            {
                var it = AssetDatabase.LoadAssetAtPath<ItemData>(AssetDatabase.GUIDToAssetPath(guid));
                if (it != null && !string.IsNullOrEmpty(it.id)) items[it.id] = it;
            }
        }

        static ItemData I(string id)
        {
            if (!items.TryGetValue(id, out var it)) throw new Exception($"아이템 '{id}' 없음");
            return it;
        }

        static void WriteLog()
        {
            Directory.CreateDirectory(OutDir);
            File.WriteAllText(Path.Combine(OutDir, "_log.txt"), log.ToString(), new UTF8Encoding(false));
        }
    }
}
