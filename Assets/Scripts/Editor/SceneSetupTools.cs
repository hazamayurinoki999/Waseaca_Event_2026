using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using EscapeGame.Core;
using EscapeGame.UI;
using EscapeGame.Scenes;
using EscapeGame.Exploration;
using EscapeGame.Puzzle;
using EscapeGame.NPC;
using EscapeGame.Player;
using EscapeGame.Camera;
using System.IO;

namespace EscapeGame.Editor
{
    public class SceneSetupTools
    {
        /// <summary>
        /// 🎮 メインのセットアップコマンド - これを実行してください！
        /// プレイ可能な脱出ゲームシーンを作成します（廊下+教室）
        /// </summary>
        // 旧バージョン - 「シーンを最新バージョンに適用」を使ってください
        // [MenuItem("脱出ゲーム/▶️ ゲームシーンを作成（これを実行！）")]
        public static void CreateGameScene()
        {
            bool result = EditorUtility.DisplayDialog(
                "ゲームシーンを作成",
                "廊下と教室のあるプレイ可能なシーンを作成します。\n\n" +
                "含まれるもの:\n" +
                "• プレイヤーキャラクター\n" +
                "• 廊下エリア\n" +
                "• 教室エリア\n" +
                "• ドア（行き来できる）\n" +
                "• NPCキャラクター\n\n" +
                "既存のMainGame.unityは上書きされます。",
                "作成する",
                "キャンセル"
            );

            if (result)
            {
                SetupMainGameSceneImproved();
                EditorUtility.DisplayDialog(
                    "✅ 完了！",
                    "ゲームシーンが作成されました！\n\n" +
                    "再生ボタン（▶️）を押してテストしてください。\n\n" +
                    "操作方法:\n" +
                    "• WASD: 移動\n" +
                    "• Shift: 走る（左右どちらでもOK）\n" +
                    "• Space: ジャンプ",
                    "OK"
                );
            }
        }

        // [MenuItem("脱出ゲーム/📋 プロジェクト情報を見る")]
        public static void ShowProjectInfo()
        {
            string info = "=== 🎮 脱出ゲーム プロジェクト情報 ===\n\n";
            info += "現在のシーン: " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name + "\n\n";
            info += "ビルド設定:\n";
            foreach (var scene in EditorBuildSettings.scenes)
            {
                info += "  • " + System.IO.Path.GetFileNameWithoutExtension(scene.path) +
                       (scene.enabled ? " ✓" : " ✗") + "\n";
            }
            info += "\nシーン内のオブジェクト:\n";
            info += "  • プレイヤー: " + (GameObject.FindGameObjectWithTag("Player") != null ? "あり ✓" : "なし ✗") + "\n";
            info += "  • カメラ: " + (GameObject.FindGameObjectWithTag("MainCamera") != null ? "あり ✓" : "なし ✗") + "\n";

            EditorUtility.DisplayDialog("プロジェクト情報", info, "OK");
        }



        private static void SetupTitleScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            string scenePath = "Assets/Scenes/Title.unity";
            
