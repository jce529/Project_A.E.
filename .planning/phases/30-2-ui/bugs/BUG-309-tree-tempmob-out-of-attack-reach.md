# BUG-309 2-1 나무 몬스터 TempMob 이 플레이어 공격 범위 위에 떠 있어 맞지 않음

- 심각도: 높음 (SC5 미완 — 나무 몬스터 처치 불가)
- 상태: 확인됨 — 미해결
- 발견일: 2026-12-24
- 발견 경로: 30-05 Task 3, SC5-attack (Real-attack procedure)
- 영향 범위: `Assets/Scenes/2 stage/2 stage.unity` 의 `Anchors_Phase30/A21_TreeMonster/TempMob` (30-02 Phase30Wiring21 이 배치). 석판 TempMob 3마리는 영향 없음.

## 증상
나무 트리거에 2초 머물면 TempMob 이 나타나지만(변신 정상), 땅 위에서 기본 공격을 아무리 해도 체력이 줄지 않는다. 점프 공격도 맞지 않았다.

## 재현
1. 2 stage Play, 2-1 키 초기화 후 `A21_TreeMonster` 트리거 중심(423.04,-13.36)에 플레이어를 두고 2.5초 대기 → Transformed=True.
2. 플레이어를 TempMob 왼쪽 attackDistance(1.5) 지점 지면에 두고 오른쪽을 보게 한 뒤 `OnBasicAttackEvent` 10회.
3. TempMob HP 확인.

## 기대 / 실제
- 기대: 석판 몹처럼 30>20>10>destroyed.
- 실제: 30 그대로(10회), PlayerAttackDamager 충돌 로그 없음. 점프+공격 6회도 30.

## 증거
- `evidence/30-05-sc2-5.txt` 의 SC5-attack 줄
- `evidence/30-05-eval-sc5attack.cs`
- 측정값: TempMob collider y -13.86..-12.86 (Kinematic Rigidbody2D, 중력 영향 없음), 지면 -15.57, 플레이어 collider y -15.57..-14.05, attackBox y -15.45..-14.25.

## 원인 (추정, 측정 근거)
TempMob 이 `A21_TreeMonster` 앵커 위치(트리거 중심, 지면 위 약 2.2)에 localPosition 0 으로 놓이고 Kinematic 이라 떨어지지 않는다. 몸 아래가 지면보다 1.71 높아 기본 공격 판정(위쪽 끝 -14.25)과 0.39 떨어져 있다. 같은 prefab 의 석판 몹은 지면+1.0 에 있어 맞는다. 점프 공격이 왜 안 맞았는지는 확인하지 않았다(점프 실제 발생 여부 미확인).

## 수정 방향
TempMob 을 지면 높이로 내린다(예: localPosition y 를 지면+0.5 가 되게, 석판 몹과 같은 높이 기준). 코드 변경 없이 씬 배치만. Phase30Wiring21 에서 위치를 정한다면 그 스크립트에서 함께 고친다.

## 완료 기준
30-05 SC5-attack 을 같은 절차로 다시 돌려 `SC5-attack PASS` (OnBasicAttackEvent, health 30>…>destroyed) 가 evidence 에 추가될 것.

## 관련 문서
- `.planning/phases/30-2-ui/30-CONTEXT.md`, `30-02-PLAN.md`/`30-02-SUMMARY.md` (TempMob 배치), `30-05-PLAN.md`, `30-05-SUMMARY.md`

## 해결
- 해결일:
- 수정 커밋:
- 검증 증거:
