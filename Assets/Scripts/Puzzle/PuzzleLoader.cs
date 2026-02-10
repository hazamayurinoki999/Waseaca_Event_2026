using System.Collections.Generic;
using UnityEngine;

namespace EscapeGame.Puzzle
{
    /// <summary>
    /// JSONから謎データを読み込むローダー
    /// </summary>
    public class PuzzleLoader : MonoBehaviour
    {
        [Header("JSONファイル")]
        [SerializeField] private TextAsset puzzlesJson;
        [SerializeField] private TextAsset additionalPuzzlesJson;

        private Dictionary<string, PuzzleContent> loadedPuzzles = new Dictionary<string, PuzzleContent>();

        [System.Serializable]
        public class PuzzleContent
        {
            public string id;
            public string name;
            public string type;
            public int difficulty;
            public string location;
            public string teacher;
            public string description;
            public string question;
            public string answer;
            public string hint1;
            public string hint2;
            public string hint3;
            public string solution_explanation;
            public RewardData reward;
        }

        [System.Serializable]
        public class RewardData
        {
            public string type;
            public string target;
        }

        [System.Serializable]
        private class PuzzleJsonWrapper
        {
            public List<PuzzleContent> puzzles;
            public List<PuzzleContent> additional_puzzles;
        }

        private void Awake()
        {
            LoadPuzzles();
        }

        public void LoadPuzzles()
        {
            loadedPuzzles.Clear();

            if (puzzlesJson != null)
            {
                var wrapper = JsonUtility.FromJson<PuzzleJsonWrapper>(puzzlesJson.text);
                if (wrapper?.puzzles != null)
                {
                    foreach (var puzzle in wrapper.puzzles)
                    {
                        loadedPuzzles[puzzle.id] = puzzle;
                    }
                }
            }

            if (additionalPuzzlesJson != null)
            {
                var wrapper = JsonUtility.FromJson<PuzzleJsonWrapper>(additionalPuzzlesJson.text);
                if (wrapper?.additional_puzzles != null)
                {
                    foreach (var puzzle in wrapper.additional_puzzles)
                    {
                        loadedPuzzles[puzzle.id] = puzzle;
                    }
                }
            }

            Debug.Log($"[PuzzleLoader] {loadedPuzzles.Count}個の謎を読み込みました");
        }

        public PuzzleContent GetPuzzle(string puzzleId)
        {
            return loadedPuzzles.TryGetValue(puzzleId, out var puzzle) ? puzzle : null;
        }

        public List<PuzzleContent> GetPuzzlesByLocation(string location)
        {
            var result = new List<PuzzleContent>();
            foreach (var puzzle in loadedPuzzles.Values)
            {
                if (puzzle.location == location)
                {
                    result.Add(puzzle);
                }
            }
            return result;
        }

        public List<PuzzleContent> GetPuzzlesByTeacher(string teacherId)
        {
            var result = new List<PuzzleContent>();
            foreach (var puzzle in loadedPuzzles.Values)
            {
                if (puzzle.teacher == teacherId)
                {
                    result.Add(puzzle);
                }
            }
            return result;
        }

        public string GetHint(string puzzleId, int hintLevel)
        {
            var puzzle = GetPuzzle(puzzleId);
            if (puzzle == null) return null;

            return hintLevel switch
            {
                1 => puzzle.hint1,
                2 => puzzle.hint2,
                3 => puzzle.hint3,
                _ => null
            };
        }

        public bool CheckAnswer(string puzzleId, string playerAnswer)
        {
            var puzzle = GetPuzzle(puzzleId);
            if (puzzle == null) return false;

            // 大文字小文字・全角半角を無視して比較
            string normalizedAnswer = NormalizeString(puzzle.answer);
            string normalizedPlayerAnswer = NormalizeString(playerAnswer);

            return normalizedAnswer == normalizedPlayerAnswer;
        }

        private string NormalizeString(string input)
        {
            if (string.IsNullOrEmpty(input)) return "";

            // 全角を半角に、大文字を小文字に
            return input
                .ToLower()
                .Replace("　", " ")
                .Replace("０", "0").Replace("１", "1").Replace("２", "2")
                .Replace("３", "3").Replace("４", "4").Replace("５", "5")
                .Replace("６", "6").Replace("７", "7").Replace("８", "8").Replace("９", "9")
                .Trim();
        }
    }
}
