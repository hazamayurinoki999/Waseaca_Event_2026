using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using EscapeGame.Core;
using EscapeGame.UI;
using EscapeGame.NPC;
using EscapeGame.Player;
using EscapeGame.Exploration;
using EscapeGame.Camera;
using UnityEngine.UI; // 追加: CanvasScaler, GraphicRaycaster用
using System.Collections.Generic;

namespace EscapeGame.Editor
{

    /// <summary>
    /// リトルナイトメア風のシーンセットアップ (v3.32)
    /// 
    /// 更新内容:
    /// 1. 階段修正: メッシュランプの頂点計算を修正（フライト2が壁になっていたバグを修正）
    /// 2. 教室拡張: 36m四方へ拡大、壁コライダーの確実な生成
    /// 3. カメラ: 教室専用カメラ(RoomCameraController)の自動セットアップ
    /// 4. キャラ: ちびキャラ（2頭身・緑チュニック）、GLB読み込み対応
    /// </summary>
    public class LittleNightmareStyleSetup
    {
        private const string ASSET_PATH = "Assets/PurchasedAssets/JP_School classroom_V2/Prefabs/";
        private const string TEX_PATH   = "Assets/PurchasedAssets/JP_School classroom_V2/Textures/";
        
        private const float FLOOR_H = 8f; 
        private const float HALL_W  = 100f; 
        private const float HALL_D  = 14f;

        [MenuItem("脱出ゲーム/🌙 リトルナイトメア風シーン作成")]
        public static void CreateLittleNightmareScene()
        {
            if (EditorApplication.isPlaying) return;
            if (EditorUtility.DisplayDialog("シーン作成 (v3.32)", 
                "階段バグ修正・広くなった教室・GLBキャラ対応版", "作成", "キャンセル"))
            {
                CreateScene();
            }
        }

        private static void CreateScene()
        {
            EnsureDoorPrefabHasCollider();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            SetupCoreSystems();
            SetupAtmosphere(); 
            
            var player = CreatePlayer(new Vector3(-45f, 1.0f, -3f));
            SetupCamera(player);

            var roomEntrances = new Dictionary<string, Transform>();
            var hallwayDoors  = new Dictionary<string, GameObject>();

            // 1F〜3F 廊下生成
            for (int f = 1; f <= 3; f++) {
                var fObj = new GameObject($"{f}F_Hallway");
                fObj.transform.position = new Vector3(0, (f - 1) * FLOOR_H, 0);
                BuildHallway(fObj.transform, f, hallwayDoors);
            }

            // 部屋生成
            for (int f = 1; f <= 3; f++) {
                for (int r = 1; r <= 3; r++) {
                    string id = $"{f}-{r}";
                    var roomObj = new GameObject($"Room_{id}");
                    // 部屋の配置を少し離す（カメラの干渉を防ぐため）
                    var roomPos = new Vector3(f * 200f + r * 100f, 1000f, 0); 
                    roomEntrances[id] = BuildPuzzleRoom(roomObj.transform, roomPos, id, 
                        hallwayDoors.ContainsKey(id) ? hallwayDoors[id] : null, player);
                }
            }

            // ドアとポータルのリンク
            foreach (var kvp in hallwayDoors) {
                if (roomEntrances.ContainsKey(kvp.Key)) {
                    var portal = kvp.Value.GetComponent<RoomPortal>();
                    if (portal != null) {
                        portal.targetPoint = roomEntrances[kvp.Key];
                        portal.isEnteringRoom = true;
                    }
                }
            }

            EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainGame.unity");
            Debug.Log("✅ v3.32: 階段形状修正完了、教室拡張、GLB対応");
        }

