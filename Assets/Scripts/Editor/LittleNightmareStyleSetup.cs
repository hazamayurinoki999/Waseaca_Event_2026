using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using EscapeGame.Core;
using EscapeGame.UI;
using EscapeGame.NPC;
using EscapeGame.Player;
using EscapeGame.Exploration;
using System.IO;
using System.Collections.Generic;

namespace EscapeGame.Editor
{
    /// <summary>
    /// リトルナイトメア風のシーンセットアップ (v3.30)
    /// 
    /// 階段の根本解決:
    ///   不可視ランプ方式は CharacterController との相性問題があった。
    ///   → 各段を高さ 0.2m のキューブ（BoxCollider付き）として配置。
    ///   → stepOffset = 0.5 で 0.2m の段差を確実に乗り越えられる。
    ///   → これはUnityにおける最も確実な階段実装方式。
    /// 
    /// 部屋の根本解決:
    ///   床が薄すぎてプレイヤーが貫通していた。
    ///   → 2m厚の巨大な床を配置し、スポーンを床面直上に設定。
    /// </summary>
    public class LittleNightmareStyleSetup
    {
        private const string ASSET_PATH = "Assets/PurchasedAssets/JP_School classroom_V2/Prefabs/";
        private const string TEX_PATH = "Assets/PurchasedAssets/JP_School classroom_V2/Textures/";
        
        private const float FLOOR_H = 8f; 
        private const float HALL_W = 100f; 
        private const float HALL_D = 14f;

        [MenuItem("脱出ゲーム/🌙 リトルナイトメア風シーン作成")]
        public static void CreateLittleNightmareScene()
        {
            if (EditorApplication.isPlaying) return;
            if (EditorUtility.DisplayDialog("シーン作成 (v3.30)", 
                "確実に登れる階段・落下しない部屋・アニメキャラ版を生成します。", "作成", "キャンセル"))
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
            SetupCamera();
            
            var player = CreateAnimePlayer(new Vector3(-45f, 1.0f, -3f));

            var roomEntrances = new Dictionary<string, Transform>();
            var hallwayDoors = new Dictionary<string, GameObject>();

            for (int f = 1; f <= 3; f++) {
                try {
                    var fObj = new GameObject($"{f}F_Hallway");
                    fObj.transform.position = new Vector3(0, (f - 1) * FLOOR_H, 0);
                    BuildHallway(fObj.transform, f, hallwayDoors);
                } catch (System.Exception e) {
                    Debug.LogError($"{f}F廊下生成失敗: " + e.Message + "\n" + e.StackTrace);
                }
            }

            for (int f = 1; f <= 3; f++) {
                for (int r = 1; r <= 3; r++) {
                    string id = $"{f}-{r}";
                    try {
                        var roomObj = new GameObject($"Room_{id}");
                        var roomPos = new Vector3(f * 200f + r * 80f, 1000f, 0); 
                        roomEntrances[id] = BuildPuzzleRoom(roomObj.transform, roomPos, id, 
                            hallwayDoors.ContainsKey(id) ? hallwayDoors[id] : null);
                    } catch (System.Exception e) {
                        Debug.LogError($"部屋{id}生成失敗: " + e.Message);
                    }
                }
            }

            foreach (var kvp in hallwayDoors) {
                if (roomEntrances.ContainsKey(kvp.Key)) {
                    var portal = kvp.Value.GetComponent<RoomPortal>();
                    if (portal != null) portal.targetPoint = roomEntrances[kvp.Key];
                }
            }

            EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainGame.unity");
            Debug.Log("✅ v3.30: 確実に登れる階段＋落下しない部屋");
        }

