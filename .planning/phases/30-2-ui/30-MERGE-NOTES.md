# 통합 브랜치 병합 기준 (매니저 전달, 2026-12-24) — 참고용, 시작 승인 아님

시작 조건: 사용자가 이 세션에 직접 입력할 때만. 순서: 30-03 완료 → 미커밋 에디터 자동 변경 백업·되돌리기 → `refs/heads/integration/jce-jgj-plus-local` 을 이 브랜치로 병합 → 보고, 30-04 전 정지. 통합 브랜치 변경·push 금지.

충돌 7개 (merge-base f60c58df, 비교 기준 361ce531):
1. `2 stage.unity`: 이 브랜치 씬을 택하고 통합 브랜치 변경을 옮김(YAML 수작업 병합 금지).
   - UI Group/ESC: StagePauseMenu.prefab 인스턴스, 기존 PauseMenuController m_Enabled 0·pausePanel 비움, UIPanelProperties targetState 1
   - HealthBarController: healthBarPrefab guid 3e770b89e82ef3844a984267d8fbecd6, canvasParent 482171007, heartsParent·heartContainerPrefab 비움
   - WaterUIController: waterController 는 fileID 를 옮기지 말고 에디터에서 씬 Player 프리팹 인스턴스(1769671197)의 WaterController 컴포넌트로 연결, 저장 후 null 아님 확인. waterBarPrefab guid c1f84ff39561a9945853c7b001635abe, canvasParent 482171007, min 0.07, max 1, bottlesParent·bottleSlotPrefab 비움
   - UI Canvas/HP Panel, Bottle Panel: m_IsActive 0
   - portal(SignpostPortal): nextSceneName `3 stage main`, spawnPointName `3 stage start`
   - Grid/Secretwall(InteractableWall): allowPlayerInteraction 0
   - Stage21Progress 의 stage22Entry 오버라이드는 옮기지 않음
   - ControllMenu·SettingMenu·KeyBindMenu·UIManager·EnvironmentManager·체크포인트: 빈 필드·기본값만 추가, 옮길 것 없음. ESC·ClearPanel 의 UIPanelProperties targetState 1 확인
   - StagePauseMenu.prefab(guid 4274a630ea195def9a6792810d3aadc2)은 UI Group/ESC(RectTransform 219304654) 아래에 오버라이드 없이 추가(파일은 병합으로 들어옴)
2. `1 stage.unity`: 통합 브랜치 버전 + 끝 포탈 spawnPointName 만 `A21_SpawnFromStage1`
3. `Stage21Stage22Gate.cs`: 이 브랜치 버전, `stage22Entry` 필드 제거
4. `EditorBuildSettings.asset`: 통합 브랜치 버전, `2 stage` 1회 등록 확인
5. `PlayerInteraction.cs`·`PlayerAbsorb.cs`·`PlayerInteractionVerification.cs`: 통합 브랜치 버전

병합 후: 6000.6.11f1 런타임·에디터 어셈블리 컴파일 / Grid/Surface·Grid/Wall CompositeCollider2D 재생성, 형상 ≠ 0 (dc32a99a 참고) / Phase30Wiring21·30-03 빌더 재실행 → TempMob 4, Teleport 2, areaEnemies 3 / portal (337.36,-40.85)·check (94.5,49.4)·check2 (644.5,49.4) 는 뜨거나 묻혔는지 확인만, 좌표 이동 금지.
7개 외 충돌이나 기준과 다른 내용 → 멈추고 보고.
정정: clearedKey s2.a.area5.cleared 는 씬 오버라이드가 아니라 Stage21Progress.prefab(1032행)에 있음.

## 보정 (매니저, 2026-12-24 2차)
- 병합 시작 전: `git merge-base --is-ancestor 0ae4258f refs/heads/integration/jce-jgj-plus-local` 확인. 0ae4258f(`claude/play-verify-e638ec`: 버그 6건 수정 + 키보드 메뉴)가 없으면 병합하지 말고 사용자에게 물어봄. 들어온 뒤에도 충돌은 같은 7개로 예상.
- 병합 후 Play 확인 추가: `2 stage` Play → Esc 로 메뉴 열림, 방향키·Enter 로 이동·닫힘, 체력·물 막대 표시와 값 변화. 참고 기록: `refs/heads/claude/play-verify-e638ec` 의 `.planning/fix-verify-2026-12-24/MENU_stages.log`.

## 병합 결과 (2026-12-24)
- 백업: `C:/Users/chang/AppData/Roaming/Claude/side-session-notes/local_79f0fa19-4660-43e6-9f85-d2636b5e2b99/phase30-backup-editor-autochanges-2026-12-24/` (tracked.patch = 추적 파일 13개 diff, untracked/ = 3개 파일, manifest.json.worktree). 되돌리기 전 에디터 종료.
- 병합 7be7447d (76b2015f, 0ae4258f 포함 확인, 충돌 정확히 7개). 2 stage 이식 b9fe396a (에디터 SerializedObject).
- 컴파일: 6000.6.11f1 런타임·에디터 어셈블리 통과.
- CompositeCollider2D: Surface 10 shapes/56 points, Wall 6/24 — 재생성해도 동일, 씬 diff 없음(형상 0 아님).
- 재실행: Phase30Wiring21 done, TempMob 4, Teleport 2, 2-1 areaEnemies 3. PanelBuilder 재실행은 패널을 새 fileID 로 다시 만들어 diff 만 생겨 커밋본으로 되돌림(되돌린 뒤 3패널 eval OK).
- Play(2 stage): 체력 100→90, 물 1→0.814(5→4) 표시·갱신. 메뉴: pause 이벤트로 StagePauseMenu 열림(ts 0, Paused), 첫 선택 TabGame, 아래 이동 LangPrev>ScreenShakeToggle>TutorialHintToggle>QuitBtn, ResumeBtn Enter 로 닫힘, 재열기·pause 로 닫힘, 에러 0.
  - 한계: 에디터 창 포커스가 없어 실제 키 입력은 게임 액션에 전달되지 않고(Esc 키 상태는 눌림, pause 액션 미발생) 프레임도 멈춘다. 그래서 pause 이벤트 직접 호출 + EventSystem move/submit 이벤트 + EditorApplication.Step 으로 확인했다. 물리 키 입력 자체는 미확인.
  - 기존 `UI Group/ESC/Pause` 에도 PauseMenu 가 켜져 있음(통합 브랜치와 동일, play-verify 로그 pauseMenus=2). 이번엔 StagePauseMenu 가 열림.
- 좌표: check (150,-14.9)·check2 (700,-14.9) 는 지면(Surface -15.57) 위 정상(이미 stage2-layout 이 옮겨 둔 값으로, 매니저가 적은 옛 좌표와 다름). portal (337.36,-40.85) 는 아래에 지면이 없고 지형 바닥(-24.53)보다 약 16 아래 — 맵 밖, 도달 불가로 보임. 좌표는 옮기지 않음.