        // ================================================================
        // 廊下 & 階段
        // ================================================================
        private static void BuildHallway(Transform parent, int floor, Dictionary<string, GameObject> doorLib)
        {
            float stairXStart = 10f;
            float stairXEnd   = 22f;
            Color floorC = new Color(0.12f, 0.12f, 0.15f);
            
            // 床
            if (floor == 1) {
                var f1 = Box("Floor_1F", parent, V(0, -0.15f, 0), V(HALL_W, 0.3f, HALL_D), floorC);
                ApplyTex(f1, TEX_PATH + "classroom_floor01_7.png", new Vector2(20f, 3f));
            } else {
                float leftW = HALL_W/2 + stairXStart;
                var fl = Box("Floor_L", parent, V(-HALL_W/2 + leftW/2, -0.15f, 0), V(leftW, 0.3f, HALL_D), floorC);
                ApplyTex(fl, TEX_PATH + "classroom_floor01_7.png", new Vector2(leftW/5f, 3f));
                float rightW = HALL_W/2 - stairXEnd;
                var fr = Box("Floor_R", parent, V(HALL_W/2 - rightW/2, -0.15f, 0), V(rightW, 0.3f, HALL_D), floorC);
                ApplyTex(fr, TEX_PATH + "classroom_floor01_7.png", new Vector2(rightW/5f, 3f));
            }

            if (floor == 3) Box("Roof", parent, V(0, 8f, 0), V(HALL_W, 0.3f, HALL_D), floorC);

            // 壁
            float backZ = HALL_D/2 - 0.25f;
            Box("BackWall",  parent, V(0, 4f, backZ), V(HALL_W, 10f, 0.5f), new Color(0.18f, 0.18f, 0.22f));
            Box("EndWall_L", parent, V(-50f, 4f, 0), V(1f, 10f, HALL_D), new Color(0.15f, 0.15f, 0.18f));
            Box("EndWall_R", parent, V(50f, 4f, 0), V(1f, 10f, HALL_D), new Color(0.15f, 0.15f, 0.18f));
            var fw = Box("FrontWall", parent, V(0, 4f, -HALL_D/2 - 1f), V(HALL_W, 30f, 1f), Color.white);
            fw.GetComponent<MeshRenderer>().enabled = false;

            // ドア
            float doorZ = backZ - 0.3f;
            float[] doorX = { -35f, -10f, 38f };
            for (int i = 0; i < 3; i++) {
                string id = $"{floor}-{i+1}";
                var d = CreateDoor(parent, V(doorX[i], 0, doorZ), id);
                if (d != null) { 
                    doorLib[id] = d; 
                    MakeSign(parent, V(doorX[i]-2.8f, 5f, doorZ-1.2f), id); 
                }
            }

            PopulateAssets(parent, floor, doorZ);
            BuildMeshRampStairwell(parent, floor);
        }

        private static void PopulateAssets(Transform parent, int floor, float wallZ)
        {
            // 廊下のアセット配置（既存と同じ）
            float lockerZ = wallZ - 0.8f;
            for (float x = -45f; x < -15f; x += 4f)
                Spawn(ASSET_PATH+"locker01_close.prefab", parent, V(x,0,lockerZ), V(0,180,0), Vector3.one*1.2f);
            for (float x = 28f; x < 48f; x += 4f)
                Spawn(ASSET_PATH+"locker01_close.prefab", parent, V(x,0,lockerZ), V(0,180,0), Vector3.one*1.2f);
            
            for (float x = -40f; x < 45f; x += 15f) {
                if (x > 8f && x < 24f) continue;
                var lg = new GameObject("CLight"); lg.transform.SetParent(parent, false);
                lg.transform.localPosition = V(x, 7.5f, 0);
                var l = lg.AddComponent<Light>(); l.type = LightType.Point; l.range = 30f; l.intensity = 1.4f; l.color = new Color(0.6f, 1f, 0.6f);
                Spawn(ASSET_PATH+"lamp02.prefab", parent, V(x,7.8f,0), Vector3.zero, Vector3.one*1.5f);
            }
        }

