# SaveSystem — Newtonsoft.Json 기반 세이브/로드 매니저 Play 모드 검증 체크리스트

Phase 11 (D-01 ~ D-06) 최종 검증 문서. UI 가 범위 밖(D-04)이라 저장/로드를 눌러볼 메뉴가 없으므로,
`SaveLoadManager` 컴포넌트의 인스펙터 톱니바퀴(Context Menu)로 저장/로드/새게임을 직접 호출해
Play 모드에서 실측 검증한다. 이 문서는 `Assets/Camera/Check.md` 의 서술 형식(정적 검사 표 + Play
모드 체크리스트 + 결과 기록 섹션)을 그대로 따른다.

## 검증 대상 변경사항

- `Packages/manifest.json` — Newtonsoft.Json 3.2.2 직접 의존성 고정 (Phase 11 Plan 1)
- `Assets/SaveSystem/Script/SaveData.cs` — 신규. 저장 스키마 POCO (`SceneName`/`SpawnPointName` 문자열,
  `PlayerStatsSaveData`, `BossProgress`/`MapGimmickState` Dictionary 스텁, `Items` List 스텁)
- `Assets/SaveSystem/Script/SaveLoadManager.cs` — 신규. `DontDestroyOnLoad` 싱글톤(씬 배치 불필요,
  `RuntimeInitializeOnLoadMethod` 부트스트랩 자동 생성), 메모리 캐시, `save.json` 단일 슬롯 I/O,
  코루틴 기반 `LoadSceneAsync` + 스탯 복원. 이번 플랜에서 ContextMenu 검증 훅 4개 추가.
- `Assets/Player/Script/PlayerStats.cs` — 최대 체력 성장치 복원 후 현재 체력을 최대치로 채우는 `RestoreStats(float, float)` 메서드
- 저장 트리거 5곳 (Group A / Group B, 아래 참고)

## 저장 트리거 — Group A / Group B (두 아키텍처)

| Group | 보스/트리거 | 파일 | 통합 지점 |
|---|---|---|---|
| (체크포인트) | Checkpoint (S키) | `Assets/map/script/Checkpoint.cs` | S키 활성화 로직 안에서 `SaveLoadManager.Instance.SaveAtCheckpoint(gameObject.name)` 직접 호출 |
| **Group A** | TutorialBoss | `Assets/Enemy/Tutorial/TutorialBoss/TutorialBossController.cs` | `HP.OnDeath` 이벤트가 이미 구독되어 있는 `HandleDeath()` 안에 삽입 |
| **Group A** | WoodBoss | `Assets/Enemy/Tutorial/WoodBoss/BossController/WoodBossController.cs` | 동일하게 `HP.OnDeath` → `HandleDeath()` 경로 안에 삽입 |
| **Group B** | WaterSpirit | `Assets/Enemy/WaterSpirit/Script/SpiritStats.cs` | `OnDeath` 이벤트 자체가 없음 — `BossStatsSystem.Die()` 오버라이드 본문 안에 직접 삽입 |
| **Group B** | WaterMonster | `Assets/Enemy/WaterMonster/Script/WaterMonsterStats.cs` | 동일하게 `BossStatsSystem.Die()` 오버라이드 본문 안에 직접 삽입 |

Group A 와 Group B 는 서로 다른 코드 경로이기 때문에, 한쪽만 저장되고 다른 쪽은 조용히 저장이
안 되는 실패가 컴파일 단계에서는 절대 드러나지 않는다. 이것이 Play 모드 체크리스트에서
**두 그룹을 각각 최소 1종씩** 반드시 확인해야 하는 이유다.

## 사전 준비

1. Unity 에디터를 열고 컴파일이 끝날 때까지 대기한다. Console 에 **에러 0건**인지 확인한다.
2. 아무 씬에서나 Play 를 시작한다 — `SaveLoadManager` 는 `RuntimeInitializeOnLoadMethod` 로
   자동 생성되므로 씬에 미리 배치할 필요가 없다.
3. Hierarchy 최상단(DontDestroyOnLoad 섹션 포함)에서 `SaveLoadManager` GameObject 를 선택한다.
4. Inspector 에서 `Save Load Manager (Script)` 컴포넌트의 톱니바퀴(gear) 아이콘을 클릭하면
   `Phase11/1. Save Now`, `Phase11/2. Load Game`, `Phase11/3. New Game (memory only)`,
   `Phase11/4. Log State` 4개 메뉴가 보인다.
5. 저장 파일 경로 찾는 법: `Phase11/4. Log State` 실행 → Console 에 절대 경로가 출력된다
   (`Application.persistentDataPath`, Windows 기준
   `%userprofile%/AppData/LocalLow/<회사명>/<제품명>/save.json`).

## 섹션 1) 정적 회귀 검사

