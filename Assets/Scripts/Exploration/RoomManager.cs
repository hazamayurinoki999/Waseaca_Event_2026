using System;
using System.Collections.Generic;
using UnityEngine;

namespace EscapeGame.Exploration
{
    /// <summary>
    /// 部屋/シーン管理システム
    /// プレイヤーの部屋間移動を制御
    /// </summary>
    public class RoomManager : MonoBehaviour
    {
        public static RoomManager Instance { get; private set; }

        [Header("部屋設定")]
        [SerializeField] private List<Room> rooms = new List<Room>();
        [SerializeField] private string startingRoomId = "entrance";

        public Room CurrentRoom { get; private set; }
        public event Action<Room, Room> OnRoomChanged; // (前の部屋, 新しい部屋)

        private Dictionary<string, Room> roomDict = new Dictionary<string, Room>();

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            // 部屋を辞書に登録
            foreach (var room in rooms)
            {
                roomDict[room.RoomId] = room;
            }
        }

        private void Start()
        {
            // 最初の部屋に移動
            MoveToRoom(startingRoomId);
        }

        /// <summary>
        /// 指定した部屋に移動
        /// </summary>
        public bool MoveToRoom(string roomId)
        {
            if (!roomDict.TryGetValue(roomId, out var targetRoom))
            {
                Debug.LogWarning($"[RoomManager] 部屋が見つかりません: {roomId}");
                return false;
            }

            // 部屋がロックされているか確認
            if (targetRoom.IsLocked)
            {
                Debug.Log($"[RoomManager] {targetRoom.DisplayName}は施錠されています");
                UI.UIManager.Instance?.ShowMessage($"{targetRoom.DisplayName}は施錠されています");
                return false;
            }

            var previousRoom = CurrentRoom;
            
            // 前の部屋を非アクティブに
            if (CurrentRoom != null)
            {
                CurrentRoom.OnExit();
                CurrentRoom.gameObject.SetActive(false);
            }

            // 新しい部屋に移動
            CurrentRoom = targetRoom;
            CurrentRoom.gameObject.SetActive(true);
            CurrentRoom.OnEnter();

            OnRoomChanged?.Invoke(previousRoom, CurrentRoom);
            Debug.Log($"[RoomManager] {CurrentRoom.DisplayName}に移動しました");

            return true;
        }

        /// <summary>
        /// 部屋のロックを解除
        /// </summary>
        public void UnlockRoom(string roomId)
        {
            if (roomDict.TryGetValue(roomId, out var room))
            {
                room.Unlock();
                Debug.Log($"[RoomManager] {room.DisplayName}のロックを解除しました");
            }
        }

        /// <summary>
        /// 隣接部屋のリストを取得
        /// </summary>
        public List<Room> GetAdjacentRooms()
        {
            if (CurrentRoom == null) return new List<Room>();
            return CurrentRoom.AdjacentRooms;
        }
    }

    // Room class has been moved to Room.cs
}