        // ================================================================
        // 階段 (Mesh Ramp)
        // ================================================================
        private static void BuildMeshRampStairwell(Transform parent, int floor)
        {
            Color stepC = new Color(0.35f, 0.30f, 0.25f);
            Color landC = new Color(0.30f, 0.26f, 0.22f);
            Color railC = new Color(0.06f, 0.06f, 0.06f);

            float rampW = 4f; float rampRise = 4f; float rampRun = 10f; float rampThick = 0.5f;
            float slopeAngle = Mathf.Atan2(rampRise, rampRun) * Mathf.Rad2Deg;

            // ========== フライト1 (Z=-3 → Z=+7, Y=0 → Y=4) 奥へ上る ==========
            float f1_cx = 13f; float f1_z0 = -3f;
            CreateWedgeRamp("Ramp1", parent, V(f1_cx - rampW/2, 0, f1_z0), rampW, rampRun, rampRise, rampThick, true, stepC);

            // 装飾ステップ
            int numSteps = 20;
            for (int i=0; i<numSteps; i++) {
                float t = (float)i/numSteps;
                BoxV($"V1_{i}", parent, V(f1_cx, t*rampRise+0.1f, f1_z0 + t*rampRun + rampRun/numSteps/2), 
                    V(rampW-0.05f, 0.15f, rampRun/numSteps-0.02f), stepC);
            }

            // 手摺
            float railH = 1.0f; float railLen = Mathf.Sqrt(rampRise*rampRise + rampRun*rampRun);
            BoxR("R1L", parent, V(f1_cx-rampW/2-0.05f, rampRise/2+railH/2, f1_z0+rampRun/2), V(0.06f,railH,railLen), railC, -slopeAngle);
            BoxR("R1R", parent, V(f1_cx+rampW/2+0.05f, rampRise/2+railH/2, f1_z0+rampRun/2), V(0.06f,railH,railLen), railC, -slopeAngle);

            // ========== 踊り場 ==========
            float landZ_start = f1_z0 + rampRun; // =7
            float landDepth = 3f;
            Box("Landing", parent, V(16f, 4f, landZ_start + landDepth/2), V(12f, 0.3f, landDepth), landC);
            Box("LandRail", parent, V(16f, 4.6f, landZ_start+landDepth-0.05f), V(12f, 1f, 0.08f), railC);

            // ========== フライト2 (Z=10 → Z=0, Y=4 → Y=8) 手前へ上る ==========
            // ★重要修正: 前回のバグはここで頂点計算をミスしていた★
            float f2_cx = 19f; float f2_z0 = landZ_start + landDepth; // =10
            
            // ascendPositiveZ=false を指定 → Zマイナス方向に上る
            CreateWedgeRamp("Ramp2", parent, V(f2_cx - rampW/2, 4f, f2_z0), rampW, rampRun, rampRise, rampThick, false, stepC);

            // 装飾ステップ
            for (int i=0; i<numSteps; i++) {
                float t = (float)i/numSteps;
                BoxV($"V2_{i}", parent, V(f2_cx, 4f + t*rampRise+0.1f, f2_z0 - (t*rampRun + rampRun/numSteps/2)), 
                     V(rampW-0.05f, 0.15f, rampRun/numSteps-0.02f), stepC);
            }

            // 手摺
            BoxR("R2L", parent, V(f2_cx-rampW/2-0.05f, 4f+rampRise/2+railH/2, f2_z0-rampRun/2), V(0.06f,railH,railLen), railC, slopeAngle);
            BoxR("R2R", parent, V(f2_cx+rampW/2+0.05f, 4f+rampRise/2+railH/2, f2_z0-rampRun/2), V(0.06f,railH,railLen), railC, slopeAngle);

            // ブリッジ
            float topZ = f2_z0 - rampRun;
            Box("Bridge", parent, V(22f, 8f, topZ), V(4f, 0.3f, rampW+2f), landC);
        }

        private static void CreateWedgeRamp(string name, Transform parent, Vector3 startCorner, 
            float w, float run, float h, float t, bool ascendPosZ, Color c)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            go.transform.localPosition = startCorner;

            // 頂点生成: 
            // ascendPosZ=true  (奥へ上る): 手前(Z=0)が低、奥(Z=run)が高
            // ascendPosZ=false (手前へ上る): 手前(Z=0)が高、奥(Z=-run)が低
            
            Vector3[] v;
            if (ascendPosZ) {
                // ローカル座標系: Z=0～run
                v = new Vector3[] {
                    new Vector3(0, -t, 0), new Vector3(w, -t, 0), new Vector3(0, 0, 0), new Vector3(w, 0, 0),
                    new Vector3(0, h-t, run), new Vector3(w, h-t, run), new Vector3(0, h, run), new Vector3(w, h, run)
                };
            } else {
                // ローカル座標系: Z=0～-run
                // v3.32修正: Z=0 (Start) が Low, Z=-run (End) が High
                float r = -run;
                v = new Vector3[] {
                    new Vector3(0, -t, 0), new Vector3(w, -t, 0), new Vector3(0, 0, 0), new Vector3(w, 0, 0),
                    new Vector3(0, h-t, r), new Vector3(w, h-t, r), new Vector3(0, h, r), new Vector3(w, h, r)
                };
            }