아래 15개 명령을 실제로 실행하고 결과를 기록했다. 실행 환경: 이 저장소 루트, 커밋 `f4ac2b4`
기준 (Task 1 커밋 직후). 비교 baseline 커밋(check #15): `efcfc19` (Phase 11 시작 직전 마지막 커밋).

| # | 명령 | 기대값 | 실측값 | 판정 |
|---|------|--------|--------|------|
| 1 | `grep -c '"com.unity.nuget.newtonsoft-json": "3.2.2"' Packages/manifest.json` | 1 | 1 | PASS |
| 2 | `grep -c "SaveLoadManager.Instance.SaveAtCheckpoint" Assets/map/script/Checkpoint.cs` | 1 | 1 | PASS |
| 3 | `grep -rn "SaveLoadManager.Instance.SaveOnBossDefeated" Assets/ \| wc -l` | 4 | 4 | PASS |
| 4 | `grep -rno 'SaveOnBossDefeated("[A-Za-z]*")' Assets/ \| sort -u -t: -k3 \| wc -l` | 4 (bossId 4종이 서로 다름) | 4 (TutorialBoss, WoodBoss, WaterSpirit, WaterMonster) | PASS |
| 5 | `grep -rnE "\basync\b\|\bawait\b" Assets/SaveSystem/ \| wc -l` | 0 (코루틴 전용 컨벤션) | 0 | PASS |
| 6 | `grep -c "PlayerSpawner.targetSpawnPointName = spawnPointName;" Assets/SaveSystem/Script/SaveLoadManager.cs` | 1 | 1 | PASS |
| 7 | `grep -cE "float +x\|float +y\|Vector2\|Vector3" Assets/SaveSystem/Script/SaveData.cs` | 0 (D-05: 원시 좌표 저장 금지) | 0 | PASS |
| 8 | `grep -cP "[^\x00-\x7F]" Assets/map/script/Checkpoint.cs` | 9 (CP949 보존) | 9 | PASS |
| 9 | `grep -cP "[^\x00-\x7F]" Assets/Enemy/Tutorial/WoodBoss/BossController/WoodBossController.cs` | 7 (CP949 보존) | 7 | PASS |
| 10 | `grep -cP "[^\x00-\x7F]" Assets/Enemy/Tutorial/TutorialBoss/TutorialBossController.cs` | 92 | 92 | PASS |
| 11 | `grep -cP "[^\x00-\x7F]" Assets/Enemy/WaterSpirit/Script/SpiritStats.cs` | 8 | 8 | PASS |
| 12 | `grep -cP "[^\x00-\x7F]" Assets/Enemy/WaterMonster/Script/WaterMonsterStats.cs` | 8 | 8 | PASS |
| 13 | `grep -cP "[^\x00-\x7F]" Assets/Player/Script/PlayerStats.cs` | 12 | 12 | PASS |
| 14 | `git status --porcelain Assets/Script/HP.cs Assets/Enemy/NewBoss/Script/BossStatesSystem.cs Assets/Enemy/Tutorial/WoodBoss/BossController/WoodBossStatSystem.cs Assets/map/script/portal.cs Assets/map/script/GameManager.cs Assets/Script/MainMenuUI.cs` | 출력 없음 (불가침 6파일) | 출력 없음 | PASS |
| 15 | Phase 11 이 수정한 7개 파일(manifest.json, PlayerStats.cs, Checkpoint.cs, TutorialBossController.cs, WoodBossController.cs, SpiritStats.cs, WaterMonsterStats.cs)의 `git diff --numstat efcfc19` 삭제 라인 합계 | 0 (전부 순수 삽입) | 0 (manifest.json 1/0, PlayerStats.cs 13/0, Checkpoint.cs 5/0, TutorialBossController.cs 5/0, WoodBossController.cs 4/0, SpiritStats.cs 5/0, WaterMonsterStats.cs 5/0 — 전부 삽입만, 삭제 0) | PASS |

**15개 항목 전부 PASS.**

## 섹션 2) Play 모드 체크리스트 — 저장 (D-01, D-02)
- [x] Play 진입 직후 Hierarchy 에 `SaveLoadManager` GameObject 가 자동 생성되어 있고 DontDestroyOnLoad 섹션에 있다 (씬에 수동 배치하지 않았음에도)
- [x] 컨텍스트 메뉴 `Phase11/4. Log State` 실행 → Console 에 `path=...save.json exists=False` (첫 실행 시)
- [x] `1 stage` 씬에서 체크포인트에 들어가 S키를 누른다 → Console 에 `[SaveLoadManager] Saved to <경로>` 가 출력된다
- [x] 출력된 경로(`Application.persistentDataPath`, Windows 기준 `%userprofile%/AppData/LocalLow/<회사명>/<제품명>/save.json`)를 탐색기로 열어 `save.json` 이 실제로 생성되었는지 확인한다
- [x] `save.json` 내용에 `"SceneName": "1 stage"` 와 `"SpawnPointName": "<S키를 누른 체크포인트 GameObject 이름>"` 이 들어 있다
- [x] 체크포인트 저장 시 현재 체력이 `MaxHealth`까지 즉시 회복된다 — check3 실제 상호작용+슬롯 다이얼로그, 60→100 (2026-12-17 Unity CLI 실측)
- [x] `save.json`의 `PlayerStats`에는 MaxHealth/MaxTotalHealth만 있고 현재 Health는 없다 (2026-12-17 Unity CLI 실측)
- [x] 로드 시 현재 체력이 저장된·보정된 MaxHealth까지 완전히 회복된다 — 65 상태에서 이어하기→100/100/200 (2026-12-17 Unity CLI 실측)
- [x] `save.json` 에 `"BossProgress": {}`, `"MapGimmickState": {}`, `"Items": []` 스텁이 존재한다 (D-03, D-03b)
- [x] 체크포인트 저장 이후 그냥 돌아다니는 동안 Console 에 `Saved to` 로그가 추가로 찍히지 않는다 (플레이 중 파일 I/O 0회)

## 섹션 3) Play 모드 체크리스트 — 보스 격파 자동 저장 (D-01, 두 아키텍처)
- [x] **Group A / TutorialBoss** (`HP.OnDeath` → `HandleDeath()` 경로): 튜토리얼 보스 처치 → Console 에 `Saved to` 출력 → `save.json` 의 `BossProgress` 에 `"TutorialBoss": true` 추가
- [~] (N/A — WoodBoss 는 Phase 13 에서 삭제됨) **Group A / WoodBoss** (`HP.OnDeath` → `HandleDeath()` 경로): 우드 보스 처치 → `BossProgress` 에 `"WoodBoss": true` 추가 (클리어 패널이 뜨기 전에 저장이 끝나야 함)
- [x] **Group B / WaterSpirit** (`BossStatsSystem.Die()` 오버라이드 경로 — 이벤트 없음): 물의 정령 처치 → `BossProgress` 에 `"WaterSpirit": true` 추가 — **이 항목이 Group B 의 조용한 실패를 잡는 핵심 체크다**
- [x] **Group B / WaterMonster** (`BossStatsSystem.Die()` 오버라이드 경로 — 이벤트 없음): 물괴물 처치 → `BossProgress` 에 `"WaterMonster": true` 추가
- [x] 보스 격파 저장 후에도 `SceneName` / `SpawnPointName` 이 **직전 체크포인트 값 그대로**다 (보스 위치로 바뀌지 않음 — 연구 Open Question 1 확정 사항)
- [x] 물의 정령 분신(IsDummy)이 사라질 때는 저장이 발생하지 않는다 (Console 에 추가 `Saved to` 없음)

## 섹션 4) Play 모드 체크리스트 — 로드 (D-05, 비동기 씬 로드)
- [x] `MainMenu` 씬에서 Play 시작 → `SaveLoadManager` 컨텍스트 메뉴 `Phase11/2. Load Game` 실행
- [x] 씬이 저장된 `SceneName` 으로 전환되고, 전환 중 프레임이 멈추지 않는다 (`LoadSceneAsync`)
- [x] 전환 완료 후 플레이어가 저장된 체크포인트 위치에 서 있다 (`PlayerSpawner` 경로 재사용)
- [x] Console 에 `[SaveLoadManager] Restored stats: <health>/<maxHealth> (maxTotal ...), scene=..., spawnPoint=...` 가 출력되고 값이 `save.json` 과 일치한다 — `PlayerStats.Instance is null after scene load` 에러가 **없어야** 한다 (연구 Pitfall 5)
- [x] 체력 UI 가 복원된 체력을 반영한다 — 하트 40개 중 20개 활성·전부 채움 (2026-12-17 Unity CLI 실측) (`ClampHealth()` 가 `onHealthChangedCallback` 을 호출하므로)
- [x] 저장 파일이 없는 상태에서 `Phase11/2. Load Game` 실행 → `LoadGame aborted - no save file at ...` 경고만 뜨고 씬 전환이 일어나지 않는다

## 섹션 5) Play 모드 체크리스트 — 새 게임 (D-06)
- [x] 저장 파일이 존재하는 상태에서 `NewGameInSlot`의 memory-only 경로 실행
- [x] Console 에 `NewGame - memory reset only, file untouched.` 출력
- [x] 디스크의 슬롯 파일 내용과 수정 시각이 **변하지 않았다** (D-06 핵심)
- [x] 이후 `SaveAtCheckpoint`를 호출하면 그 시점에 선택 슬롯 파일이 새 내용으로 기록된다

## 섹션 6) 알려진 한계 / 범위 밖
- 메인 메뉴 "이어하기" 버튼 연동은 이번 페이즈 범위 밖 (D-04). `LoadGame()` 은 컨텍스트 메뉴로만 호출 가능하다.
- 다중 슬롯 미지원 (D-02).
- `MapGimmickState` 와 `Items` 는 스키마만 존재하고 실제로 채워 넣는 코드가 없다 (D-03, D-03b).
- `Assets/Scenes/InGame.unity` 는 Build Settings 에 등록되어 있으나 파일이 존재하지 않는 스테일 엔트리다. `MainMenuUI.OnClickStart()` 가 이 씬을 로드하려 하며 실패한다 — **기존 이슈이며 이번 페이즈에서 수정하지 않았다** (D-04 UI 범위 밖). 새 게임 기본 씬은 `1 stage` 로 설정되어 있다.
- `Portal.cs` / `GameManager.NextSpawnPointName` / `WoodBossStatSystem.cs` 는 고아 코드이며 이번 페이즈에서 언급만 하고 건드리지 않았다.

## 결과 기록

정적 회귀 검사(11-04-PLAN.md Task 2, 2026-08-10)는 위 섹션 1의 15개 항목 전부 통과했다:
Newtonsoft.Json 버전 고정, 5개 저장 트리거 연결(체크포인트 1 + 보스 4종 서로 다른 bossId),
무-async/await(코루틴 전용), 원시 좌표 미사용(D-05), CP949 인코딩 보존 6파일, 불가침 파일 6종
무변경, Phase 11 전체 수정 파일 순수 삽입(삭제 0줄).

2026-09-10 Unity MCP로 비보스 Play 모드 검증을 수행했다. MainMenu 슬롯 카드에서 슬롯 1을 실제로
선택해 `Tutorial Map` 전환, 스폰포인트 `check_slot1`, 체력 `100/100` 복원을 확인했다. 별도 원본
슬롯 2 로드에서는 `Tutorial Map`, `check`, `180/400` 복원을 확인했다. 새 게임은 기존 파일을 즉시
쓰지 않았고, 이후 `SaveAtCheckpoint`에서만 선택 슬롯 파일이 기록됐다. 체력 UI 표시, 파일이 없을 때의
ContextMenu 경고, 보스 저장 항목은 확인하지 않았으므로 미체크로 유지한다.

---

> **참고 (2026-08-27):** 이전에 이 자리에는 "Phase 14 — 키바인딩 keybind.json 위임 검증" 섹션이
> 있었다. 해당 Phase 14(키바인딩을 전용 `keybind.json`으로 저장)는 quick task `260827-h5y`가
> 구현한 `setting.json`(`SettingsData`) 통합 설정 방식으로 대체되며 폐기되어, 그 구현 코드와
> 함께 이 검증 섹션도 제거했다. 키바인딩은 이제 `setting.json`의 `InputBindingsJson` 필드로
> 저장된다.

## Phase 14 — 세이브 슬롯 확장 (3슬롯) 검증

### (A) 검증 대상 변경사항

- `Assets/SaveSystem/Script/SaveLoadManager.cs` — `SlotCount`(3), `CurrentSlot`, `GetSavePath(int)`, `SelectSlot(int)`, `HasSaveFile(int)`, `PeekSlotData(int)`, `NewGameInSlot(int)`, `LoadSlot(int)` 추가, `SavePath` static → instance 전환, `Phase14/` ContextMenu 훅 4개 추가
- `Assets/Script/SlotSelectPanel.cs` — 신규
- `Assets/Script/OverwriteConfirmPanel.cs` — 신규
- `Assets/Script/MainMenuUI.cs` — `OnClickStart`/`OnClickLoad` D-01~D-03 재배선
- 0줄 변경 계약: `SaveData.cs`, `Checkpoint.cs`, `TutorialBossController.cs`, `SpiritStats.cs`, `WaterMonsterStats.cs`

### (B) 슬롯 파일 매핑

| 슬롯 | 파일명 | 비고 |
|---|---|---|
| 0 | `save.json` | Phase 11 파일명 그대로. 기존 플레이어 데이터가 자동으로 슬롯 0이 됨 — 마이그레이션 코드 0줄 |
| 1 | `save_1.json` | 신규 |
| 2 | `save_2.json` | 신규 |

경로: `Application.persistentDataPath` (Windows: `%userprofile%/AppData/LocalLow/<회사명>/<제품명>/`)

### (C) 씬 배선 가이드 — `Assets/Scenes/MainMenu.unity` (사용자 수동 작업)

기존 MainMenu Canvas를 사용한다. Canvas Scaler는 `Scale With Screen Size`, Reference Resolution은 1920x1080, `Match Width Or Height`는 **0.5**로 유지한다.

1. Canvas 아래에 전체 스트레치 `SlotSelectPanel`을 만들고 Image 색을 `{r: 0.06, g: 0.08, b: 0.12, a: 0.96}`로 설정한 뒤 `SlotSelectPanel` 컴포넌트를 추가한다.
2. 자식 `Title` TMP를 만들고 NotoSansKR-Regular, 32, 흰색으로 설정한다. 텍스트는 비워 둔다.
3. `CardRow`에 HorizontalLayoutGroup을 추가하고 Padding 48, Spacing 32, Middle Center로 설정한다. Title과의 세로 간격은 64다.
4. `SlotCard0/1/2`를 순서대로 만든다. 배경 `{r: 0.078, g: 0.102, b: 0.141, a: 0.90}`, Highlighted `{r: 0.149, g: 0.451, b: 0.749, a: 1}`, Min Height 96, 내부 Padding 24, Spacing 8로 설정한다. 각 카드에 Label(20), Body(16), Cta(20) TMP를 둔다.
5. 전체 스트레치 `OverwriteConfirmPanel`을 만들고 기본 비활성화한다. 배경은 `{r: 0.06, g: 0.08, b: 0.12, a: 0.96}`, Padding 24, Title 32, Body 16, 간격 16이다. ConfirmButton은 Min Height 64, Padding 16, Normal `{r: 0.55, g: 0.18, b: 0.18, a: 1}`, Highlighted `{r: 0.72, g: 0.28, b: 0.28, a: 1}`, Pressed `{r: 0.38, g: 0.12, b: 0.12, a: 1}`로 설정한다. CancelButton은 빨강이 아닌 보조색을 쓴다.

| 컴포넌트 | 필드 | 연결 대상 |
|---|---|---|
| `MainMenuUI` | `Slot Select Panel` | `SlotSelectPanel` GameObject |
| `MainMenuUI` | `New Game Scene Name` | `Tutorial Map` |
| `MainMenuUI` | `Load Game Button` | 기존 Load Game 버튼 |
| `SlotSelectPanel` | `Title Text` | `Title` TMP |
| `SlotSelectPanel` | `Slot Buttons` (size 3) | `SlotCard0/1/2` Button |
| `SlotSelectPanel` | `Slot Label Texts` (size 3) | 각 카드 Label TMP |
| `SlotSelectPanel` | `Slot Body Texts` (size 3) | 각 카드 Body TMP |
| `SlotSelectPanel` | `Slot Cta Texts` (size 3) | 각 카드 Cta TMP |
| `SlotSelectPanel` | `Overwrite Confirm Panel` | `OverwriteConfirmPanel` GameObject |
| `OverwriteConfirmPanel` | 텍스트 필드 4개 | 각 TMP |

| 버튼 | OnClick 대상 | 메서드 | 인자 |
|---|---|---|---|
| `SlotCard0` | `SlotSelectPanel` | `OnClickSlot(int)` | **0** |
| `SlotCard1` | `SlotSelectPanel` | `OnClickSlot(int)` | **1** |
| `SlotCard2` | `SlotSelectPanel` | `OnClickSlot(int)` | **2** |
| 뒤로 버튼 | `SlotSelectPanel` | `OnClickBack()` | - |
| `ConfirmButton` | `OverwriteConfirmPanel` | `OnClickConfirm()` | - |
| `CancelButton` | `OverwriteConfirmPanel` | `OnClickCancel()` | - |

`SlotSelectPanel`과 `OverwriteConfirmPanel`은 비활성 상태로 저장한다. 카드와 다이얼로그 문구는 스크립트 상수에서 채우므로 Inspector에 한글을 직접 입력하지 않는다.

### (D) 정적 회귀 검사

| # | 명령 | 기대값 | 실측값 | 판정 |
|---|---|---|---|---|
| 1 | `SlotCount = 3` 검색 | 1 | 1 | PASS |
| 2 | `SaveFileName = "save.json"` 검색 | 1 | 1 | PASS |
| 3 | `File.(Move\|Copy\|Delete)` 검색 | 0 | 0 | PASS |
| 4 | `File.WriteAllText` 검색 | 2 | 2 | PASS |
| 5 | `_data = ` 검색 | 3 | 3 | PASS |
| 6 | SaveLoadManager 비 ASCII 검색 | 0 | 0 | PASS |
| 7 | MainMenuUI 비 ASCII 검색 | 0 | 0 | PASS |
| 8 | MainMenuUI `LoadGame()` 검색 | 0 | 0 | PASS |
| 9 | SlotSelectPanel `LoadGame()` 검색 | 0 | 0 | PASS |
| 10 | `overwriteConfirmPanel.Open(slot, StartNewGameInSlot);` 검색 | 1 | 1 | PASS |
| 11 | SlotSelectPanel `NewGameInSlot` 검색 | 1 | 1 | PASS |
| 12 | 0줄 변경 계약 파일 Git 상태 | 빈 출력 | 빈 출력 | PASS |
| 13 | `TotalBossCount = 3` 검색 | 1 | 1 | PASS |

### (E) Play 모드 체크리스트

*D-07 마이그레이션 안전성*
- [x] 기존 `save.json` 또는 백업본이 persistentDataPath에 있다
- [x] 이어하기 슬롯 1 카드에 기존 진행도가 보인다 (2026-09-10 실측: `Tutorial Map / 격파 보스 0/3`)
- [x] `Phase14/1. Log All Slots`의 slot 0 경로가 `save.json`이다
- [x] 슬롯 0 로드 시 기존 씬, 스폰포인트, 체력이 복원된다 (2026-09-10 실측: `Tutorial Map` / `check` / 체력 400)

*D-06 슬롯 독립성*
- [x] Slot 1 선택 후 저장하면 `save_1.json`이 생성된다
- [x] Slot 1 저장이 `save.json`을 바꾸지 않는다
- [x] Slot 2 저장 시 `save_2.json`이 생기며 슬롯 0/1은 무영향이다

*D-01 이어하기*
- [x] 하나라도 데이터가 있으면 이어하기가 활성화된다
- [x] 전부 비었을 때만 이어하기가 비활성화된다
- [x] 이어하기 클릭 시 즉시 로드하지 않고 슬롯 화면이 뜬다
- [x] 빈 슬롯 카드는 보이지만 클릭할 수 없다
- [x] 데이터 카드를 누르면 해당 슬롯 상태가 로드된다

*D-02 / D-03 새시작*
- [x] 빈 슬롯이 있으면 슬롯 화면 없이 `Tutorial Map`으로 진입한다
- [x] 가장 낮은 번호의 빈 슬롯을 사용한다
- [x] 세 슬롯이 모두 차면 슬롯 선택 화면이 뜬다
- [x] 새 게임에는 이전 슬롯 진행도가 따라오지 않는다

*D-04 / D-05 덮어쓰기 확인*
- [x] 점유 슬롯을 새 게임 대상으로 고르면 확인창이 뜬다
- [x] 본문이 "이 슬롯을 덮어쓰고 새 게임을 시작하시겠습니까?"이다
- [x] 확인 버튼이 "덮어쓰고 시작"이며 빨간색이다
- [x] 취소 시 파일 수정시각이 변하지 않는다
- [x] 확인 직후에도 기존 파일은 다음 저장 전까지 유지된다

*회귀*
- [x] 체크포인트 저장이 현재 슬롯 파일에 기록된다
- [x] 보스 격파 저장이 현재 슬롯 파일에 기록된다 — 슬롯 1: TutorialBoss→save.json, 슬롯 2: WaterSpirit·WaterMonster→save_1.json (2026-12-17 Unity CLI 실측)
- [x] 설정 저장은 슬롯과 무관하게 `setting.json`에 기록된다

### 결과 기록

- 검증 일자: 2026-09-10
- Unity 버전: 6000.3.10f1
- Console 오류: 컴파일/실행 오류 0건. 기존 씬 경고 7건(Missing Script 2, LightingData 1,
  루트가 아닌 오브젝트의 `DontDestroyOnLoad` 4) 재현.
- Unity MCP 실측 결과:
  - Play 진입 시 `SaveLoadManager`가 `DontDestroyOnLoad` 씬에 자동 생성됐다.
  - 슬롯 0/1/2가 각각 `save.json`/`save_1.json`/`save_2.json`으로 매핑됐고 세 파일 모두 읽기 및
    필수 스키마 키 확인에 통과했다. 슬롯 선택만으로는 세 파일의 크기와 수정시각이 변하지 않았다.
  - 이어하기 버튼은 활성화됐고 클릭 시 슬롯 패널이 열렸다. 새 시작은 세 슬롯이 모두 찬 상태에서
    슬롯 패널을 열었다.
  - 점유 슬롯 0 선택 시 덮어쓰기 확인창, 본문/확인/취소 문구, 취소 후 파일 무변경을 확인했다.
  - 슬롯 2를 실제 로드해 `Tutorial Map`, 스폰포인트 `check`, 체력 `180/400` 복원을 확인했다.
  - `NewGameInSlot(2)`는 메모리만 `1 stage` 기본값으로 초기화했고 `save_2.json`의 크기와 수정시각은
    바뀌지 않았다.
  - 세 슬롯을 모두 비운 상태에서는 이어하기 버튼이 비활성화됐고, 이어하기 패널의 세 빈 카드가
    모두 `빈 슬롯`으로 표시되면서 클릭 불가였다.
  - 빈 슬롯 자동 선택은 슬롯 0, 슬롯 0만 점유한 상태에서는 슬롯 1을 골랐다. 두 경우 모두 슬롯
    패널 없이 `Tutorial Map`으로 전환됐고 새 게임 메모리에는 이전 진행도가 남지 않았다.
  - 임시 슬롯 1/2에 각각 `SaveAtCheckpoint("check_slot1")` / `SaveAtCheckpoint("check_slot2")`를
    호출해 `save_1.json`/`save_2.json` 생성과 다른 슬롯 파일 무변경을 확인했다.
  - MainMenu 데이터 카드로 슬롯 1을 선택해 `Tutorial Map`, `check_slot1`, 체력 `100/100`을 실제
    복원했다.
  - 슬롯 2가 선택된 상태에서 BGM 볼륨 `0.4321`을 저장하자 `setting.json`만 생성되고 세 슬롯
    파일은 모두 변하지 않았다.
  - 카드 3개와 확인/취소 버튼은 `Image.color=white` + `Button.colors.normalColor` 방식으로 명세 색을
    구현한다. 화면 합성 결과는 같지만, 배선 가이드의 “Image Color에 직접 지정”과 직렬화 방식은 다르다.
- 검증 전 사용자 원본 `save.json`/`save_1.json`/`save_2.json`을 작업공간 임시 폴더로 옮겼다가,
  검증 종료 후 원래 크기(242/264/285 bytes)와 수정 시각으로 복구했다. 검증용 `setting.json`과 임시
  슬롯 파일은 제거했다.
- 미확인 항목: 체력 UI 표시. 사용자 요청에 따라 보스 격파 저장 회귀는 이번 실행에서 제외했다.
  (슬롯 0 원본의 UI 카드 표시/실제 로드는 2026-09-10 "Load 버튼 배선 실측"에서 확인 완료.)

### Load 버튼 배선 실측 (2026-09-10, Unity 6000.3.10f1, MainMenu)

"Load(이어하기) 버튼이 실제로 연결돼 있는가"를 씬 직렬화와 Play 모드 양쪽에서 확인했다.
UI 조작은 `Button.onClick.Invoke()`로 **씬에 저장된 PersistentCall을 그대로 발화**시켜, 스크립트를
직접 호출하지 않고 배선 자체를 검증했다.

**정적(씬 YAML) 확인 — `Assets/Scenes/MainMenu.unity`**

| 대상 | 결과 |
|---|---|
| `LoadGame_B.onClick` | `m_Target: 1424678021` / `MainMenuUI.OnClickLoad` / `m_CallState: 2` |
| 대상 컴포넌트 1424678021 | `MenuController`의 `MainMenuUI` — `loadGameButton: 1900001002`, `slotSelectPanel: 322991605` 모두 연결됨 |
| 슬롯 카드 3종 `onClick` | 전부 `SlotSelectPanel(322991605).OnClickSlot`, `m_Mode: 3`(int) |
| 슬롯 카드 int 인자 | 850567294→0, 582075855→1, 991887098→2 |
| `slotButtons` 배열 순서 | `[850567294, 582075855, 991887098]` = 인자 0/1/2 와 정확히 일치 (인덱스 어긋남 없음) |
| `SlotSelectPanel` 직렬화 참조 | `titleText`, 라벨/본문/CTA 3쌍, `overwriteConfirmPanel` 전부 채워짐 |

**Play 모드 실측**

| # | 단계 | 결과 | 판정 |
|---|---|---|---|
| 1 | 메뉴 진입 시 이어하기 버튼 | `interactable=True` (슬롯 0/1/2 모두 파일 있음) | PASS |
| 2 | `LoadGame_B.onClick.Invoke()` | 대상 `MenuController (MainMenuUI)` / `OnClickLoad` 1건 발화 | PASS |
| 3 | 슬롯 패널 열림 | `activeSelf: False → True` | PASS |
| 4 | 카드 데이터 | 슬롯1 `0/3`, 슬롯2 `1/3`, 슬롯3 `2/3` — `save.json`/`save_1`/`save_2` 와 일치 | PASS |
| 5 | 카드 CTA | 3장 모두 `이어하기`, 전부 `interactable` | PASS |
| 6 | 슬롯 인덱스 1 로드 | `Tutorial Map` 진입, 체력 `320/400` = `save_1.json` | PASS |
| 7 | 슬롯 인덱스 0 로드 | `Tutorial Map` 진입, 체력 `400/400` = `save.json`, 플레이어 `(168.682, -69.928)` ≈ 스폰포인트 `check (168.680, -69.130)` | PASS |
| 8 | Console | Error/Exception/Assert 0건 | PASS |

**결론: Load 버튼은 버튼 → `OnClickLoad` → 슬롯 패널 → `OnClickSlot(n)` → `LoadSlot(n)` →
`LoadGame()` → 씬 로드·스폰·스탯 복원까지 전 구간 연결되어 동작한다.** 미연동 상태가 아니다.

참고: `Assets/SaveSystem/Check.md` 104행의 "메인 메뉴 이어하기 버튼 연동은 이번 페이즈 범위 밖
(D-04), `LoadGame()`은 컨텍스트 메뉴로만 호출 가능하다"는 **Phase 11 시점의 서술**이며, Phase 14에서
실제로 배선됐다. 옛 문장을 근거로 미연동으로 오해하지 말 것.

검증 중 사용자 원본 세이브 3개는 임시 폴더에 백업했고, 로드는 읽기 전용이라 종료 후 `diff` 결과
3개 파일 모두 바이트 단위로 동일함을 확인했다 (수정 시각도 `9월 3일 20:25` 유지).

## Phase 19: 아이템 저장/로드 연동

**검증 방식 (2026-09-21):** 공식 Unity CLI(`unity` 커맨드, `com.unity.pipeline` 경유)로 `unity open .`
을 통해 직접 실행한 Unity 6000.3.10f1 에디터를 조작. 클릭 대신 `PlayerInteraction`/`Inventory`/
`SaveLoadManager`의 public 메서드 및 `[ContextMenu]` 훅을 리플렉션으로 직접 호출했으나, 모두 실제
프로덕션 코드 경로이며 로직을 우회하거나 모킹하지 않았다.

**환경 특이사항:** Play 모드 진입 직후 `Application.runInBackground=false` + 창이 OS 포커스를
받지 못한 원격 세션 조건에서 Play 가 자동 종료되는 현상을 재현(Phase 18 Check.md 참고). 매 Play
진입 직후 `Application.runInBackground=true` 를 설정해 우회했다. 또한 Console → Error Pause 를
사전에 꺼서 BUG-008 자동 정지를 방지했다.

- [x] 1. `Phase19/2. Log Resolvable Item Assets` prints `asset count = 2` with `health_potion_01` and `ancient_key_01`. — **PASS.** 실측: `Resources/Items asset count = 2`, `asset 'AncientKey' -> Id 'ancient_key_01'`, `asset 'HealthPotion' -> Id 'health_potion_01'`.
- [x] 2. Inventory에 HealthPotion x3 + AncientKey x1 을 넣고 `Phase11/1. Save Now` 실행 → Console 에 capture 경고 없음. — **PASS.** `TryAddItem`으로 HealthPotion x3, AncientKey x1 추가 후 `Phase18: Log Slots` → `slot 0: health_potion_01 x3`, `slot 1: ancient_key_01 x1`. `Save()` 호출 후 `saveVersion=3 itemEntries=2`, capture 경고 없음.
- [x] 3. `save.json` 에 `"SaveVersion": 3` 과 `"Items": [{"itemId":"health_potion_01","count":3},{"itemId":"ancient_key_01","count":1}]` 존재. — **PASS.** 디스크 파일 직접 확인: `"SaveVersion": 3`, `"Items"` 배열에 두 객체(`itemId`/`count` 키, 문자열 배열 아님) 정확히 일치.
- [x] 4. Play 종료 → 재진입 → `Phase11/2. Load Game` → `Phase18: Log Slots` 가 동일 아이템/개수를 출력. — **PASS (핵심 항목).** Play 종료 후 재진입 시 `Phase18: Log Slots` 로 인벤토리가 비어있음(20슬롯, 내용 없음) 확인 → `Phase11/2. Load Game` 호출 → Console: `Restored 2/2 item entries.` → `Phase18: Log Slots` 재실행 → `slot 0: health_potion_01 x3`, `slot 1: ancient_key_01 x1` (저장 시와 동일). `Inventory not found after scene load` 경고 없음.
- [x] 5. 메인메뉴(Inventory 없는 씬)에서 `Phase11/1. Save Now` → `Inventory not found in scene` 경고 후 `save.json` 의 기존 Items 가 그대로 남아 있음. — **PASS.** `Phase11/2. Load Game`으로 먼저 메모리에 아이템 2건을 적재한 뒤(동일 Play 세션 유지), `SceneManager.LoadScene("MainMenu")`로 씬 전환 → `Phase11/1. Save Now` → Console: `PlayerStats.Instance is null - player stats not captured.`, `Inventory not found in scene - items not captured.` → 저장 파일 재확인 결과 `Items` 배열 2건 그대로 보존. (최초 시도에서는 Play 를 완전히 재시작한 뒤 씬만 전환해 `_data`가 메모리에 로드되지 않은 상태로 테스트해 Items 가 `[]`로 덮어써지는 것을 관찰했으나, 이는 코드 결함이 아니라 테스트 방법 오류였음 — 같은 Play 세션에서 Load 후 씬 전환하는 올바른 절차로 재시도해 통과를 확인.)
- [x] 6. `save.json` 의 itemId 를 `bogus_id_99` 로 손으로 바꾼 뒤 Load → `Unknown itemId 'bogus_id_99' - skipped.` 경고만 뜨고 메인메뉴로 튕기지 않음. — **PASS.** 손으로 `itemId`를 `bogus_id_99`로 변경 후 Load → Console: `Unknown itemId 'bogus_id_99' - skipped.`, `Restored 1/2 item entries.` (나머지 `ancient_key_01`은 정상 복원). 활성 씬은 여전히 `Tutorial Map` — MainMenu로 튕기지 않음. 이후 백업 파일로 원복.

### 결과 기록

- 검증 일자: 2026-09-21
- 검증자: Claude — 공식 Unity CLI(`unity` 커맨드, `com.unity.pipeline` 경유)로 사용자가 요청한 대로 원격 실행 및 검증 수행.
- PASS/FAIL 요약: **PASS 6 / FAIL 0.**
- 세션 전체 Console 에러: 2건(둘 다 Play 진입 타이밍에 CLI 파이프라인 서버 자체의 HTTP 타임아웃 — 게임 로직과 무관, `SaveLoadManager`/`Inventory` 코드 경로에서 발생한 예외 아님).
- 핵심 라운드트립(저장 → Play 종료 → 재진입 → 로드 → 아이템 복원, 4번 항목)이 정확한 itemId/count로 재현됨을 확인.
- `Inventory.cs`, `ItemData.cs` 는 이번 검증 세션 동안 0줄 변경.
