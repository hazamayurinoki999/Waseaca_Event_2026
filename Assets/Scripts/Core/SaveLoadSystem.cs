using System;
using System.Collections.Generic;
using UnityEngine;

namespace EscapeGame.Core
{
    /// <summary>
    /// セーブ/ロードシステム
    /// PlayerPrefsを使用してローカル保存
    /// </summary>
    public class SaveLoadSystem : MonoBehaviour
    {
        private const string SAVE_KEY = "EscapeGame_SaveData";
        private const string SAVE_EXISTS_KEY = "EscapeGame_HasSave";

        /// <summary>
        /// ゲームをセーブ
        /// </summary>
        public void Save(GameSaveData data)
        {
            string json = JsonUtility.ToJson(data);
            PlayerPrefs.SetString(SAVE_KEY, json);
            PlayerPrefs.SetInt(SAVE_EXISTS_KEY, 1);
            PlayerPrefs.Save();
            Debug.Log("[Save] ゲームをセーブしました");
        }

        /// <summary>
        /// ゲームをロード
        /// </summary>
        public GameSaveData Load()
        {
            if (!HasSaveData())
            {
                Debug.LogWarning("[Save] セーブデータが存在しません");
                return null;
            }

            string json = PlayerPrefs.GetString(SAVE_KEY);
            var data = JsonUtility.FromJson<GameSaveData>(json);
            Debug.Log("[Save] ゲームをロードしました");
            return data;
        }

        /// <summary>
        /// セーブデータが存在するか
        /// </summary>
        public bool HasSaveData()
        {
            return PlayerPrefs.GetInt(SAVE_EXISTS_KEY, 0) == 1;
        }

        /// <summary>
        /// セーブデータを削除
        /// </summary>
        public void DeleteSave()
        {
            PlayerPrefs.DeleteKey(SAVE_KEY);
            PlayerPrefs.DeleteKey(SAVE_EXISTS_KEY);
            PlayerPrefs.Save();
            Debug.Log("[Save] セーブデータを削除しました");
        }
    }

    /// <summary>
    /// セーブデータ構造
    /// </summary>
    [Serializable]
    public class GameSaveData
    {
        public float RemainingTime;
        public string CurrentScene;
        public string SaveTimeString;
        
        // Dictionaryはシリアライズできないため、リスト形式で保存
        public List<FlagEntry> FlagList = new List<FlagEntry>();

        [NonSerialized]
        public DateTime SaveTime;

        [NonSerialized]
        private Dictionary<string, bool> _flags;

        public Dictionary<string, bool> Flags
        {
            get
            {
                if (_flags == null)
                {
                    _flags = new Dictionary<string, bool>();
                    foreach (var entry in FlagList)
                    {
                        _flags[entry.Key] = entry.Value;
                    }
                }
                return _flags;
            }
            set
            {
                _flags = value;
                FlagList.Clear();
                if (value != null)
                {
                    foreach (var kvp in value)
                    {
                        FlagList.Add(new FlagEntry { Key = kvp.Key, Value = kvp.Value });
                    }
                }
            }
        }

        public void PrepareForSave()
        {
            SaveTimeString = SaveTime.ToString("o");
        }

        public void AfterLoad()
        {
            if (!string.IsNullOrEmpty(SaveTimeString))
            {
                DateTime.TryParse(SaveTimeString, out SaveTime);
            }
        }
    }

    [Serializable]
    public class FlagEntry
    {
        public string Key;
        public bool Value;
    }
}