        // ================================================================
        // 廊下
        // ================================================================
        private static void BuildHallway(Transform parent, int floor, Dictionary<string, GameObject> doorLib)
        {
            float stairXStart = 10f;
            float stairXEnd = 22f;
            Color floorColor = new Color(0.12f, 0.12f, 0.15f);
            string texPath = TEX_PATH + "classroom_floor01_7.png";

            // --- 床 ---
            if (floor == 1) {
                // 1階は全面床
                var f1 = Box("Floor_1F", parent, V3(0, -0.15f, 0), V3(HALL_W, 0.3f, HALL_D), floorColor);
                ApplyTex(f1, texPath, new Vector2(20f, 3f));
            } else {
                // 2-3階: 吹き抜け部分に穴を開ける
                float leftW = HALL_W/2 + stairXStart;
                var fl = Box("Floor_L", parent, 
                    V3(-HALL_W/2 + leftW/2, -0.15f, 0), V3(leftW, 0.3f, HALL_D), floorColor);
                ApplyTex(fl, texPath, new Vector2(leftW/5f, 3f));

                float rightW = HALL_W/2 - stairXEnd;
                var fr = Box("Floor_R", parent, 
                    V3(HALL_W/2 - rightW/2, -0.15f, 0), V3(rightW, 0.3f, HALL_D), floorColor);
                ApplyTex(fr, texPath, new Vector2(rightW/5f, 3f));
            }

            // 天井 (3F)
            if (floor == 3)
                Box("Roof", parent, V3(0, 8f, 0), V3(HALL_W, 0.3f, HALL_D), floorColor);

            // 壁
            float backZ = HALL_D/2 - 0.25f;
            Box("BackWall", parent, V3(0, 4f, backZ), V3(HALL_W, 10f, 0.5f), new Color(0.18f, 0.18f, 0.22f));
            Box("EndWall_L", parent, V3(-50f, 4f, 0), V3(1f, 10f, HALL_D), new Color(0.15f, 0.15f, 0.18f));
            Box("EndWall_R", parent, V3(50f, 4f, 0), V3(1f, 10f, HALL_D), new Color(0.15f, 0.15f, 0.18f));

            // 落下防止 (不可視)
            var fw = Box("FrontWall", parent, V3(0, 4f, -HALL_D/2 - 1f), V3(HALL_W, 30f, 1f), Color.white);
            fw.GetComponent<MeshRenderer>().enabled = false;

            // ドア
            float doorZ = backZ - 0.3f;
            float[] doorX = { -35f, -10f, 38f };
            for (int i = 0; i < 3; i++) {
                string id = $"{floor}-{i+1}";
                var d = CreateDoor(parent, V3(doorX[i], 0, doorZ), id);
                if (d != null) {
                    doorLib[id] = d;
                    MakeSign(parent, V3(doorX[i] - 2.8f, 5f, doorZ - 1.2f), id);
                }
            }

            // 照明
            for (float x = -HALL_W/2 + 10f; x < HALL_W/2; x += 12f) {
                if (x > stairXStart - 2 && x < stairXEnd + 2) continue;
                var lg = new GameObject("CLight");
                lg.transform.SetParent(parent, false);
                lg.transform.localPosition = V3(x, 7.5f, 0);
                var l = lg.AddComponent<Light>();
                l.type = LightType.Point; l.range = 30f; l.intensity = 1.4f;
                l.color = new Color(0.6f, 1f, 0.6f);
            }

            // アセット
            PopulateAssets(parent, floor, doorZ);

            // ★★★ 階段 V19 (個別ステップ方式 - 確実に歩行可能) ★★★
            BuildStairwellV19(parent, floor);
        }

