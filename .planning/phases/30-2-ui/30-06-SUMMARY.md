---
phase: 30-2-ui
plan: 06
status: open
date: 2026-12-25
editor: 6000.6.11f1
---

# 30-06 SUMMARY — 2-2 실측 (미완료, 버그 4건 열림)

아트 브랜치 병합(408cb58e) 뒤 Task 1·2 를 실행했다. 열린 버그가 있어 Task 3 사용자 승인은 아직 요청할 수 없다(plan 전제 조건). `30-06-signoff.txt` 는 만들지 않았다. 이 plan 에서 코드·씬은 고치지 않았다.

## SC 결과 (30-05 + 30-06)
| SC | 상태 | 비고 |
|---|---|---|
| SC1 | PASS | 30-05 |
| SC2, SC3, SC4, SC5 | 기믹 동작 PASS | 30-05 는 지점마다 플레이어를 놓고 쟀다. 걸어서는 2-1 위층에 못 올라간다 → BUG-311 |
| SC6 | OPEN — BUG-310 | 탑승은 정상, 화면에 안 보임 |
| SC7 | OPEN — BUG-311, BUG-312, BUG-313 | 기믹·저장은 정상, 실제 이동 경로가 막힘 |

## 30-06 항목
| ID | 상태 |
|---|---|
| D1 | PASS (화면은 OPEN — [BUG-310](bugs/BUG-310-stage2-camera-maxx-1000.md)) |
| D3-a | OPEN — [BUG-313](bugs/BUG-313-stage22-zone-triggers-narrow.md) |
| D3-b | PASS |
| D3-block (추가) | OPEN — [BUG-312](bugs/BUG-312-gate5to8-blocks-corridor.md) |
| D-20 | PASS (함수 호출 기준) |
| D-18 | PASS |
| D2 | OPEN — [BUG-313](bugs/BUG-313-stage22-zone-triggers-narrow.md) |
| D2-walk | PASS |
| D-13, D-14 | PASS |
| PORTAL3-walk (추가) | PASS |
| LADDER (추가) | OPEN — [BUG-311](bugs/BUG-311-stage2-ladder-tilemap-offset.md) |
| ART (추가) | PASS, 임시 그림 목록은 results 참고 |

상세: `evidence/30-06-results.txt`.

## 총괄 확인이 필요한 것 (배치·아트)
- BUG-311: Grid/Ladder 위치와 사다리 아트를 함께 옮겨야 한다.
- BUG-312: Gate_5to8 Blocker 위치. BUG-311 과 같이 고친다.
- BUG-313: 트리거를 넓힐지, 기준을 바꿀지 사용자 결정.

## 확인하지 못한 것
- 1 stage 끝부터 09 까지 끊김 없는 전체 플레이(BUG-311 때문에 불가).
- 물리 키 입력(입력 이벤트를 직접 발생시켜 확인).
