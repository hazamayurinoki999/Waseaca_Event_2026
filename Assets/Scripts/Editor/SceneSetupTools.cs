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

namespace EscapeGame.Editor
{
    public class SceneSetupTools
    {
        [MenuItem("EscapeGame/Setup Default Scenes")]
        public static void SetupScenes()
        {
            SetupTitleScene();
            SetupMainLink();
            SetupMainGameScene();
            
            EditorUtility.DisplayDialog("Setup Complete", "Title and MainGame scenes have been created in Assets/Scenes.", "OK");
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
            var cam = camObj.AddComponent<Camera>();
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
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            string scenePath = "Assets/Scenes/MainGame.unity";

            // Camera (Orthographic for 2D)
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera"; // Ensure Tag is set
            camObj.transform.position = new Vector3(0, 0, -10f); 
            var cam = camObj.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 3f; // Zoom In (was 5f)
            cam.backgroundColor = new Color(0.2f, 0.2f, 0.2f); 
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 1000f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            camObj.AddComponent<AudioListener>();

            // EventSystem
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

            // UIManager
            GameObject uiMgrObj = new GameObject("UIManager");
            var uiMgr = uiMgrObj.AddComponent<UIManager>();

            // Canvas
            GameObject canvasObj = new GameObject("MainCanvas");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();
            
            // --- UI Panels Setup ---
            // 1. Hint Panel
            GameObject hintPanelObj = new GameObject("HintPanel");
            hintPanelObj.transform.SetParent(canvasObj.transform, false);
            var hintImg = hintPanelObj.AddComponent<Image>();
            hintImg.color = new Color(0, 0, 0, 0.7f);
            var hintRect = hintPanelObj.GetComponent<RectTransform>();
            hintRect.anchorMin = new Vector2(0.1f, 0.7f);
            hintRect.anchorMax = new Vector2(0.9f, 0.95f);
            hintRect.offsetMin = Vector2.zero;
            hintRect.offsetMax = Vector2.zero;
            
            GameObject hintTextObj = new GameObject("HintText");
            hintTextObj.transform.SetParent(hintPanelObj.transform, false);
            var hintText = hintTextObj.AddComponent<Text>();
            hintText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            hintText.fontSize = 24;
            hintText.color = Color.white;
            hintText.alignment = TextAnchor.MiddleCenter;
            hintTextObj.GetComponent<RectTransform>().anchorMin = Vector2.zero;
            hintTextObj.GetComponent<RectTransform>().anchorMax = Vector2.one;

            // 2. Message Panel
            GameObject msgPanelObj = new GameObject("MessagePanel");
            msgPanelObj.transform.SetParent(canvasObj.transform, false);
            var msgImg = msgPanelObj.AddComponent<Image>();
            msgImg.color = new Color(0, 0, 0, 0.5f);
            var msgRect = msgPanelObj.GetComponent<RectTransform>();
            msgRect.anchorMin = new Vector2(0.2f, 0.4f);
            msgRect.anchorMax = new Vector2(0.8f, 0.6f);
            msgRect.offsetMin = Vector2.zero;
            msgRect.offsetMax = Vector2.zero;
            msgPanelObj.SetActive(false); // Hidden by default

            GameObject msgTextObj = new GameObject("MessageText");
            msgTextObj.transform.SetParent(msgPanelObj.transform, false);
            var msgText = msgTextObj.AddComponent<Text>();
            msgText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            msgText.fontSize = 32;
            msgText.color = Color.yellow;
            msgText.alignment = TextAnchor.MiddleCenter;
            msgTextObj.GetComponent<RectTransform>().anchorMin = Vector2.zero;
            msgTextObj.GetComponent<RectTransform>().anchorMax = Vector2.one;
            
            // Managers
            GameObject itemSysObj = new GameObject("ItemSystem");
            itemSysObj.AddComponent<ItemSystem>();

            GameObject roomMgrObj = new GameObject("RoomManager");
            var roomMgr = roomMgrObj.AddComponent<RoomManager>();
            
            GameObject puzzleLoaderObj = new GameObject("PuzzleLoader");
            puzzleLoaderObj.AddComponent<PuzzleLoader>();

            GameObject dialogueSysObj = new GameObject("DialogueSystem");
            dialogueSysObj.AddComponent<DialogueSystem>();

            GameObject hintSysObj = new GameObject("HintSystem");
            var hintSys = hintSysObj.AddComponent<HintSystem>();
            
            // Assign Hint System Refs
            var hintSo = new SerializedObject(hintSys);
            hintSo.Update();
            hintSo.FindProperty("hintPanel").objectReferenceValue = hintPanelObj;
            hintSo.FindProperty("hintText").objectReferenceValue = hintText;
            hintSo.ApplyModifiedProperties();

            // UIManager Refs
            var uiSo = new SerializedObject(uiMgr);
            uiSo.Update();
            uiSo.FindProperty("hintPanel").objectReferenceValue = hintPanelObj;
            uiSo.FindProperty("hintContentText").objectReferenceValue = hintText; // Mapping to content for now
            uiSo.FindProperty("messagePanel").objectReferenceValue = msgPanelObj;
            uiSo.FindProperty("messageText").objectReferenceValue = msgText;
            uiSo.ApplyModifiedProperties();

            // --- Time Freeze / Physics Engine ---
            GameObject timeEngineObj = new GameObject("TimeFreezeEngine");
            timeEngineObj.AddComponent<Systems.TimeFreezeEngine>();

            // --- Story Manager (Stage 1) ---
            GameObject storyMgrObj = new GameObject("StoryManager_Stage1");
            var storyScript = storyMgrObj.AddComponent<Story.Stage1_ClassroomZero>();
            // Note: References (HintSystem, etc.) would ideally be found via Instance or GetComponent, 
            // but we can try to wire them up if possible, or let Start() handle Singletons.
            
            // --- Default Content (The Entrance Room) ---
            GameObject entranceObj = new GameObject("Room_Entrance");
            var entranceRoom = entranceObj.AddComponent<Room>();
            
            // Reflection to set private fields for Room
            var roomSo = new SerializedObject(entranceRoom);
            roomSo.Update();
            roomSo.FindProperty("roomId").stringValue = "entrance";
            roomSo.FindProperty("displayName").stringValue = "第零教室"; // Updated Name
            roomSo.ApplyModifiedProperties();

            // Background for Entrance (Wood Floor)
            GameObject bgObj = new GameObject("Background");
            bgObj.transform.SetParent(entranceObj.transform, false);
            var sr = bgObj.AddComponent<SpriteRenderer>();
            sr.sprite = CreateFloorSprite(256, 256);
            if (sr.sprite != null) Debug.Log("Floor Sprite Assigned");
            else Debug.LogError("Floor Sprite Failed to Load");

            sr.sortingOrder = -10; // Background layer
            bgObj.transform.localScale = new Vector3(5, 5, 1); 

            // --- Decoration: Walls ---
            Sprite wallSprite = CreateWallSprite();
            // Up
            GameObject wallUp = new GameObject("Wall_Up");
            wallUp.transform.SetParent(entranceObj.transform, false);
            wallUp.transform.localPosition = new Vector3(0, 6.5f, 0);
            wallUp.transform.localScale = new Vector3(14, 1, 1);
            var wsr1 = wallUp.AddComponent<SpriteRenderer>();
            wsr1.sprite = wallSprite;
            wsr1.sortingOrder = -5;
            wallUp.AddComponent<BoxCollider2D>();
            
            // Down
            GameObject wallDown = new GameObject("Wall_Down");
            wallDown.transform.SetParent(entranceObj.transform, false);
            wallDown.transform.localPosition = new Vector3(0, -6.5f, 0);
            wallDown.transform.localScale = new Vector3(14, 1, 1);
            var wsr2 = wallDown.AddComponent<SpriteRenderer>();
            wsr2.sprite = wallSprite;
            wsr2.sortingOrder = -5;
            wallDown.AddComponent<BoxCollider2D>();

            // Left
            GameObject wallLeft = new GameObject("Wall_Left");
            wallLeft.transform.SetParent(entranceObj.transform, false);
            wallLeft.transform.localPosition = new Vector3(-6.5f, 0, 0);
            wallLeft.transform.localScale = new Vector3(1, 14, 1);
            var wsr3 = wallLeft.AddComponent<SpriteRenderer>();
            wsr3.sprite = wallSprite;
            wsr3.sortingOrder = -5;
            wallLeft.AddComponent<BoxCollider2D>();

            // Right
            GameObject wallRight = new GameObject("Wall_Right");
            wallRight.transform.SetParent(entranceObj.transform, false);
            wallRight.transform.localPosition = new Vector3(6.5f, 0, 0);
            wallRight.transform.localScale = new Vector3(1, 14, 1);
            var wsr4 = wallRight.AddComponent<SpriteRenderer>();
            wsr4.sprite = wallSprite;
            wsr4.sortingOrder = -5;
            wallRight.AddComponent<BoxCollider2D>();

            // --- Decoration: Blackboard ---
            GameObject bbObj = new GameObject("Blackboard");
            bbObj.transform.SetParent(entranceObj.transform, false);
            bbObj.transform.localPosition = new Vector3(0, 5f, 0);
            var bbSr = bbObj.AddComponent<SpriteRenderer>();
            bbSr.sprite = CreateBlackboardSprite();
            bbSr.sortingOrder = -4;

            // --- Decoration: Desks ---
            Vector3[] deskPositions = new Vector3[] {
                new Vector3(-3, 2, 0), new Vector3(0, 2, 0), new Vector3(3, 2, 0),
                new Vector3(-3, -1, 0), new Vector3(0, -1, 0), new Vector3(3, -1, 0)
            };
            
            Sprite deskSprite = CreateDeskSprite();

            foreach(var pos in deskPositions)
            {
                GameObject deskObj = new GameObject("Desk");
                deskObj.transform.SetParent(entranceObj.transform, false);
                deskObj.transform.localPosition = pos;
                deskObj.transform.localScale = new Vector3(2f, 2f, 1f); // Scale UP Desks
                var deskSr = deskObj.AddComponent<SpriteRenderer>();
                deskSr.sprite = deskSprite;
                deskSr.sortingOrder = 0; 
                deskObj.AddComponent<BoxCollider2D>(); 
            }

            // --- Player Setup ---
            GameObject playerObj = new GameObject("Player");
            var playerSr = playerObj.AddComponent<SpriteRenderer>();
            playerSr.sprite = CreatePlayerSprite();
            playerSr.sortingOrder = 10; 
            playerObj.transform.localScale = new Vector3(1.5f, 1.5f, 1f); // Scale UP Player 
            
            var rb = playerObj.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0;
            rb.freezeRotation = true; 
            
            var col = playerObj.AddComponent<CircleCollider2D>();
            col.radius = 0.16f;
            
            playerObj.AddComponent<Animator>(); 
            var playerCtrl = playerObj.AddComponent<PlayerController>();
            
            // Camera Follow
            var camFollow = camObj.AddComponent<CameraFollow>();
            camFollow.SetTarget(playerObj.transform);

            // --- NPC Setup (Mizohata) ---
            GameObject mizohataObj = new GameObject("NPC_Mizohata");
            mizohataObj.transform.SetParent(entranceObj.transform, false);
            mizohataObj.transform.localPosition = new Vector3(2f, 0f, 0f); // Near Player
            
            // Visuals (Simple Color for now)
            var mizohataSr = mizohataObj.AddComponent<SpriteRenderer>();
            mizohataSr.sprite = CreatePlayerSprite(); // Re-use player sprite for now but distinctive color
            mizohataSr.color = new Color(0.8f, 0.9f, 1f); // Light Blue
            mizohataSr.sortingOrder = 9;
            
            mizohataObj.AddComponent<BoxCollider2D>(); // For Click Interaction
            var mizohataScript = mizohataObj.AddComponent<NPC.Teachers.MizohataTeacher>();
            
            // Reflection to set NPC ID/Name
            var npcSo = new SerializedObject(mizohataScript);
            npcSo.Update();
            npcSo.FindProperty("npcId").stringValue = "mizohata";
            npcSo.FindProperty("displayName").stringValue = "溝畑先生";
            npcSo.ApplyModifiedProperties();

            // Assign to RoomManager
            var roomMgrSo = new SerializedObject(roomMgr);
            roomMgrSo.Update();
            SerializedProperty roomsProp = roomMgrSo.FindProperty("rooms");
            roomsProp.arraySize = 1;
            roomsProp.GetArrayElementAtIndex(0).objectReferenceValue = entranceRoom;
            roomMgrSo.FindProperty("startingRoomId").stringValue = "entrance";
            roomMgrSo.ApplyModifiedProperties();
            
            EditorSceneManager.SaveScene(scene, scenePath);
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

        // --- Procedural Asset Generation Helpers ---

        private static Sprite CreateSpriteFromTexture(Texture2D texture, string name)
        {
            string folderPath = "Assets/Sprites";
            string path = $"{folderPath}/{name}.png";
            
            if (!System.IO.Directory.Exists(folderPath))
            {
                System.IO.Directory.CreateDirectory(folderPath); 
            }

            // Write the file
            byte[] bytes = texture.EncodeToPNG();
            System.IO.File.WriteAllBytes(path, bytes);
            
            // Force refresh to ensure Unity sees the file
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
            
            // Set importer settings
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                // Try importing explicitly if importer is null
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                importer = AssetImporter.GetAtPath(path) as TextureImporter;
            }

            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spritePixelsPerUnit = 100;
                importer.filterMode = FilterMode.Point;
                importer.SaveAndReimport();
            }
            else
            {
                Debug.LogError($"Failed to get TextureImporter for {path}");
            }
            
