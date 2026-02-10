using System;
using System.Collections.Generic;
using UnityEngine;
using EscapeGame.NPC;

namespace EscapeGame.Exploration
{
    /// <summary>
    /// 部屋クラス
    /// </summary>
    public class Room : MonoBehaviour
    {
        [Header("基本情報")]
        [SerializeField] private string roomId;
        [SerializeField] private string displayName;
        [SerializeField] private Sprite backgroundImage;

        [Header("接続")]
        [SerializeField] private List<Room> adjacentRooms = new List<Room>();
        [SerializeField] private bool isLocked = false;
        [SerializeField] private string unlockFlagId;

        [Header("コンテンツ")]
        [SerializeField] private List<InteractableObject> interactables = new List<InteractableObject>();
        [SerializeField] private List<NPCBase> npcsInRoom = new List<NPCBase>();

        public string RoomId => roomId;
        public string DisplayName => displayName;
        public Sprite BackgroundImage => backgroundImage;
        public List<Room> AdjacentRooms => adjacentRooms;
        public bool IsLocked => isLocked;
        public List<InteractableObject> Interactables => interactables;
        public List<NPCBase> NPCs => npcsInRoom;

        /// <summary>
        /// 部屋に入った時
        /// </summary>
        public void OnEnter()
        {
            // インタラクタブルを表示
            foreach (var obj in interactables)
            {
                obj.gameObject.SetActive(true);
                obj.RefreshState();
            }

            // NPCを表示
            foreach (var npc in npcsInRoom)
            {
                npc.gameObject.SetActive(true);
            }
        }

        /// <summary>
        /// 部屋を出る時
        /// </summary>
        public void OnExit()
        {
            // 必要に応じてクリーンアップ
        }

        public void Unlock()
        {
            isLocked = false;
        }

        public void Lock()
        {
            isLocked = true;
        }
    }
}
