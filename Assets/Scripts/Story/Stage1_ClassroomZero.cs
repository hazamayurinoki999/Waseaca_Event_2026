using UnityEngine;
using System.Collections;
using EscapeGame.NPC;
using EscapeGame.UI;

namespace EscapeGame.Story
{
    /// <summary>
    /// Stage 1: The Stagnant Classroom Zero
    /// Manages story events, Mizohata's guidance, and Hirose's entrance.
    /// </summary>
    public class Stage1_ClassroomZero : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private HintSystem hintSystem;
        [SerializeField] private GameObject anxietyFogEffect; // Particle system or UI overlay
        [SerializeField] private NPCBase hiroseTeacher;
        [SerializeField] private NPCBase mizohataTeacher;

        [Header("State")]
        [SerializeField] private bool hasInfinitePrints;
        [SerializeField] private bool isFogActive;

        private bool hasMetMizohata = false;

        private void Start()
        {
            // Auto-wire references if missing
            if (hintSystem == null) hintSystem = HintSystem.Instance;
            
            // Subscribe to Dialogue System
            var dialogueSystem = FindFirstObjectByType<DialogueSystem>();
            if (dialogueSystem != null)
            {
                dialogueSystem.OnDialogueStart += OnDialogueStarted;
            }
            
            // Find Mizohata
            if (mizohataTeacher == null)
            {
                var teachers = FindObjectsByType<NPC.Teachers.MizohataTeacher>(FindObjectsSortMode.None);
                if (teachers.Length > 0) mizohataTeacher = teachers[0];
            }
        }

        private void OnDestroy()
        {
            var dialogueSystem = FindFirstObjectByType<DialogueSystem>();
            if (dialogueSystem != null)
            {
                dialogueSystem.OnDialogueStart -= OnDialogueStarted;
            }
        }

        private void OnDialogueStarted(NPCBase npc, string dialogueId)
        {
            // If talking to Mizohata for the first time
            if (!hasMetMizohata && npc != null && npc.NPCId == "mizohata")
            {
                hasMetMizohata = true;
                StartCoroutine(PlayMizohataIntro());
            }
        }

        private IEnumerator PlayMizohataIntro()
        {
            // Wait a frame to let the default dialogue start (or override it)
            // Actually, we want to OVERRIDE the default "Hi" with the Story Intro.
            // But since DialogueSystem just started, we can queue this or show it immediately.
            
            yield return null; 

            // Intro Dialogue (Younger Tone)
            if (hintSystem != null)
            {
                // Using HintSystem to overlay thoughts/narration or specific dialogue
                // But properly we should use DialogueSystem. Since we are already in dialogue, 
                // we might want to chain it. For now, using HintSystem as a "Cutscene" mechanism 
                // overlaying the dialogue is a safe bet to ensure it's seen.
                
                hintSystem.ShowSpecificHint("……また『11時59分』か。\n落ち着いて、周りをよく見て。");
                yield return new WaitForSeconds(4f);
                hintSystem.ShowSpecificHint("重力が仕事してないね。\nこの浮いてる机……足場に使えないかな？");
            }
        }

        // Called when player interacts with the "Infinite Prints" stack
        public void OnPickupPrints()
        {
            if (!hasInfinitePrints)
            {
                hasInfinitePrints = true;
                UIManager.Instance?.ShowMessage("『無限プリント』を手に入れた！\n（何度取っても減らない……）");
                // Logic to keep the item in inventory or treating it as a key item
            }
        }

        // Triggered when player reaches specific zone or timer
        public void TriggerFogEvent()
        {
            if (isFogActive) return;
            isFogActive = true;
            
            if (anxietyFogEffect != null) anxietyFogEffect.SetActive(true);
            UIManager.Instance?.ShowMessage("……頭がぼんやりする……\n（焦りの霧が立ち込めてきた）");

            StartCoroutine(MizohataFogWarning());
        }

        private IEnumerator MizohataFogWarning()
        {
            yield return new WaitForSeconds(2f);
            hintSystem.ShowSpecificHint("いけない、焦りに飲み込まれるな！\n深呼吸して、目の前の『論理』だけを見つめるんだ。");
            
            yield return new WaitForSeconds(3f);
            
            // Trigger Hirose's Entrance
            TriggerHiroseEntrance();
        }

        private void TriggerHiroseEntrance()
        {
            // Dramatic Entrance
            UIManager.Instance?.ShowMessage("ドゴォォォン！！\n（壁が突き破られた！）");
            
            if (hiroseTeacher != null)
            {
                hiroseTeacher.gameObject.SetActive(true);
                // Make him dash in or appear (Visuals to be added)
            }

            if (anxietyFogEffect != null)
            {
                // Fog blocked by Hirose's energy
                StartCoroutine(ClearFogSequence());
            }
            
            StartCoroutine(HiroseDialogue());
        }

        private IEnumerator ClearFogSequence()
        {
            yield return new WaitForSeconds(1f);
            if (anxietyFogEffect != null) anxietyFogEffect.SetActive(false);
            UIManager.Instance?.ShowMessage("霧が晴れた！\n何者かが熱気で吹き飛ばしたようだ。");
        }

        private IEnumerator HiroseDialogue()
        {
            yield return new WaitForSeconds(2f);
            // Assuming DialogueSystem is available, or use HintSystem for now
            hintSystem.ShowSpecificHint("廣瀬先生: 「ここは僕が食い止めます！\n　君たちはその間にパズルを！」");
        }
    }
}