            // Load the sprite
            Sprite loadedSprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (loadedSprite == null)
            {
                Debug.LogError($"FAILED to load sprite at {path}. Trying to load as Texture2D and creating Sprite manually as fallback.");
                
                // Fallback: Load texture and create sprite in memory (won't persist well but shows something)
                Texture2D loadedTex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                if (loadedTex != null)
                {
                    Debug.Log($"Loaded Texture2D for {name}, creating runtime sprite.");
                    return Sprite.Create(loadedTex, new Rect(0, 0, loadedTex.width, loadedTex.height), new Vector2(0.5f, 0.5f), 100);
                }
            }
            else
            {
                 Debug.Log($"Successfully loaded sprite: {name}");
            }

            return loadedSprite;
        }

        private static Sprite CreateFloorSprite(int w, int h)
        {
            Texture2D tex = new Texture2D(w, h);
            Color woodLight = new Color(0.85f, 0.7f, 0.5f);
            Color woodDark = new Color(0.75f, 0.6f, 0.4f);
            
            for (int y = 0; y < h; y++)
            {
                bool isVertical = ((y / 32) % 2 == 0); // Horizontal strips
                if ((y / 128) % 2 != 0) isVertical = !isVertical;

                for (int x = 0; x < w; x++)
                {
                    float line = isVertical ? x % 16 : y % 16;
                    tex.SetPixel(x, y, line == 0 ? woodDark : woodLight);
                }
            }
            tex.Apply();
            return CreateSpriteFromTexture(tex, "Floor_Wood");
        }
        
