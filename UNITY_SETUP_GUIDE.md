# Unity で現状を確認する手順

## 1. Unity Hub でプロジェクトを開く

1. **Unity Hub** を起動
2. **「Open」** ボタンをクリック
3. フォルダを選択: `c:\Users\mizob\脱出ゲーム2D`
4. Unity バージョンを選択（推奨: 2022.3 LTS 以上）

---

## 2. 初回起動時の設定

### TextMeshPro のインストール
1. Unity が開いたら **Window → TextMeshPro → Import TMP Essential Resources**
2. ダイアログで **Import** をクリック

### ビルド設定
1. **File → Build Settings**
2. **Add Open Scenes** でシーンを追加（後で作成）

---

## 3. シーンを作成する

### Title シーン
1. **File → New Scene**
2. **File → Save As** → `Assets/Scenes/Title.unity`
3. 空の GameObject を作成 → 名前を「TitleController」に
4. **TitleSceneController** スクリプトをアタッチ

### MainGame シーン
1. **File → New Scene**
2. **File → Save As** → `Assets/Scenes/MainGame.unity`
3. 空の GameObject を作成 → 以下をアタッチ:
   - **GameManager**
   - **TimerSystem**
   - **FlagManager**
   - **RoomManager**
   - **UIManager**

### Ending シーン
1. **File → New Scene**
2. **File → Save As** → `Assets/Scenes/Ending.unity`
3. **EndingSceneController** をアタッチ

---

## 4. 動作確認（最小構成）

### ステップ1: スクリプトのコンパイル確認
1. Unity の **Console** ウィンドウを開く（Window → General → Console）
2. 赤いエラーがなければOK
3. エラーがあれば教えてください

### ステップ2: シンプルなテストシーン
1. 新規シーン作成
2. 空の GameObject に **GameManager** をアタッチ
3. Play ボタンを押す
4. Console に「[GameManager] 初期化完了」と出ればOK

---

## 5. フォルダ構成確認

Unity の Project ウィンドウで以下を確認:

```
Assets/
├── Scripts/
│   ├── Core/       ← GameManager 等
│   ├── NPC/        ← 教師NPC
│   ├── Puzzle/     ← 謎解きシステム
│   ├── UI/         ← UI管理
│   ├── Exploration/← 探索システム ★新規
│   ├── Player/     ← プレイヤー操作 ★新規
│   └── Scenes/     ← シーン管理 ★新規
├── Data/
│   ├── rooms.json
│   ├── puzzles.json
│   └── teachers.json
└── Art/
    └── ASSET_LIST.md
```

---

## エラーが出た場合

### "namespace 'TMPro' could not be found"
→ TextMeshPro をインストールしてください

### "The type or namespace 'EscapeGame' could not be found"  
→ .asmdef ファイルの依存関係を確認

### その他のエラー
→ エラーメッセージを教えてください、対応します！
