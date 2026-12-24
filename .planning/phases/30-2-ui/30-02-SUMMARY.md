---
phase: 30
plan: 02
status: complete
completed: 2026-12-24
editor: 6000.6.11f1
commits: [41f39905, 1bb99232, 8ef086de, 06739ea9]
---

# 30-02 SUMMARY — 1 stage → 2 stage 진입, 2-1 연결

## 결과
- Task 1 (체크포인트): 사용자가 에디터 6000.6.11f1 선택. 기록 `evidence/30-02-editor-confirm.txt` (anchors=1, NOTICE, USER, EDITOR, dataPath, compile).
- Task 2 (8ef086de): `EditorBuildSettings.asset` 에 `2 stage` 등록(guid 85644ae2…), `1 stage.unity` SignpostPortal 2줄 변경(nextSceneName `2 stage`, spawnPointName `A21_SpawnFromStage1`). 에디터가 지운 `m_UseUCBPForAssetBundles: 0` 한 줄은 사용자 결정으로 이 커밋에 포함.
- Task 3 (06739ea9): `Assets/Editor/Stage2/Phase30Wiring21.cs` 작성(Codex) 후 에디터에서 2회 실행 → 2회 모두 `[Phase30Wiring21] done`, TempMob 인스턴스 4(태블릿 3 + 나무 몬스터 1) 유지.

## Acceptance
| 항목 | 결과 |
|---|---|
| TempMob.prefab: Enemy 태그·enemy·maxHealth 30·firePoint≠0 | 1·1·1·1 PASS |
| Stage21Progress: removesFog 1 / Monster 0 | 1 / 0 PASS |
| 2 stage: Stage2FadeTeleport 2, Phase30_UI 1 | PASS |
| 2 stage: Teleport 호출 2 | PASS — 단 게이트가 프리팹 인스턴스라 `propertyPath: …m_MethodName` + `value: Teleport` 오버라이드로 저장됨. plan 의 `grep "m_MethodName: Teleport"` 패턴은 0 이 나오며, 오버라이드 기준 2 |
| 2 stage: clearedKey s2.a.area5.cleared | PASS — 씬이 아니라 `Stage21Progress.prefab` 에 저장됨(씬 grep 0 은 그 때문). 에디터 리플렉션으로 확인 |
| eval "3\|True\|True" | 태블릿 오브젝트 이름은 `StoneTablet`(plan 의 "2-1" 이름 매칭은 실패) — 2-1 태블릿 areaEnemies=3, clearedKey s2.a.area5.cleared / TreeMonster enemy True / HiddenPath06 fog==self True → PASS |
| 좌표 미작성 | 앵커 아래 localPosition 0 만 기록. 크기는 D-00d A21_HiddenPath06 (2,4) 와 TempMob 내부 지오메트리(plan 명시 예외)뿐 |

## 이탈·수정
- 6000.6 컴파일 차단: GetInstanceID CS0619 → GetEntityId, 런타임 3곳(41f39905)·에디터 테스트 2줄(1bb99232). 둘 다 사용자 승인.
- Phase30Wiring21 `GetOrAdd` 의 `??` 가 Unity fake-null 로 Canvas 를 추가하지 않아 첫 실행 실패 → `!= null` 1줄 수정 후 재실행(06739ea9 에 포함). 첫 실행은 저장 전에 예외로 중단되어 씬은 저장되지 않았다.
- 6000.6 재직렬화: `serializedVersion 3`, `m_BlendShapeWeights`, hex 배열 타입 접미사(`answer: 010001y` = bool[] T/F/T, 로드 값 확인).
- `UI Canvas/Bottle Panel` 등 ContentSizeFitter 가 구동하는 sizeDelta 가 저장 시 0 으로 재계산됨(런타임에 다시 계산, 배치값 아님).

## 남은 주의
- D-02: `1 stage.unity`: 2-line change (nextSceneName/spawnPointName) at the SignpostPortal; main checkout has uncommitted 1 stage.unity edits → possible merge conflict at these lines.
- 새 스크립트·프리팹의 .meta 는 함께 커밋됨(Phase30Wiring21.cs.meta, Stage2.meta, TempMob.prefab.meta).
- 워킹트리에 6000.6 자동 변경(ProjectVersion, Packages, ProjectSettings 일부, .psb.meta, URP 설정)과 로컬 `com.unity.ai.assistant` 제거가 미커밋으로 남아 있다(의도적).
- 런타임 동작 검증은 30-05.