            if (!System.IO.Directory.Exists("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");

            // Setup Camera
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            camObj.transform.position = new Vector3(0, 0, -10f);
            var cam = camObj.AddComponent<UnityEngine.Camera>();
            cam.backgroundColor = Color.white; // Pure White Background
            cam.clearFlags = CameraClearFlags.SolidColor;
            camObj.AddComponent<AudioListener>();

            // Setup Controller
            GameObject controllerObj = new GameObject("TitleController");
            var controller = controllerObj.AddComponent<TitleSceneController>();

            // Setup UI
            GameObject canvasObj = new GameObject("Canvas");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();

            // --- Waseda Style Design (New) ---
            
            // 1. Top Header Bar (White)
            GameObject headerObj = new GameObject("HeaderBar");
            headerObj.transform.SetParent(canvasObj.transform, false);
            var headerImage = headerObj.AddComponent<Image>();
            headerImage.color = Color.white; // White
            var headerRect = headerObj.GetComponent<RectTransform>();
            headerRect.anchorMin = new Vector2(0, 0.85f);
            headerRect.anchorMax = Vector2.one;
            headerRect.offsetMin = Vector2.zero;
            headerRect.offsetMax = Vector2.zero;

            // 2. Logo (Yellow Square + Blue W)
            GameObject logoContainer = new GameObject("LogoContainer");
            logoContainer.transform.SetParent(headerObj.transform, false);
            var logoBg = logoContainer.AddComponent<Image>();
            logoBg.color = new Color(1f, 0.8f, 0f); // Waseda Yellow (approx)
            var logoRect = logoContainer.GetComponent<RectTransform>();
            logoRect.anchorMin = new Vector2(0.5f, 0.5f);
            logoRect.anchorMax = new Vector2(0.5f, 0.5f);
            logoRect.sizeDelta = new Vector2(100, 100); // Slightly larger
            logoRect.anchoredPosition = new Vector2(0, 0);

            GameObject logoTextObj = new GameObject("LogoText");
            logoTextObj.transform.SetParent(logoContainer.transform, false);
            var logoText = logoTextObj.AddComponent<Text>();
            logoText.text = "W";
            logoText.fontStyle = FontStyle.Bold;
            logoText.fontSize = 72;
            logoText.alignment = TextAnchor.MiddleCenter;
            logoText.color = new Color(0, 44f/255f, 95f/255f); // Navy Blue Text
            logoTextObj.GetComponent<RectTransform>().sizeDelta = new Vector2(100, 100);

            // 3. Main Title Area (Blue Text)
            GameObject titleObj = new GameObject("TitleText");
            titleObj.transform.SetParent(canvasObj.transform, false);
            var titleText = titleObj.AddComponent<Text>();
            titleText.text = "60分後の\n無限居残り";
            titleText.fontStyle = FontStyle.Bold;
            titleText.fontSize = 80;
            titleText.alignment = TextAnchor.MiddleCenter;
            titleText.color = new Color(0, 44f/255f, 95f/255f); // Navy Blue
            titleText.horizontalOverflow = HorizontalWrapMode.Overflow;
            titleText.verticalOverflow = VerticalWrapMode.Overflow;
            
            // Add Outline and Shadow for better look
            var outline = titleObj.AddComponent<Outline>();
            outline.effectColor = Color.white;
            outline.effectDistance = new Vector2(3, -3);
            var shadow = titleObj.AddComponent<Shadow>();
            shadow.effectColor = new Color(0, 0, 0, 0.3f);
            shadow.effectDistance = new Vector2(5, -5);

            var titleRect = titleObj.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.5f, 0.6f);
            titleRect.anchorMax = new Vector2(0.5f, 0.6f);
            titleRect.sizeDelta = new Vector2(800, 300);
            titleRect.anchoredPosition = new Vector2(0, 20);
            
            // Subtitle
            GameObject subObj = new GameObject("SubtitleText");
            subObj.transform.SetParent(canvasObj.transform, false);
            var subText = subObj.AddComponent<Text>();
            subText.text = "〜塾に迷い込んだ放課後〜";
            subText.fontSize = 36;
            subText.alignment = TextAnchor.MiddleCenter;
            subText.color = new Color(0, 44f/255f, 95f/255f); // Navy Blue Subtitle too
            var subRect = subObj.GetComponent<RectTransform>();
            subRect.anchorMin = new Vector2(0.5f, 0.45f);
            subRect.anchorMax = new Vector2(0.5f, 0.45f);
            subRect.sizeDelta = new Vector2(800, 60);
            subRect.anchoredPosition = new Vector2(0, 0);

            // 4. Start Button (Yellow Bg, Blue Text)
            GameObject btnObj = new GameObject("NewGameButton");
            btnObj.transform.SetParent(canvasObj.transform, false);
            var btnImage = btnObj.AddComponent<Image>();
            btnImage.color = new Color(1f, 0.8f, 0f); // Yellow Button
            var btn = btnObj.AddComponent<Button>();
            var btnRect = btnObj.GetComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(0.5f, 0.25f);
            btnRect.anchorMax = new Vector2(0.5f, 0.25f);
            btnRect.sizeDelta = new Vector2(320, 80);
            btnRect.anchoredPosition = Vector2.zero;
            
