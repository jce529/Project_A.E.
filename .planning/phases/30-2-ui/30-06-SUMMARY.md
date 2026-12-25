---
phase: 30-2-ui
plan: 06
status: awaiting-user-signoff
date: 2026-12-25
editor: 6000.6.11f1
---

# 30-06 SUMMARY — 2-2 실측 (버그 모두 해결, 사용자 승인 대기)

아트 브랜치 병합(408cb58e) 뒤 Task 1·2 를 실행했다. 열린 버그가 없어 Task 3 사용자 승인만 남았다. `30-06-signoff.txt` 는 아직 만들지 않았다. 이 plan 자체는 코드·씬을 고치지 않았고, BUG-310·311·312 는 사용자 지시("세 건 고치기")로 plan 밖에서 고쳐(b609e593) 다시 쟀다. BUG-313·314·315 도 사용자 지시("추천대로 고치기")로 고쳐(f8542f30) 다시 쟀다.

## SC 결과 (30-05 + 30-06)
| SC | 상태 | 비고 |
|---|---|---|
| SC1 | PASS | 30-05 |
| SC2, SC3, SC4, SC5 | PASS | 30-05. BUG-311·314 수정 후 걸어서 도달 |
| SC6 | PASS (재실행) | BUG-310·315 해결. 걸어서 탑승·하차 |
| SC7 | PASS (재실행) | BUG-311·312·313·314 해결. 01→09→01 걸어서 완주 |

## 30-06 항목
| ID | 상태 |
|---|---|
| D1 | PASS (화면도 재실행 PASS — [BUG-310](bugs/BUG-310-stage2-camera-maxx-1000.md) 해결) |
| D3-a | PASS (재실행) — [BUG-313](bugs/BUG-313-stage22-zone-triggers-narrow.md) 해결 |
| D3-b | PASS |
| D3-block (추가) | PASS (재실행) — [BUG-312](bugs/BUG-312-gate5to8-blocks-corridor.md) 해결 |
| D-20 | PASS (함수 호출 기준) |
| D-18 | PASS |
| D2 | PASS (재실행) — [BUG-313](bugs/BUG-313-stage22-zone-triggers-narrow.md) 해결 |
| D2-walk | PASS |
| D-13, D-14 | PASS |
| PORTAL3-walk (추가) | PASS |
| LADDER (추가) | PASS (재실행) — [BUG-311](bugs/BUG-311-stage2-ladder-tilemap-offset.md) 해결 |
| WALK (추가) | PASS (재실행) — [BUG-314](bugs/BUG-314-stage2-steps-higher-than-jump.md), [BUG-315](bugs/BUG-315-lift-leaves-before-boarding.md) 해결 |
| ART (추가) | PASS, 임시 그림 목록은 results 참고 |

상세: `evidence/30-06-results.txt`.

## 총괄 확인이 필요한 것 (배치·아트)
- BUG-311: Grid/Ladder 와 사다리 그림을 옮겼다(배치·아트 값 변경, b609e593).
- BUG-312: Gate_5to8 을 사다리 구멍으로 올렸다(배치 값 변경, b609e593).
- BUG-313·314·315: 구역 트리거, 턱 높이, 리프트 방식 변경(배치 값 변경, f8542f30).
- 배치 원본 `.planning/quick/2026-12-17-stage2-layout/`(SPEC.md, stage2_zones.json)의 행 -10 세 곳을 -11 로 고쳐야 한다. 이 phase 범위 밖이라 고치지 않았다.
- 1·3스테이지 Surface Composite 에도 마찰 0 재질이 빠져 있다.

## 확인하지 못한 것
- 1 stage 끝부터 09 까지 끊김 없는 전체 플레이. 2-2 는 한 바퀴를, 2-1 은 01→05→02 를 각각 이어서 걸었다. 2-1 은 적을 끄고 걸었고, 석등 퍼즐 뒤 06 포탈까지는 이어서 걷지 않았다.
- 마지막 Play 세션의 콘솔 error 1건 내용(에디터 종료 전에 읽지 못함).
- 물리 키 입력(입력 이벤트를 직접 발생시켜 확인).