            int[] tris = { 
                2,6,3, 3,6,7, // Top
                0,1,4, 1,5,4, // Bottom
                0,2,1, 1,2,3, // Front
                4,5,6, 5,7,6, // Back
                0,4,2, 2,4,6, // Left
                1,3,5, 3,7,5  // Right
            };

            var mesh = new Mesh(); mesh.vertices = v; mesh.triangles = tris;
            mesh.RecalculateNormals(); mesh.RecalculateBounds();

            go.AddComponent<MeshFilter>().mesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.material = new Material(Shader.Find("Standard")) { color = c };
            mr.enabled = false; // 視覚は非表示
            go.AddComponent<MeshCollider>().sharedMesh = mesh;
        }

        // ================================================================
        // 教室 (36m x 36m)
        // ================================================================
        private static Transform BuildPuzzleRoom(Transform parent, Vector3 pos, string id, 
            GameObject hallwayDoor, GameObject player)
        {
            parent.position = pos;

            // 床: 36m x 36m, 厚さ5m, 上面Y=0
            var floor = Box("RoomFloor", parent, V(0, -2.5f, 0), V(36f, 5f, 36f), new Color(0.15f, 0.12f, 0.1f));
            ApplyTex(floor, TEX_PATH + "classroom_floor01_7.png", new Vector2(8f, 8f));

            // 壁 (36m四方を囲む)
            Color wallC = new Color(0.18f, 0.16f, 0.14f);
            float wallDist = 18f;
            Box("Wall_N", parent, V(0, 3f, wallDist),   V(36f, 6f, 0.5f), wallC);
            Box("Wall_S", parent, V(0, 3f, -wallDist),  V(36f, 6f, 0.5f), wallC);
            Box("Wall_E", parent, V(wallDist, 3f, 0),   V(0.5f, 6f, 36f), wallC);
            Box("Wall_W", parent, V(-wallDist, 3f, 0),  V(0.5f, 6f, 36f), wallC);
            Box("Ceiling", parent, V(0, 5.8f, 0),       V(36f, 0.2f, 36f), new Color(0.2f, 0.2f, 0.22f));

            // 教室アセット (中央に配置)
            Spawn(ASSET_PATH + "classroom01_8x10x3.5m.prefab", parent, Vector3.zero, Vector3.zero, Vector3.one);

            // 机と椅子 (6x5)
            for (int row = 0; row < 5; row++) {
                for (int col = 0; col < 6; col++) {
                    float dx = -6f + col * 2.5f;
                    float dz = -5f + row * 2.5f;
                    Spawn(ASSET_PATH+"desk01_1.prefab", parent, V(dx,0,dz), Vector3.zero, Vector3.one);
                    Spawn(ASSET_PATH+"chair01_1.prefab", parent, V(dx,0,dz-0.4f), Vector3.zero, Vector3.one);
                }
            }
            // 黒板 (見える位置に移動)
            Spawn(ASSET_PATH+"blackboard01_1.prefab", parent, V(0, 1.5f, 10.5f), V(0,180,0), Vector3.one);

            // 出口
            if (hallwayDoor != null) {
                var ex = Spawn(ASSET_PATH+"door01_B.prefab", parent, V(0, 0, -11.5f), V(0,180,0), Vector3.one*2.2f);
                if (ex != null) {
                    var rp = ex.AddComponent<RoomPortal>();
                    rp.targetPoint = hallwayDoor.transform;
                    rp.interactionDistance = 10f;
                    rp.isEnteringRoom = false; // 廊下へ戻る
                    
                    // 出口ターゲット: 廊下の床より少し上 (Y=0.1) を指定して落下防止
                    // targetPointはHallwayDoorそのままだとY=0なので、廊下Door生成時にSpawnPointを作っておくのがベストだが
                    // ここではRoomPortalの仕様上、Transformをそのまま使うので
                    // Hallway生成時にDoorの位置をY=0にしているなら、PlayerController.ResetVelocity()が効くはず。
                }
            }

            // スポーン地点 (床の上)
            var sp = new GameObject("SpawnPoint");
            sp.transform.SetParent(parent, false);
            sp.transform.localPosition = V(0, 0.1f, -8f);

            // 部屋カメラのセットアップ
            var camCtrl = parent.gameObject.AddComponent<RoomCameraController>();
            camCtrl.enabled = false; // 初期無効
            // パラメータ調整
            camCtrl.targetOffset = new Vector3(0, 1.5f, 0);
            camCtrl.minDistance = 3f;
            camCtrl.maxDistance = 20f;
            camCtrl.target = player.transform; // ターゲット事前設定

            return sp.transform;
        }

