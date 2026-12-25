---
phase: 30-2-ui
plan: 06
status: open
date: 2026-12-25
editor: 6000.6.11f1
---

# 30-06 SUMMARY — 2-2 실측 (미완료, BUG-313·314·315 열림)

아트 브랜치 병합(408cb58e) 뒤 Task 1·2 를 실행했다. 열린 버그가 있어 Task 3 사용자 승인은 아직 요청할 수 없다(plan 전제 조건). `30-06-signoff.txt` 는 만들지 않았다. 이 plan 자체는 코드·씬을 고치지 않았고, BUG-310·311·312 는 사용자 지시("세 건 고치기")로 plan 밖에서 고쳐(b609e593) 다시 쟀다.

## SC 결과 (30-05 + 30-06)
| SC | 상태 | 비고 |
|---|---|---|
| SC1 | PASS | 30-05 |
| SC2, SC3, SC4, SC5 | 기능 PASS, 걸어서 도달 OPEN — BUG-314 | 30-05. 2-1 위층 사다리는 BUG-311 수정 후 통과. 첫 언덕(x 365.9)을 점프로 못 넘음 |
| SC6 | OPEN — BUG-315 | 리프트 자체는 PASS(BUG-310 해결), 켠 뒤 걸어서는 탈 수 없음 |
| SC7 | OPEN — BUG-313, BUG-314 | BUG-311·312 해결. 걸어서 순환하면 구역 기록이 빠지고, 01→02 턱을 못 넘음 |

## 30-06 항목
| ID | 상태 |
|---|---|
| D1 | PASS (화면도 재실행 PASS — [BUG-310](bugs/BUG-310-stage2-camera-maxx-1000.md) 해결) |
| D3-a | OPEN — [BUG-313](bugs/BUG-313-stage22-zone-triggers-narrow.md) |
| D3-b | PASS |
| D3-block (추가) | PASS (재실행) — [BUG-312](bugs/BUG-312-gate5to8-blocks-corridor.md) 해결 |
| D-20 | PASS (함수 호출 기준) |
| D-18 | PASS |
| D2 | OPEN — [BUG-313](bugs/BUG-313-stage22-zone-triggers-narrow.md) |
| D2-walk | PASS |
| D-13, D-14 | PASS |
| PORTAL3-walk (추가) | PASS |
| LADDER (추가) | PASS (재실행) — [BUG-311](bugs/BUG-311-stage2-ladder-tilemap-offset.md) 해결 |
| WALK (추가) | OPEN — [BUG-314](bugs/BUG-314-stage2-steps-higher-than-jump.md), [BUG-315](bugs/BUG-315-lift-leaves-before-boarding.md). 04→09→01→x 722 는 이어서 PASS |
| ART (추가) | PASS, 임시 그림 목록은 results 참고 |

상세: `evidence/30-06-results.txt`.

## 총괄 확인이 필요한 것 (배치·아트)
- BUG-311: Grid/Ladder 와 사다리 그림을 옮겼다(배치·아트 값 변경, b609e593).
- BUG-312: Gate_5to8 을 사다리 구멍으로 올렸다(배치 값 변경, b609e593).
- BUG-313: 트리거를 넓힐지 사용자 결정(추천: 넓힌다).
- BUG-314: 3칸 턱을 낮출지, 플레이어 점프를 높일지 사용자 결정.
- BUG-315: 리프트 출발 방식 사용자 결정.

## 확인하지 못한 것
- 1 stage 끝부터 09 까지 끊김 없는 전체 플레이. 2-2 는 01→02 받침 위, 02→03, 03→04 탑승을 걸어서 지나지 못했고, 2-1 은 첫 언덕 이후를 이어서 걷지 않았다.
- 마지막 Play 세션의 콘솔 error 1건 내용(에디터 종료 전에 읽지 못함).
- 물리 키 입력(입력 이벤트를 직접 발생시켜 확인).