        // ================================================================
        // アセット配置
        // ================================================================
        private static void PopulateAssets(Transform parent, int floor, float wallZ)
        {
            float lockerZ = wallZ - 0.8f;
            for (float x = -45f; x < -15f; x += 4f)
                Spawn(ASSET_PATH + "locker01_close.prefab", parent, V3(x, 0, lockerZ), V3(0,180,0), Vector3.one*1.2f);
            for (float x = 28f; x < 48f; x += 4f)
                Spawn(ASSET_PATH + "locker01_close.prefab", parent, V3(x, 0, lockerZ), V3(0,180,0), Vector3.one*1.2f);
            Spawn(ASSET_PATH + "clock01.prefab", parent, V3(-25f, 6f, wallZ-0.3f), V3(0,180,0), Vector3.one*1.5f);
            Spawn(ASSET_PATH + (floor%2==0 ? "trashbox01_blue1.prefab" : "trashbox01_gray1.prefab"), 
                parent, V3(-33f, 0, -2f), Vector3.zero, Vector3.one*1.5f);
            Spawn(ASSET_PATH + "broom01_1.prefab", parent, V3(-48f, 0, lockerZ-0.5f), V3(0,0,5f), Vector3.one*1.5f);
            Spawn(ASSET_PATH + "poster01_1_1.prefab", parent, V3(-20f, 4.5f, wallZ-0.1f), V3(0,180,0), Vector3.one*2f);
            Spawn(ASSET_PATH + "poster01_2_1.prefab", parent, V3(30f, 4.5f, wallZ-0.1f), V3(0,180,0), Vector3.one*2f);
            for (float x = -40f; x < 45f; x += 15f) {
                if (x > 8f && x < 24f) continue;
                Spawn(ASSET_PATH + "lamp02.prefab", parent, V3(x, 7.8f, 0), Vector3.zero, Vector3.one*1.5f);
            }
        }

        // ================================================================
        // 階段 V19: 実体キューブ方式 (最も確実)
        // ================================================================
        //
        // 各段が独立したBoxCollider付きキューブ。
        // stepOffset = 0.5 なので、高さ 0.2m の段差は確実に超えられる。
        //
        // レイアウト (ワールド座標):
        //   フライト1: X=11〜15, Z=0〜+8,   Y=0→4
        //   踊り場:    X=10〜22, Z=8〜11,    Y=4
        //   フライト2: X=17〜21, Z=11→3,     Y=4→8
        //   ブリッジ:  X=21〜24, Z=3 付近,   Y=8 (右側の床に接続)
        //
        private static void BuildStairwellV19(Transform parent, int floor)
        {
            Color stepC = new Color(0.35f, 0.30f, 0.25f);
            Color landC = new Color(0.30f, 0.26f, 0.22f);
            Color railC = new Color(0.06f, 0.06f, 0.06f);

            int stepsPerFlight = 20;
            float stepH = 0.2f;        // ★ 0.2m — stepOffset(0.5) の半分以下
            float stepD = 0.4f;        // 奥行き 0.4m
            float stepW = 4.0f;        // 幅 4m

            // ========== フライト1 (1階→踊り場) ==========
            // X中心=13, Z: 0→8, Y: 0→4
            float f1_cx = 13f;
            for (int i = 0; i < stepsPerFlight; i++) {
                float y = i * stepH;          // 底面のY
                float z = i * stepD;          // Z位置
                // キューブの中心は (y + stepH/2) に配置
                Box($"S1_{i}", parent, V3(f1_cx, y + stepH/2, z + stepD/2), 
                    V3(stepW, stepH, stepD), stepC);
            }
            // フライト1頂上: Y=4.0, Z=8.0

            // 手摺 (フライト1)
            float f1_railAngle = Mathf.Atan2(stepsPerFlight * stepH, stepsPerFlight * stepD) * Mathf.Rad2Deg;
            float f1_railLen = Mathf.Sqrt(Mathf.Pow(stepsPerFlight*stepH, 2) + Mathf.Pow(stepsPerFlight*stepD, 2));
            float f1_railMidY = stepsPerFlight * stepH / 2 + 0.7f;
            float f1_railMidZ = stepsPerFlight * stepD / 2;
            // 左手摺
            var r1L = Box("Rail1_L", parent, V3(f1_cx - stepW/2 - 0.05f, f1_railMidY, f1_railMidZ), 
                V3(0.06f, 0.8f, f1_railLen), railC);
            r1L.transform.localRotation = Quaternion.Euler(f1_railAngle, 0, 0);
            // 右手摺
            var r1R = Box("Rail1_R", parent, V3(f1_cx + stepW/2 + 0.05f, f1_railMidY, f1_railMidZ), 
                V3(0.06f, 0.8f, f1_railLen), railC);
            r1R.transform.localRotation = Quaternion.Euler(f1_railAngle, 0, 0);

            // ========== 踊り場 ==========
            // Z: 8〜11, X: 10〜22, Y: 4.0 (十分な広さ)
            float landZ = stepsPerFlight * stepD;   // = 8
            float landDepth = 3.0f;
            Box("Landing", parent, V3(16f, 4.0f, landZ + landDepth/2), V3(12f, 0.3f, landDepth), landC);
            // 踊り場奥側の手摺（落下防止）
            Box("LandRail", parent, V3(16f, 4.6f, landZ + landDepth - 0.05f), V3(12f, 1.0f, 0.08f), railC);

            // ========== フライト2 (踊り場→上階) ==========
            // X中心=19, Z: 11→3, Y: 4→8
            float f2_cx = 19f;
            float f2_startZ = landZ + landDepth;    // = 11
            for (int i = 0; i < stepsPerFlight; i++) {
                float y = 4.0f + i * stepH;
                float z = f2_startZ - i * stepD;
                Box($"S2_{i}", parent, V3(f2_cx, y + stepH/2, z - stepD/2), 
                    V3(stepW, stepH, stepD), stepC);
            }
            // フライト2頂上: Y=8.0, Z=11-20*0.4=3

            // 手摺 (フライト2)
            float f2_railMidY = 4.0f + stepsPerFlight * stepH / 2 + 0.7f;
            float f2_railMidZ = f2_startZ - stepsPerFlight * stepD / 2;
            var r2L = Box("Rail2_L", parent, V3(f2_cx - stepW/2 - 0.05f, f2_railMidY, f2_railMidZ), 
                V3(0.06f, 0.8f, f1_railLen), railC);
            r2L.transform.localRotation = Quaternion.Euler(-f1_railAngle, 0, 0);
            var r2R = Box("Rail2_R", parent, V3(f2_cx + stepW/2 + 0.05f, f2_railMidY, f2_railMidZ), 
                V3(0.06f, 0.8f, f1_railLen), railC);
            r2R.transform.localRotation = Quaternion.Euler(-f1_railAngle, 0, 0);

            // ========== 接続ブリッジ (上階の床へ) ==========
            // フライト2頂上: X=17〜21, Z=3, Y=8
            // 右側の床: X=22〜50, Y=(floor)*8
            // ブリッジ: X=21〜23, Y=8.0 で廊下の床に重なるように配置
            float topZ = f2_startZ - stepsPerFlight * stepD;  // = 3
            Box("Bridge", parent, V3(22f, 8.0f, topZ), V3(4f, 0.3f, stepW + 2f), landC);
        }

