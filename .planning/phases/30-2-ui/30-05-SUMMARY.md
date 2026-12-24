---
phase: 30-2-ui
plan: 05
status: complete
date: 2026-12-24
editor: 6000.6.11f1
---

# 30-05 SUMMARY — 2-1 과 진입 경로 실측

10개 항목 모두 최종 PASS. 처음 실행에서 SC5-attack 이 FAIL(BUG-309)이었고, plan 밖에서 /gsd:debug 로 고친 뒤(3a36e97b) 같은 절차로 다시 돌려 PASS. 이 plan 자체는 코드·씬을 고치지 않았다.

## 확인 (Task 1)
- 사용자 답: "포탈을 09 최종 구간으로 옮기고 30-05 진행해줘" (2026-12-24, 총괄 /gsd:manager 경유). 기록: `evidence/30-05-editor-confirm.txt`.
- plan 의 안내문(6000.3.10f1, 메인 미커밋 업그레이드)은 예전 상태라 지금 상태로 바꿔 적었다: 이 worktree 6000.6.11f1, 메인 에디터 닫힘(총괄 확인), 세이브는 백업 후 복원.
- dataPath 에 `phase-27-gimmicks-6e4fe7` 포함 확인.

## 결과
| ID | 결과 | 근거 |
|---|---|---|
| SC1-entry | PASS | 1 stage portal → 2 stage, A21_SpawnFromStage1 거리 0.494 (`evidence/30-05-sc1.txt`) |
| SC2-a | PASS | 몹 3 생존 중 석판 Unlocked=False, CanInteract=False |
| SC2-b | PASS | OnBasicAttackEvent 로 3마리 각각 30>20>10>destroyed, Unlocked=True, area5.cleared=True |
| SC2-c | PASS | 열기 ts=0, `evidence/30-05-hint21.png` 에 ●○● / ON OFF ON 보임, 닫기 버튼·재열기·Pause 로 닫기 |
| SC3-a | PASS | 해결 전 게이트 → A21_LoopbackReturn(0.494), HiddenPath06 유지, 페이드 0 |
| D-12 | PASS | T/F/T 로 해결 후 랜턴 계속 조작 가능, Lantern2 켰다 꺼도 solved·flag 유지 |
| SC3-b | PASS | Area6 → 안개·HiddenPath06 제거, 게이트 → A22_Arrival01(0.494) |
| SC3-c | PASS | 씬 다시 로드 후 안개·HiddenPath06 꺼진 채, 루프백 없음 |
| SC4 | PASS | ViewPanel 열림 ts=0, `evidence/30-05-view.png`, 닫기 ts=1, telescope.viewed=True |
| SC5 | PASS | 나무 트리거 2초 → Transformed=True, TempMob 활성 |
| SC5-attack | PASS (재실행) — [BUG-309](bugs/BUG-309-tree-tempmob-out-of-attack-reach.md) 해결 | 처음: 10타에도 HP 30 (몹이 지면 위 1.71 에 떠 공격 판정보다 0.39 높음). 수정 후: 3타 30>20>10>destroyed |

상세: `evidence/30-05-sc2-5.txt`. eval 스크립트 `evidence/30-05-eval-sc2b.cs`, `30-05-eval-sc5attack.cs` 에 `TakeDamage(` 없음.

## 참고 (결함 아님, 기록만)
- `SignpostPortal.CanInteract(null)` 은 False — 병합된 코드가 플레이어를 요구한다. 실제 PlayerInteraction 을 넘겨 확인.
- 석판 힌트가 열린 상태에서 Pause 를 누르면 힌트만 닫히고 일시정지 메뉴는 열리지 않는다.
- SC3-a 직전 실수로 Area6 트리거에 한 번 들어갔지만 순서 위반으로 거부돼 플래그 변화 없음(확인함).
- `evidence/30-05-console.json` 은 Play 종료 뒤 받아 비어 있다. 필요한 로그 줄은 evidence 텍스트에 옮겨 적었다. Play 중 error 0.
- 세이브: `save.json`, `save.json.bak` 을 백업에서 되돌림. 백업 위치는 editor-confirm 에 적음.

## 30-06 으로 넘길 것
- 3스테이지 포탈(후보 A, (1000, 20.77)): 2-2 를 진행해 09 에 걸어서 닿는지, 상호작용하면 `3 stage main` / `3 stage start` 로 가는지.

## Defects
- [BUG-309](bugs/BUG-309-tree-tempmob-out-of-attack-reach.md) — 2-1 나무 몬스터 TempMob 이 공격 범위 위에 떠 있음. 해결됨: 3a36e97b, SC5-attack 재실행 PASS. 점프 공격이 안 맞은 이유는 점프 꼭대기 근처에서 판정이 생겨 예전 몹보다 높았던 것(코드 결함 아님).
