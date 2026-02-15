using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using EscapeGame.Core;
using EscapeGame.UI;
using EscapeGame.NPC;
using EscapeGame.Player;
using EscapeGame.Exploration;
using EscapeGame.Camera;
using UnityEngine.UI;
using EscapeGame.Scenes;
using System.Collections.Generic;

namespace EscapeGame.Editor
{
    /// <summary>
    /// リトルナイトメア風のシーンセットアップ (v3.52)
    /// - 2.5D横スクロール（X=進行方向、Z=奥行き）
    /// - 購入アセット活用（JP_School classroom_V2, Doors_Vol_4）
    /// - 塾に閉じ込められた恐怖感のある暗い照明
    /// - Hazama GLBキャラ対応
    /// </summary>
    public class LittleNightmareStyleSetup
    {
        // === 廊下パラメータ ===
        private const float HALL_LENGTH = 100f;
        private const float HALL_DEPTH  = 12f;
        private const float FLOOR_Y_1F  = 0f;
        private const float FLOOR_Y_2F  = 6f;
        private const float FLOOR_Y_3F  = 12f;
        private const float WALL_HEIGHT = 5f;
        private const float FLOOR_THICK = 0.3f;

        // === アセットパス ===
        private const string SCHOOL_PREFAB = "Assets/PurchasedAssets/JP_School classroom_V2/Prefabs/";
        private const string DOOR_PREFAB   = "Assets/PurchasedAssets/Doors_Vol_4/Prefabs/";

        // === スプライトパス（フォールバック用） ===
        private const string SPR_FLOOR = "Assets/Sprites/Floor_Wood.png";
        private const string SPR_WALL  = "Assets/Sprites/Wall_Cream.png";

        [MenuItem("脱出ゲーム/シーンを最新バージョンに適用")]
        public static void CreateLittleNightmareScene()
        {
            if (EditorApplication.isPlaying) return;
            if (EditorUtility.DisplayDialog("シーン適用 (v3.52)",
                "最新バージョンでシーンを再構築します。\n購入アセット・キャラクター・暗い雰囲気を適用します。", "適用", "キャンセル"))
            {
                CreateScene();
            }
        }