        // ================================================================
        // 部屋 (堅牢な床 + 教室アセット)
        // ================================================================
        private static Transform BuildPuzzleRoom(Transform parent, Vector3 pos, string id, GameObject hallwayDoor)
        {
            parent.position = pos;

            // ★★★ 非常に厚い床 (2m厚) ★★★
            // 上面が Y=0 に来るように配置 (center Y = -1.0, height = 2.0)
            var floor = Box("RoomFloor", parent, V3(0, -1.0f, 0), V3(60f, 2.0f, 60f), new Color(0.15f, 0.12f, 0.1f));
            // テクスチャを貼る
            string texPath = TEX_PATH + "classroom_floor01_7.png";
            ApplyTex(floor, texPath, new Vector2(10f, 10f));

            // 壁 (4面)
            Color wallC = new Color(0.18f, 0.16f, 0.14f);
            Box("Wall_N", parent, V3(0, 2f, 10f), V3(20f, 5f, 0.3f), wallC);
            Box("Wall_S", parent, V3(0, 2f, -10f), V3(20f, 5f, 0.3f), wallC);
            Box("Wall_E", parent, V3(10f, 2f, 0), V3(0.3f, 5f, 20f), wallC);
            Box("Wall_W", parent, V3(-10f, 2f, 0), V3(0.3f, 5f, 20f), wallC);
            // 天井
            Box("Ceiling", parent, V3(0, 4.5f, 0), V3(20f, 0.2f, 20f), new Color(0.2f, 0.2f, 0.22f));

            // 教室アセット
            Spawn(ASSET_PATH + "classroom01_8x10x3.5m.prefab", parent, Vector3.zero, Vector3.zero, Vector3.one);

            // 机と椅子
            for (int row = 0; row < 4; row++) {
                for (int col = 0; col < 5; col++) {
                    float dx = -3f + col * 1.5f;
                    float dz = -3f + row * 1.8f;
                    Spawn(ASSET_PATH + "desk01_1.prefab", parent, V3(dx, 0, dz), Vector3.zero, Vector3.one);
                    Spawn(ASSET_PATH + "chair01_1.prefab", parent, V3(dx, 0, dz - 0.4f), Vector3.zero, Vector3.one);
                }
            }
            // 黒板
            Spawn(ASSET_PATH + "blackboard01_1.prefab", parent, V3(0, 1.5f, 9.5f), V3(0,180,0), Vector3.one);

            // 出口ドア
            if (hallwayDoor != null) {
                var ex = Spawn(ASSET_PATH + "door01_B.prefab", parent, V3(0, 0, -9.5f), V3(0,180,0), Vector3.one*2.2f);
                if (ex != null) {
                    var rp = ex.AddComponent<RoomPortal>();
                    rp.targetPoint = hallwayDoor.transform;
                    rp.interactionDistance = 10f;
                }
            }

            // ★ スポーン位置: 床面(Y=0)の直上、Y=0.2
            var sp = new GameObject("SpawnPoint");
            sp.transform.SetParent(parent, false);
            sp.transform.localPosition = V3(0, 0.2f, -5f);
            return sp.transform;
        }