        // ================================================================
        // プレイヤー & カメラ
        // ================================================================
        private static GameObject CreatePlayer(Vector3 pos)
        {
            var p = new GameObject("Player");
            p.tag = "Player";
            p.transform.position = pos;
            Debug.Log($"[Setup] Player root created at {pos}");

            var cc = p.AddComponent<CharacterController>();
            cc.stepOffset = 0.6f; cc.slopeLimit = 55f;
            cc.center = V(0, 0.9f, 0); cc.height = 1.8f; cc.radius = 0.3f;

            var pc = p.AddComponent<PlayerController3D>();
            var pSo = new SerializedObject(pc); pSo.Update();
            pSo.FindProperty("walkSpeed").floatValue = 5.0f;
            pSo.FindProperty("runSpeed").floatValue  = 9.0f;
            pSo.FindProperty("groundCheckDistance").floatValue = 0.4f;
            pSo.ApplyModifiedProperties();

            // GLB モデル or ちびキャラ
            GameObject model = TryLoadGLBCharacter();
            if (model != null) {
                // モデルが見つかった場合
                model.transform.SetParent(p.transform, false);
                model.transform.localPosition = Vector3.zero;
                Debug.Log("[Setup] GLB Character loaded successfully.");
            } else {
                // フォールバック: ちびキャラ
                Debug.Log("[Setup] GLB Character NOT found or failed. Building Chibi Character.");
                BuildChibiCharacter(p.transform);
            }

            p.AddComponent<SimpleWalkAnimation>();
            return p;
        }

        private static GameObject TryLoadGLBCharacter()
        {
            // Assets/Models 以下の Hazama を探す
            string[] guids = AssetDatabase.FindAssets("Hazama t:Model", new[] { "Assets/Models" });
            if (guids.Length == 0) {
                Debug.LogWarning("[Setup] 'Hazama' model not found in Assets/Models.");
                return null;
            }

            foreach (var g in guids) {
                string path = AssetDatabase.GUIDToAssetPath(g);
                Debug.Log($"[Setup] Found model candidate: {path}");
                var aset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (aset != null) {
                    var instance = PrefabUtility.InstantiatePrefab(aset) as GameObject;
                    if (instance != null) {
                         // スケール調整が必要な場合があるためログ出力
                         Debug.Log($"[Setup] Instantiated {instance.name}. Scale: {instance.transform.localScale}");
                         return instance;
                    }
                }
            }
            return null;
        }

