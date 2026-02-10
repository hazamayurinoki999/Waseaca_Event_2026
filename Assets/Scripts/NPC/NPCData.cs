using System;
using System.Collections.Generic;
using UnityEngine;

namespace EscapeGame.NPC
{
    /// <summary>
    /// NPCデータ定義（ScriptableObject）
    /// キャラクターごとの設定を外部データ化
    /// </summary>
    [CreateAssetMenu(fileName = "NewNPCData", menuName = "EscapeGame/NPC Data")]
    public class NPCData : ScriptableObject
    {
        [Header("基本情報")]
        public string npcId;
        public string displayName;
        public NPCAttribute attribute;
        
        [TextArea(3, 5)]
        public string description;

        [Header("ビジュアル設定")]
        public Sprite defaultSprite;
        public List<ExpressionSprite> expressions = new List<ExpressionSprite>();
        public Color themeColor = Color.white;

        [Header("カスタマイズ可能パーツ")]
        public CharacterCustomization customization;

        [Header("キャラクター性格")]
        public PersonalityType personality;
        [Range(0, 100)]
        public int talkSpeed = 50; // 塩澤先生は100（超早口）
        
        [Header("出現条件")]
        public List<AppearanceCondition> appearanceConditions;

        [Header("ヒント設定")]
        public List<HintData> availableHints;
    }

    [Serializable]
    public class ExpressionSprite
    {
        public ExpressionType type;
        public Sprite sprite;
    }

    [Serializable]
    public class CharacterCustomization
    {
        [Header("パーツ選択")]
        public int hairStyleIndex;
        public int faceIndex;
        public int outfitIndex;
        public int accessoryIndex;

        [Header("カラー設定")]
        public Color hairColor = Color.black;
        public Color eyeColor = Color.brown;
        public Color skinTone = new Color(1f, 0.9f, 0.8f);
    }

    [Serializable]
    public class AppearanceCondition
    {
        public ConditionType type;
        public string targetId;      // フラグ名やパズルID
        public int requiredValue;    // 必要な値（試行回数など）
        public float remainingTime;  // 残り時間条件（秒）
    }

    public enum ConditionType
    {
        None,
        FlagRequired,           // 特定フラグが必要
        ItemRequired,           // 特定アイテムが必要
        PuzzleAttempts,         // 謎の試行回数
        RemainingTimeLessThan,  // 残り時間が〇〇以下
        FavorabilityRequired,   // 好感度が必要
        Always                  // 常に出現
    }

    public enum PersonalityType
    {
        Kind,       // 優しい（溝畑）
        Rookie,     // 新人（廣瀬）
        Strict,     // 厳格（河野）
        Fast,       // 早口（塩澤）
        Passionate, // 熱血（渡辺）
        Calm,       // 落ち着き（佐藤）
        Busy,       // 多忙（大神）
        Playful,    // 遊び心（大野）
        Cheerful,   // 陽気（栗原）
        Mysterious, // 神出鬼没（岡林）
        Helpful,    // 親切（シャーメイン）
        Energetic   // 超元気（浦）
    }
}
