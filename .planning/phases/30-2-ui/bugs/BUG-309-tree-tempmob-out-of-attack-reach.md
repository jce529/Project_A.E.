# BUG-309 2-1 나무 몬스터 TempMob 이 플레이어 공격 범위 위에 떠 있어 맞지 않음

- 심각도: 높음 (SC5 미완 — 나무 몬스터 처치 불가)
- 상태: 해결됨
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

## 수정 준비 (/gsd:debug, 2026-12-24, 에디터 없이)
사용자 승인: "아트 적용 끝나면 BUG-309 고쳐줘" (총괄 경유). 2스테이지 아트 세션이 에디터를 반납하고 총괄이 차례를 알린 뒤 시작한다.

### 가설
- H1 (주원인): TempMob 이 지면보다 높이 떠서 공격 판정에 안 닿는다. 측정치로 뒷받침됨(0.39 모자람).
- H2 (점프 공격 실패): 미확인. 후보는 (a) 점프가 실제로 안 됐거나(Jump 는 jumpCount<1 일 때만, ResetJumpCount 는 착지 때), (b) attackBox 가 생성 순간 위치에 고정되는데 점프 0.25초 뒤 높이가 모자라거나 이미 내려왔거나, (c) 두 번째 점프부터 jumpCount 가 리셋되지 않았을 수 있다. 수정 후 진단으로 확인만 하고 따로 고치지 않는다.

### 원인 위치 (코드)
- `Assets/Editor/Stage2/Phase30Wiring21.cs` 의 `EnsureMobInstance(parent, prefab, active)` 가 매번 `instance.transform.localPosition = Vector3.zero` 로 덮는다. 나무 몹은 `A21_TreeMonster` 앵커(423.04, -13.36 — stage2-layout 이 TreeMonster 트리거 중심과 같게 잡은 자리) 바로 아래에 놓인다.
- 그래서 씬에서 몹만 내려도 Wiring21 을 다시 돌리면 되돌아간다.

### 높이 계산
- 석판 몹(맞음): 앵커 y 3.56, 지면 2.56 → 몹 중심 = 지면 + 1.0 (collider 1×1 → 아래 끝 지면+0.5).
- 나무: 지면 -15.57 (30-05 에서 플레이어 collider 아래 끝, x≈422). 같은 기준이면 몹 중심 y = -14.57 → 앵커 기준 localPosition y = -1.21.
- 확인: 몹 collider -15.07..-14.07 이 공격 판정 -15.45..-14.25 와 겹치고, 나무 트리거(-15.36..-11.36) 안에 남는다.
- 에디터에서 x 423.04 지면을 Physics2D 레이캐스트(트리거 제외)로 다시 재고, -15.57 이 아니면 그 값 + 1.0 을 쓴다.

### 수정안 (최소)
1. Wiring21: `EnsureMobInstance` 에 `Vector3 localPosition` 인자를 더한다. 석판 몹 호출은 `Vector3.zero` 그대로, 나무 몹 호출만 `new Vector3(0f, -1.21f, 0f)` (측정값으로 확정, 이유 주석 1줄).
   - 앵커를 옮기지 않는 이유: 앵커는 stage2-layout 이 정한 TreeMonster 자리이고, 아트 브랜치도 같은 씬을 고치므로 레이아웃 값은 건드리지 않는다.
2. 에디터에서 Wiring21 을 실행해 씬을 저장한다.
3. 씬 diff 확인: 나무 TempMob 프리팹 인스턴스의 `m_LocalPosition.y` override 한 곳만 바뀌어야 한다. 다른 줄이 섞이면 되돌리고 원인을 본다.
4. Wiring21 두 번째 실행 → 씬 변경 없음(재실행 안전) 확인.
5. 에디터 recompile 후 console error CS 0 확인.

### 재확인 절차 (30-05 SC5 / SC5-attack 과 같게)
1. 세이브 폴더 백업(이전과 같은 방식, 새 폴더).
2. 2 stage Play, runInBackground=true, 2-1 키 13개 false → LoadScene("2 stage").
3. SC5: 나무 트리거 중심에 2.5초 → Transformed=True, TempMob active.
4. SC5-attack: `evidence/30-05-eval-sc5attack.cs` 와 같은 driver 로 OnBasicAttackEvent → health 30>20>10>destroyed 기대, PlayerAttackDamager 충돌 로그 확인.
5. 진단(H2): SC5-attack 전에 점프 1회 후 0.1초 간격으로 플레이어 y·jumpCount·IsGrounded 를 찍어 점프가 실제로 되는지 기록.
6. Play 종료, 세이브 복원, evidence 에 "SC5-attack PASS" 추가, 이 문서 상태 `수정됨 — 재검증 필요` → 통과 확인 후 `해결됨`, README 행·30-05 SUMMARY 갱신, 커밋.

## 해결
- 해결일: 2026-12-24
- 수정 커밋: 3a36e97b (Phase30Wiring21 에 위치 인자 추가, 나무 몹 localPosition y -1.21; 씬 diff 는 그 몹의 m_LocalPosition.y override 한 줄, Wiring21 재실행 시 추가 변경 없음)
- 검증 증거: `evidence/30-05-sc2-5.txt` 의 "BUG-309 재확인" 절 — SC5-attack PASS (30>20>10>destroyed, 3타), `evidence/30-05-console-bug309.json`. 점프 공격 실패 원인(H2)도 같은 절에 기록: 점프는 정상, 판정이 점프 꼭대기 근처에서 생겨 예전 몹보다 높았음.