        private static GameObject BuildChibiCharacter(Transform parent)
        {
            var vis = new GameObject("AnimeBody");
            vis.transform.SetParent(parent, false);

            // ちびキャラ: 2頭身 (Total Height ~1.6m, Head 0.8m, Body 0.8m)
            Color skin = new Color(0.96f, 0.85f, 0.78f);
            Color hair = new Color(0.2f, 0.1f, 0.05f); // Dark Brown
            Color tunic = new Color(0.1f, 0.4f, 0.2f); // Green Tunic
            Color belt  = new Color(0.4f, 0.25f, 0.1f);

            // Head (Big!)
            Prim("Head", vis, PrimitiveType.Sphere, V(0, 1.3f, 0), V(0.6f, 0.55f, 0.55f), skin);
            
            // Eyes
            Prim("EyeL", vis, PrimitiveType.Sphere, V(-0.12f, 1.25f, 0.22f), V(0.15f, 0.15f, 0.05f), Color.black);
            Prim("EyeR", vis, PrimitiveType.Sphere, V(0.12f, 1.25f, 0.22f), V(0.15f, 0.15f, 0.05f), Color.black);
            
            // Hair
            Prim("Hair", vis, PrimitiveType.Sphere, V(0, 1.45f, -0.05f), V(0.65f, 0.5f, 0.6f), hair);
            Prim("Bangs", vis, PrimitiveType.Cube, V(0, 1.55f, 0.2f), V(0.55f, 0.15f, 0.1f), hair);

            // Body (Short)
            Prim("Torso", vis, PrimitiveType.Cube, V(0, 0.65f, 0), V(0.4f, 0.7f, 0.3f), tunic);
            Prim("Belt", vis, PrimitiveType.Cube, V(0, 0.5f, 0), V(0.42f, 0.1f, 0.32f), belt);

            // Arms (Short)
            Prim("Arm_L", vis, PrimitiveType.Capsule, V(-0.25f, 0.7f, 0), V(0.12f, 0.45f, 0.12f), tunic);
            Prim("Arm_R", vis, PrimitiveType.Capsule, V(0.25f, 0.7f, 0), V(0.12f, 0.45f, 0.12f), tunic);

            // Legs
            Prim("Leg_L", vis, PrimitiveType.Capsule, V(-0.1f, 0.3f, 0), V(0.14f, 0.6f, 0.14f), new Color(0.2f, 0.2f, 0.2f));
            Prim("Leg_R", vis, PrimitiveType.Capsule, V(0.1f, 0.3f, 0), V(0.14f, 0.6f, 0.14f), new Color(0.2f, 0.2f, 0.2f));

            return vis;
        }

        private static void SetupCamera(GameObject player)
        {
            var cam = UnityEngine.Camera.main;
            if (cam == null) return;
            
            cam.backgroundColor = new Color(0.01f, 0.02f, 0.01f);
            var cm = cam.GetComponent<EscapeGame.Camera.CameraManager>();
            if (cm == null) cm = cam.gameObject.AddComponent<EscapeGame.Camera.CameraManager>();
            
            // 既存のCinemachineCameraがあれば削除（重複防止）
            var existing = Object.FindFirstObjectByType<Unity.Cinemachine.CinemachineCamera>();
            if (existing != null) Object.DestroyImmediate(existing.gameObject);

            // Hallway Camera (Cinemachine)
            var vcamObj = new GameObject("CM vcam1");
            var vcam = vcamObj.AddComponent<Unity.Cinemachine.CinemachineCamera>();
            
            // Followターゲット設定
            vcam.Follow = player.transform;

            // レンズ設定
            vcam.Lens.FieldOfView = 60f;
            vcam.Lens.NearClipPlane = 0.1f;
            vcam.Lens.FarClipPlane = 1000f;

            // Position Composer (Offset)
            var component = vcam.GetComponent<Unity.Cinemachine.CinemachinePositionComposer>();
            if (component == null) component = vcam.gameObject.AddComponent<Unity.Cinemachine.CinemachinePositionComposer>();
            
            // オフセット設定 (Little Nightmares風: 横から少し見下ろし)
            component.TargetOffset = new Vector3(0, 3.5f, 0); 
            component.CameraDistance = 9f; // 距離
            // ※Cinemachine 3.xではCameraDistanceとTargetOffset等で制御

            // CameraManagerに登録
            cm.hallwayCam = vcam;
            cm.SetTarget(player.transform);
            
            Debug.Log("[Setup] Cinemachine Camera created and assigned.");
        }