        private static Sprite CreateWallSprite()
        {
            int w = 32, h = 32;
            Texture2D tex = new Texture2D(w, h);
            Color wallColor = new Color(0.9f, 0.85f, 0.8f); // Cream
            Color border = new Color(0.5f, 0.4f, 0.3f);
            
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (x < 2 || x > w-3 || y < 2 || y > h-3) tex.SetPixel(x, y, border);
                    else tex.SetPixel(x, y, wallColor);
                }
            }
            tex.Apply();
            return CreateSpriteFromTexture(tex, "Wall_Cream");
        }

        private static Sprite CreateBlackboardSprite()
        {
            int w = 256, h = 96;
            Texture2D tex = new Texture2D(w, h);
            Color darkGreen = new Color(0.1f, 0.3f, 0.1f);
            Color frame = new Color(0.6f, 0.4f, 0.2f);
            
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (x < 6 || x > w-7 || y < 6 || y > h-7) tex.SetPixel(x, y, frame);
                    else tex.SetPixel(x, y, darkGreen);
                }
            }
            tex.Apply();
            return CreateSpriteFromTexture(tex, "Blackboard");
        }

        private static Sprite CreatePlayerSprite()
        {
            int w = 32, h = 32;
            Texture2D tex = new Texture2D(w, h);
            Color transparent = new Color(0, 0, 0, 0);
            Color uniformBlue = new Color(0.1f, 0.2f, 0.5f);
            Color skin = new Color(1f, 0.8f, 0.6f);
            
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = x - w/2f;
                    float dy = y - h/2f;
                    float dist = Mathf.Sqrt(dx*dx + dy*dy);
                    
                    if (dist > 14) tex.SetPixel(x, y, transparent);
                    else if (dist < 6) tex.SetPixel(x, y, skin); // Head
                    else tex.SetPixel(x, y, uniformBlue); // Body
                }
            }
            tex.Apply();
            return CreateSpriteFromTexture(tex, "Player_Student");
        }

        private static Sprite CreateDeskSprite()
        {
            int w = 32, h = 24;
            Texture2D tex = new Texture2D(w, h);
            Color brown = new Color(0.6f, 0.4f, 0.2f);
            Color white = Color.white;
            
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    // Desk body
                    if (x < 2 || x > w-3 || y < 2 || y > h-3) tex.SetPixel(x, y, new Color(0.4f, 0.2f, 0f)); // Border
                    else if (x > 5 && x < 15 && y > 5 && y < 20) tex.SetPixel(x, y, white); // Paper
                    else tex.SetPixel(x, y, brown);
                }
            }
            tex.Apply();
            return CreateSpriteFromTexture(tex, "School_Desk");
        }
    }
}
