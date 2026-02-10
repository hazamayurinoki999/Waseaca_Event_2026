using UnityEngine;
using EscapeGame.Core;
using EscapeGame.Exploration;
using System.Collections.Generic;

namespace EscapeGame.NPC.Teachers
{
    /// <summary>
    /// 溝畑先生 - 同行型NPC
    /// プレイヤーと常に一緒に行動し、サポートを提供
    /// </summary>
    public class MizohataCompanion : MonoBehaviour
    {
        public static MizohataCompanion Instance { get; private set; }

        [Header("参照")]
        [SerializeField] private MizohataTeacher mizohataTeacher;
        [SerializeField] private Transform playerTransform;
        [SerializeField] private Vector3 followOffset = new Vector3(1.5f, 0, 0);

        [Header("反応設定")]
        [SerializeField] private float commentCooldown = 30f; // コメント間隔
        [SerializeField] private int roomVisitCountForHint = 3; // 同じ部屋訪問回数でヒント

        private RoomManager roomManager;
        private FlagManager flagManager;
        private TimerSystem timerSystem;
        private DialogueSystem dialogueSystem;

        private float lastCommentTime;
        private Dictionary<string, int> roomVisitCounts = new Dictionary<string, int>();
        private string currentRoomId;
        private bool isFollowing = true;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            roomManager = RoomManager.Instance;
            flagManager = FindFirstObjectByType<FlagManager>();
            timerSystem = FindFirstObjectByType<TimerSystem>();
            dialogueSystem = FindFirstObjectByType<DialogueSystem>();

            // 部屋移動イベントを購読
            if (roomManager != null)
            {
                roomManager.OnRoomChanged += OnRoomChanged;
            }

            // タイマーイベントを購読
            if (timerSystem != null)
            {
                timerSystem.OnTimeWarning20Min += OnTime20MinWarning;
                timerSystem.OnTimeWarning10Min += OnTime10MinWarning;
                timerSystem.OnTimeCritical5Min += OnTime5MinCritical;
            }
        }

        private void OnDestroy()
        {
            if (roomManager != null)
            {
                roomManager.OnRoomChanged -= OnRoomChanged;
            }
            if (timerSystem != null)
            {
                timerSystem.OnTimeWarning20Min -= OnTime20MinWarning;
                timerSystem.OnTimeWarning10Min -= OnTime10MinWarning;
                timerSystem.OnTimeCritical5Min -= OnTime5MinCritical;
            }
        }

        private void Update()
        {
            if (isFollowing)
            {
                FollowPlayer();
            }
        }