        // ユーティリティ
        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        private static GameObject Box(string n, Transform p, Vector3 pos, Vector3 s, Color c) {
            var o = GameObject.CreatePrimitive(PrimitiveType.Cube); o.name = n;
            o.transform.SetParent(p, false); o.transform.localPosition = pos; o.transform.localScale = s;
            o.GetComponent<Renderer>().material = new Material(Shader.Find("Standard")) { color = c };
            return o;
        }
        private static void BoxV(string n, Transform p, Vector3 pos, Vector3 s, Color c) {
            var o = Box(n,p,pos,s,c); Object.DestroyImmediate(o.GetComponent<BoxCollider>());
        }
        private static void BoxR(string n, Transform p, Vector3 pos, Vector3 s, Color c, float ang) {
            var o = Box(n,p,pos,s,c); o.transform.localRotation = Quaternion.Euler(ang,0,0);
        }
        private static void Prim(string n, GameObject p, PrimitiveType t, Vector3 pos, Vector3 s, Color c) {
            var o = GameObject.CreatePrimitive(t); o.name = n;
            o.transform.SetParent(p.transform, false); o.transform.localPosition = pos; o.transform.localScale = s;
            o.GetComponent<Renderer>().material = new Material(Shader.Find("Standard")) { color = c };
            Object.DestroyImmediate(o.GetComponent<Collider>());
        }
        private static void ApplyTex(GameObject obj, string path, Vector2 tiling) {
            var r = obj.GetComponent<Renderer>();
            var tex = AssetDatabase.LoadAssetAtPath<Texture>(path);
            if (tex != null) {
                var m = new Material(Shader.Find("Standard")); 
                m.mainTexture = tex; m.mainTextureScale = tiling; m.color = Color.gray;
                r.sharedMaterial = m;
                MaterialFixer.FixMaterialsRecursively(obj);
            }
        }
        private static GameObject Spawn(string path, Transform p, Vector3 pos, Vector3 rot, Vector3 scale) {
            var pf = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if(pf==null)return null;
            var i = PrefabUtility.InstantiatePrefab(pf) as GameObject;
            i.transform.SetParent(p,false); i.transform.localPosition=pos; i.transform.localEulerAngles=rot; i.transform.localScale=scale;
            MaterialFixer.FixMaterialsRecursively(i);
            return i;
        }
        private static GameObject CreateDoor(Transform p, Vector3 pos, string id) {
             var d = Spawn(ASSET_PATH+"door01_A.prefab", p, pos, Vector3.zero, Vector3.one*2.2f);
             if(d==null)return null;
             var bc=d.GetComponent<BoxCollider>()??d.AddComponent<BoxCollider>();
             bc.size=V(3,5,3); bc.center=V(0,2.5f,-0.5f); // Trigger area
             var rp=d.AddComponent<RoomPortal>(); rp.interactionDistance=10f;
             d.AddComponent<InteractableObject>().displayName=id+"組";
             return d;
        }
        
        private static void EnsureDoorPrefabHasCollider()
        {
            string path = ASSET_PATH+"door01_A.prefab";
            var pf = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (pf == null || pf.GetComponent<BoxCollider>() != null) return;
            var c = PrefabUtility.LoadPrefabContents(path);
            if (c.GetComponent<BoxCollider>() == null) {
                var bc = c.AddComponent<BoxCollider>();
                bc.size = V(1.2f, 2.2f, 0.2f); bc.center = V(0, 1.1f, 0);
                PrefabUtility.SaveAsPrefabAsset(c, path);
            }
            PrefabUtility.UnloadPrefabContents(c);
        }

        private static void MakeSign(Transform p, Vector3 pos, string id) {
            var s=Box("Sign",p,pos,V(0.1f,0.6f,1.4f),new Color(0.9f,0.9f,0.9f));
            var t=new GameObject("T"); t.transform.SetParent(s.transform,false);
            t.transform.localPosition=V(0.6f,0,0); t.transform.localRotation=Quaternion.Euler(0,90,0);
            var tm=t.AddComponent<TextMesh>(); tm.text=id; tm.fontSize=80; tm.characterSize=0.05f; tm.anchor=TextAnchor.MiddleCenter; tm.color=Color.black;
        }
        private static void SetupAtmosphere() {
             RenderSettings.fog=true; RenderSettings.fogColor=new Color(0.01f,0.05f,0.01f); RenderSettings.fogDensity=0.12f;
        }
        private static void SetupCoreSystems() {
             if(Object.FindFirstObjectByType<GameManager>()!=null)return;
             new GameObject("_Systems").AddComponent<GameManager>().gameObject.AddComponent<FlagManager>();
             var c=new GameObject("Canvas"); c.AddComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
             c.AddComponent<CanvasScaler>(); c.AddComponent<GraphicRaycaster>(); c.AddComponent<UIManager>();
        }
    }
}
