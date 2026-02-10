using System;
using System.Collections.Generic;
using UnityEngine;

namespace EscapeGame.Puzzle
{
    /// <summary>
    /// 謎データ定義（ScriptableObject）
    /// </summary>
    [CreateAssetMenu(fileName = "NewPuzzleData", menuName = "EscapeGame/Puzzle Data")]
    public class PuzzleData : ScriptableObject
    {
        [Header("基本情報")]
        public string puzzleId;
        public string displayName;
        public PuzzleType type;
        
        [TextArea(3, 5)]
        public string description;

        [Header("問題内容")]
        [TextArea(3, 10)]
        public string questionText;
        public List<string> correctAnswers = new List<string>(); // 複数正解対応
        public bool caseSensitive = false;

        [Header("選択肢（選択式の場合）")]
        public List<PuzzleChoice> choices = new List<PuzzleChoice>();

        [Header("アンロック条件")]
        public List<PuzzleUnlockCondition> unlockConditions = new List<PuzzleUnlockCondition>();

        [Header("報酬")]
        public List<PuzzleReward> rewards = new List<PuzzleReward>();

        [Header("関連NPC")]
        public string relatedNpcId;
        
        [Header("難易度")]
        [Range(1, 5)]
        public int difficulty = 1;
        
        [Header("並列グループ")]
        public int parallelGroup = 0; // 0-2で最大3系統
    }

    [Serializable]
    public class PuzzleChoice
    {
        public string choiceText;
        public bool isCorrect;
    }

    [Serializable]
    public class PuzzleUnlockCondition
    {
        public UnlockConditionType type;
        public string targetId;
    }

    public enum UnlockConditionType
    {
        Always,
        FlagRequired,
        ItemRequired,
        PuzzleSolved
    }

    [Serializable]
    public class PuzzleReward
    {
        public RewardType type;
        public string rewardId;
        public string displayName;
    }

    public enum RewardType
    {
        Flag,
        Item,
        Key
    }
}