        /// <summary>
        /// プレイヤーについていく
        /// </summary>
        private void FollowPlayer()
        {
            if (playerTransform == null) return;

            Vector3 targetPosition = playerTransform.position + followOffset;
            transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * 5f);
        }

        /// <summary>
        /// 部屋が変わった時の反応
        /// </summary>
        private void OnRoomChanged(Room previousRoom, Room newRoom)
        {
            currentRoomId = newRoom.RoomId;

            // 訪問回数をカウント
            if (!roomVisitCounts.ContainsKey(currentRoomId))
            {
                roomVisitCounts[currentRoomId] = 0;
            }
            roomVisitCounts[currentRoomId]++;

            // 初めての部屋ならコメント
            if (roomVisitCounts[currentRoomId] == 1)
            {
                SayRoomComment(newRoom);
            }
            // 同じ部屋を何度も訪問している場合はヒント
            else if (roomVisitCounts[currentRoomId] >= roomVisitCountForHint)
            {
                SuggestHelp(newRoom);
            }
        }

        /// <summary>
        /// 部屋についてコメント
        /// </summary>
        private void SayRoomComment(Room room)
        {
            if (Time.time - lastCommentTime < commentCooldown) return;
            lastCommentTime = Time.time;

            string comment = GetRoomComment(room.RoomId);
            if (!string.IsNullOrEmpty(comment))
            {
                UI.UIManager.Instance?.ShowCompanionBubble("溝畑", comment);
            }
        }

        private string GetRoomComment(string roomId)
        {
            return roomId switch
            {
                "classroom_a" => "この教室、何か手がかりがありそうだね。黒板を見てみようか。",
                "corridor" => "廊下にはいろんな掲示物があるよ。よく見てみて。",
                "staff_room" => "職員室か。先生たちの机を調べてみよう。",
                "principal_office" => "校長室だ。塩澤校長は早口だから注意してね。",
                "library" => "図書室には本がたくさん。暗号の手がかりがあるかも。",
                "reception" => "受付だね。大神先生が忙しそうにしているよ。",
                "toilet" => "トイレか...鏡をチェックしてみて。",
                "music_room" => "音楽室だ。ピアノに何かあるかな？",
                "science_lab" => "理科室だよ。化学の知識が役立つかもね。",
                "art_room" => "美術室か。栗原先生はここにいることが多いよ。",
                _ => null
            };
        }

        /// <summary>
        /// 困っていそうな時にサポートを提案
        /// </summary>
        private void SuggestHelp(Room room)
        {
            if (Time.time - lastCommentTime < commentCooldown / 2) return;
            lastCommentTime = Time.time;

            // 未解決のパズルがあるかチェック
            var interactables = room.Interactables;
            foreach (var obj in interactables)
            {
                if (obj is PuzzleObject puzzleObj && !puzzleObj.IsExamined)
                {
                    UI.UIManager.Instance?.ShowCompanionBubble("溝畑", 
                        $"何度もここに来ているね。{obj.DisplayName}を調べてみた？ヒントが必要なら言ってね。");
                    return;
                }
            }

            UI.UIManager.Instance?.ShowCompanionBubble("溝畑", 
                "うーん、困っているみたいだね。何か手伝おうか？");
        }

        /// <summary>
        /// オブジェクトを調べた時の反応
        /// </summary>
        public void OnObjectExamined(InteractableObject obj)
        {
            // 重要なオブジェクトならコメント
            string comment = GetExaminationComment(obj.ObjectId);
            if (!string.IsNullOrEmpty(comment))
            {
                UI.UIManager.Instance?.ShowCompanionBubble("溝畑", comment);
            }
        }

        private string GetExaminationComment(string objectId)
        {
            return objectId switch
            {
                "poster_weekday" => "このポスター、曜日に意味がありそうだね。",
                "clock_a" => "時計が止まってる...3時15分。何か意味があるのかな？",
                "blackboard" => "黒板に何か書いてあるね。最初の文字に注目してみて。",
                "mirror" => "鏡文字だ！反対から読むと意味が通じるかも。",
                "bookshelf" => "本棚か...印のある本に注目してみよう。",
                _ => null
            };
        }

        /// <summary>
        /// 時間警告への反応
        /// </summary>
        private void OnTime20MinWarning()
        {
            UI.UIManager.Instance?.ShowCompanionBubble("溝畑", 
                "残り20分になったね。まだ時間はあるよ。落ち着いていこう。");
        }

        private void OnTime10MinWarning()
        {
            UI.UIManager.Instance?.ShowCompanionBubble("溝畑", 
                "残り10分だ。少し急いだ方がいいかも。ヒントが必要なら遠慮なく言ってね！");
        }

        private void OnTime5MinCritical()
        {
            UI.UIManager.Instance?.ShowCompanionBubble("溝畑", 
                "あと5分！浦先生が最後のヒントをくれるはず。諦めないで！");
        }

        /// <summary>
        /// プレイヤーが謎で詰まった時
        /// </summary>
        public void OnPlayerStuck(string puzzleId, int failedAttempts)
        {
            if (failedAttempts >= 3)
            {
                UI.UIManager.Instance?.ShowCompanionBubble("溝畑", 
                    $"何度か間違えたみたいだね。ヒントを出そうか？（話しかけてね）");
            }
        }

        /// <summary>
        /// 話しかけた時の会話
        /// </summary>
        public void Talk()
        {
            if (mizohataTeacher != null)
            {
                mizohataTeacher.Interact();
            }
        }
    }
}
