# Milktea — Checkpoint 01

## 專案與暫停位置

- 專案根目錄 `F:/Unity Project/First-Edition_Capstone-Project-3`。
- 開發分支 `Milktea/refactor/project-structure-maintain`，upstream `origin/Milktea/refactor/project-structure-maintain`。
- 原始 Baseline Commit 為 `78477d19094969850fb50e305e4261fc35bc2a0c`，也是本機 `main` 的基準。本文件提交前的開發分支 HEAD 為 `56bf3be8a2ccc8a3903801cc60bc721ae909de97`。封存提交的 SHA 請以本文件的 Git 歷史查詢。
- Unity `6000.3.4f1`，revision `fdd3b8998ec4`。實查平台 Windows、Intel 64-bit、Mono，作為 Baseline 候選平台。
- 目前暫停在 Phase 0C-02A-R01 Continuation 01 驗收及 Checkpoint 01 封存。下一階段 Phase 0C-02B-01 尚未開始。

## 規劃、人工審查與執行記錄

| 階段 | 狀態與交付 |
|---|---|
| Phase 0A | 人工驗收 PASS。完成 Git、Unity、套件與本機環境盤點。 |
| Phase 0B | 人工驗收 PASS。完成場景、Prefab、C# 模組與資產分類盤點。 |
| Phase 0B-R01 | 人工驗收 PASS。完成資產引用與架構簡化分析，提出 Hybrid Structure V1.0。 |
| Phase 0C-01-R01 | 已完成人工審查。Runtime Baseline Test Plan V1.0 共六組、17 項主要案例，獲接受。 |
| Phase 0C-02A-R01 | Codex 完成精確版本啟動、授權、匯入及編譯。人工接受 RB-01-01、RB-01-02、RB-02-01 的 PASS。初次匯入後觀察到設定檔被重新寫入，依停止條件暫停。 |
| Continuation 01 | 人工審查完成。設定檔比對未觀察到實質內容或模式差異。Codex 完成平台、資產引用與 Test Runner 查核，整合為 5 PASS、1 FAIL。 |
| Checkpoint 01 | 已完成 Untitled 檢查、人工關閉 Unity、兩個 TMP 資產的備份與限定還原。此文件交接目前基準。 |

ChatGPT 規劃與人工審查已完成至上述基準，Codex 實際驗證只涵蓋 RB-01、RB-02，以及本次關閉和備份還原。未執行 RB-03 至 RB-06、Build、TMP 修正或目錄重構。

## Runtime Baseline Test Plan V1.0

共 5 PASS、1 FAIL、11 PENDING。PENDING 表示尚未執行或預期須人工確認。RB-02-03 的 PASS 代表已完成測試發現盤點，EditMode 與 PlayMode 各發現 0 項，也未執行測試。

| ID | 驗證項目 | 狀態與結果 |
|---|---|---|
| RB-01-01 | 版本與工作區 | PASS。分支、HEAD、upstream、Editor 版本及 revision 已核對。 |
| RB-01-02 | Editor 啟動與授權 | PASS。Unity Personal 授權更新成功，首次資產匯入完成。 |
| RB-01-03 | 目標平台與模組 | PASS。Windows Active、Intel 64-bit、Mono，已在 Editor 看到實際欄位。 |
| RB-02-01 | 套件匯入與 C# 編譯 | PASS。套件解析成功，C# 錯誤 0，唯一警告 1。 |
| RB-02-02 | Scene／Prefab References | FAIL。兩個 TMP Prefab 的原始字型與材質引用無法解析，SampleScene 有失效的舊推理元件。 |
| RB-02-03 | Test Runner Discovery | PASS。EditMode 0，PlayMode 0，執行 0。 |
| RB-03-01 | 標題入口與 UI 輸入 | PENDING。先確認正式開始場景與支援的輸入。 |
| RB-03-02 | 玩家、攝影機與換場 | PENDING。驗證移動、門、指定出生點與控制恢復。 |
| RB-03-03 | 對話、單選與推理 | PENDING。驗證 Auto、Skip、ESC、分支及推理結果。 |
| RB-04-01 | 任務、追蹤與 NPC | PENDING。驗證到點、追蹤和 NPC 完成條件。 |
| RB-04-02 | 線索書、地圖與傳送 | PENDING。驗證 HUD、探索限制、取消與確認傳送。 |
| RB-04-03 | 音訊、選單與獎章牆 | PENDING。驗證設定、互動與測試成就資料。 |
| RB-05-01 | 存檔、重啟與讀檔 | PENDING。先確認讀檔入口與隔離的測試存檔位置。 |
| RB-05-02 | 舊檔與異常 fixture | PENDING。確認回退規格及隔離的 JSON 資料。 |
| RB-05-03 | PlayerPrefs 與新遊戲邊界 | PENDING。先確認音量及成就保留規格。 |
| RB-06-01 | Build 場景與產物 | PENDING。需另行確認發布平台、backend 與場景清單。 |
| RB-06-02 | 獨立 Player Smoke Test | PENDING。依賴 RB-06-01 的可執行產物。 |

## Known Issues 與關閉事件