            GameObject btnTextObj = new GameObject("Text");
            btnTextObj.transform.SetParent(btnObj.transform, false);
            var btnText = btnTextObj.AddComponent<Text>();
            btnText.text = "受験生スタート";
            btnText.fontSize = 32;
            btnText.fontStyle = FontStyle.Bold;
            btnText.alignment = TextAnchor.MiddleCenter;
            btnText.color = new Color(0, 44f/255f, 95f/255f); // Navy Blue Text
            btnTextObj.GetComponent<RectTransform>().sizeDelta = new Vector2(320, 80);

            // 5. Fade Panel (Overlay)
            GameObject fadePanelObj = new GameObject("FadePanel");
            fadePanelObj.transform.SetParent(canvasObj.transform, false);
            var fadeImage = fadePanelObj.AddComponent<Image>();
            fadeImage.color = Color.black;
            fadeImage.raycastTarget = false; // Initially allow clicks
            var fadeGroup = fadePanelObj.AddComponent<CanvasGroup>();
            fadeGroup.alpha = 0f; // Start transparent
            fadeGroup.blocksRaycasts = false; // Don't block clicks initially
            
            var fadeRect = fadePanelObj.GetComponent<RectTransform>();
            fadeRect.anchorMin = Vector2.zero;
            fadeRect.anchorMax = Vector2.one;
            fadeRect.offsetMin = Vector2.zero;
            fadeRect.offsetMax = Vector2.zero;

            // Assign References
            var so = new SerializedObject(controller);
            so.Update();
            so.FindProperty("titleText").objectReferenceValue = titleText;
            so.FindProperty("subtitleText").objectReferenceValue = subText;
            so.FindProperty("newGameButton").objectReferenceValue = btn;
            so.FindProperty("fadePanel").objectReferenceValue = fadeGroup; // IMPORTANT: Assign Fade Panel
            so.ApplyModifiedProperties();

            // EventSystem
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

            // Setup GameManager
            SetupGameManager();

            EditorSceneManager.SaveScene(scene, scenePath);
        }

        private static void SetupGameManager()
        {
            GameObject gmObj = new GameObject("GameManager");
            gmObj.AddComponent<GameManager>();
            gmObj.AddComponent<TimerSystem>();
            gmObj.AddComponent<FlagManager>();
            gmObj.AddComponent<SaveLoadSystem>();
        }

        private static void SetupMainGameScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            string scenePath = "Assets/Scenes/MainGame.unity";

            // Get Main Camera from default scene
            GameObject camObj = GameObject.FindGameObjectWithTag("MainCamera");
            if (camObj == null)
            {
                camObj = new GameObject("Main Camera");
                camObj.tag = "MainCamera";
                camObj.AddComponent<UnityEngine.Camera>();
                camObj.AddComponent<AudioListener>();
            }

            camObj.transform.position = new Vector3(0, 1.5f, -5f);
            camObj.transform.rotation = Quaternion.Euler(10f, 0, 0);
            var cam = camObj.GetComponent<UnityEngine.Camera>();
            cam.fieldOfView = 60f;
            cam.backgroundColor = new Color(0.1f, 0.1f, 0.15f);
            cam.clearFlags = CameraClearFlags.Skybox;