        public static void CreateScene()
        {
            Debug.Log("========== START SCENE SETUP v3.52 ==========");
            try
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                Debug.Log("[1/7] New Scene Created.");

                SetupCoreSystems();
                Debug.Log("[2/7] Core Systems.");

                SetupAtmosphere();
                Debug.Log("[3/7] Atmosphere (dark horror).");

                var player = CreatePlayer(new Vector3(-40f, 0.5f, HALL_DEPTH / 2f));
                Debug.Log($"[4/7] Player at {player.transform.position}");

                SetupCamera(player);
                Debug.Log("[5/7] Camera.");

                var root = new GameObject("SideViewMap");

                CreateHallway(root, "1F_Hallway", FLOOR_Y_1F);
                CreateHallway(root, "2F_Hallway", FLOOR_Y_2F);
                CreateHallway(root, "3F_Hallway", FLOOR_Y_3F);

                CreateStairwell(root, "Stairwell_East", 42f);

                CreateClassroom(root, "Room_1-1", new Vector3(-20f, 0f, HALL_DEPTH + 2f));

                CreateGoal(root, new Vector3(48f, 1f, HALL_DEPTH / 2f));

                CreateHallwayLights(root);

                Debug.Log("[6/7] Geometry & Props.");

                EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainGame.unity");
                Debug.Log("[7/7] Saved.");
                Debug.Log("========== SCENE SETUP v3.52 COMPLETE ==========");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"FATAL: {e.Message}\n{e.StackTrace}");
            }
        }

        // ================================================================
        // プレイヤー
        // ================================================================
        private static GameObject CreatePlayer(Vector3 pos)
        {
            var p = new GameObject("Player");
            p.tag = "Player";
            p.transform.position = pos;

            var cc = p.AddComponent<CharacterController>();
            cc.stepOffset = 0.6f; cc.slopeLimit = 55f;
            cc.center = V(0, 0.9f, 0); cc.height = 1.8f; cc.radius = 0.3f;

            var pc = p.AddComponent<PlayerController3D>();
            var pSo = new SerializedObject(pc); pSo.Update();
            pSo.FindProperty("walkSpeed").floatValue = 5.0f;
            pSo.FindProperty("runSpeed").floatValue  = 9.0f;
            pSo.FindProperty("groundCheckDistance").floatValue = 0.4f;
            pSo.ApplyModifiedProperties();

            // まずHazamaモデルを試す
            GameObject model = TryLoadGLBCharacter();
            if (model != null) {
                model.transform.SetParent(p.transform, false);
                model.transform.localPosition = Vector3.zero;
                MaterialFixer.FixMaterialsRecursively(model);
                Debug.Log("[Player] Hazama GLB loaded.");
            } else {
                Debug.LogWarning("[Player] Hazama not found. Creating visible capsule player.");
            }

            // 常にカプセルを作成（視認性確保、Hazamaがあっても当たり判定の参考になる）
            // Hazamaがロードできた場合はカプセルを非表示にする
            var capsule = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            capsule.name = "PlayerCapsule";
            capsule.transform.SetParent(p.transform, false);
            capsule.transform.localPosition = V(0, 0.9f, 0);
            capsule.transform.localScale = V(0.6f, 0.9f, 0.6f);
            Object.DestroyImmediate(capsule.GetComponent<Collider>()); // CharacterControllerがあるので不要
            // 明るい黄色で視認しやすくする
            capsule.GetComponent<Renderer>().sharedMaterial = MakeMat(new Color(1f, 0.9f, 0.2f));

            if (model != null) {
                // Hazamaがあればカプセルは非表示
                capsule.GetComponent<Renderer>().enabled = false;
            }

            // プレイヤーの上にポイントライトを配置（暗いシーンでも見える）
            var playerLight = new GameObject("PlayerLight");
            playerLight.transform.SetParent(p.transform, false);
            playerLight.transform.localPosition = V(0, 2.5f, 0);
            var pl = playerLight.AddComponent<Light>();
            pl.type = LightType.Point;
            pl.color = new Color(1f, 0.95f, 0.8f);
            pl.intensity = 1.5f;
            pl.range = 8f;
            pl.shadows = LightShadows.Soft;

            p.AddComponent<SimpleWalkAnimation>();
            Debug.Log($"[Player] Created at {pos} with capsule + light.");
            return p;
        }

        private static GameObject TryLoadGLBCharacter()
        {
            string[] guids = AssetDatabase.FindAssets("Hazama t:Model", new[] { "Assets/Models" });
            Debug.Log($"[Player] Hazama search: {guids.Length} results.");
            if (guids.Length == 0) return null;

            foreach (var g in guids) {
                string path = AssetDatabase.GUIDToAssetPath(g);
                var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (asset != null) {
                    var instance = PrefabUtility.InstantiatePrefab(asset) as GameObject;
                    if (instance != null) {
                        Debug.Log($"[Player] Loaded: {path}");
                        return instance;
                    }
                }
            }
            return null;
        }

        private static void BuildChibiCharacter(Transform parent)
        {
            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Body"; body.transform.SetParent(parent, false);
            body.transform.localPosition = V(0, 0.7f, 0);
            body.transform.localScale = V(0.5f, 0.7f, 0.3f);
            Object.DestroyImmediate(body.GetComponent<Collider>());
            body.GetComponent<Renderer>().sharedMaterial = MakeMat(new Color(0.15f, 0.15f, 0.2f));

            var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "Head"; head.transform.SetParent(parent, false);
            head.transform.localPosition = V(0, 1.35f, 0);
            head.transform.localScale = V(0.6f, 0.6f, 0.6f);
            Object.DestroyImmediate(head.GetComponent<Collider>());
            head.GetComponent<Renderer>().sharedMaterial = MakeMat(new Color(0.9f, 0.8f, 0.7f));

            var hood = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            hood.name = "Hood"; hood.transform.SetParent(head.transform, false);
            hood.transform.localScale = V(1.15f, 1.15f, 1.15f);
            hood.transform.localPosition = V(0, 0.05f, 0);
            Object.DestroyImmediate(hood.GetComponent<Collider>());
            hood.GetComponent<Renderer>().sharedMaterial = MakeMat(new Color(0.2f, 0.25f, 0.1f));
        }

        // ================================================================
        // カメラ（2.5Dサイドビュー）
        // ================================================================
        private static void SetupCamera(GameObject player)
        {
            var cam = UnityEngine.Camera.main;
            if (cam == null) {
                Debug.LogError("[Camera] Main Camera not found!");
                return;
            }

            cam.backgroundColor = new Color(0.01f, 0.01f, 0.02f);

            var cm = cam.GetComponent<CameraManager>();
            if (cm == null) cm = cam.gameObject.AddComponent<CameraManager>();

            // 既存のCinemachineカメラを削除
            var existing = Object.FindFirstObjectByType<Unity.Cinemachine.CinemachineCamera>();
            if (existing != null) Object.DestroyImmediate(existing.gameObject);

            // Cinemachineカメラ: 斜め上後方からプレイヤーを追う
            var vcamObj = new GameObject("CM vcam1");
            var vcam = vcamObj.AddComponent<Unity.Cinemachine.CinemachineCamera>();
            vcam.Follow = player.transform;
            vcam.LookAt = player.transform;
            vcam.Lens.FieldOfView = 50f;
            vcam.Lens.NearClipPlane = 0.1f;
            vcam.Lens.FarClipPlane = 500f;

            var composer = vcam.GetComponent<Unity.Cinemachine.CinemachinePositionComposer>();
            if (composer == null) composer = vcamObj.AddComponent<Unity.Cinemachine.CinemachinePositionComposer>();
            composer.TargetOffset = new Vector3(0, 2f, 0);   // プレイヤーの少し上を見る
            composer.CameraDistance = 15f;                     // 距離

            // PlayerController3Dにカメラ参照を設定
            var pc = player.GetComponent<PlayerController3D>();
            if (pc != null)
            {
                var pcSo = new SerializedObject(pc);
                pcSo.Update();
                pcSo.FindProperty("cameraTransform").objectReferenceValue = cam.transform;
                pcSo.ApplyModifiedProperties();
            }

            cm.hallwayCam = vcam;
            cm.SetTarget(player.transform);

            Debug.Log("[Camera] Cinemachine setup: follow + lookAt player, diagonal view.");
        }

        // ================================================================
        // 廊下生成
        // ================================================================
        private static void CreateHallway(GameObject root, string name, float floorY)
        {
            var h = new GameObject(name);
            h.transform.SetParent(root.transform, false);

            float halfLen = HALL_LENGTH / 2f;
            float zCenter = HALL_DEPTH / 2f;

            // 床 - 階段口（X=39.5〜44.5）を避けて分割（1F以外）
            float stairXMin = 39.5f;
            float stairXMax = 44.5f;
            float stairGap = stairXMax - stairXMin;

            if (floorY == FLOOR_Y_1F)
            {
                // 1Fは一枚床でOK
                var floor = Box("Floor", h.transform,
                    V(0, floorY, zCenter), V(HALL_LENGTH, FLOOR_THICK, HALL_DEPTH),
                    new Color(0.2f, 0.15f, 0.1f));
                floor.AddComponent<BoxCollider>();
                ApplyTexture(floor, SPR_FLOOR, 10f, 1.2f);
            }
            else
            {
                // 2F,3Fは階段口を空ける（左側 + 右側の2分割）
                float leftLen = stairXMin - (-halfLen);
                float leftCenter = (-halfLen + stairXMin) / 2f;
                var floorL = Box("Floor_L", h.transform,
                    V(leftCenter, floorY, zCenter), V(leftLen, FLOOR_THICK, HALL_DEPTH),
                    new Color(0.2f, 0.15f, 0.1f));
                floorL.AddComponent<BoxCollider>();
                ApplyTexture(floorL, SPR_FLOOR, leftLen / 10f, 1.2f);

                float rightLen = halfLen - stairXMax;
                float rightCenter = (stairXMax + halfLen) / 2f;
                var floorR = Box("Floor_R", h.transform,
                    V(rightCenter, floorY, zCenter), V(rightLen, FLOOR_THICK, HALL_DEPTH),
                    new Color(0.2f, 0.15f, 0.1f));
                floorR.AddComponent<BoxCollider>();
                ApplyTexture(floorR, SPR_FLOOR, rightLen / 10f, 1.2f);
            }

            // 天井
            BoxV("Ceiling", h.transform,
                V(0, floorY + WALL_HEIGHT, zCenter), V(HALL_LENGTH, 0.3f, HALL_DEPTH),
                new Color(0.15f, 0.15f, 0.15f));

            // 奥の壁
            var backWall = Box("BackWall", h.transform,
                V(0, floorY + WALL_HEIGHT / 2f, HALL_DEPTH), V(HALL_LENGTH, WALL_HEIGHT, 0.3f),
                new Color(0.25f, 0.22f, 0.2f));
            backWall.AddComponent<BoxCollider>();
            ApplyTexture(backWall, SPR_WALL, 10f, 1f);

            // 手前の壁（透明）
            var frontWall = Box("FrontWall_Transparent", h.transform,
                V(0, floorY + WALL_HEIGHT / 2f, -0.15f), V(HALL_LENGTH, WALL_HEIGHT, 0.3f),
                Color.clear);
            frontWall.AddComponent<BoxCollider>();
            MakeTransparent(frontWall, 0f);

            // 左壁・右壁
            var lw = Box("LeftWall", h.transform, V(-halfLen, floorY + WALL_HEIGHT / 2f, zCenter), V(0.3f, WALL_HEIGHT, HALL_DEPTH), new Color(0.2f, 0.18f, 0.16f));
            lw.AddComponent<BoxCollider>();
            var rw = Box("RightWall", h.transform, V(halfLen, floorY + WALL_HEIGHT / 2f, zCenter), V(0.3f, WALL_HEIGHT, HALL_DEPTH), new Color(0.2f, 0.18f, 0.16f));
            rw.AddComponent<BoxCollider>();

            // === 購入アセット配置 ===

            // ロッカー（奥の壁沿い）
            for (float x = -42f; x < -10f; x += 2.5f)
                Spawn(SCHOOL_PREFAB + "locker01_close.prefab", h.transform, V(x, floorY, HALL_DEPTH - 1.2f), V(0, 180, 0), Vector3.one);

            // 蛍光灯（天井付近、所々ON）- 不気味に間引き
            for (float x = -40f; x <= 40f; x += 20f)
            {
                // 3つに1つだけ点灯
                bool isOn = (Mathf.Abs(x) % 40 < 10);
                string lampPrefab = isOn ? "lamp01_1_on.prefab" : "lamp01_1.prefab";
                Spawn(SCHOOL_PREFAB + lampPrefab, h.transform, V(x, floorY + WALL_HEIGHT - 0.3f, zCenter), V(0, 0, 0), Vector3.one);
            }

            // 窓（奥の壁上部）
            for (float x = 5f; x <= 35f; x += 10f)
                Spawn(SCHOOL_PREFAB + "window01.prefab", h.transform, V(x, floorY + 1.5f, HALL_DEPTH - 0.3f), V(0, 180, 0), Vector3.one);

            // 掃除用具
            Spawn(SCHOOL_PREFAB + "broom01_1.prefab", h.transform, V(-8f, floorY, HALL_DEPTH - 1f), V(0, 15, 0), Vector3.one);
            Spawn(SCHOOL_PREFAB + "dustpan01.prefab", h.transform, V(-6f, floorY, HALL_DEPTH - 1f), Vector3.zero, Vector3.one);
            Spawn(SCHOOL_PREFAB + "trashbox01_gray1.prefab", h.transform, V(10f, floorY, HALL_DEPTH - 1f), Vector3.zero, Vector3.one);

            // 時計
            Spawn(SCHOOL_PREFAB + "clock01.prefab", h.transform, V(0f, floorY + WALL_HEIGHT - 0.8f, HALL_DEPTH - 0.2f), V(0, 180, 0), Vector3.one);

            Debug.Log($"[Hallway] '{name}' Y={floorY}");
        }

        // ================================================================
        // 教室生成
        // ================================================================
        private static void CreateClassroom(GameObject root, string name, Vector3 pos)
        {
            var r = new GameObject(name);
            r.transform.SetParent(root.transform, false);
            r.transform.position = pos;

            float roomW = 30f, roomD = 24f, roomH = 5f;

            // 床
            var floor = Box("Floor", r.transform, V(0, 0, roomD / 2f), V(roomW, FLOOR_THICK, roomD), new Color(0.3f, 0.22f, 0.15f));
            floor.AddComponent<BoxCollider>();
            ApplyTexture(floor, SPR_FLOOR, 4f, 3f);

            // 壁
            BoxV("Ceiling", r.transform, V(0, roomH, roomD / 2f), V(roomW, 0.3f, roomD), new Color(0.2f, 0.2f, 0.2f));
            var wBack  = Box("Wall_Back",  r.transform, V(0, roomH / 2f, roomD),        V(roomW, roomH, 0.3f), new Color(0.3f, 0.28f, 0.25f)); wBack.AddComponent<BoxCollider>();
            var wFront = Box("Wall_Front", r.transform, V(0, roomH / 2f, 0),             V(roomW, roomH, 0.3f), new Color(0.3f, 0.28f, 0.25f)); wFront.AddComponent<BoxCollider>();
            var wLeft  = Box("Wall_Left",  r.transform, V(-roomW / 2f, roomH / 2f, roomD / 2f), V(0.3f, roomH, roomD), new Color(0.28f, 0.25f, 0.22f)); wLeft.AddComponent<BoxCollider>();
            var wRight = Box("Wall_Right", r.transform, V(roomW / 2f, roomH / 2f, roomD / 2f),  V(0.3f, roomH, roomD), new Color(0.28f, 0.25f, 0.22f)); wRight.AddComponent<BoxCollider>();

            // === 購入アセットで教室を埋める ===

            // 黒板
            Spawn(SCHOOL_PREFAB + "blackboard01_1.prefab", r.transform, V(0, 1.2f, roomD - 0.5f), V(0, 180, 0), Vector3.one * 1.2f);

            // 机と椅子（6列×5行）
            for (int row = 0; row < 5; row++) {
                for (int col = 0; col < 6; col++) {
                    float x = (col - 2.5f) * 2.5f;
                    float z = 3f + row * 3.5f;
                    Spawn(SCHOOL_PREFAB + "desk01_1.prefab", r.transform, V(x, 0, z), Vector3.zero, Vector3.one);
                    Spawn(SCHOOL_PREFAB + "chair01_1.prefab", r.transform, V(x, 0, z - 0.5f), Vector3.zero, Vector3.one);
                }
            }

            // 教卓
            Spawn(SCHOOL_PREFAB + "desk02_1.prefab", r.transform, V(0, 0, roomD - 3f), V(0, 180, 0), Vector3.one * 1.3f);

            // 蛍光灯（天井 - 半分消灯で不気味に）
            Spawn(SCHOOL_PREFAB + "lamp02_on.prefab", r.transform, V(-5f, roomH - 0.3f, roomD / 2f), Vector3.zero, Vector3.one);
            Spawn(SCHOOL_PREFAB + "lamp02.prefab", r.transform, V(5f, roomH - 0.3f, roomD / 2f), Vector3.zero, Vector3.one);

            // カーテン
            Spawn(SCHOOL_PREFAB + "curtains01.prefab", r.transform, V(-roomW / 2f + 1f, 1.5f, roomD / 2f), V(0, 90, 0), Vector3.one);

            // スピーカー
            Spawn(SCHOOL_PREFAB + "speaker01_1.prefab", r.transform, V(0, roomH - 0.5f, roomD - 0.3f), V(0, 180, 0), Vector3.one);

            // 照明（暗めのポイントライト1つだけ）
            CreateLight(r.transform, V(-5f, roomH - 0.5f, roomD / 2f), new Color(0.8f, 0.7f, 0.5f), 3f, 20f);

            // ドア（引き戸アセット）
            CreateClassroomDoor(r.transform, V(-8f, 0, -0.2f), name.Replace("Room_", ""));

            Debug.Log($"[Classroom] '{name}' at {pos}");
        }

        // ================================================================
        // 階段
        // ================================================================
        private static void CreateStairwell(GameObject root, string name, float xPos)
        {
            var s = new GameObject(name);
            s.transform.SetParent(root.transform, false);

            float zCenter = HALL_DEPTH / 2f;
            float stairDepth = HALL_DEPTH; // 廊下の幅いっぱい

            // 1F→2F: スロープ型（CharacterControllerで歩ける）
            CreateStairRamp(s.transform, "Stairs_1F_2F", xPos, FLOOR_Y_1F, FLOOR_Y_2F, zCenter, stairDepth);

            // 2F→3F
            CreateStairRamp(s.transform, "Stairs_2F_3F", xPos, FLOOR_Y_2F, FLOOR_Y_3F, zCenter, stairDepth);

            // 階段室の壁（左右）
            for (float fy = FLOOR_Y_1F; fy <= FLOOR_Y_3F; fy += FLOOR_Y_2F - FLOOR_Y_1F)
            {
                if (fy == FLOOR_Y_3F) break; // 最上階は壁不要
                var wallL = Box("StairWall_L", s.transform, V(xPos - 3f, fy + 3f, zCenter), V(0.3f, 6f, stairDepth), new Color(0.22f, 0.2f, 0.18f));
                wallL.AddComponent<BoxCollider>();
                var wallR = Box("StairWall_R", s.transform, V(xPos + 3f, fy + 3f, zCenter), V(0.3f, 6f, stairDepth), new Color(0.22f, 0.2f, 0.18f));
                wallR.AddComponent<BoxCollider>();
            }

            // 階段照明
            CreateLight(s.transform, V(xPos, FLOOR_Y_1F + 3f, zCenter), new Color(0.6f, 0.4f, 0.3f), 2f, 10f);
            CreateLight(s.transform, V(xPos, FLOOR_Y_2F + 3f, zCenter), new Color(0.6f, 0.4f, 0.3f), 2f, 10f);

            Debug.Log($"[Stairwell] '{name}' at X={xPos}");
        }

        /// <summary>
        /// スロープ型の階段（CharacterControllerで歩いて上れる）
        /// slopeLimit=55なので45度以下の傾斜にする
        /// </summary>
        private static void CreateStairRamp(Transform parent, string name, float xPos, float fromY, float toY, float zCenter, float depth)
        {
            var group = new GameObject(name);
            group.transform.SetParent(parent, false);

            float rise = toY - fromY;    // 6
            float run = 5f;              // X方向5m
            float rampLen = Mathf.Sqrt(rise * rise + run * run);
            float angle = Mathf.Atan2(rise, run) * Mathf.Rad2Deg; // ~50度→もっと緩やかに

            // 傾斜を45度以下にするためrunを長くする
            float safeRun = rise * 1.2f; // 45度弱にする (rise/run = 0.83 → ~40度)
            float safeLen = Mathf.Sqrt(rise * rise + safeRun * safeRun);
            float safeAngle = Mathf.Atan2(rise, safeRun) * Mathf.Rad2Deg;

            // スロープ本体
            var ramp = Box("Ramp", group.transform,
                V(xPos, fromY + rise / 2f, zCenter),
                V(safeLen, 0.3f, depth * 0.5f),
                new Color(0.3f, 0.25f, 0.2f));
            ramp.transform.localRotation = Quaternion.Euler(0, 0, safeAngle);
            ramp.AddComponent<BoxCollider>();

            // ステップ表現（段差なし、ビジュアルのみ + コリジョン補助）
            int steps = 12;
            float stepRunX = safeRun / steps;
            float stepRise = rise / steps;
            for (int i = 0; i < steps; i++)
            {
                float x = xPos - safeRun / 2f + i * stepRunX + stepRunX / 2f;
                float y = fromY + i * stepRise;
                var step = Box($"Step_{i}", group.transform,
                    V(x, y, zCenter),
                    V(stepRunX * 1.05f, 0.15f, depth * 0.5f),
                    new Color(0.28f, 0.23f, 0.2f));
                step.AddComponent<BoxCollider>();
            }

            // 手すり風の壁
            var rail = Box("Handrail", group.transform,
                V(xPos, fromY + rise / 2f, zCenter + depth * 0.28f),
                V(safeLen, 1.2f, 0.1f),
                new Color(0.15f, 0.12f, 0.1f));
            rail.transform.localRotation = Quaternion.Euler(0, 0, safeAngle);
        }

        // ================================================================
        // 照明（暗い廊下 - 恐怖感）
        // ================================================================
        private static void CreateHallwayLights(GameObject root)
        {
            var lightsObj = new GameObject("Lights");
            lightsObj.transform.SetParent(root.transform, false);

            float zCenter = HALL_DEPTH / 2f;

            // Directional Light を月光風に暗く
            var dirLight = Object.FindFirstObjectByType<Light>();
            if (dirLight != null)
            {
                dirLight.color = new Color(0.3f, 0.35f, 0.5f); // 青白い月光
                dirLight.intensity = 0.3f;  // 暗め
                dirLight.transform.rotation = Quaternion.Euler(50f, -30f, 0);
                dirLight.shadows = LightShadows.Soft;
            }

            // 各階にまばらなポイントライト（不気味な間隔）
            float[] floorYs = { FLOOR_Y_1F, FLOOR_Y_2F, FLOOR_Y_3F };
            foreach (float floorY in floorYs)
            {
                // 廊下のライトは20m間隔で暗め
                for (float x = -40f; x <= 40f; x += 20f)
                {
                    CreateLight(lightsObj.transform,
                        V(x, floorY + WALL_HEIGHT - 0.5f, zCenter),
                        new Color(0.9f, 0.7f, 0.4f), // 暖色系だが暗い
                        2.5f, 12f);
                }
            }

            Debug.Log("[Lights] Dark hallway lights.");
        }

        private static void CreateLight(Transform parent, Vector3 pos, Color color, float intensity, float range)
        {
            var lightObj = new GameObject("PointLight");
            lightObj.transform.SetParent(parent, false);
            lightObj.transform.localPosition = pos;
            var light = lightObj.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.None;
        }

        // ================================================================
        // ゴール
        // ================================================================
        private static void CreateGoal(GameObject root, Vector3 pos)
        {
            var g = Box("Goal_SchoolGate", root.transform, pos, V(2, 4, 4), new Color(0.5f, 0.1f, 0.1f));
            var col = g.AddComponent<BoxCollider>();
            col.isTrigger = true;
            g.AddComponent<EndingSceneController>();
            CreateLight(root.transform, pos + V(0, 3, 0), new Color(1f, 0.2f, 0.2f), 3f, 8f);
            Debug.Log("[Goal] created.");
        }

        // ================================================================
        // ドア＆ポータル
        // ================================================================
        private static void CreateClassroomDoor(Transform parent, Vector3 pos, string id)
        {
            // 購入アセットのドアを使う
            var door = Spawn(SCHOOL_PREFAB + "door01_A.prefab", parent, pos, Vector3.zero, Vector3.one * 1.5f);
            if (door == null) {
                // フォールバック: プリミティブドア
                door = new GameObject("Door_" + id);
                door.transform.SetParent(parent, false);
                door.transform.localPosition = pos;
                Box("DoorPanel", door.transform, V(0, 1.2f, 0), V(1.8f, 2.2f, 0.08f), new Color(0.35f, 0.25f, 0.15f));
            }

            var bc = door.GetComponent<BoxCollider>();
            if (bc == null) bc = door.AddComponent<BoxCollider>();
            bc.size = V(2.5f, 3f, 1.5f);
            bc.center = V(0, 1.2f, 0);

            var rp = door.AddComponent<RoomPortal>();
            rp.interactionDistance = 3f;
            rp.isEnteringRoom = true;

            var io = door.AddComponent<InteractableObject>();
            io.displayName = id + "組";
        }

        // ================================================================
        // ユーティリティ
        // ================================================================
        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        private static Material MakeMat(Color c) =>
            new Material(Shader.Find("Standard")) { color = c };

        private static GameObject Box(string n, Transform p, Vector3 pos, Vector3 s, Color c)
        {
            var o = GameObject.CreatePrimitive(PrimitiveType.Cube); o.name = n;
            o.transform.SetParent(p, false); o.transform.localPosition = pos; o.transform.localScale = s;
            o.GetComponent<Renderer>().sharedMaterial = MakeMat(c);
            return o;
        }

        private static void BoxV(string n, Transform p, Vector3 pos, Vector3 s, Color c)
        {
            var o = Box(n, p, pos, s, c); Object.DestroyImmediate(o.GetComponent<BoxCollider>());
        }

        private static GameObject Spawn(string path, Transform p, Vector3 pos, Vector3 rot, Vector3 scale)
        {
            var pf = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (pf == null) {
                Debug.LogWarning($"[Spawn] NOT FOUND: {path}");
                return null;
            }
            var i = PrefabUtility.InstantiatePrefab(pf) as GameObject;
            if (i == null) return null;
            i.transform.SetParent(p, false);
            i.transform.localPosition = pos;
            i.transform.localEulerAngles = rot;
            i.transform.localScale = scale;
            MaterialFixer.FixMaterialsRecursively(i);
            return i;
        }

        private static void ApplyTexture(GameObject obj, string texPath, float tilingX, float tilingY)
        {
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            if (tex == null) return;
            var r = obj.GetComponent<Renderer>();
            if (r == null) return;
            r.sharedMaterial.mainTexture = tex;
            r.sharedMaterial.mainTextureScale = new Vector2(tilingX, tilingY);
        }

        private static void MakeTransparent(GameObject obj, float alpha)
        {
            var r = obj.GetComponent<Renderer>();
            if (r == null) return;
            var mat = new Material(Shader.Find("Standard"));
            mat.SetFloat("_Mode", 3);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
            mat.color = new Color(1, 1, 1, alpha);
            r.sharedMaterial = mat;
        }

        private static void SetupAtmosphere()
        {
            // 暗い・不気味な雰囲気
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogColor = new Color(0.02f, 0.02f, 0.04f); // ほぼ黒
            RenderSettings.fogDensity = 0.035f; // 中程度のフォグ
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.06f, 0.06f, 0.08f); // 非常に暗いアンビエント
        }

        private static void SetupCoreSystems()
        {
            if (Object.FindFirstObjectByType<GameManager>() != null) return;
            new GameObject("_Systems").AddComponent<GameManager>().gameObject.AddComponent<FlagManager>();
            var c = new GameObject("Canvas");
            c.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            c.AddComponent<CanvasScaler>(); c.AddComponent<GraphicRaycaster>(); c.AddComponent<UIManager>();
        }
    }
}
