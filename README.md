# 60分後の無限居残り (60-Minute Infinite Detention)

## Project Overview
A 2D Escape Room game built in Unity. The player must escape from "Classroom Zero" and subsequent rooms by solving logic puzzles provided by various teachers.

## Technical Stack
- **Engine**: Unity 2022.3+
- **Language**: C#
- **Platform**: PC (Windows)

## Key Systems
- **DialogueSystem**: Handles NPC interactions and text display.
- **PuzzleSystem**: JSON-driven puzzle logic.
- **TimerSystem**: Manages the 60-minute countdown.

---

# AI Collaboration Guide

This project is designed to be developed by multiple AI agents (e.g., Antigravity, Claude, ChatGPT). Please follow these guidelines:

## 1. Documentation
- Always update `task.md` in the `.gemini/antigravity/brain` directory (or similar tracker) to reflect current progress.
- Maintain `stage1_design_and_status.md` for story/puzzle state.

## 2. Visuals vs. Logic
- Currently, the project uses **simple primitives (Circles/Squares)** for faster prototyping.
- **Do not** spend excessive time on complex manual mesh work. 
- Use `SpriteRenderer` and `Animator` for visuals. 
- Goal: Replace placeholders with generated or professional assets once the logic is solid.

## 3. Communication
- If you make architectural changes, document them in a new KI (Knowledge Item) or update the `AI_COLLABORATION_GUIDE.md`.
- Be proactive but avoid breaking existing puzzle logic in `puzzles.json`.

## 4. Workflows
- Check `.agent/workflows` for specific automated tasks.
