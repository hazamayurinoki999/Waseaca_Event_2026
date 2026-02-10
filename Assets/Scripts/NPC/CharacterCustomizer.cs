using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace EscapeGame.NPC
{
    /// <summary>
    /// キャラクターカスタマイズシステム
    /// プレイヤーまたはNPCの外見をカスタマイズ可能
    /// </summary>
    public class CharacterCustomizer : MonoBehaviour
    {
        [Header("パーツデータ")]
        [SerializeField] private CharacterPartsDatabase partsDatabase;
        
        [Header("表示コンポーネント")]
        [SerializeField] private SpriteRenderer hairRenderer;
        [SerializeField] private SpriteRenderer faceRenderer;
        [SerializeField] private SpriteRenderer bodyRenderer;
        [SerializeField] private SpriteRenderer accessoryRenderer;

        private CharacterCustomization currentCustomization;

        public event Action<CharacterCustomization> OnCustomizationChanged;

        public void Initialize(CharacterCustomization customization)
        {
            currentCustomization = customization ?? new CharacterCustomization();
            ApplyCustomization();
        }

        /// <summary>
        /// カスタマイズを適用
        /// </summary>
        public void ApplyCustomization()
        {
            if (partsDatabase == null) return;

            // 髪型
            if (hairRenderer != null && currentCustomization.hairStyleIndex < partsDatabase.hairStyles.Count)
            {
                hairRenderer.sprite = partsDatabase.hairStyles[currentCustomization.hairStyleIndex];
                hairRenderer.color = currentCustomization.hairColor;
            }

            // 顔
            if (faceRenderer != null && currentCustomization.faceIndex < partsDatabase.faces.Count)
            {
                faceRenderer.sprite = partsDatabase.faces[currentCustomization.faceIndex];
            }

            // 服
            if (bodyRenderer != null && currentCustomization.outfitIndex < partsDatabase.outfits.Count)
            {
                bodyRenderer.sprite = partsDatabase.outfits[currentCustomization.outfitIndex];
            }

            // アクセサリー
            if (accessoryRenderer != null && currentCustomization.accessoryIndex < partsDatabase.accessories.Count)
            {
                accessoryRenderer.sprite = partsDatabase.accessories[currentCustomization.accessoryIndex];
            }

            OnCustomizationChanged?.Invoke(currentCustomization);
        }

        #region パーツ変更メソッド

        public void SetHairStyle(int index)
        {
            currentCustomization.hairStyleIndex = Mathf.Clamp(index, 0, partsDatabase.hairStyles.Count - 1);
            ApplyCustomization();
        }

        public void SetHairColor(Color color)
        {
            currentCustomization.hairColor = color;
            ApplyCustomization();
        }

        public void SetFace(int index)
        {
            currentCustomization.faceIndex = Mathf.Clamp(index, 0, partsDatabase.faces.Count - 1);
            ApplyCustomization();
        }

        public void SetOutfit(int index)
        {
            currentCustomization.outfitIndex = Mathf.Clamp(index, 0, partsDatabase.outfits.Count - 1);
            ApplyCustomization();
        }

        public void SetAccessory(int index)
        {
            currentCustomization.accessoryIndex = Mathf.Clamp(index, 0, partsDatabase.accessories.Count - 1);
            ApplyCustomization();
        }

        public void SetEyeColor(Color color)
        {
            currentCustomization.eyeColor = color;
            ApplyCustomization();
        }

        public void SetSkinTone(Color color)
        {
            currentCustomization.skinTone = color;
            ApplyCustomization();
        }

        #endregion

        #region ナビゲーション

        public void NextHairStyle() => SetHairStyle(currentCustomization.hairStyleIndex + 1);
        public void PrevHairStyle() => SetHairStyle(currentCustomization.hairStyleIndex - 1);
        public void NextFace() => SetFace(currentCustomization.faceIndex + 1);
        public void PrevFace() => SetFace(currentCustomization.faceIndex - 1);
        public void NextOutfit() => SetOutfit(currentCustomization.outfitIndex + 1);
        public void PrevOutfit() => SetOutfit(currentCustomization.outfitIndex - 1);
        public void NextAccessory() => SetAccessory(currentCustomization.accessoryIndex + 1);
        public void PrevAccessory() => SetAccessory(currentCustomization.accessoryIndex - 1);

        #endregion

        /// <summary>
        /// 現在のカスタマイズを取得
        /// </summary>
        public CharacterCustomization GetCurrentCustomization()
        {
            return currentCustomization;
        }

        /// <summary>
        /// ランダムカスタマイズ
        /// </summary>
        public void Randomize()
        {
            if (partsDatabase == null) return;

            currentCustomization.hairStyleIndex = UnityEngine.Random.Range(0, partsDatabase.hairStyles.Count);
            currentCustomization.faceIndex = UnityEngine.Random.Range(0, partsDatabase.faces.Count);
            currentCustomization.outfitIndex = UnityEngine.Random.Range(0, partsDatabase.outfits.Count);
            currentCustomization.accessoryIndex = UnityEngine.Random.Range(0, partsDatabase.accessories.Count);
            currentCustomization.hairColor = UnityEngine.Random.ColorHSV(0f, 1f, 0.5f, 1f, 0.5f, 1f);
            currentCustomization.eyeColor = UnityEngine.Random.ColorHSV(0f, 1f, 0.5f, 1f, 0.5f, 1f);
            
            ApplyCustomization();
        }
    }

    /// <summary>
    /// キャラクターパーツデータベース
    /// </summary>
    [CreateAssetMenu(fileName = "CharacterPartsDatabase", menuName = "EscapeGame/Character Parts Database")]
    public class CharacterPartsDatabase : ScriptableObject
    {
        [Header("髪型")]
        public List<Sprite> hairStyles = new List<Sprite>();
        
        [Header("顔")]
        public List<Sprite> faces = new List<Sprite>();
        
        [Header("服")]
        public List<Sprite> outfits = new List<Sprite>();
        
        [Header("アクセサリー")]
        public List<Sprite> accessories = new List<Sprite>();

        [Header("プリセット")]
        public List<CharacterPreset> presets = new List<CharacterPreset>();
    }

    /// <summary>
    /// キャラクタープリセット（教師用）
    /// </summary>
    [Serializable]
    public class CharacterPreset
    {
        public string presetName;
        public CharacterCustomization customization;
    }
}
