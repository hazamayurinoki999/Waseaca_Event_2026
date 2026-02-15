using UnityEngine;
using Unity.Cinemachine;

namespace EscapeGame.Camera
{
    public enum CameraPerspective
    {
        Hallway,
        Stairwell,
        Room
    }

    /// <summary>
    /// カメラマネージャー (v3.32)
    /// - CinemachineとRoomCameraControllerのハイブリッド
    /// - SetTarget() で追跡対象を設定
    /// - SetPerspective() でカメラモード切替
    /// </summary>
    public class CameraManager : MonoBehaviour
    {
        [Header("Cinemachine")]
        public CinemachineCamera hallwayCam;
        public CinemachineCamera classroomCam; 

        [Header("Room Camera")]
        public RoomCameraController roomCamController;

        [Header("Settings")]
        public Vector3 hallwayOffset = new Vector3(0, 3.5f, -9f);
        public Vector3 stairOffset = new Vector3(0, 6f, -12f);

        [Header("Compatibility")]
        public int activePriority = 20;
        public int idlePriority = 10;
        
        private Transform target;
        private CameraPerspective currentMode = CameraPerspective.Hallway;

        void Awake()
        {
            // RoomCameraControllerを同じオブジェクトまたは子から探す
            if (roomCamController == null)
                roomCamController = GetComponent<RoomCameraController>() ?? GetComponentInChildren<RoomCameraController>();
        }

        public void SetTarget(Transform t)
        {
            target = t;
            if (hallwayCam != null) hallwayCam.Follow = t;
            // RoomCamはActive時にTargetを渡すのでここでは保持だけ
        }

        public void SetPerspective(CameraPerspective mode, bool force = false)
        {
            if (currentMode == mode && !force) return;
            currentMode = mode;

            // 1. Cinemachineの制御
            if (hallwayCam != null)
            {
                // Hallway/StairモードならCinemachine有効
                bool useCine = (mode != CameraPerspective.Room);
                hallwayCam.gameObject.SetActive(useCine);
                
                if (useCine)
                {
                    var trans = hallwayCam.GetComponent<CinemachinePositionComposer>(); 
                    if (trans != null) 
                    {
                        // Cinemachineのオフセット調整（簡易的）
                        // 実際はCinemachineのbody設定をいじる必要があるが、
                        // ここではFollowTargetのオフセット用ダミーオブジェクトを使う等の工夫が必要。
                        // 今回は簡易的に位置をそのまま使うか、CinemachineのLens設定を変える
                    }
                }
            }

            // 2. RoomCameraの制御
            if (roomCamController != null)
            {
                if (mode == CameraPerspective.Room)
                {
                    roomCamController.Activate(target);
                }
                else
                {
                    roomCamController.Deactivate();
                }
            }
        }

        // RoomPortalから呼ばれる簡易メソッド
        public void SwitchToClassroom() => SetPerspective(CameraPerspective.Room);
        public void SwitchToHallway() => SetPerspective(CameraPerspective.Hallway);

        /// <summary>
        /// 旧API / CameraZoneSwitch用
        /// 指定されたCinemachineカメラを優先し、モードをHallway(Cinemachine有効)にする
        /// </summary>
        public void SetActive(CinemachineCamera cam)
        {
            SetPerspective(CameraPerspective.Hallway);
            if (cam != null)
            {
                cam.Priority.Value = 20;
                // デフォルトの廊下カメラが別にあるなら優先度を下げる
                if (hallwayCam != null && hallwayCam != cam)
                {
                    hallwayCam.Priority.Value = 10;
                }
            }
        }
    }
}
