using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace EscapeGame.UI
{
    /// <summary>
    /// インベントリUI表示
    /// </summary>
    public class InventoryUI : MonoBehaviour
    {
        [Header("UI要素")]
        [SerializeField] private GameObject inventoryPanel;
        [SerializeField] private Transform itemsContainer;
        [SerializeField] private GameObject itemSlotPrefab;

        [Header("詳細表示")]
        [SerializeField] private GameObject detailPanel;
        [SerializeField] private Text detailName;
        [SerializeField] private Text detailDescription;
        [SerializeField] private Image detailImage;
        [SerializeField] private Button useButton;

        private Puzzle.ItemSystem itemSystem;
        private List<ItemSlot> itemSlots = new List<ItemSlot>();
        private Puzzle.ItemData selectedItem;

        private void Start()
        {
            itemSystem = FindFirstObjectByType<Puzzle.ItemSystem>();
            
            if (inventoryPanel != null)
            {
                inventoryPanel.SetActive(false);
            }

            if (detailPanel != null)
            {
                detailPanel.SetActive(false);
            }

            if (useButton != null)
            {
                useButton.onClick.AddListener(OnUseClick);
            }

            if (itemSystem != null)
            {
                itemSystem.OnItemAdded += OnItemAdded;
                itemSystem.OnItemRemoved += OnItemRemoved;
            }
        }

        private void OnDestroy()
        {
            if (itemSystem != null)
            {
                itemSystem.OnItemAdded -= OnItemAdded;
                itemSystem.OnItemRemoved -= OnItemRemoved;
            }
        }

        public void Toggle()
        {
            if (inventoryPanel != null)
            {
                inventoryPanel.SetActive(!inventoryPanel.activeSelf);
                if (inventoryPanel.activeSelf)
                {
                    RefreshInventory();
                }
            }
        }

        public void Open()
        {
            if (inventoryPanel != null)
            {
                inventoryPanel.SetActive(true);
                RefreshInventory();
            }
        }

        public void Close()
        {
            if (inventoryPanel != null)
            {
                inventoryPanel.SetActive(false);
            }
        }

        private void RefreshInventory()
        {
            // 既存スロットをクリア
            foreach (var slot in itemSlots)
            {
                if (slot != null && slot.gameObject != null)
                {
                    Destroy(slot.gameObject);
                }
            }
            itemSlots.Clear();

            // アイテムを表示
            if (itemSystem != null)
            {
                var items = itemSystem.GetAllItems();
                foreach (var item in items)
                {
                    CreateItemSlot(item);
                }
            }
        }

        private void CreateItemSlot(Puzzle.ItemData item)
        {
            if (itemSlotPrefab == null || itemsContainer == null) return;

            var slotObj = Instantiate(itemSlotPrefab, itemsContainer);
            var slot = slotObj.GetComponent<ItemSlot>();
            
            if (slot == null)
            {
                slot = slotObj.AddComponent<ItemSlot>();
            }

            slot.Setup(item, OnItemSelected);
            itemSlots.Add(slot);
        }

        private void OnItemSelected(Puzzle.ItemData item)
        {
            selectedItem = item;

            if (detailPanel != null)
            {
                detailPanel.SetActive(true);
            }

            if (detailName != null)
            {
                detailName.text = item.displayName;
            }

            if (detailDescription != null)
            {
                detailDescription.text = item.description;
            }

            if (detailImage != null && item.icon != null)
            {
                detailImage.sprite = item.icon;
            }

            if (useButton != null)
            {
                useButton.interactable = item.isUsable;
            }
        }

        private void OnUseClick()
        {
            if (selectedItem != null && itemSystem != null)
            {
                itemSystem.UseItem(selectedItem.itemId);
                RefreshInventory();

                if (detailPanel != null)
                {
                    detailPanel.SetActive(false);
                }
            }
        }

        private void OnItemAdded(Puzzle.ItemData item)
        {
            if (inventoryPanel != null && inventoryPanel.activeSelf)
            {
                RefreshInventory();
            }
        }

        private void OnItemRemoved(Puzzle.ItemData item)
        {
            if (inventoryPanel != null && inventoryPanel.activeSelf)
            {
                RefreshInventory();
            }
        }
    }

    /// <summary>
    /// アイテムスロット
    /// </summary>
    public class ItemSlot : MonoBehaviour
    {
        [SerializeField] private Image iconImage;
        [SerializeField] private Text quantityText;
        [SerializeField] private Button button;

        private Puzzle.ItemData item;
        private System.Action<Puzzle.ItemData> onSelect;

        public void Setup(Puzzle.ItemData itemData, System.Action<Puzzle.ItemData> selectCallback)
        {
            item = itemData;
            onSelect = selectCallback;

            if (iconImage == null) iconImage = GetComponentInChildren<Image>();
            if (button == null) button = GetComponent<Button>();

            if (iconImage != null && item.icon != null)
            {
                iconImage.sprite = item.icon;
            }

            if (button != null)
            {
                button.onClick.AddListener(OnClick);
            }
        }

        private void OnClick()
        {
            if (onSelect != null)
            {
                onSelect.Invoke(item);
            }
        }
    }
}
