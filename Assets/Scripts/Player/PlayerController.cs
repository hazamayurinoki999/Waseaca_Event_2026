using UnityEngine;
using EscapeGame.Core;
using EscapeGame.Exploration;

namespace EscapeGame.Player
{
    /// <summary>
    /// プレイヤー操作コントローラー
    /// 移動、オブジェクト調査、アイテム使用
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        [Header("移動設定")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float dashMultiplier = 1.5f;
        [SerializeField] private float jumpForce = 5f;
        [SerializeField] private bool canMove = true;

        [Header("探索設定")]
        [SerializeField] private float interactionRange = 2f;
        [SerializeField] private LayerMask interactableLayer;

        private Rigidbody2D rb;
        private Animator animator;
        private SpriteRenderer spriteRenderer;
        private Puzzle.ItemSystem itemSystem;
        private RoomManager roomManager;

        private InteractableObject nearestInteractable;
        private string selectedItemId;

        // Visual / State variables
        private Vector2 movementInput;
        private bool isDashing;
        private bool isGrounded = true;

        private void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            animator = GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            itemSystem = FindFirstObjectByType<Puzzle.ItemSystem>();
            roomManager = RoomManager.Instance;
        }

        private void Update()
        {
            if (!canMove) return;

            // Input Processing
            float h = 0f;
            float v = 0f;

            // WASD & Arrow Keys mapping
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) v = 1f;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) v = -1f;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) h = -1f;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) h = 1f;

            movementInput = new Vector2(h, v).normalized; // Normalize for consistent diagonal speed

            // Dash
            isDashing = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

            // Jump
            if (Input.GetKeyDown(KeyCode.Space))
            {
                StartCoroutine(PerformJump());
            }

            // Facing Direction
            if (movementInput.x != 0 && spriteRenderer != null)
            {
                spriteRenderer.flipX = movementInput.x < 0; // Left = flip, Right = normal
            }
            
            UpdateAnimation();

            HandleInteraction();
            HandleMouseInteraction(); // New Mouse Logic
            HandleItemSelection();
        }

        private void HandleMouseInteraction()
        {
            if (Input.GetMouseButtonDown(0)) // Left Click
            {
                // UI Click check (scenariowise usually needed, but for now we assume game interaction)
                if (UnityEngine.EventSystems.EventSystem.current != null && 
                    UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
                {
                    return; // Clicked on UI
                }

                Vector2 mousePos = UnityEngine.Camera.main.ScreenToWorldPoint(Input.mousePosition);
                RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero, 0f, interactableLayer);

                if (hit.collider != null)
                {
                    float distance = Vector2.Distance(transform.position, hit.transform.position);
                    if (distance <= interactionRange)
                    {
                        var interactable = hit.collider.GetComponent<InteractableObject>();
                        if (interactable != null)
                        {
                            InteractWith(interactable);
                            return;
                        }

                        var npc = hit.collider.GetComponent<NPC.NPCBase>();
                        if (npc != null)
                        {
                            npc.Interact(); // Talk to NPC
                        }
                    }
                    else
                    {
                        UI.UIManager.Instance?.ShowMessage("遠すぎる…");
                    }
                }
            }
        }

        private void FixedUpdate()
        {
            float currentSpeed = moveSpeed * (isDashing ? dashMultiplier : 1f);
            rb.linearVelocity = movementInput * currentSpeed;
        }

        private System.Collections.IEnumerator PerformJump()
        {
            if (!isGrounded) yield break;
            isGrounded = false;
            
            // Apply upward force if using physics in future (TimeFreeze world)
            // For now, we use visual scaling, but we reference jumpForce to suppress warning and prepare logic
            if (rb.gravityScale > 0)
            {
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            }

            // Visual Jump (Scale/Offset simulation)
            float jumpDuration = 0.8f; // Increased duration (was 0.5f)
            float elapsed = 0f;
            Vector3 originalScale = transform.localScale;
            Vector3 jumpScale = originalScale * 1.3f; // Increased height/scale (was 1.2f)
            
            while (elapsed < jumpDuration)
            {
                elapsed += Time.deltaTime;
                float progress = elapsed / jumpDuration;
                transform.localScale = Vector3.Lerp(originalScale, jumpScale, Mathf.Sin(progress * Mathf.PI));
                yield return null;
            }
            transform.localScale = originalScale;
            isGrounded = true;
        }

        private void UpdateAnimation()
        {
            if (animator != null && animator.runtimeAnimatorController != null)
            {
                bool isMoving = movementInput.magnitude > 0;
                animator.SetBool("IsMoving", isMoving);
                animator.SetFloat("MoveX", movementInput.x);
                animator.SetFloat("MoveY", movementInput.y);
            }
        }

        /// <summary>
        /// オブジェクト調査処理
        /// </summary>
        private void HandleInteraction()
        {
            // 近くのインタラクタブルを検索
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, interactionRange, interactableLayer);
            
            nearestInteractable = null;
            float nearestDistance = float.MaxValue;

            foreach (var collider in colliders)
            {
                var interactable = collider.GetComponent<InteractableObject>();
                if (interactable != null && interactable.IsInteractable)
                {
                    float distance = Vector2.Distance(transform.position, collider.transform.position);
                    if (distance < nearestDistance)
                    {
                        nearestDistance = distance;
                        nearestInteractable = interactable;
                    }
                }
            }

            // インタラクトキー（スペース or クリック）
            if (nearestInteractable != null && Input.GetKeyDown(KeyCode.Space))
            {
                InteractWith(nearestInteractable);
            }
        }

        /// <summary>
        /// オブジェクトと相互作用
        /// </summary>
        private void InteractWith(InteractableObject obj)
        {
            // アイテムを選択していれば使用を試みる
            if (!string.IsNullOrEmpty(selectedItemId))
            {
                if (obj.UseItem(selectedItemId))
                {
                    // アイテム使用成功
                    ClearSelectedItem();
                    return;
                }
            }

            // 通常の調査
            obj.Examine();

            // 溝畑先生に通知
            NPC.Teachers.MizohataCompanion.Instance?.OnObjectExamined(obj);
        }

        /// <summary>
        /// アイテム選択処理
        /// </summary>
        private void HandleItemSelection()
        {
            // 数字キーでアイテム選択
            for (int i = 1; i <= 9; i++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha0 + i))
                {
                    SelectItemByIndex(i - 1);
                }
            }

            // Escでアイテム選択解除
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                ClearSelectedItem();
            }
        }

        private void SelectItemByIndex(int index)
        {
            var items = itemSystem?.GetAllItems();
            if (items != null && index < items.Count)
            {
                selectedItemId = items[index].itemId;
                UI.UIManager.Instance?.ShowMessage($"{items[index].displayName}を選択中");
            }
        }

        public void SelectItem(string itemId)
        {
            selectedItemId = itemId;
        }

        public void ClearSelectedItem()
        {
            selectedItemId = null;
            UI.UIManager.Instance?.ShowMessage("アイテム選択を解除");
        }

        /// <summary>
        /// 移動可否を設定
        /// </summary>
        public void SetCanMove(bool value)
        {
            canMove = value;
            if (!canMove && rb != null)
            {
                rb.linearVelocity = Vector2.zero;
            }
        }

        /// <summary>
        /// 部屋の出入り口に触れた時
        /// </summary>
        private void OnTriggerEnter2D(Collider2D other)
        {
            var exit = other.GetComponent<RoomExit>();
            if (exit != null)
            {
                roomManager?.MoveToRoom(exit.TargetRoomId);
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, interactionRange);
        }
    }

    /// <summary>
    /// 部屋の出入り口
    /// </summary>
    public class RoomExit : MonoBehaviour
    {
        [SerializeField] private string targetRoomId;
        public string TargetRoomId => targetRoomId;
    }
}