        // ================================================================
        // アニメ風プレイヤー
        // ================================================================
        private static GameObject CreateAnimePlayer(Vector3 pos)
        {
            var p = new GameObject("Player");
            p.tag = "Player";
            p.transform.position = pos;

            // CharacterController: 確実に段差を越えられる設定
            var cc = p.AddComponent<CharacterController>();
            cc.stepOffset = 0.5f;     // 0.2mの段差を楽々超える
            cc.slopeLimit = 55f;
            cc.center = V3(0, 1.0f, 0);
            cc.height = 2.0f;
            cc.radius = 0.3f;

            var pc = p.AddComponent<PlayerController3D>();
            var pSo = new SerializedObject(pc); pSo.Update();
            pSo.FindProperty("walkSpeed").floatValue = 6.4f;
            pSo.FindProperty("runSpeed").floatValue = 11.0f;
            pSo.ApplyModifiedProperties();

            // ビジュアル
            var vis = new GameObject("AnimeBody");
            vis.transform.SetParent(p.transform, false);

            Color skin   = new Color(0.95f, 0.82f, 0.72f);
            Color hair   = new Color(0.15f, 0.08f, 0.25f);
            Color top    = new Color(0.15f, 0.18f, 0.35f);
            Color skirt  = new Color(0.12f, 0.12f, 0.25f);
            Color shoe   = new Color(0.08f, 0.05f, 0.03f);

            Prim("Head", vis, PrimitiveType.Sphere, V3(0,1.55f,0), V3(.38f,.4f,.35f), skin);
            Prim("HairBack", vis, PrimitiveType.Sphere, V3(0,1.62f,-.05f), V3(.42f,.32f,.4f), hair);
            Prim("HairFront", vis, PrimitiveType.Cube, V3(0,1.72f,.12f), V3(.36f,.08f,.1f), hair);
            Prim("EyeL", vis, PrimitiveType.Sphere, V3(-.08f,1.55f,.16f), V3(.06f,.08f,.03f), new Color(.1f,.5f,.9f));
            Prim("EyeR", vis, PrimitiveType.Sphere, V3(.08f,1.55f,.16f), V3(.06f,.08f,.03f), new Color(.1f,.5f,.9f));
            Prim("Torso", vis, PrimitiveType.Cube, V3(0,1.15f,0), V3(.35f,.4f,.2f), top);
            Prim("Collar", vis, PrimitiveType.Cube, V3(0,1.30f,.05f), V3(.38f,.08f,.22f), Color.white);
            Prim("Skirt", vis, PrimitiveType.Cube, V3(0,.88f,0), V3(.38f,.2f,.25f), skirt);
            Prim("Arm_L", vis, PrimitiveType.Capsule, V3(-.24f,1.12f,0), V3(.08f,.22f,.08f), skin);
            Prim("Arm_R", vis, PrimitiveType.Capsule, V3(.24f,1.12f,0), V3(.08f,.22f,.08f), skin);
            Prim("Leg_L", vis, PrimitiveType.Capsule, V3(-.08f,.45f,0), V3(.1f,.4f,.1f), skin);
            Prim("Leg_R", vis, PrimitiveType.Capsule, V3(.08f,.45f,0), V3(.1f,.4f,.1f), skin);
            Prim("ShoeL", vis, PrimitiveType.Cube, V3(-.08f,.05f,.03f), V3(.1f,.1f,.15f), shoe);
            Prim("ShoeR", vis, PrimitiveType.Cube, V3(.08f,.05f,.03f), V3(.1f,.1f,.15f), shoe);

            p.AddComponent<SimpleWalkAnimation>();

            // カメラ
            var cam = UnityEngine.Camera.main;
            if (cam != null) {
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0.01f, 0.04f, 0.01f);
                var cm = cam.GetComponent<CameraManager>();
                if (cm != null) {
                    cm.SetTarget(p.transform);
                    var so = new SerializedObject(cm); so.Update();
                    so.FindProperty("hallwayOffset").vector3Value = V3(0, 3.5f, -9f);
                    so.FindProperty("stairOffset").vector3Value = V3(0, 2.5f, -4.5f);
                    so.ApplyModifiedProperties();
                    cm.SetPerspective(CameraPerspective.Hallway, true);
                }
            }
            return p;
        }