            // Post Processing / Fog
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.05f, 0.05f, 0.1f);
            RenderSettings.fogDensity = 0.01f;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.2f, 0.2f, 0.25f);

            // Managers
            GameObject eventSystem = GameObject.Find("EventSystem");
            if (eventSystem == null)
            {
                eventSystem = new GameObject("EventSystem");
                eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
                eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }

            GameObject uiMgrObj = new GameObject("UIManager");
            uiMgrObj.AddComponent<UIManager>();

            // Camera Manager (on main camera)
            var camMgr = camObj.AddComponent<CameraManager>();

            // --- Create a single classroom with purchased assets ---
            // Path to purchased asset (cross-project reference)
            string purchasedAssetPath = "Assets/../../脱出ゲーム/Assets/PurchasedAssets/JP_School classroom_V2/Prefabs/classroom01_8x10x3.5m.prefab";

            // Create classroom using purchased asset if available
            GameObject classroomPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(purchasedAssetPath);
            GameObject classroomRoom = null;

            if (classroomPrefab != null)
            {
                classroomRoom = PrefabUtility.InstantiatePrefab(classroomPrefab) as GameObject;
                classroomRoom.name = "Classroom_Purchased";
                classroomRoom.transform.position = new Vector3(0, 0, 5f);
                Debug.Log("Loaded purchased classroom asset");
            }
            else
            {
                // Fallback: Create simple classroom with primitives
                classroomRoom = new GameObject("Classroom_Simple");
                classroomRoom.transform.position = new Vector3(0, 0, 5f);

                // Floor
                GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
                floor.name = "Floor";
                floor.transform.SetParent(classroomRoom.transform, false);
                floor.transform.localPosition = new Vector3(0, -0.05f, 0);
                floor.transform.localScale = new Vector3(10f, 0.1f, 10f);
                floor.GetComponent<Renderer>().sharedMaterial.color = new Color(0.8f, 0.7f, 0.6f);

                // Walls
                Create3DWall(classroomRoom.transform, new Vector3(0, 2f, 5f), new Vector3(10, 4, 0.2f)); // Back
                Create3DWall(classroomRoom.transform, new Vector3(-5f, 2f, 0), new Vector3(0.2f, 4, 10)); // Left
                Create3DWall(classroomRoom.transform, new Vector3(5f, 2f, 0), new Vector3(0.2f, 4, 10)); // Right

                // Simple desks
                string deskPath = "Assets/../../脱出ゲーム/Assets/PurchasedAssets/JP_School classroom_V2/Prefabs/desk01_1.prefab";
                GameObject deskPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(deskPath);

                for (int i = 0; i < 6; i++)
                {
                    GameObject desk;
                    if (deskPrefab != null)
                    {
                        desk = PrefabUtility.InstantiatePrefab(deskPrefab) as GameObject;
                    }
                    else
                    {
                        desk = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        desk.transform.localScale = new Vector3(0.8f, 0.6f, 0.6f);
                        desk.GetComponent<Renderer>().sharedMaterial.color = new Color(0.6f, 0.4f, 0.2f);
                    }

                    desk.name = $"Desk_{i+1}";
                    desk.transform.SetParent(classroomRoom.transform, false);
                    desk.transform.localPosition = new Vector3((i % 3 - 1) * 2.5f, 0, (i / 3 - 0.5f) * 2f);
                }

                Debug.Log("Using fallback simple classroom (purchased assets not found at cross-project path)");
            }

            // Lighting Setup
            GameObject dirLightObj = GameObject.Find("Directional Light");
            if (dirLightObj == null)
            {
                dirLightObj = new GameObject("Directional Light");
                dirLightObj.AddComponent<Light>();
            }

            var dl = dirLightObj.GetComponent<Light>();
            dl.type = LightType.Directional;
            dl.intensity = 0.8f;
            dl.color = new Color(1f, 0.95f, 0.9f);
            dirLightObj.transform.rotation = Quaternion.Euler(50, -30, 0);

            // Classroom point light
            GameObject roomLight = new GameObject("ClassroomLight");
            roomLight.transform.SetParent(classroomRoom.transform, false);
            roomLight.transform.localPosition = new Vector3(0, 3f, 0);
            var rl = roomLight.AddComponent<Light>();
            rl.type = LightType.Point;
            rl.range = 15f;
            rl.intensity = 1.2f;
            rl.color = new Color(1f, 0.9f, 0.7f);

            // --- Player Setup (3D) ---
            GameObject playerObj = new GameObject("Player");
            playerObj.tag = "Player";
            playerObj.transform.position = new Vector3(0, 1f, 0);

            // Visual: Capsule
            GameObject visualObj = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            visualObj.name = "PlayerVisual";
            visualObj.transform.SetParent(playerObj.transform, false);
            visualObj.transform.localPosition = new Vector3(0, 0.9f, 0);
            visualObj.transform.localScale = new Vector3(0.6f, 0.9f, 0.6f);
            visualObj.GetComponent<Renderer>().sharedMaterial.color = new Color(0.2f, 0.4f, 1f);
            UnityEngine.Object.DestroyImmediate(visualObj.GetComponent<CapsuleCollider>());

            // Character Controller
            var cc = playerObj.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.3f;
            cc.center = new Vector3(0, 0.9f, 0);

            // Player Controller
            var playerCtrl = playerObj.AddComponent<PlayerController3D>();
            var playerSo = new SerializedObject(playerCtrl);
            playerSo.Update();
            playerSo.FindProperty("walkSpeed").floatValue = 3.5f;
            playerSo.FindProperty("runSpeed").floatValue = 6f;
            playerSo.FindProperty("jumpHeight").floatValue = 1.2f;
            playerSo.FindProperty("cameraTransform").objectReferenceValue = camObj.transform;
            playerSo.ApplyModifiedProperties();

            // Setup Camera Manager to follow player
            var camMgrSo = new SerializedObject(camMgr);
            camMgrSo.Update();
            camMgrSo.FindProperty("target").objectReferenceValue = playerObj.transform;
            camMgrSo.FindProperty("smoothSpeed").floatValue = 0.15f;
            camMgrSo.ApplyModifiedProperties();

            // --- NPC Setup (Mizohata Teacher) ---
            GameObject npcObj = new GameObject("NPC_Mizohata");
            npcObj.transform.SetParent(classroomRoom.transform, false);
            npcObj.transform.localPosition = new Vector3(2f, 0, 0);

            GameObject npcVisual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            npcVisual.name = "NPCVisual";
            npcVisual.transform.SetParent(npcObj.transform, false);
            npcVisual.transform.localPosition = new Vector3(0, 1f, 0);
            npcVisual.transform.localScale = new Vector3(0.6f, 1f, 0.6f);
            npcVisual.GetComponent<Renderer>().sharedMaterial.color = new Color(0.8f, 0.9f, 1f);

            npcObj.AddComponent<SphereCollider>().radius = 1f;
            var npcScript = npcObj.AddComponent<NPC.Teachers.MizohataTeacher>();

            var npcSo = new SerializedObject(npcScript);
            npcSo.Update();
            npcSo.FindProperty("npcId").stringValue = "mizohata";
            npcSo.FindProperty("displayName").stringValue = "溝畑先生";
            npcSo.ApplyModifiedProperties();

            // --- Ground Plane (for reference) ---
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.position = new Vector3(0, 0, 0);
            ground.transform.localScale = new Vector3(5f, 1f, 5f);
            ground.GetComponent<Renderer>().sharedMaterial.color = new Color(0.3f, 0.3f, 0.35f);

            // Save scene
            EditorSceneManager.SaveScene(scene, scenePath);
            Debug.Log($"MainGame scene created at: {scenePath}");
        }

        /// <summary>
        /// 改良版のメインゲームシーン作成
        /// 廊下 + 教室 + ドア + 購入アセット使用
        /// </summary>
        private static void SetupMainGameSceneImproved()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            string scenePath = "Assets/Scenes/MainGame.unity";

            if (!Directory.Exists("Assets/Scenes"))
                AssetDatabase.CreateFolder("Assets", "Scenes");

            // === CAMERA ===
            GameObject camObj = GameObject.FindGameObjectWithTag("MainCamera");
            if (camObj == null)
            {
                camObj = new GameObject("Main Camera");
                camObj.tag = "MainCamera";
                camObj.AddComponent<UnityEngine.Camera>();
                camObj.AddComponent<AudioListener>();
            }

            camObj.transform.position = new Vector3(0, 2f, -6f);
            camObj.transform.rotation = Quaternion.Euler(15f, 0, 0);
            var cam = camObj.GetComponent<UnityEngine.Camera>();
            cam.fieldOfView = 70f;
            cam.backgroundColor = new Color(0.1f, 0.1f, 0.15f);
            cam.clearFlags = CameraClearFlags.Skybox;

            var camMgr = camObj.AddComponent<CameraManager>();

            // === LIGHTING & FOG ===
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.05f, 0.05f, 0.1f);
            RenderSettings.fogDensity = 0.008f;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.25f, 0.25f, 0.3f);

            GameObject dirLight = GameObject.Find("Directional Light");
            if (dirLight == null)
            {
                dirLight = new GameObject("Directional Light");
                dirLight.AddComponent<Light>();
            }
            var dl = dirLight.GetComponent<Light>();
            dl.type = LightType.Directional;
            dl.intensity = 0.7f;
            dl.color = new Color(1f, 0.95f, 0.85f);
            dirLight.transform.rotation = Quaternion.Euler(50, -30, 0);

            // === MANAGERS ===
            GameObject eventSystem = GameObject.Find("EventSystem");
            if (eventSystem == null)
            {
                eventSystem = new GameObject("EventSystem");
                eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
                eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }

            GameObject uiMgr = new GameObject("UIManager");
            uiMgr.AddComponent<UIManager>();

            // === HALLWAY AREA (廊下) ===
            GameObject hallway = new GameObject("=== HALLWAY ===");
            hallway.transform.position = Vector3.zero;

            // Hallway Floor
            GameObject hallFloor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            hallFloor.name = "HallwayFloor";
            hallFloor.transform.SetParent(hallway.transform, false);
            hallFloor.transform.localPosition = new Vector3(0, -0.1f, 0);
            hallFloor.transform.localScale = new Vector3(30f, 0.2f, 6f); // 長い廊下
            hallFloor.GetComponent<Renderer>().sharedMaterial.color = new Color(0.3f, 0.3f, 0.35f);

            // Hallway Walls
            CreateWall(hallway.transform, "HallWall_Left", new Vector3(-3f, 2f, 0), new Vector3(0.2f, 4f, 30f), new Color(0.5f, 0.5f, 0.55f));
            CreateWall(hallway.transform, "HallWall_Right", new Vector3(3f, 2f, 0), new Vector3(0.2f, 4f, 30f), new Color(0.5f, 0.5f, 0.55f));

            // Hallway Ceiling
            GameObject hallCeiling = GameObject.CreatePrimitive(PrimitiveType.Cube);
            hallCeiling.name = "HallwayCeiling";
            hallCeiling.transform.SetParent(hallway.transform, false);
            hallCeiling.transform.localPosition = new Vector3(0, 4f, 0);
            hallCeiling.transform.localScale = new Vector3(6f, 0.2f, 30f);
            hallCeiling.GetComponent<Renderer>().sharedMaterial.color = new Color(0.6f, 0.6f, 0.65f);

            // Hallway Light
            GameObject hallLight = new GameObject("HallwayLight");
            hallLight.transform.SetParent(hallway.transform, false);
            hallLight.transform.localPosition = new Vector3(0, 3.5f, 0);
            var hl = hallLight.AddComponent<Light>();
            hl.type = LightType.Point;
            hl.range = 20f;
            hl.intensity = 1.5f;
            hl.color = new Color(0.9f, 0.85f, 0.7f);

            // === CLASSROOM AREA (教室) ===
            GameObject classroom = new GameObject("=== CLASSROOM ===");
            classroom.transform.position = new Vector3(15f, 0, 0); // 廊下の右側

            // Try to load purchased classroom asset
            string classroomAssetPath = "Assets/PurchasedAssets/JP_School classroom_V2/Prefabs/classroom01_8x10x3.5m.prefab";
            GameObject classroomPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(classroomAssetPath);

            if (classroomPrefab != null)
            {
                GameObject classroomModel = PrefabUtility.InstantiatePrefab(classroomPrefab) as GameObject;
                classroomModel.name = "ClassroomModel";
                classroomModel.transform.SetParent(classroom.transform, false);
                classroomModel.transform.localPosition = Vector3.zero;
                classroomModel.transform.localScale = Vector3.one * 1.5f; // 少し大きく
                Debug.Log("✓ Loaded purchased classroom asset");
            }
            else
            {
                // Fallback: Simple classroom
                CreateSimpleClassroom(classroom.transform);
                Debug.Log("Using fallback classroom (purchased asset not found)");
            }

            // Classroom Light
            GameObject classLight = new GameObject("ClassroomLight");
            classLight.transform.SetParent(classroom.transform, false);
            classLight.transform.localPosition = new Vector3(0, 3.5f, 0);
            var cl = classLight.AddComponent<Light>();
            cl.type = LightType.Point;
            cl.range = 18f;
            cl.intensity = 1.8f;
            cl.color = new Color(1f, 0.9f, 0.75f);

            // === DOOR (connecting hallway and classroom) ===
            string doorAssetPath = "Assets/PurchasedAssets/JP_School classroom_V2/Prefabs/door01_A.prefab";
            GameObject doorPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(doorAssetPath);
            GameObject door;

            if (doorPrefab != null)
            {
                door = PrefabUtility.InstantiatePrefab(doorPrefab) as GameObject;
                door.name = "Door_ClassroomEntrance";
                door.transform.position = new Vector3(3f, 0, 0);
                door.transform.rotation = Quaternion.Euler(0, 90, 0);
            }
            else
            {
                // Fallback door
                door = GameObject.CreatePrimitive(PrimitiveType.Cube);
                door.name = "Door_ClassroomEntrance";
                door.transform.position = new Vector3(3f, 1f, 0);
                door.transform.localScale = new Vector3(0.2f, 2.5f, 1.5f);
                door.GetComponent<Renderer>().sharedMaterial.color = new Color(0.4f, 0.25f, 0.1f);
            }

            // === PLAYER ===
            GameObject player = new GameObject("Player");
            player.tag = "Player";
            player.transform.position = new Vector3(-5f, 1.2f, 0); // Start in hallway

            // Player Visual - larger capsule
            GameObject playerVisual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            playerVisual.name = "PlayerVisual";
            playerVisual.transform.SetParent(player.transform, false);
            playerVisual.transform.localPosition = new Vector3(0, 1f, 0);
            playerVisual.transform.localScale = new Vector3(0.8f, 1.2f, 0.8f); // より大きく
            playerVisual.GetComponent<Renderer>().sharedMaterial.color = new Color(0.2f, 0.5f, 1f);
            UnityEngine.Object.DestroyImmediate(playerVisual.GetComponent<CapsuleCollider>());

            // Character Controller
            var cc = player.AddComponent<CharacterController>();
            cc.height = 2.4f;
            cc.radius = 0.4f;
            cc.center = new Vector3(0, 1f, 0);

            // Player Controller
            var playerCtrl = player.AddComponent<PlayerController3D>();
            var playerSo = new SerializedObject(playerCtrl);
            playerSo.Update();
            playerSo.FindProperty("walkSpeed").floatValue = 4f;
            playerSo.FindProperty("runSpeed").floatValue = 7f;
            playerSo.FindProperty("jumpHeight").floatValue = 1.5f;
            playerSo.FindProperty("cameraTransform").objectReferenceValue = camObj.transform;
            playerSo.ApplyModifiedProperties();

            // Camera follows player
            var camMgrSo = new SerializedObject(camMgr);
            camMgrSo.Update();
            camMgrSo.FindProperty("target").objectReferenceValue = player.transform;
            camMgrSo.FindProperty("smoothSpeed").floatValue = 0.15f;
            camMgrSo.ApplyModifiedProperties();

            // === NPC (in classroom) ===
            GameObject npc = new GameObject("NPC_Mizohata");
            npc.transform.SetParent(classroom.transform, false);
            npc.transform.localPosition = new Vector3(2f, 0, 2f);

            GameObject npcVisual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            npcVisual.name = "NPCVisual";
            npcVisual.transform.SetParent(npc.transform, false);
            npcVisual.transform.localPosition = new Vector3(0, 1.2f, 0);
            npcVisual.transform.localScale = new Vector3(0.7f, 1.1f, 0.7f);
            npcVisual.GetComponent<Renderer>().sharedMaterial.color = new Color(0.8f, 0.9f, 1f);

            npc.AddComponent<SphereCollider>().radius = 1.2f;
            var npcScript = npc.AddComponent<NPC.Teachers.MizohataTeacher>();
            var npcSo = new SerializedObject(npcScript);
            npcSo.Update();
            npcSo.FindProperty("npcId").stringValue = "mizohata";
            npcSo.FindProperty("displayName").stringValue = "溝畑先生";
            npcSo.ApplyModifiedProperties();

            // === SAVE ===
            EditorSceneManager.SaveScene(scene, scenePath);
            SetupMainLink();
            Debug.Log("✅ Game scene created successfully!");
        }

        private static void CreateSimpleClassroom(Transform parent)
        {
            // Floor
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "ClassroomFloor";
            floor.transform.SetParent(parent, false);
            floor.transform.localPosition = new Vector3(0, -0.1f, 0);
            floor.transform.localScale = new Vector3(12f, 0.2f, 12f);
            floor.GetComponent<Renderer>().sharedMaterial.color = new Color(0.7f, 0.6f, 0.5f);

            // Walls
            CreateWall(parent, "Wall_Back", new Vector3(0, 2f, 6f), new Vector3(12f, 4f, 0.2f), new Color(0.6f, 0.6f, 0.65f));
            CreateWall(parent, "Wall_Left", new Vector3(-6f, 2f, 0), new Vector3(0.2f, 4f, 12f), new Color(0.6f, 0.6f, 0.65f));
            CreateWall(parent, "Wall_Right", new Vector3(6f, 2f, 0), new Vector3(0.2f, 4f, 12f), new Color(0.6f, 0.6f, 0.65f));

            // Simple desks
            string deskPath = "Assets/PurchasedAssets/JP_School classroom_V2/Prefabs/desk01_1.prefab";
            GameObject deskPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(deskPath);

            for (int i = 0; i < 6; i++)
            {
                GameObject desk;
                if (deskPrefab != null)
                {
                    desk = PrefabUtility.InstantiatePrefab(deskPrefab) as GameObject;
                }
                else
                {
                    desk = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    desk.transform.localScale = new Vector3(1.2f, 0.8f, 0.8f);
                    desk.GetComponent<Renderer>().sharedMaterial.color = new Color(0.6f, 0.4f, 0.2f);
                }

                desk.name = $"Desk_{i + 1}";
                desk.transform.SetParent(parent, false);
                desk.transform.localPosition = new Vector3((i % 3 - 1) * 3f, 0, (i / 3 - 0.5f) * 2.5f);
            }
        }

        private static void CreateWall(Transform parent, string name, Vector3 pos, Vector3 scale, Color color)
        {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = name;
            wall.transform.SetParent(parent, false);
            wall.transform.localPosition = pos;
            wall.transform.localScale = scale;
            wall.GetComponent<Renderer>().sharedMaterial.color = color;
        }

        private static void Create3DWall(Transform parent, Vector3 localPos, Vector3 scale)
        {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.transform.SetParent(parent, false);
            wall.transform.localPosition = localPos;
            wall.transform.localScale = scale;
            wall.GetComponent<Renderer>().sharedMaterial.color = new Color(0.4f, 0.4f, 0.45f);
        }

        private static void SetupMainLink()
        {
            var newSettings = new EditorBuildSettingsScene[] 
            {
                new EditorBuildSettingsScene("Assets/Scenes/Title.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/MainGame.unity", true)
            };
            EditorBuildSettings.scenes = newSettings;
        }
    }
}
