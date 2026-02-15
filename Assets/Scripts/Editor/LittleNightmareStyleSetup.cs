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
    /// リトルナイトメア風のシーンセットアップ (v3.32)
    /// </summary>
    public class LittleNightmareStyleSetup
    {
        private const string ASSET_PATH = "Assets/PurchasedAssets/JP_School classroom_V2/Prefabs/";
        private const string TEX_PATH   = "Assets/PurchasedAssets/JP_School classroom_V2/Textures/";
        
        private const float FLOOR_H = 8f; 
        private const float HALL_W  = 100f; 
        private const float HALL_D  = 14f;
        private const float FLOOR_THICK = 0.3f;
        private const float CEIL_H = 10f;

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

        public static void CreateScene()
        {
            Debug.Log("========== START SCENE SETUP v3.32 ==========");
            try 
            {
                EnsureDoorPrefabHasCollider();

                var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                Debug.Log("[1/6] New Scene Created.");

                SetupCoreSystems();
                Debug.Log("[2/6] Core Systems Setup.");

                SetupAtmosphere(); 
                Debug.Log("[3/6] Atmosphere Setup.");
                
                // プレイヤー生成
                var player = CreatePlayer(new Vector3(-45f, 1.0f, -3f));
                if (player == null) Debug.LogError("❌ Player creation FAILED!");
                else Debug.Log($"[4/6] Player Created at {player.transform.position}");

                // カメラ設定
                SetupCamera(player);
                Debug.Log("[5/6] Camera Setup Complete.");

                var root = new GameObject("SideViewMap");
                
                // 廊下 (1F, 2F, 3F)
                CreateHallway(root, "1F_Hallway", 0, -50, 50);
                CreateHallway(root, "2F_Hallway", 4, -50, 50);
                CreateHallway(root, "3F_Hallway", 8, -50, 50);

                // 階段
                BuildMeshRampStairwell(root, "Stairwell_East", 45f);

                // 教室 (謎解き部屋)
                CreateRoom(root, "Room_1-1", new Vector3(-30, 0, 10)); // Z=10

                // ゴール (校門)
                CreateGoal(root, new Vector3(48, 1, 0));

                Debug.Log("[6/6] Geometry & Props Generated.");
                
                EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainGame.unity");
                Debug.Log("========== SCENE SETUP COMPLETE ==========");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"❌ SCENE SETUP FATAL ERROR: {e.Message}\n{e.StackTrace}");
            }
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
                model.transform.SetParent(p.transform, false);
                model.transform.localPosition = Vector3.zero;
                Debug.Log("[Setup] GLB Character loaded.");
            } else {
                Debug.Log("[Setup] GLB Character NOT found. Building Chibi Character.");
                BuildChibiCharacter(p.transform);
            }

            p.AddComponent<SimpleWalkAnimation>();
            return p;
        }

        private static GameObject TryLoadGLBCharacter()
        {
            string[] guids = AssetDatabase.FindAssets("Hazama t:Model", new[] { "Assets/Models" });
            if (guids.Length == 0) return null;

            foreach (var g in guids) {
                string path = AssetDatabase.GUIDToAssetPath(g);
                var aset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (aset != null) {
                    var instance = PrefabUtility.InstantiatePrefab(aset) as GameObject;
                    if (instance != null) {
                         Debug.Log($"[Setup] Instantiated {instance.name}");
                         return instance;
                    }
                }
            }
            return null;
        }

        private static void BuildChibiCharacter(Transform parent)
        {
            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Body";
            body.transform.SetParent(parent, false);
            body.transform.localPosition = V(0, 0.7f, 0);
            body.transform.localScale = V(0.5f, 0.7f, 0.3f);
            Object.DestroyImmediate(body.GetComponent<Collider>());
            
            var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "Head";
            head.transform.SetParent(parent, false);
            head.transform.localPosition = V(0, 1.35f, 0);
            head.transform.localScale = V(0.6f, 0.6f, 0.6f);
            Object.DestroyImmediate(head.GetComponent<Collider>());
            
            var hood = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            hood.name = "Hood";
            hood.transform.SetParent(head.transform, false);
            hood.transform.localScale = V(1.1f, 1.1f, 1.1f);
            Object.DestroyImmediate(hood.GetComponent<Collider>());
            hood.GetComponent<Renderer>().sharedMaterial = new Material(Shader.Find("Standard")) { color = new Color(0.2f, 0.3f, 0.1f) }; 
        }

        private static void SetupCamera(GameObject player)
        {
            var cam = UnityEngine.Camera.main;
            if (cam == null) return;
            
            cam.backgroundColor = new Color(0.01f, 0.02f, 0.01f);
            var cm = cam.GetComponent<EscapeGame.Camera.CameraManager>();
            if (cm == null) cm = cam.gameObject.AddComponent<EscapeGame.Camera.CameraManager>();
            
            var existing = Object.FindFirstObjectByType<Unity.Cinemachine.CinemachineCamera>();
            if (existing != null) Object.DestroyImmediate(existing.gameObject);

            var vcamObj = new GameObject("CM vcam1");
            var vcam = vcamObj.AddComponent<Unity.Cinemachine.CinemachineCamera>();
            vcam.Follow = player.transform;
            vcam.Lens.FieldOfView = 60f;
            vcam.Lens.NearClipPlane = 0.1f;
            vcam.Lens.FarClipPlane = 1000f;

            var component = vcam.GetComponent<Unity.Cinemachine.CinemachinePositionComposer>();
            if (component == null) component = vcam.gameObject.AddComponent<Unity.Cinemachine.CinemachinePositionComposer>();
            
            component.TargetOffset = new Vector3(0, 3.5f, 0); 
            component.CameraDistance = 9f; 

            cm.hallwayCam = vcam;
            cm.SetTarget(player.transform);
            
            Debug.Log("[Setup] Cinemachine Camera created and assigned.");
        }

        // ================================================================
        // 廊下生成
        // ================================================================
        private static void CreateHallway(GameObject root, string name, int offsetY, float startZ, float endZ)
        {
            var h = new GameObject(name);
            h.transform.SetParent(root.transform, false);
            
            float depth = endZ - startZ;
            float zCenter = startZ + depth / 2;
            var floor = Box("Floor", h.transform, V(0, offsetY, zCenter), V(100f, FLOOR_THICK, depth), Color.gray);
            floor.AddComponent<BoxCollider>();

            var ceil = Box("Ceiling", h.transform, V(0, offsetY + CEIL_H, zCenter), V(100f, 0.5f, depth), Color.gray);
            var backWall = Box("BackWall", h.transform, V(0, offsetY + CEIL_H/2, zCenter + depth/2), V(100f, CEIL_H, 0.5f), new Color(0.3f, 0.3f, 0.3f));
            
            Debug.Log($"[Gener] Hallway '{name}' created. Y={offsetY}");
            
            // Assets
            float lockerZ = (zCenter + depth/2) - 0.8f; 
            for (float x = -45f; x < -15f; x += 6f)
                Spawn(ASSET_PATH+"locker01_close.prefab", h.transform, V(x, offsetY, lockerZ), V(0,180,0), Vector3.one*1.2f);
        }

        // ================================================================
        // 教室生成
        // ================================================================
        private static void CreateRoom(GameObject root, string name, Vector3 pos)
        {
            var r = new GameObject(name);
            r.transform.SetParent(root.transform, false);
            r.transform.position = pos;

            float roomW = 36f, roomD = 36f, roomH = 6f;

            var floor = Box("Floor", r.transform, V(0, -2.5f, 0), V(roomW, 5f, roomD), new Color(0.6f, 0.5f, 0.4f));
            floor.AddComponent<BoxCollider>();

            CreateRoomWalls(r.transform, roomW, roomD, roomH);
            SpawnDesks(r.transform);

            var doorPos = V(-10f, 0, -roomD/2);
            var door = CreateDoor(r.transform, doorPos, name.Replace("Room_", ""));
            
            Debug.Log($"[Gener] Room '{name}' created at {pos}");
        }

        private static void CreateRoomWalls(Transform p, float w, float d, float h)
        {
            BoxV("Ceiling", p, V(0, h, 0), V(w, 0.5f, d), Color.white);
            var b = Box("Wall_Back", p, V(0, h/2, d/2), V(w, h, 0.5f), Color.white); b.AddComponent<BoxCollider>();
            var f = Box("Wall_Front", p, V(0, h/2, -d/2), V(w, h, 0.5f), Color.white); f.AddComponent<BoxCollider>();
            var l = Box("Wall_Left", p, V(-w/2, h/2, 0), V(0.5f, h, d), Color.white); l.AddComponent<BoxCollider>();
            var r = Box("Wall_Right", p, V(w/2, h/2, 0), V(0.5f, h, d), Color.white); r.AddComponent<BoxCollider>();
        }

        private static void SpawnDesks(Transform p)
        {
            for (int x = 0; x < 6; x++) {
                for (int z = 0; z < 5; z++) {
                    float dx = (x - 2.5f) * 3f;
                    float dz = (z - 2f) * 2.5f;
                    BoxV("Desk", p, V(dx, 0.8f, dz), V(1.2f, 0.1f, 0.6f), new Color(0.7f, 0.6f, 0.4f)); 
                }
            }
        }

        // ================================================================
        // 階段
        // ================================================================
        private static void BuildMeshRampStairwell(GameObject root, string name, float xOffset)
        {
            var s = new GameObject(name);
            s.transform.SetParent(root.transform, false);
            s.transform.position = V(xOffset, 0, 0);

            // Ramp1
            float rampW = 3f; float rampRun = 10f; float rampRise = 4f; float stepC = 20;
            CreateWedgeRamp("Ramp1", s.transform, V(0, 0, 0), rampW, rampRun, rampRise, 0.5f, true, stepC);

            // Landing
            var land = Box("Landing_1-2", s.transform, V(0 + rampW, 4f - 0.25f, 10f), V(6f, 0.5f, 3f), Color.gray);
            land.AddComponent<BoxCollider>();

            // Ramp2
            CreateWedgeRamp("Ramp2", s.transform, V(6f, 4f, 10f), rampW, rampRun, rampRise, 0.5f, false, stepC);
            Debug.Log($"[Gener] Stairwell '{name}' created.");
        }

        private static void CreateWedgeRamp(string n, Transform p, Vector3 startPos, float w, float run, float h, float t, bool ascendPosZ, float stepCount)
        {
            var go = new GameObject(n);
            go.transform.SetParent(p, false);
            go.transform.localPosition = startPos; 

            var mf = go.AddComponent<MeshFilter>();
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = new Material(Shader.Find("Standard")); 
            var mc = go.AddComponent<MeshCollider>(); 

            Mesh mesh = new Mesh();
            Vector3[] v;
            int[] tris;
            
            float zEnd = ascendPosZ ? run : -run;
            float r = zEnd;
            v = new Vector3[] {
                V(0,-t,0), V(w,-t,0), V(0,0,0), V(w,0,0),
                V(0,-t,r), V(w,-t,r), V(0,h,r), V(w,h,r)
            };
            tris = new int[] {
                0, 2, 1, 1, 2, 3, // Start
                4, 5, 6, 5, 7, 6, // End
                0, 1, 4, 1, 5, 4, // Bottom
                2, 6, 3, 3, 6, 7, // Top
                0, 4, 2, 2, 4, 6, // Left
                1, 3, 5, 3, 7, 5  // Right
            };
            mesh.vertices = v; mesh.triangles = tris;
            mesh.RecalculateNormals(); mesh.RecalculateBounds();
            
            mf.sharedMesh = mesh; mc.sharedMesh = mesh;
            
            if (stepCount > 0) {
                float stepD = Mathf.Abs(run) / stepCount;
                float stepH = h / stepCount;
                for(int i=0; i<stepCount; i++) {
                    float z = ascendPosZ ? i*stepD : -i*stepD;
                    float y = i*stepH;
                    var step = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    step.transform.SetParent(go.transform, false);
                    step.transform.localPosition = V(w/2, y + stepH/2, z + (ascendPosZ?stepD/2:-stepD/2));
                    step.transform.localScale = V(w, stepH, stepD);
                    Object.DestroyImmediate(step.GetComponent<Collider>());
                    step.GetComponent<Renderer>().material.color = new Color(0.4f, 0.4f, 0.4f);
                }
            }
        }
        
        private static void CreateGoal(GameObject root, Vector3 pos)
        {
            var g = Box("Goal_SchoolGate", root.transform, pos, V(1, 4, 4), Color.red);
            var col = g.AddComponent<BoxCollider>();
            col.isTrigger = true;
            g.AddComponent<EndingSceneController>(); 
            Debug.Log("[Gener] Goal created.");
        }

        // ================================================================
        // ユーティリティ
        // ================================================================
        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        private static GameObject Box(string n, Transform p, Vector3 pos, Vector3 s, Color c) {
            var o = GameObject.CreatePrimitive(PrimitiveType.Cube); o.name = n;
            o.transform.SetParent(p, false); o.transform.localPosition = pos; o.transform.localScale = s;
            o.GetComponent<Renderer>().sharedMaterial = new Material(Shader.Find("Standard")) { color = c };
            return o;
        }
        private static void BoxV(string n, Transform p, Vector3 pos, Vector3 s, Color c) {
            var o = Box(n,p,pos,s,c); Object.DestroyImmediate(o.GetComponent<BoxCollider>());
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
             bc.size=V(3,5,3); bc.center=V(0,2.5f,-0.5f); 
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
    }
}