        // ================================================================
        // ヘルパー
        // ================================================================
        private static Vector3 V3(float x, float y, float z) => new Vector3(x, y, z);

        private static void Prim(string name, GameObject parent, PrimitiveType t, Vector3 pos, Vector3 s, Color c)
        {
            var o = GameObject.CreatePrimitive(t);
            o.name = name;
            o.transform.SetParent(parent.transform, false);
            o.transform.localPosition = pos;
            o.transform.localScale = s;
            o.GetComponent<Renderer>().material = new Material(Shader.Find("Standard")) { color = c };
            UnityEngine.Object.DestroyImmediate(o.GetComponent<Collider>());
        }

        private static GameObject Box(string name, Transform p, Vector3 pos, Vector3 s, Color c)
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            cube.transform.SetParent(p, false);
            cube.transform.localPosition = pos;
            cube.transform.localScale = s;
            cube.GetComponent<Renderer>().material = new Material(Shader.Find("Standard")) { color = c };
            return cube;
        }

        private static void ApplyTex(GameObject obj, string path, Vector2 tiling)
        {
            var r = obj.GetComponent<Renderer>();
            var tex = AssetDatabase.LoadAssetAtPath<Texture>(path);
            if (tex != null) {
                var m = new Material(Shader.Find("Standard"));
                m.mainTexture = tex; m.mainTextureScale = tiling;
                m.color = new Color(0.6f, 0.6f, 0.6f);
                r.sharedMaterial = m;
                MaterialFixer.FixMaterialsRecursively(obj);
            } else {
                r.sharedMaterial = new Material(Shader.Find("Standard")) { color = new Color(0.12f, 0.12f, 0.15f) };
            }
        }

        private static GameObject CreateDoor(Transform p, Vector3 pos, string label)
        {
            var d = Spawn(ASSET_PATH + "door01_A.prefab", p, pos, Vector3.zero, Vector3.one * 2.2f);
            if (d == null) return null;
            var bc = d.GetComponent<BoxCollider>() ?? d.AddComponent<BoxCollider>();
            bc.size = V3(3f, 5f, 3f); bc.center = V3(0, 2.5f, -0.5f);
            var interact = d.AddComponent<InteractableObject>();
            interact.displayName = label + "組の扉"; interact.objectId = "door_" + label;
            var rp = d.AddComponent<RoomPortal>();
            rp.interactionDistance = 10f;
            return d;
        }

        private static void EnsureDoorPrefabHasCollider()
        {
            string path = ASSET_PATH + "door01_A.prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) return;
            if (prefab.GetComponent<BoxCollider>() == null) {
                var c = PrefabUtility.LoadPrefabContents(path);
                if (c.GetComponent<BoxCollider>() == null) {
                    var bc = c.AddComponent<BoxCollider>();
                    bc.size = V3(1.2f, 2.2f, 0.2f); bc.center = V3(0, 1.1f, 0);
                    PrefabUtility.SaveAsPrefabAsset(c, path);
                }
                PrefabUtility.UnloadPrefabContents(c);
            }
        }

        private static void MakeSign(Transform p, Vector3 pos, string id)
        {
            var sign = Box("Sign", p, pos, V3(0.1f, 0.6f, 1.4f), new Color(0.9f, 0.9f, 0.9f));
            var t = new GameObject("T");
            t.transform.SetParent(sign.transform, false);
            t.transform.localPosition = V3(0.6f, 0, 0);
            t.transform.localRotation = Quaternion.Euler(0, 90, 0);
            var tm = t.AddComponent<TextMesh>();
            tm.text = id; tm.fontSize = 80; tm.characterSize = 0.05f;
            tm.anchor = TextAnchor.MiddleCenter; tm.color = Color.black;
        }

        private static void SetupAtmosphere()
        {
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.01f, 0.05f, 0.01f);
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = 0.12f;
            var dl = GameObject.Find("Directional Light")?.GetComponent<Light>();
            if (dl != null) dl.intensity = 0.08f;

            var dust = new GameObject("Dust");
            dust.transform.position = V3(0, 4, 0);
            var ps = dust.AddComponent<ParticleSystem>();
            dust.GetComponent<ParticleSystemRenderer>().material = 
                new Material(Shader.Find("Particles/Standard Unlit"));
            var main = ps.main;
            main.startColor = new Color(1f, 1f, 0.9f, 0.85f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.1f);
            main.startSpeed = 0.06f; main.maxParticles = 2000;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var em = ps.emission; em.rateOverTime = 150;
            var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = V3(100, 10, 12);
            var n = ps.noise; n.enabled = true; n.strength = 1.2f; n.frequency = 0.8f;
            ps.Play();
        }

        private static void SetupCoreSystems()
        {
            if (Object.FindFirstObjectByType<GameManager>() != null) return;
            var s = new GameObject("_Systems");
            s.AddComponent<GameManager>(); s.AddComponent<FlagManager>();
            var c = new GameObject("Canvas");
            c.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            c.AddComponent<CanvasScaler>(); c.AddComponent<GraphicRaycaster>();
            c.AddComponent<UIManager>();
        }

        private static void SetupCamera()
        {
            var cam = UnityEngine.Camera.main;
            if (cam.gameObject.GetComponent<CameraManager>() == null)
                cam.gameObject.AddComponent<CameraManager>();
        }

        private static GameObject Spawn(string path, Transform p, Vector3 pos, Vector3 rot, Vector3 scale)
        {
            var pf = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (pf == null) return null;
            var i = PrefabUtility.InstantiatePrefab(pf) as GameObject;
            i.transform.SetParent(p, false);
            i.transform.localPosition = pos;
            i.transform.localEulerAngles = rot;
            i.transform.localScale = scale;
            MaterialFixer.FixMaterialsRecursively(i);
            return i;
        }
    }
}