- `Assets/Script/TaskGuide/TaskGuideUI.cs:70` 有 `CS0618`，涉及 `TMP_Text.enableWordWrapping`。
- `GridItem_Prefab`、`TabButton_Prefab` 的原始 TMP 字型及材質 GUID 無法解析，Inspector 顯示預設 `LiberationSans SDF`。`SampleScene` 的舊推理 `GameManager` 仍有指向 `DeductionGameManager` 的腳本資產引用，對應類別已註解。Input Actions、Square Sprite 與抽查的 NotebookHUD 欄位已確認可解析。
- `TitleScene` 的 `StartButton` 序列化回呼為空。`AtriumNpc1` 完成來源、正式讀檔入口及 `Scenes/Game` 的停用舊路徑仍須依各階段的規格查核。
- `Untitled*` 在附加載入 `TitleScene`、`Atrium`、`SampleScene` 前已存在。Hierarchy 只見 `Main Camera`，Inspector 顯示 Transform、Camera、Audio Listener、Universal Additional Camera Data。使用者確認不需保留並選擇 **Don't Save**。Editor 正常退出，程序與專案 lockfile 均已消失，最終日誌有正常清理紀錄。
- Unity 關閉後，`GenSekiGothic2TW-B SDF.asset` 與 `GenSekiGothic2TW-M SDF.asset` 出現實質差異。兩者的主要 Font Atlas Texture 均由 1024 × 1024 變為 1 × 1。M 版第二張 atlas 消失，Character Table 與 Glyph Table 各由 101 筆降為 0；B 版兩張表的條目數仍均為 0。異動觸發原因尚未確認。
- 已用外部備份保存關閉後版本、HEAD 版本、完整 diff、雜湊與最終 Editor Log。雜湊驗證通過後，僅對上述兩個 `.asset` 執行指定範圍的 `git restore --source=HEAD --worktree`。還原後 Git 正規化 blob 與原 HEAD 相同，對應 `.meta` 及 GUID 未變，實質 diff 為空。此次還原只恢復 Git 基準，未驗證或修復 TMP 字型行為。
- 後續字型調查應另行授權。可在隔離工作區比對 TMP 字型的 Atlas Population Mode、Multi Atlas、清理設定、引用的 GUID 及編輯器載入與關閉前後的序列化結果，再確認原因與重現條件。

## Git 狀態與外部證據

- 封存前，`EditorBuildSettings.asset` 與 `ShaderGraphSettings.asset` 即使出現在 Git 狀態中，內容 blob 與 HEAD、Index 一致且無模式差異。`AGENTS.md` 仍為已驗收版本。
- `.vsconfig` 是已核准保留的未追蹤檔，僅包含 `Microsoft.VisualStudio.Workload.ManagedGame`，內容與原始證據副本一致。交接文件為本次唯一提交範圍。
- Runtime Run 與 Continuation 01：`F:/Unity Project/Milktea_Evidence/Phase-0C-02A-R01/56bf3be_20261231-010718_UTC+0800_run01`。索引包含 `continuation-01/test-case-results.csv`、`continuation-01/asset-reference-findings.md`、截圖及 Editor Log 快照。
- TMP 關閉事件與還原：`F:/Unity Project/Milktea_Evidence/Checkpoint-01_TMP-assets_20261231-022611_UTC+0800`。索引包含 `manifest-before.json`、`tracked-before.patch`、`worktree/`、`HEAD/`、`Editor-final.log`、`stop-event.md` 與 `recovery-verification.json`。

## Hybrid Structure V1.0

目標架構保留中央 `Scenes/`、`Prefabs/`、`Resources/`、`Settings/` 與 TMP 資源位置。C# 規劃按 `Story`、`SceneFlow`、`Player`、`Progress`、`Dialogue`、`Choices`、`Investigation`、`TaskGuide`、`Notebook`、`Achievements`、`Audio`、`Menus` 分組。跨功能內容維持集中管理，CSV、美術、音訊可分批歸入 `Content/Dialogue/`、`Art/`、`Audio/`。待驗證基準和引用後再移動資產，維持 `.meta`、GUID、fileID、UnityEvent 與動態載入路徑的相容性。

## 下次恢復 Codex Session

1. 回到本次 Codex 工作脈絡 **Milktea — Checkpoint 01**，重讀 `AGENTS.md` 與本文件，並核對目前 branch、HEAD、upstream、Git diff 及 `.vsconfig`。原始基準和下一階段證據以本文索引為準。
2. 由人工確認 Phase 0C-02B-01 的授權與設計預期，再從 **RB-03 Core Gameplay** 和 **RB-04 Game Systems** 開始。先確認標題入口、預期第一關與 NPC 任務的完成接線。首次開啟與關閉 Editor 前後重新比對字型與其他已追蹤資產。
3. 沿用 Unity `6000.3.4f1 (fdd3b8998ec4)` 與核准的 Windows x64 Mono Baseline，為下一次執行建立獨立的外部 Run。若標題或 NPC 缺失阻塞相依案例，保留證據並照實記錄。
4. RB-05、RB-06、TMP 修正、功能開發與 Hybrid Structure V1.0 的搬移另行安排。掛起期間保留既有證據與已核准例外。
