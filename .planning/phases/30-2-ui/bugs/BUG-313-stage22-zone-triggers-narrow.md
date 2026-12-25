# BUG-313 2-2 구역 트리거가 구역 일부만 덮어 D3-a·D2 기준과 맞지 않음

- 심각도: 높음 (정상 경로로 걸어도 08·09·01 이 기록되지 않음. 2026-12-25 연속 걷기 후 낮음→높음)
- 상태: 확인됨 — 미해결
- 발견일: 2026-12-25
- 발견 경로: 30-06 Task 1 D3-a, Task 2 D2
- 영향 범위: `2 stage.unity` Stage22Progress/ZoneTriggers/Zone1..9 (폭 6)

## 증상
09→01 포탈로 도착해도 바로 01 로 기록되지 않고 loop.completed 가 켜지지 않는다. 수문과 폭포도 자기 구역 트리거 밖에 있다.

## 재현
1. 09 상태에서 A22_Portal09 상호작용.
2. 도착 직후 Current 와 s2.b.loop.completed 를 본다.

## 기대 / 실제
- 기대: 도착 직후 Current=Z1, loop.completed=True. 수문은 Zone7, 폭포는 Zone8 트리거 안.
- 실제: TryEnter 로 09 까지 만든 뒤에는 도착 직후 Current=Z9, loop.completed=False 이고 약 42 걸어 x 714 를 지나야 켜진다. **실제로 걸어서 순환하면 x 722 까지 가도 Current=Z5, loop.completed=False 로 끝내 켜지지 않는다.** 수문 768.64 는 Zone7(727..733) 밖, 폭포 927.36 은 Zone8(881..887) 밖.

## 증거
- `evidence/30-06-results.txt` D3-a, D2

## 원인
트리거가 구역 전체가 아니라 대표 지점에만 놓여 있다(폭 6). 05→08 사다리는 x 896.62 이고 석판·09 는 그 오른쪽이라 Zone8 트리거(880.84..886.84)를 지나지 않는다. 그래서 5→9, 5→1 이 인접하지 않은 이동으로 거부된다(`Stage22Progress.Adjacent`). 현재 loop.completed 를 읽는 코드는 없어 플레이 진행이 막히지는 않는다. 물체 배치 자체는 배치 SPEC 의 구역 범위와 맞는다.

## 수정 방향
(a) 트리거를 SPEC 의 구역 범위로 넓힌다(추천). (b) plan 기준만 바꾸는 방법은 실제 걷기에서 기록이 빠지는 문제를 해결하지 못한다. 사용자가 정한다.

## 완료 기준
D3-a·D2 절차와, 걸어서 04→09→01 순환했을 때 loop.completed=True 확인.

## 관련 문서
- `30-CONTEXT.md`, `30-06-PLAN.md`, `30-06-SUMMARY.md`

## 해결
- 해결일:
- 수정 커밋:
- 검증 증거:
