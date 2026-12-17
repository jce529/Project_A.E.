# Roadmap: Project A.E — 최종보스 물괴물 (Water Monster)

## Overview

최종보스 '물괴물'을 4개 페이즈로 구현한다. 물 속성으로 회복되는 치유 필터, 공격 시 자가 HP 소모, 비/웅덩이 환경 기믹, 스택 기반 연쇄 폭발, 보스 순간이동, 이속/감속 장판, 광폭화까지 점진적으로 쌓아 올린다. 기존 `Assets/Enemy/NewBoss/Script/` 의 `BossController` / `BossStatsSystem` / State 패턴을 상속해 재사용한다.

## Phases

**Phase Numbering:**
- Integer phases (1, 2, 3, 4): 물괴물 보스 구현 순서
- Decimal phases (e.g., 2.1): 긴급 삽입 작업 (없음)

- [x] **Phase 1: 보스 기본 엔티티 및 코어 메커니즘** — 물괴물 엔티티, 물 속성 힐링 필터, HP 코스트 공격 (2026-04-12)
- [x] **Phase 2: 날씨 시스템 및 물 웅덩이 상호작용** — 비 날씨, 웅덩이 스포너/파괴/흡수, 파괴 불가 상태 전환 (2026-04-16)
- [x] **Phase 3: 폭발 기믹 연계 및 보스 순간이동** — 스택 임계 연쇄 폭발, 파괴 불가 웅덩이 텔레포트 패턴 (2026-04-16)
- [x] **Phase 4: 광폭화 및 장판 시스템** — 이속/감속 장판, 광폭화 모드 AI (completed 2026-04-16)

## Phase Details

### Phase 1: 보스 기본 엔티티 및 코어 메커니즘
**Goal**: 물괴물 보스가 씬에 존재하며, 물 속성 스킬에 맞으면 HP가 회복되고, 비-물 속성 스킬에는 대미지를 입으며, 공격 패턴 시전 시 자신의 HP를 스스로 소모한다.
**Depends on**: Nothing (first phase)
**Requirements**: REQ-WM-01, REQ-WM-02, REQ-WM-03, REQ-WM-P1-01, REQ-WM-P1-02, REQ-WM-P1-03, REQ-WM-X-01, REQ-WM-X-02
**Success Criteria** (what must be TRUE):
  1. 씬에 물괴물 보스(`WaterMonsterController : BossController`)가 배치되어 Idle/Chase/Combat 상태 전환이 동작한다.
  2. 플레이어가 Water 태그가 붙은 스킬로 보스를 타격하면 보스 HP가 회복된다 (시각 피드백 포함).
  3. 플레이어가 비-Water 스킬로 보스를 타격하면 정상 대미지가 들어간다.
  4. 보스가 공격 패턴을 시전할 때마다 보스의 HP가 패턴별로 정의된 값만큼 자가 소모된다 (최소 1 HP 보장).
  5. 최소 2종 기본 패턴(근접 1 + 원거리 1)이 동작하며 각 패턴은 HP 코스트를 가진다.
**Plans**: 5 plans

Plans:
- [x] 01-01-PLAN.md — 데미지 파이프라인 기반 (DamageInfo, BossStatsSystem 상속 친화화, CombatState 가상 가드)
- [x] 01-02-PLAN.md — WaterMonsterStats/Controller/CombatState 엔티티 3종
- [x] 01-03-PLAN.md — 플레이어 스킬 element 태그 + BossStatsSystem 우선 데미지 라우팅
- [x] 01-04-PLAN.md — Water 공격 패턴 (Melee/Ranged/Projectile) + Heal popup + SelectAttackStrategy override
- [x] 01-05-PLAN.md — Scene/Prefab/Animator 셋업 + Play Mode 수동 검증 체크포인트

### Phase 2: 날씨 시스템 및 물 웅덩이 상호작용
**Goal**: 2페이즈 진입 시 맵 전체에 비가 내리고, 랜덤하게 물 웅덩이가 스폰되며, 플레이어는 '물 가르기'로 파괴하거나 흡수하여 파괴 불가 상태로 전환할 수 있다.
**Depends on**: Phase 1
**Requirements**: REQ-WM-P2-01, REQ-WM-P2-02, REQ-WM-P2-03, REQ-WM-P2-04, REQ-WM-P2-05, REQ-WM-X-01
**Success Criteria** (what must be TRUE):
  1. 보스 HP가 특정 임계치(N%) 이하로 떨어지면 맵 전체에 비 이펙트가 발생한다.
  2. 비가 내리는 동안 맵 랜덤 위치에 `WaterPuddle` 오브젝트가 주기적으로 스폰된다.
  3. 플레이어의 `WaveSlice` 스킬이 파괴 가능 상태의 웅덩이를 파괴한다.
  4. 플레이어가 흡수 상호작용을 사용하면 플레이어 수분이 회복되고 해당 웅덩이는 파괴 불가 상태로 전환되며 시각적으로 구분된다.
  5. `PuddleStackManager` 가 파괴 불가 웅덩이 개수를 중앙에서 카운팅한다.
**Plans**: 3 plans

Plans:
- [x] 02-01-PLAN.md — Phase 2 인프라 (WeatherController, WaterPuddle, PuddlePool, PuddleSpawner, PuddleStackManager) + 페이즈 전환 트리거
- [x] 02-02-PLAN.md — 플레이어 상호작용 (WaveSlice 웅덩이 파괴 + F키 흡수 메커니즘)
- [x] 02-03-PLAN.md — 에디터 셋업 (프리팹/태그/씬 배치) + Play Mode 검증 체크포인트

### Phase 3: 폭발 기믹 연계 및 보스 순간이동
**Goal**: 파괴 불가 웅덩이가 임계치 이상 누적되면 연쇄 AoE 폭발이 발동해 플레이어에게 치명적 대미지를 주고, 보스는 파괴 불가 웅덩이를 매개체로 순간이동 패턴을 사용한다.
**Depends on**: Phase 2
**Requirements**: REQ-WM-P3-01, REQ-WM-P3-02, REQ-WM-02, REQ-WM-X-01
**Success Criteria** (what must be TRUE):
  1. 파괴 불가 웅덩이 개수가 설정된 임계치에 도달하면 연쇄 AoE 폭발 이벤트가 트리거된다.
  2. 폭발은 Player 레이어에만 대미지를 주며 시각적/사운드 피드백이 명확하다.
  3. 보스에 `WaterTeleportState` 가 추가되어 맵의 파괴 불가 웅덩이로 순간이동한다.
  4. 순간이동 패턴에도 REQ-WM-02 자가 HP 소모가 적용된다.
  5. 파괴 불가 웅덩이가 하나도 없을 땐 순간이동 패턴이 사용되지 않는다.
**Plans**: 2 plans

Plans:
- [x] 03-01-PLAN.md — 스택 임계 폭발 (PuddleStackManager 목록 API + PuddleExplosionController 경고/AoE/Pool Return)
- [x] 03-02-PLAN.md — 보스 순간이동 패턴 (WaterTeleportState + CombatState 텔레포트 분기 + 쿨다운)

### Phase 4: 광폭화 및 장판 시스템
**Goal**: 보스가 HP M% 이하에서 광폭화 모드로 진입해 공격 쿨타임이 대폭 감소하고, 맵에 이속/감속 장판을 생성하며 패턴을 난사한다.
**Depends on**: Phase 3
**Requirements**: REQ-WM-P4-01, REQ-WM-P4-02, REQ-WM-P4-03, REQ-WM-X-01
**Success Criteria** (what must be TRUE):
  1. 보스 HP가 M% 이하로 떨어지면 광폭화 상태로 전환되어 공격 쿨타임이 감소하고 패턴 시전 빈도가 증가한다.
  2. 보스가 맵에 `SpeedUpZone` / `SlowDownZone` 장판을 무작위 위치에 생성한다.
  3. 두 장판은 Player 레이어에만 이동 속도 버프/디버프를 적용한다.
  4. 광폭화 상태 전용 AI 로직이 장판 생성과 패턴 난사를 번갈아 수행한다.
  5. 광폭화 상태에서도 REQ-WM-02 HP 자가 소모는 유지되며 소모 속도가 증가한다.
**Plans**: 2 plans

Plans:
- [x] 04-01-PLAN.md — Zone 스크립트 신규 작성 + PlayerController speedModifier + 베이스 클래스 접근자 수정
- [x] 04-02-PLAN.md — 광폭화 트리거 + Zone 생성 + tick HP 소모 + CombatState 쿨다운 배율/장판 AI

## Progress

**Execution Order:**
Phases execute in numeric order: 1 -> 2 -> 3 -> 4

| Phase | Plans Complete | Status | Completed |
|-------|----------------|--------|-----------|
| 1. 보스 기본 엔티티 및 코어 메커니즘 | 5/5 | Complete | 2026-04-12 |
| 2. 날씨 시스템 및 물 웅덩이 상호작용 | 3/3 | Complete | 2026-04-16 |
| 3. 폭발 기믹 연계 및 보스 순간이동 | 2/2 | Complete | 2026-04-16 |
| 4. 광폭화 및 장판 시스템 | 0/2 | Complete    | 2026-04-16 |

# Roadmap: Project A.E — Milestone v2.0 물의_정령_보스_구현

## Overview

2스테이지 구조의 '분노한 물의 정령' 신규 보스를 순수 로직/상태머신으로 구현한다. 기존 `BossController` / `BossStatsSystem` 상속 구조를 재사용하며, 스테이지 1 3종 공격 패턴, 스테이지 2 은신·분신 시스템을 2개 페이즈로 완성한다. 애니메이션·시각 이펙트 없이 로직과 상태머신만 구현한다.

## Phases

**Phase Numbering:**
- v1.0 Phase 1~4 완료 이후 Phase 5부터 시작
- Integer phases (5, 6, 7): 물의 정령 보스 구현 순서 + 공격 패턴 판단 로직 리팩토링

- [x] **Phase 5: 보스 기반 엔티티 및 스테이지 1 공격 패턴** — 물의 정령 독립 엔티티, HP 시스템, 사망 처리, 돌진/투사체/튕겨내기 3종 패턴 (2026-04-30)
- [x] **Phase 6: 스테이지 전환 및 스테이지 2 은신·분신 시스템** — HP 50% 스테이지 2 전환, 은신 순간이동, 분신 3개 동시 존재 (2026-04-30)
- [ ] **Phase 7: 보스 공격 패턴 판단 로직 리팩토링** — CombatState 공유 기반에 TutorialBoss 스타일 조건부 판단 로직 도입, WaterSpirit 보스에 적용

## Phase Details

### Phase 5: 보스 기반 엔티티 및 스테이지 1 공격 패턴
**Goal**: 물의 정령 보스가 씬에 독립 엔티티로 존재하며, 플레이어를 감지해 전투 상태로 진입하고, 돌진/투사체/튕겨내기 3종 공격 패턴이 쿨다운 기반으로 동작하며, HP가 0이 되면 사망 처리된다.
**Depends on**: Nothing (first phase of milestone v2.0)
**Requirements**: CORE-01, CORE-02, CORE-04, S1-01, S1-02, S1-03
**Success Criteria** (what must be TRUE):
  1. 씬에 `SpiritController : BossController` 가 배치되어 플레이어 감지 시 Idle → Combat 상태 전환이 동작한다.
  2. 보스가 플레이어 피격을 받으면 `BossStatsSystem` 상속 HP가 감소하고, HP 0 도달 시 사망 처리(오브젝트 비활성화 또는 DeadState 전환)가 실행된다.
  3. 중거리 조건을 만족하면 돌진 패턴(S1-01)이 발동해 보스가 빠른 속도로 플레이어 방향으로 직선 이동 후 쿨다운 상태로 전환된다.
  4. 원거리 조건에서 투사체 패턴(S1-02)이 발동해 발사 시점의 플레이어 위치를 향해 Projectile이 날아가고, 히트 시 Player 레이어에 데미지가 적용된다.
  5. 플레이어가 근접 거리 내에 있을 때 튕겨내기 패턴(S1-03)이 발동해 플레이어에게 knockback과 데미지가 동시에 적용된다.
**Plans**: 2 plans

Plans:
- [x] 05-01-PLAN.md — SpiritStats + SpiritController + SpiritCombatState 기반 엔티티 3종
- [x] 05-02-PLAN.md — 3종 공격 패턴 (SpiritCharge / SpiritProjectileAttack+Projectile / SpiritRepel)

### Phase 6: 스테이지 전환 및 스테이지 2 은신·분신 시스템
**Goal**: 보스 HP가 50% 이하로 떨어지면 스테이지 2로 1회 전환되어 기존 3종 패턴을 유지하면서 은신(순간이동 재등장)과 분신 3개 동시 존재 메커니즘이 추가된다. 분신은 공격 모션을 수행하되 데미지는 0이며, 진짜 보스만 피격 데미지를 정상 적용한다.
**Depends on**: Phase 5
**Requirements**: CORE-03, S2-01, S2-02, S2-03, S2-04, S2-05
**Success Criteria** (what must be TRUE):
  1. 보스 HP가 50% 이하로 최초 도달 시 스테이지 2 전환이 정확히 1회 발동되고, 이후 동일 조건에서 재발동되지 않는다.
  2. 스테이지 2에서도 S1-01(돌진), S1-02(투사체), S1-03(튕겨내기) 3종 패턴이 정상 동작한다.
  3. 은신 패턴 발동 시 보스 콜라이더가 비활성화되고 피격이 불가능한 상태에서 다른 위치로 순간이동 후 재등장한다.
  4. 분신 생성 패턴 발동 시 진짜 보스 1개 + 분신 2개 = 총 3개의 GameObject가 씬에 동시 존재하며, 각 분신은 동일한 공격 패턴 상태머신을 실행한다.
  5. `isDummy` 플래그가 true인 분신은 피격 시 데미지가 0으로 처리되고, false인 진짜 보스만 정상 HP 감소가 발생한다.
**Plans**: 2 plans

Plans:
- [x] 06-01-PLAN.md — Stage 2 인프라 (SpiritStats HP 50% 트리거 + IsDummy 데미지 가드 + SpiritController DummyPrefab/Stealth 파라미터/OnStage2Trigger 콜백/Stage2 인터셉트 + Stage2CombatState 컴파일 스텁)
- [x] 06-02-PLAN.md — Stage 2 오케스트레이션 (SpiritStealth 어택 전략 + Stage2CombatState 분신 관리/사이클 카운터/헤비콤보 분배/그로기 전환 + SpiritController.TriggerHeavyCombo)

### Phase 7: 보스 공격 패턴 판단 로직 리팩토링
**Goal**: 정령 보스가 고정 순서 라운드로빈이 아니라, 거리(선택적)·쿨다운·연속사용금지 조건을 통과한 후보들 중 가중치 랜덤으로 공격 패턴을 고르며, SpiritExhaustion 직후에는 반드시 SpiritWakeRepel 이 이어진다. 이 판단 로직은 CombatState 의 범용 헬퍼로 구현되어 다른 보스도 재사용할 수 있다.
**Depends on**: Phase 6
**Requirements**: D-01, D-02, D-03, D-04, D-05, D-06, D-07, D-08 (07-CONTEXT.md 잠금 결정)
**Success Criteria** (what must be TRUE):
  1. `CombatState` 에 거리 조건이 선택적(`float?`)인 `PatternCandidate` 와 가중치 랜덤 선택 헬퍼 `SelectWeightedPattern` / 강제 선택 `ForceSelectPattern` 이 존재하며, 보스 종속 코드가 없다 (D-01).
  2. `SpiritCombatState` 의 `_pattern` 라운드로빈 배열과 `_patternIndex` 가 완전히 제거되고, 후보 4종(Charge/Exhaustion/WakeRepel/FarProjectile)만 선언하는 얇은 데이터 레이어가 된다 (D-01b, D-06a).
  3. SpiritCharge / SpiritFarProjectile / SpiritExhaustion 은 거리 조건 없이, SpiritWakeRepel 만 RepelRange 이내일 때 후보에 오른다 (D-02).
  4. 직전에 실행한 패턴과 동일한 패턴은 다음 판단에서 제외된다 (D-05).
  5. SpiritExhaustion 실행 직후에는 조건 평가를 건너뛰고 SpiritWakeRepel 이 강제 실행되며, 이후 일반 판단 풀로 복귀한다 (D-04).
  6. `Stage2CombatState.cs` 와 `WaterMonsterCombatState.cs` 는 단 한 줄도 변경되지 않고, Stage 2 헤비콤보 카운터가 기존대로 동작한다 (D-07, D-08b).
**Plans**: 2 plans

Plans:
- [x] 07-01-PLAN.md — CombatState 범용 패턴 후보 평가 헬퍼 추가 + SpiritCombatState 후보 선언 데이터 레이어 전환
- [ ] 07-02-PLAN.md — Play 모드 검증 체크포인트 (랜덤성/연속금지/강제 체인/Stage 2 사이클)
- [x] 07-03-PLAN.md — 갭 클로저: 패턴 추적값(PatternHistory) 재진입 유지 (Spirit 전용)

## Progress

**Execution Order:**
Phases execute in numeric order: 5 -> 6 -> 7

| Phase | Plans Complete | Status | Completed |
|-------|----------------|--------|-----------|
| 5. 보스 기반 엔티티 및 스테이지 1 공격 패턴 | 2/2 | Complete | 2026-04-30 |
| 6. 스테이지 전환 및 스테이지 2 은신·분신 시스템 | 2/2 | Complete | 2026-04-30 |
| 7. 보스 공격 패턴 판단 로직 리팩토링 | 1/2 | In Progress|  |

### Phase 8: WaterMonster 보스를 CombatState 기반 패턴 판단 로직으로 마이그레이션

**Goal:** 물괴물 보스가 수작업 `List<IAttackStrategy>` + `Random.Range` 풀-랜덤이 아니라,
Phase 7 의 `CombatState` 범용 헬퍼(`PatternCandidate` + `SelectWeightedPattern`)를 통해
거리/쿨다운/직전패턴 가중치 감쇠 조건을 반영한 가중치 랜덤으로 공격 패턴을 고른다.
`WaterWavePush` 45초 특수 잠금과 광폭화 0.5배 배율은 헬퍼 경로에서도 유지되며,
`SpiritCombatState` 의 기존 완전배제 동작은 회귀 없이 공존한다.
**Requirements**: D-01 ~ D-06 (08-CONTEXT.md 잠금 결정 — 공식 REQ-ID 미할당 페이즈)
**Depends on:** Phase 7
**Success Criteria** (what must be TRUE):
  1. `CombatState` 에 쿨다운 오버라이드(`PatternCandidate.CooldownOverride`), 광폭화 배율 훅
     (`GetPatternCooldownMultiplier`), 직전 패턴 가중치 감쇠 옵션이 존재하며 전부 기본값이
     기존 동작이다 (D-01d, D-03b, D-04a).
  2. `WaterMonsterCombatState` 에 `Random.Range` / `List<IAttackStrategy>` / `_lastWaveTime` 이
     존재하지 않고, 8개 `PatternCandidate` 만 선언하는 데이터 레이어가 된다 (D-01~D-06).
  3. `WaterWavePush` 가 45초(광폭화 시 22.5초) 재사용 잠금을 유지한다 (D-04a, D-04b).
  4. 직전 사용 패턴이 완전배제되지 않고 가중치 0.5배로 후보에 남는다 (D-01a~c).
  5. 전투 도중 페이즈가 바뀌면 다음 판단부터 해당 페이즈의 프리즌 변형이 후보에 오른다 (D-06c).
  6. 장판 스폰/텔레포트 사전 가드와 `ShouldTransitionToGroggy() => false` 가 원형 그대로다 (D-05a).
  7. `SpiritCombatState.cs` 변경 0 라인으로 완전배제 연속금지가 회귀 없이 동작한다.
**Plans:** 3 plans

Plans:
- [x] 08-01-PLAN.md — CombatState 헬퍼 확장 (쿨다운 오버라이드 + 광폭화 배율 훅 + 직전 패턴 가중치 감쇠 모드)
- [x] 08-02-PLAN.md — WaterMonsterCombatState 후보 선언 데이터 레이어 전환 + WaterMonster Check.md 작성
- [x] 08-03-PLAN.md — 정적 회귀 검사 + WaterSpirit/TutorialBoss/WaterMonster 3종 일괄 Play 모드 검증 체크포인트

### Phase 9: 일반 스테이지와 보스 스테이지 진입 시 카메라 크기(줌) 변화

**Goal:** 플레이어가 씬 내부에 배치된 보스 구역 트리거 콜라이더에 들어가면 카메라 orthographic size 가
일반 스테이지 값(5)에서 보스 값(7)으로 부드럽게 전환되고, 트리거를 벗어나면 자동으로 일반 값으로
복귀한다. 동시에 카메라가 `minX`/`maxX` Inspector 경계 밖으로 나가지 않으며, 클램프는 현재 줌의
화면 반폭(`orthographicSize * aspect`)을 반영해 줌 5/7 어느 쪽에서도 맵 경계 바깥이 보이지 않는다.
**Requirements**: D-01 ~ D-11 (09-CONTEXT.md 잠금 결정 — 공식 REQ-ID 미할당 페이즈)
**Depends on:** Phase 8 (코드 의존성은 없음 — 카메라 스크립트에만 국한된 순수 추가 작업)
**Success Criteria** (what must be TRUE):
  1. `CameraController` 에 씬 로컬 싱글톤 `Instance` 와 `SetBossZoom(bool)` 이 존재하며,
     `DontDestroyOnLoad` 는 사용하지 않는다 (스테이지마다 자기 카메라를 가짐).
  2. `BossZoomTrigger` 가 `OnTriggerEnter2D` 에서 보스 줌, `OnTriggerExit2D` 에서 일반 줌으로
     되돌리며, 필드가 없어 어느 보스 구역에나 그대로 붙일 수 있다 (D-01, D-02, D-03).
  3. 줌 값(일반 5 / 보스 7)과 줌 전환 속도가 Inspector 필드이며, 줌 속도는 기존 위치 추종
     `smoothing`(5) 과 분리된 `zoomSmoothing` 이다 (D-04, D-05, D-06, D-07).
  4. `LateUpdate` 실행 순서가 위치 추종 Lerp → 줌 Lerp → X 클램프이며, 클램프가 그 프레임의
     최신 `orthographicSize` 를 사용한다.
  5. X축만 `minX + halfWidth` ~ `maxX - halfWidth` 로 클램프되고 Y축은 제한되지 않는다
     (D-09, D-10, D-11).
  6. 기존 `CameraController.cs` 의 위치 추종 로직과 CP949 한글 주석이 한 줄도 삭제/변경되지 않는다
     (삽입 전용 편집).
  7. 실제 보스 씬에 트리거 콜라이더를 배치하는 에디터 작업은 수행하지 않는다 (D-08 — 사용자 몫).
**Plans:** 3 plans

Plans:
- [x] 09-01-PLAN.md — CameraController 확장 (싱글톤 + 줌 필드/SetBossZoom/줌 Lerp + 화면 반폭 반영 X축 클램프)
- [x] 09-02-PLAN.md — BossZoomTrigger.cs 신규 트리거 컴포넌트 + Assets/Camera/Check.md 검증 체크리스트
- [x] 09-03-PLAN.md — 정적 회귀 검사 (통과) + Unity Play 모드 검증 체크포인트 (사용자 결정으로 생략)

### Phase 10: 카메라 데드존 기법 3종 (Base Deadzone, Dynamic Asymmetrical Deadzone, Input-based Peeking) 구현 — Phase 9 CameraController에 레이어링

**Goal:** 일반 스테이지에서 카메라가 플레이어를 무조건 따라다니지 않고, (1) 데드존 박스 안에서는 완전히 정지하며 경계를 밀 때만 하드컷으로 따라붙고, (2) 경계를 미는 동안 진행 방향으로 시야가 열리도록 데드존 박스 중심이 SmoothDamp 오프셋되며, (3) 접지·정지 상태에서 수직 입력을 유지하면 카메라가 위/아래로 시야를 옮기고 이동·대시·피격 시 즉시 취소된다. 보스 구역(`SetBossZoom(true)`) 안에서는 이 3개 기법이 전부 비활성화되어 Phase 9의 레거시 Lerp 추종으로 완전히 복귀하며, 줌 Lerp와 X축 클램프는 두 경로 모두에서 Phase 9 그대로 동작한다.
**Requirements**: D-01 ~ D-17 (10-CONTEXT.md 잠금 결정 — 공식 REQ-ID 미할당 페이즈)
**Depends on:** Phase 9
**Success Criteria** (what must be TRUE):
  1. `CameraController` 에 `deadzoneWidth`/`deadzoneHeight` 월드 유닛 Inspector 필드가 있고, `OnDrawGizmos` 로 박스가 Scene 뷰에 표시되며, 줌 비율에 따라 스케일되지 않는다 (D-01, D-02, D-03).
  2. 일반 스테이지 카메라 X 가 `_deadzoneCenterX` 하드컷으로만 이동한다 — 데드존 계산 경로에 `Lerp`/`SmoothDamp` 가 없다 (D-14).
  3. 데드존 경계를 밀고 있을 때만(별도 속도 임계값 없이) 오프셋이 발동하고, 정지 후 `offsetHoldDuration` 유지 뒤 `SmoothDamp` 로 복귀하며, 진행 방향 시야가 열린다 (D-04 ~ D-07).
  4. 수직 입력을 `InputHandler.Instance.OnMoveEvent` 구독으로만 읽고, `movementLocked`·`IsGrounded()`·정지 근사·입력 유지 4조건이 모두 충족될 때만 피킹이 발동하며, 이동량 급증(대시/피격 프록시)으로 즉시 취소된다 (D-08 ~ D-13).
  5. `PlayerController.cs` 와 `InputHandler.cs` 는 0줄 변경이다 (`isDashing`/`isKnockedBack` 접근자 추가 없음).
  6. 보스 구역에서는 데드존/오프셋/피킹이 전부 꺼지고 Phase 9 레거시 `Vector3.Lerp` 결과가 그대로 유지되며, 줌 Lerp 와 X 클램프 순서가 보존된다 (D-15, D-16, D-17).
  7. `CameraController.cs` 의 기존 CP949 한글 주석이 한 줄도 훼손되지 않는다 (삭제 라인 3줄 전부 ASCII, 비-ASCII 라인 수 5 유지).
**Plans:** 4/4 plans executed

Plans:
- [x] 10-01-PLAN.md — 하드컷 Base Deadzone + `_isBossZone` 분기 구조(`ApplyNormalStageCamera`/`ResetNormalStageState`) + 데드존 Gizmo
- [x] 10-02-PLAN.md — Dynamic Asymmetrical Deadzone (밀기 방향 추적 + 유지 타이머 + SmoothDamp 오프셋 합성)
- [x] 10-03-PLAN.md — Input-based Peeking (OnMoveEvent 구독 라이프사이클 + 4조건 가드 + 수직 SmoothDamp)
- [x] 10-04-PLAN.md — 정적 9종 PASS 기록, Play 체크리스트 작성 (수동 시각·보스 항목 미검증, 사용자 확인 대기)

### Phase 11: Newtonsoft.Json 기반 싱글톤 세이브/로드 매니저 - DontDestroyOnLoad, 메모리 캐싱(플레이 중 파일 I/O 없음), 로드 시점(이어하기/체크포인트 부활), 저장 시점(체크포인트 상호작용/보스 격파 자동저장), 확장 가능한 데이터 클래스(씬+좌표, 플레이어 스탯 하위클래스, 보스 진행도 Dictionary, 맵 기믹 상태 Dictionary, 아이템 목록), 비동기 씬 로드 완료 후 좌표 이동, Application.persistentDataPath에 .json 저장

**Goal:** 게임에 `SaveLoadManager` 싱글톤(DontDestroyOnLoad)이 존재해, 플레이 중에는 메모리 캐시만 갱신하고 파일 I/O 를 전혀 하지 않으며, 체크포인트 S키 상호작용과 보스 4종 격파 시점에만 `Application.persistentDataPath/save.json` 단일 슬롯 파일을 기록한다. 로드(이어하기/체크포인트 부활)는 저장된 씬을 코루틴 기반 `LoadSceneAsync` 로 비동기 로드한 뒤, 좌표는 기존 `PlayerSpawner.targetSpawnPointName` 경로로, 플레이어 스탯은 신규 `PlayerStats.RestoreStats()` 로 복원한다. 데이터 스키마는 씬+스폰포인트(문자열), 플레이어 스탯, 보스 진행도 Dictionary, 맵 기믹 Dictionary, 아이템 List 로 확장 가능하게 구성하되 뒤 세 개는 스텁 수준으로만 채운다. 메뉴 UI 연동은 범위 밖.
**Requirements**: D-01 ~ D-06 (11-CONTEXT.md 잠금 결정 — 공식 REQ-ID 미할당 페이즈)
**Depends on:** Phase 10
**Success Criteria** (what must be TRUE):
  1. `SaveLoadManager` 가 `DontDestroyOnLoad` 싱글톤으로 존재하며, 씬에 수동 배치하지 않아도 어느 씬에서 Play 를 시작하든 `SaveLoadManager.Instance` 가 유효하다 (D-01).
  2. 저장 파일은 `Application.persistentDataPath` 아래 `save.json` 단 하나이며, 직렬화는 Newtonsoft.Json 으로 수행되고 `Dictionary<string,bool>` 이 그대로 왕복한다 (D-02, D-03).
  3. `Packages/manifest.json` 에 `"com.unity.nuget.newtonsoft-json": "3.2.2"` 가 직접 선언되어, AI 패키지 제거 시 간접 의존성이 조용히 사라지는 위험이 제거된다.
  4. 저장 트리거가 정확히 5곳이다 — `Checkpoint.cs` S키 활성화 1곳 + 보스 4종. 보스는 두 아키텍처로 나뉘어 각각 다른 지점에 연결된다: Group A(`HP.OnDeath` → `HandleDeath()`)의 TutorialBoss/WoodBoss, Group B(이벤트 없음 → `BossStatsSystem.Die()` 오버라이드 본문)의 WaterSpirit/WaterMonster (D-01).
  5. 저장 데이터의 위치 정보가 원시 XY 좌표가 아니라 `SceneName` + `SpawnPointName` 문자열이며, 로드 시 `PlayerSpawner.targetSpawnPointName` 을 씬 로드 **전에** 세팅해 기존 경로를 그대로 재사용한다 (D-05).
  6. 로드 코루틴이 `PlayerSpawner` 세팅 → `LoadSceneAsync` → `yield return op` → `PlayerStats.RestoreStats()` 순서로 실행되며, `async`/`await`/`Task` 를 전혀 사용하지 않는다 (프로젝트 무-async 컨벤션).
  7. `NewGame()` 은 메모리만 리셋하고 디스크의 `save.json` 을 즉시 덮어쓰지 않는다 (D-06).
  8. `MainMenuUI.cs`(이어하기 버튼), `Portal.cs`/`GameManager.NextSpawnPointName`, `WoodBossStatSystem.cs`, `HP.cs`, `BossStatesSystem.cs` 는 0줄 변경이다 (UI 범위 밖 D-04 + 고아 코드/공유 베이스 클래스 불가침).
  9. 기존 5개 파일 편집이 전부 순수 삽입(삭제 0줄)이며 CP949 인코딩 파일 2종(`Checkpoint.cs`, `WoodBossController.cs`)의 한글 주석이 훼손되지 않는다.
**Plans:** 4/4 plans executed

**Execution Waves:**

| Wave | Plans | Autonomous |
|------|-------|------------|
| 1 | 11-01 | yes |
| 2 | 11-02 | yes |
| 3 | 11-03 | yes |
| 4 | 11-04 | no (Play 모드 검증 체크포인트) |

Plans:
- [x] 11-01-PLAN.md — Newtonsoft.Json manifest 직접 고정 + SaveData/PlayerStatsSaveData 스키마 신규 + PlayerStats.RestoreStats additive 메서드
- [x] 11-02-PLAN.md — SaveLoadManager 싱글톤(부트스트랩/DontDestroyOnLoad) + 메모리 캐시 + save.json I/O + 코루틴 LoadSceneAsync 로드 흐름
- [x] 11-03-PLAN.md — 저장 트리거 5곳 통합 (Checkpoint S키 + Group A 2종 HandleDeath + Group B 2종 Die 오버라이드)
- [x] 11-04-PLAN.md — 훅/정적 15종 + Play 검증 전 항목 통과 (보스 자동 저장·체력 UI 포함, 2026-12-17)

### Phase 12: 피격 시 카메라 흔들림 (Camera Shake on Hit)

**Goal:** 플레이어가 피격당하면 카메라가 짧게 랜덤 방향으로 흔들렸다가 `shakeDuration` 초 안에 선형
감쇠해 완전히 멈춘다. 흔들림은 `CameraController` 파이프라인(위치추종/데드존 → 줌 Lerp → 경계 클램프 →
데드존 재앵커) 맨 **위에 얹히는 독립 레이어**로, `LateUpdate()` 의 마지막 문장에서 재앵커 블록 **바깥**에
무조건 적용된다 — 따라서 보스 구역에서도 동작하고(D-07), 흔들림 값이 데드존 앵커에 누적되지 않는다(D-08).
트리거는 `PlayerStats.TakeDamage` 단 한 곳이며 `HP.cs` 는 무수정이라 보스 피격 시에는 흔들리지 않는다.
**Requirements**: D-01 ~ D-09 (12-CONTEXT.md 잠금 결정 — 공식 REQ-ID 미할당 페이즈)
**Depends on:** Phase 11 (코드 의존성 없음 — 카메라/플레이어 스크립트에만 국한된 순수 삽입 작업)
**Success Criteria** (what must be TRUE):
  1. 플레이어가 데미지를 받으면 카메라가 랜덤 방향으로 짧게 흔들리고, `shakeDuration` 초 안에
     완전히 멈춘다 (D-01, D-05).
  2. 강도가 데미지량에 비례하지 않는 고정값이며, 감쇠 중 재피격 시 지속시간 타이머만 최대치로
     리프레시되고 강도는 누적되지 않는다 (D-04, D-06).
  3. 보스 구역(`_isBossZone` true, 줌 확대 상태)에서도 흔들림이 동일하게 발동한다 — Phase 10 의
     D-15(보스존에서 데드존/오프셋/피킹 비활성화)는 흔들림에 적용되지 않는다 (D-07).
  4. 흔들림 오프셋이 경계 클램프와 데드존 재앵커 블록 **이후** 최종 적용되고, 적용 후 다시 클램프하지
     않는다 — 경계를 살짝 뚫는 것은 의도된 동작이다 (D-08).
  5. Inspector 신규 노출 필드가 `shakeMagnitude` / `shakeDuration` 정확히 2개다. `AnimationCurve`
     감쇠 곡선 노출은 범위 밖 (D-09).
  6. `HP.cs` 는 0줄 변경이며 공용 `OnHit` 이벤트도 신설하지 않는다 — 보스가 맞을 때는 흔들리지
     않는다 (D-01, D-02).
  7. `CameraController.cs` / `PlayerStats.cs` 편집이 전부 순수 삽입(삭제 0줄)이고,
     `CameraController.cs` 의 비-ASCII 라인 수가 5로 유지된다 (12-RESEARCH 가 하향 조정한 인코딩
     위험 판정의 사후 검증).
**Plans:** 1 plan

**Execution Waves:**

| Wave | Plans | Autonomous |
|------|-------|------------|
| 1 | 12-01 | no (Play 모드 검증 체크포인트 포함) |

Plans:
- [x] 12-01-PLAN.md — Play 모드 실측 통과(2026-09-29, Unity CLI); 경계 피격·동적 오프셋/피킹·체감 항목은 수동 확인 백로그

### Phase 13: 프로젝트 폴더를 돌면서 의미 없는 코드나, 주석, 리펙토링이 필요한 코드 살펴보는 페이즈

**Goal:** `Assets/` 아래 168개 C# 스크립트 전체를 스캔해 죽은 코드(D-07) / TODO·디버그 잔재(D-08) /
중복 로직(D-09) / 과도하게 긴 함수(D-10) 4개 카테고리로 분류한 감사 보고서를 만든다. 이미 Play 모드로
검증된 보스·카메라·세이브 코드의 발견 항목은 "회귀 위험 높음"으로 분리하고, CP949 인코딩 파일 46개는
별도 목록으로 표시한다. **이 phase는 보고서만 만든다 — 실제 삭제/리팩토링은 사용자가 항목별로 승인한
뒤 별도 작업으로 진행한다 (D-01/D-02).**
**Requirements**: D-01 ~ D-10 (13-CONTEXT.md 잠금 결정 — 공식 REQ-ID 미할당 페이즈)
**Depends on:** Phase 12
**Success Criteria** (what must be TRUE):
  1. `.planning/phases/13-codebase-cleanup-audit/13-AUDIT-REPORT.md` 가 존재하고, `Assets/` 아래
     **168개 .cs 파일 전부**가 스캔 커버리지에 포함된다 (Scope A 38 + B 42 + C 32 + D 56).
  2. 모든 발견 항목에 파일 경로 + 줄번호 + 카테고리(D-07~D-10) + 사유가 있다 (CONTEXT.md D-01).
  3. Play 모드 검증된 코드(WaterMonster/WaterSpirit/NewBoss/Tutorial 보스, CameraController,
     SaveLoadManager, PlayerStats/PlayerController/InputHandler, HP.cs 등)의 항목이
     `## 회귀 위험 높음 — 신중 검토 필요` 섹션에 일반 항목과 분리 기재된다 (D-05, D-06).
  4. CP949(비-UTF-8) 인코딩 파일 46개가 별도 섹션에 전수 나열되고, 수정 시 `git show HEAD:<path>` +
     순수 바이트 스크립트 프로토콜이 필요하다는 경고가 붙는다 (D-04).
  5. D-09는 PROJECT.md/STATE.md 에 이유가 기록된 의도적 비공유 12건(E-01~E-12)을 배제 목록으로
     남기고, 그 외의 중복만 문제로 보고한다 (D-09).
  6. 기존 식별 고아 코드(`Portal.cs`, `GameManager.NextSpawnPointName`, `WoodBossStatSystem.cs`)와
     스테일 씬 엔트리(`Assets/Scenes/InGame.unity`)가 재확인되어 기재된다.
  7. 모든 항목에 미체크 승인 체크박스 `[ ]` 가 있어 사용자가 항목별로 승인/보류를 표시할 수 있다 (D-01 2단계).
  8. **`git status --porcelain Assets` 가 비어 있다 — 소스 코드 0줄 변경** (D-01/D-02, 각 플랜의 인수 기준).
**Plans:** 5 plans

**Execution Waves:**

| Wave | Plans | Autonomous |
|------|-------|------------|
| 1 | 13-01, 13-02, 13-03, 13-04 | yes, yes, yes, yes |
| 2 | 13-05 | yes |

Plans:
- [x] 13-01-PLAN.md — Scope A 스캔 (WaterMonster/WaterSpirit 38파일, 전 범위 고위험) → FINDINGS-A
- [x] 13-02-PLAN.md — Scope B 스캔 (NewBoss/Tutorial/Boss/Monster_Alpha 42파일, 혼합 위험 + CP949 16개 + WoodBossStatSystem 고아 재확인) → FINDINGS-B
- [x] 13-03-PLAN.md — Scope C 스캔 (Player/Camera/SaveSystem 32파일, Phase 9~12 수정 파일 8종 고위험 + CP949 4개) → FINDINGS-C
- [x] 13-04-PLAN.md — Scope D 스캔 (Script/map/Editor/ImportedAsset 56파일, CP949 26개 + Portal/NextSpawnPointName 고아 + InGame.unity 스테일 엔트리) → FINDINGS-D
- [x] 13-05-PLAN.md — 전역 D-09 중복 교차 분석 + 4 fragment 병합 + CP949 46개 전역 집계 + 승인 체크리스트 → 13-AUDIT-REPORT.md

### Phase 14: 세이브 슬롯 확장 - 슬롯 2개 추가(총 3슬롯), 슬롯별 독립 세이브 데이터 및 진행도 저장/표시

> **재번호 완료 (2026-08-27)**: 이 phase는 원래 다른 기기와의 동기화 전 충돌을 피하려고
> 임시 번호 50(폴더 `.planning/phases/50-2-3/`)을 썼다. 기존 Phase 14(키바인딩을
> keybind.json으로 저장)는 quick task `260827-h5y`의 `setting.json` 통합 설계로
> 대체되며 폐기(구현 커밋 2개 `36f76af`/`0c51c26`는 rebase로 제거)되어 번호가 비었고,
> 이 phase가 그 자리(14)로 재번호되었다.

**Goal:** Phase 11의 단일 슬롯 세이브 시스템(`save.json` 1개)이 3개의 독립 슬롯으로 확장되어,
메인 메뉴에서 슬롯별 진행도(씬 이름 + 격파 보스 수)를 보고 슬롯을 골라 이어하거나 새로 시작할 수
있다. 슬롯 차원은 `SaveLoadManager`에 `CurrentSlot` 필드 + 슬롯 파생 파일 경로로 들어가므로,
게임플레이 중 저장 트리거 4곳(`Checkpoint.cs` S키 + 보스 3종 격파)은 **0줄 변경**으로 현재 슬롯에
저장한다. 슬롯 0은 기존 파일명 `save.json`을 그대로 쓰고 슬롯 1/2만 `save_1.json`/`save_2.json`을
새로 만들기 때문에 **마이그레이션 코드가 0줄**이며, 기존 플레이어의 진행도가 리네임/복사/삭제
없이 구조적으로 보존된다. "이어하기"는 항상 슬롯 선택 화면을 거치고(D-01), "새시작"은 빈 슬롯이
있으면 자동으로 그 슬롯에서 즉시 시작(D-02)하되 3슬롯이 다 차면 슬롯 화면으로 보내며(D-03),
데이터가 있는 슬롯을 새 게임 대상으로 고르는 모든 경로는 예외 없이 덮어쓰기 확인창을 거친다
(D-04/D-05).
**Requirements**: D-01 ~ D-07 (14-CONTEXT.md 잠금 결정 — 공식 REQ-ID 미할당 페이즈)
**Depends on:** Phase 12
**Success Criteria** (what must be TRUE):
  1. `SaveLoadManager`에 `SlotCount`(3) / `CurrentSlot` / `GetSavePath(int)` / `SelectSlot(int)` /
     `HasSaveFile(int)` / `PeekSlotData(int)` / `NewGameInSlot(int)` / `LoadSlot(int)`이 존재하고,
     슬롯 0의 경로가 여전히 `Application.persistentDataPath/save.json`이다 (D-06, D-07).
  2. 마이그레이션 코드가 0줄이다 — `SaveLoadManager.cs`에 `File.Move`/`File.Copy`/`File.Delete`가
     존재하지 않는다 (D-07의 절대 기준을 코드가 아니라 구조로 만족).
  3. `PeekSlotData(int)`가 3슬롯을 조회해도 `_data`와 `CurrentSlot`을 건드리지 않는다 —
     `SaveLoadManager.cs`의 `_data = ` 대입 지점이 3곳(필드 초기화/NewGame/LoadGame) 그대로다.
  4. `NewGameInSlot(int)`이 디스크를 즉시 쓰지 않는다 — `File.WriteAllText` 등장 횟수가
     2회(`Save`/`SaveSettings`)로 유지되며, 실제 덮어쓰기는 다음 체크포인트 저장 때 발생한다
     (Phase 11 D-06 lazy-write 계약 보존, D-04 확인창이 무의미해지는 것을 방지).
  5. "이어하기"는 저장 유무와 무관하게 항상 슬롯 선택 화면을 열고, 자동 로드 경로가 코드에
     존재하지 않는다 — `MainMenuUI.cs`에 `LoadGame()` 호출이 0건이다 (D-01).
  6. "새시작"은 빈 슬롯이 있으면 슬롯 화면 없이 가장 낮은 번호의 빈 슬롯에서 즉시 시작하고,
     3슬롯이 전부 차면 슬롯 화면(새 게임 의도)을 연다 (D-02, D-03). 이 과정에서 기존
     `OnClickStart()`가 `NewGame()`을 전혀 호출하지 않던 잠재 버그도 함께 해소된다.
  7. 데이터가 있는 슬롯을 새 게임 대상으로 고르는 **모든** 경로가 `OverwriteConfirmPanel`을
     거친다 — `SlotSelectPanel.cs`의 `NewGameInSlot` 호출이 정확히 1곳이고 그 유일한 진입
     경로가 확인 콜백이다 (D-04, D-05).
  8. 슬롯 카드가 `SaveData`의 기존 필드(`SceneName`, `BossProgress.Count`)만 사용한다 —
     플레이타임/저장시각 같은 신규 스키마 필드 0개 (CONTEXT.md Deferred Ideas 준수).
  9. `SaveData.cs`와 저장 트리거 4곳(`Checkpoint.cs`, `TutorialBossController.cs`,
     `SpiritStats.cs`, `WaterMonsterStats.cs`)이 0줄 변경이다.
  10. `SaveLoadManager.cs`가 순수 ASCII로 유지되고, `MainMenuUI.cs`는 과거에 U+FFFD로 훼손된
      주석 1줄이 제거되어 비-ASCII 라인 수가 0이 된다.
  11. `MainMenu.unity` 씬의 UI 배치/배선은 이 페이즈가 코드로 수행하지 않는다 — Phase 9 D-08
      선례대로 `Assets/SaveSystem/Check.md`의 배선 가이드를 따라 사용자가 직접 수행한다.
**Plans:** 2/3 plans executed

**Execution Waves:**

| Wave | Plans | Autonomous |
|------|-------|------------|
| 1 | 14-01 | yes |
| 2 | 14-02 | yes |
| 3 | 14-03 | no (씬 배치 + Play 모드 검증 체크포인트) |

Plans:
- [x] 14-01-PLAN.md — SaveLoadManager 슬롯화 (SlotCount/CurrentSlot/GetSavePath/SelectSlot/HasSaveFile(int) + PeekSlotData/NewGameInSlot/LoadSlot + Phase14 ContextMenu 훅)
- [x] 14-02-PLAN.md — 슬롯 UI 스크립트 신규 (OverwriteConfirmPanel D-04/D-05 + SlotSelectPanel 3카드/의도 분기)
- [x] 14-03-PLAN.md — MainMenu 배선/정적 13종/Play 검증 전 항목 통과 (체력 UI·보스 회귀 포함, 2026-12-17)

### Phase 15: 로드 시점 및 로드 범위 정의 - 사망 시 자동 로드, 로드 실패 폴백, 격파 보스 미등장, 체력 불변식 보정

> **문서화 갭 백필 (2026-09-19)**: 이 페이즈는 15-CONTEXT.md/15-01~04-PLAN.md/15-UAT.md/Check.md까지
> 실제로 존재하고 구현도 대부분 끝났지만, ROADMAP.md에 `### Phase 15` 헤딩 자체가 누락돼 있었다.
> Item 시스템 페이즈 추가 작업 중 번호 충돌로 발견되어 뒤늦게 채워 넣는다. **주의**: 아래 상태는
> 소스 문서 기준 그대로 옮긴 것이며 완료 처리가 아니다 — 15-UAT.md가 `status: partial`이고
> Play 모드 실측이 0/34건, BUG-007(씬 전환 후 InputHandler 유실, severity: major)이 미해결이다.

**Goal:** 세이브 데이터가 **언제** 로드되는지(사망/로드 실패)와 로드가 **무엇까지** 복원하는지
(보스 진행도/체력 불변식)를 확정한다. 플레이어 HP가 0이 되면 게임오버 화면 없이 즉시 마지막
세이브가 로드되거나(세이브 없으면 현재 씬 재시작), 로드가 어느 단계에서 실패해도 메인메뉴로
안전하게 복귀하며, 씬 로드 시 이미 격파된 보스는 각자 자기 ID로 조회해 스스로 등장하지 않고,
저장된 체력값은 불변식(0 < health <= maxHealth <= maxTotalHealth)에 맞게 강제 보정된다.
**Requirements**: D-01 ~ D-10 (15-CONTEXT.md 잠금 결정 — 공식 REQ-ID 미할당 페이즈)
**Depends on:** Phase 11, Phase 14
**Success Criteria** (what must be TRUE):
  1. 플레이어 HP가 0이 되면 게임오버 화면·선택 단계 없이 즉시 마지막 세이브가 로드된다 (D-01).
  2. 세이브 파일이 없는 상태(체크포인트 미활성화)에서 사망하면 메인메뉴가 아니라 현재 씬이
     처음부터 재시작된다 (D-02).
  3. `FallZone`은 무수정으로 남아 낙하는 데미지 + `PlayerRespawn.RespawnPosition()` 복귀만
     수행한다 — 사망과 다른 층위의 페널티로 취급된다 (D-03, 의도적 미변경).
  4. 로드가 어느 단계에서 실패해도(세이브 파일 손상 / 씬 미등록 / 로드 후 `PlayerStats.Instance`
     null) 메인메뉴로 복귀하고, 세이브 파일은 지우거나 덮어쓰지 않는다 (D-04, D-05).
  5. 씬 로드 시 각 보스가 자기 ID로 `SaveLoadManager.Instance.IsBossDefeated()`를 조회해
     격파된 상태면 스스로 비활성화된다 — 로드 경로가 보스 목록을 순회하지 않는다 (D-06, D-07).
  6. 로드된 체력값이 `0 < health <= maxHealth <= maxTotalHealth`를 만족하도록 강제 보정되며,
     역전되거나 손으로 고친 값도 정상화된다 (D-08).
  7. `Player.prefab`의 시작 `maxHealth`는 100, 성장 상한 `maxTotalHealth`는 200이다 (D-09).
  8. `MapGimmickState`와 `Items`는 쓰기 훅이 아직 없으므로 이번 페이즈에서 스텁으로 유지된다
     (D-10, 저장 측이 먼저 생겨야 복원을 논할 수 있음 — Phase 17~18이 `Items`를 채우는 후속).
**Plans:** 4 plans

**Execution Waves:**

| Wave | Plans | Autonomous |
|------|-------|------------|
| 1 | 15-01, 15-02, 15-03 | yes |
| 2 | 15-04 | no (Play 모드 검증 체크포인트) |

Plans:
- [x] 15-01-PLAN.md — D-01/D-02/D-08/D-09를 `PlayerStats`/`Player.prefab`에 구현 (사망 시 자동 로드, 체력 불변식 보정, 기본 체력값)
- [x] 15-02-PLAN.md — D-04/D-05를 `SaveLoadManager`에 구현 (로드 실패 5개 분기 → 메인메뉴 복귀, 세이브 파일 무손상 보존)
- [x] 15-03-PLAN.md — D-06/D-07을 보스 스크립트 3종에 구현 (자가 제거 가드, `SaveLoadManager` 무수정)
- [x] 15-04-PLAN.md — 정적 회귀 + Play 검증 완료, UAT 6/6 통과, BUG-007 재검증 통과 (2026-12-17)

### Phase 16: 일정 간격 자동저장 - 플레이 중 주기적으로 현재 진행 상황을 자동 저장해 세이브 부재/장시간 미저장 구간을 없앤다

**Goal:** 플레이 중 실제 플레이 가능 시간 3분마다 현재 슬롯 세이브가 자동으로 갱신되고(현재 씬 기록, 회복 없음, 슬롯 대화상자 없음), 메인메뉴/일시정지/로딩 중에는 절대 발동하지 않으며, 저장이 일어나면 화면 우하단에 짧은 알림이 뜬 뒤 사라진다. 기존 저장 트리거 3종과 로드 경로는 한 줄도 바뀌지 않는다.
**Requirements**: D-01, D-02, D-03, D-03b, D-03c, D-04, D-05, D-05b, D-06, D-07, D-07b, D-07c, D-08, D-09, D-10, D-11 (`16-CONTEXT.md` 결정 ID — 이 페이즈는 v2.0 REQ-ID 체계 밖의 시스템 작업이라 결정 ID로 추적한다)
**Depends on:** Phase 15
**Plans:** 3/3 plans executed

Plans:
- [x] 16-01-PLAN.md — AutoSaveTimer 신규(자기 부트스트랩 + 1초 틱 코루틴 + Playing/PlayerStats 이중 게이트 + SaveAnywhere() 직접 호출, D-01/D-03/D-03c/D-04/D-07b) + SaveLoadManager.Save() 말미 타이머 리셋 1줄(D-05)
- [x] 16-02-PLAN.md — AutoSaveNotice 신규(런타임 생성 우하단 '자동 저장됨' 라벨, 1.2초 유지 + 0.6초 페이드아웃, D-10) + 타이머 연결
- [x] 16-03-PLAN.md — Check.md/정적 회귀 기록(원문 18/22, 명세 보정 22/22 PASS) + Unity Play 모드 실측 29/29 PASS (B 메인메뉴 미발동·E 수동 저장 무회귀 포함, Assets 0줄 변경)

### Phase 17: 아이템 코어: IItem 인터페이스(완료됨) 및 ItemData ScriptableObject(id, 종류(소모품/진행아이템), UseEffect 파라미터) 정의. 데이터 레이어만, UI 제외.

**Goal:** 이 프로젝트 최초의 ScriptableObject 인 `ItemData`(`Assets/Item/Script/ItemData.cs`)가 존재해,
아이템의 정적 데이터를 `id`(string) / `type`(Consumable|Progression) / `effectType`(Heal) / `amount`(float)
**단 4개 필드**로 스키마화하고, 이미 완료된 `IItem` 인터페이스를 직접 구현한다(`ItemData : ScriptableObject, IItem`).
`UseEffect(PlayerInteraction)` 는 스텁이 아니라 끝까지 구현되어, 소모품일 때 기존
`PlayerStats.Heal(float)`(`Assets/Player/Script/PlayerStats.cs:37`)를 널 가드 없이 그대로 재사용해
실제로 체력을 회복시키고, 진행아이템일 때는 의도적 no-op 다. 스키마가 실제로 동작함을 증명하기 위해
소모품(Heal, amount 20) 1개 + 진행아이템 1개의 실제 `.asset` 파일을 `Assets/Item/` 에 만든다.
**데이터 레이어 전용 phase** — 인벤토리(Phase 18), 월드 픽업/`PlayerInteraction` 배선(Phase 18),
세이브 연동(Phase 19), 아이콘/이름 등 UI 메타데이터(추후 UI phase)는 전부 범위 밖이다.
**Requirements**: D-01 ~ D-07 (17-CONTEXT.md 잠금 결정 — 공식 REQ-ID 미할당 페이즈)
**Depends on:** Phase 16
**Success Criteria** (what must be TRUE):
  1. `ItemData : ScriptableObject, IItem` 가 존재하고 `void UseEffect(PlayerInteraction player)` 를
     `IItem` 시그니처 그대로 구현한다. 별도의 런타임 아이템 인스턴스 클래스는 없다 (D-01).
  2. `UseEffect` 가 소모품일 때만 효과를 적용하고 진행아이템에서는 즉시 return 한다 — 스텁이 아니다 (D-02).
  3. Heal 분기가 `player.GetComponent<PlayerStats>().Heal(amount)` 로 **기존** 메서드를 재사용하며,
     `PlayerStats` 에 신규 메서드가 추가되지 않고 널 가드도 없다 (D-03 + 프로젝트 무-널가드 관행).
  4. `ItemType` 이 `Consumable` / `Progression` 정확히 2값이고, `ConsumableEffectType` 이 `Heal`
     1값이며, 타입별 SO 서브클래스가 0개다 (D-03, D-04).
  5. `id` 가 `[SerializeField] private string id;` 수동 입력 필드이고 자동 생성/중복 검증 코드가 0줄이다 (D-05).
  6. `[SerializeField]` 필드가 정확히 4개이며 `displayName`/`icon`/`description` 이 0건이다 (D-06).
  7. `Assets/Item/` 에 `.asset` 파일 2개(`HealthPotion` = Consumable/Heal/20, `AncientKey` = Progression)가
     존재하고, 둘 다 `ItemData.cs.meta` 의 guid(`501b19c5008706d0a3f2bf69aacf52f6`)를 `m_Script` 로
     참조한다 (D-07).
  8. Unity 6000.3.10f1 이 `Assets/Item/` 을 컴파일 에러 0건 / 임포트 에러 0건 / missing script 0건으로
     받아들인다 — `.asset` YAML 을 에디터 없이 손으로 작성했기 때문에 반드시 실임포트로 확인한다.
  9. Play 모드에서 `HealthPotion` 의 `UseEffect` 를 호출하면 플레이어 체력이 실제로 20 회복되고,
     `AncientKey` 는 체력 변화 0 / 예외 0 이다 (D-02/D-07 의 end-to-end 증거).
  10. `Assets/Player/Script/PlayerStats.cs`, `Assets/Player/Script/PlayerInteraction.cs`,
      `Assets/Item/Script/IItem.cs`, `Assets/SaveSystem/Script/SaveData.cs` 가 0줄 변경이다.
**Plans:** 2/2 plans complete

**Execution Waves:**

| Wave | Plans | Autonomous |
|------|-------|------------|
| 1 | 17-01 | yes |
| 2 | 17-02 | no (Play 모드 검증 체크포인트 포함) |

Plans:
- [x] 17-01-PLAN.md — ItemData.cs 신규(ScriptableObject + IItem 구현, enum 2종, 필드 4개, UseEffect 본체, 에디터 전용 ContextMenu 훅) + guid 고정 .meta + 예시 .asset 2개(HealthPotion/AncientKey) 손수 작성
- [x] 17-02-PLAN.md — Unity 6000.3.10f1 배치모드 임포트 게이트(컴파일/YAML 실검증) + Assets/Item/Check.md 작성(정적 회귀 8항목 + Play 모드 체크리스트 10항목) + Play 모드 실측 체크포인트

### Phase 18: 인벤토리 시스템: 고정 슬롯+스택 자료구조, 추가/제거/사용 API, PlayerInteraction 연동 월드 아이템 획득. Depends on Phase 17.

**Goal:** 고정 20슬롯/슬롯당 99스택의 `Inventory` 컴포넌트가 Player 에 붙어 있고, 월드에 놓인 아이템을 기존 `PlayerInteraction` 상호작용으로 주워 담고 `ItemData.UseEffect` 로 사용할 수 있다 — 인벤토리가 가득 찬 상태에서는 아이템이 유실되지 않고 월드에 남는다.
**Requirements**: D-01 ~ D-08 (18-CONTEXT.md 잠금 결정 — 공식 REQ-ID 미할당 페이즈)
**Depends on:** Phase 17
**Plans:** 2/2 plans complete (UAT 7/7 PASS, 2026-09-21)

Plans:
- [x] 18-01-PLAN.md — Inventory 컴포넌트 (InventorySlot class, 원자적 TryAddItem, RemoveItem/UseItem, ContextMenu 검증 훅)
- [x] 18-02-PLAN.md — WorldItem 월드 픽업 + Player.prefab 배선(Inventory/PlayerInteraction) + Play 모드 실측 검증 체크포인트

### Phase 19: 아이템 저장/로드 연동: SaveData.Items를 List<ItemSaveEntry>(itemId,count)로 교체, SaveVersion 마이그레이션, SaveLoadManager 인벤토리 캡처/복원. Depends on Phase 18 및 기존 SaveLoadManager.

**Goal:** 세이브 파일이 플레이어의 인벤토리를 실제로 보존한다 — 저장 시 비어있지 않은 슬롯이 `ItemSaveEntry(itemId, count)` 로 기록되고, 로드 시 그 아이템이 `Inventory` 에 그대로 돌아온다.
**Requirements**: D-01 ~ D-04 (19-CONTEXT.md 잠금 결정 — 공식 REQ-ID 미할당 페이즈, Phase 17/18 선례)
**Depends on:** Phase 18
**Plans:** 2/2 plans complete (Play 모드 왕복 검증 6/6 PASS, 2026-09-21)

Plans:
- [x] 19-01-PLAN.md — `Assets/Item/*.asset` → `Assets/Resources/Items/` 이동(GUID 보존) + `SaveData` 스키마 교체(`ItemSaveEntry`, `Items` 재타입, `SaveVersion` 3)
- [x] 19-02-PLAN.md — `SaveLoadManager` 인벤토리 캐처/복원(`CaptureInventoryItems`/`ApplyInventoryFromSave`/`ResolveItemData`) + `Phase19/` 디버그 훅 + Play 모드 왕복 검증 체크포인트

### Phase 20: 중앙 집중형 오디오 시스템 및 AudioSource 풀링

**병합 메모(2026-09-24)**: 이 phase는 `20-audio-centralization` 브랜치에서 독립적으로 진행되어 `주창은`에 병합되었다. `AudioManager`/`Master.mixer`/`AudioCue` 코드는 이 병합으로 들어왔지만, **원래 계획된 `PersistentManagers` 통합(D-13, 아래 Depends 참고)은 아직 완료되지 않았다** — `주창은`의 `PersistentManagers.cs`는 BUG-007 수정용 MonoBehaviour+프리팹 구조를 그대로 유지했고, origin의 static Bootstrap 버전과 병합하지 않기로 결정했다(InputHandler 리팩토링이 커서 별도 검토 필요). **2026-10-01 재확인 결과**: `PersistentManagers` 프리팹이 `AudioManager`를 자식으로 이미 포함해 부트스트랩 경로는 끊기지 않았고, Play 모드에서 AudioManager 1개·풀 16개·BGMSource·씬 전환 생존까지 통과했다(`Assets/Audio/Check.md`). 20-06은 Unity CLI 실측 8/10 PASS이며, 수동 UI 확인 2건(7번 배경색·10번 일시정지 메뉴 UI)만 남았다.

**Goal:** 자동 스폰 몬스터와 향후 공격·피격·스킬·보스 패턴 오디오 확장을 수용하도록, 자동 생성되는 영속 `AudioManager`가 BGM/SFX 재생 권한과 `AudioMixer`, 데이터 기반 `AudioCue`, 위치·추적 재생, `AudioSource` 풀, 동시 재생 제한·재트리거 쿨다운·우선순위를 중앙에서 소유한다. `EnvironmentManager`는 BGM `AudioSource`나 필터를 직접 조작하지 않고 환경 상태만 판정해 `AudioManager`에 음향 상태 변경을 요청하며, BUG-007에서 정리할 `PersistentManagers` 자동 부트스트랩 구조와 통합한다.
**Requirements**: D-01 ~ D-13 (`20-CONTEXT.md`의 잠금 결정이 이 phase의 사실상 요구사항 집합 — 별도 REQ-ID 없음)
**Depends on:** Nothing formally — `EnvironmentManager`/`AudioManager` 기존 코드에 얹는 독립 작업.
**Note:** `PersistentManagers` 부트스트랩 구조(BUG-007 수정 산물)와의 통합은 병합 시점에 보류했다가 2026-10-01에 경로 정상으로 확인됨 (위 병합 메모 참고).
**Plans:** 6 plans (20-01~20-05 완료, 20-06 Play 모드 실측 8/10 PASS — 수동 UI 확인 2건 대기)

Plans:
- [x] 20-01-PLAN.md — AudioCue ScriptableObject + Master.mixer 에셋(Master>BGM/SFX/UI, 노출 파라미터 3종)
- [x] 20-02-PLAN.md — AudioManager 볼륨을 AudioMixer dB로 전환 + SettingsData.UiVolume + SetEnvironmentState 신설, PlaySFX 제거
- [x] 20-03-PLAN.md — 고정 크기(16) AudioSource 풀 + 우선순위 강탈 + Play 오버로드 3종 + Cue별 쿨다운
- [x] 20-04-PLAN.md — PersistentManagers 부트스트랩(루트 DontDestroyOnLoad) + AudioManager 이관 + 씬 배치 AudioManager 제거 (origin 기준 구현 → 병합 후 로컬 프리팹 구조로 유지, 2026-10-01 경로 정상 확인)
- [x] 20-05-PLAN.md — EnvironmentManager 오디오 소유권 이관(CP949 바이트 단위 편집)
- [ ] 20-06-PLAN.md — Unity 배치모드 컴파일 게이트 + Assets/Audio/Check.md + Play 모드 체크포인트 — Unity CLI 실측 8/10 PASS (2026-10-01), **수동 UI 확인 2건(7번 배경색·10번 메뉴 UI) 대기**

### Phase 21: 인벤토리 UI(슬롯 그리드 표시/토글), 키 바인딩(인벤토리 열기/닫기 등 입력 액션), 월드 드롭 아이템 상호작용 시 인벤토리로 자동 획득되는 UI 피드백까지 다루는 페이즈. Depends on Phase 18/19.

**Goal:** 플레이어가 인벤토리 5x4 슬롯 패널을 Tab으로 열고 닫으며 아이템을 선택·사용하고, 월드 아이템 획득 시 토스트 피드백을 받는다. 인벤토리가 열린 동안 게임플레이 입력 8종은 억제되고, 컨트롤 탭에서 인벤토리 키를 리바인딩할 수 있다.
**Requirements**: TBD
**Depends on:** Phase 18, Phase 19
**Plans:** 6/6 plans complete

Plans:
- [x] 21-01~06-PLAN.md — Tab 액션·입력 억제, ItemData 메타, 런타임 패널, 획득 토스트, 리바인딩 행, SSOT 문서 (병합 커밋 60e42f0)

### Phase 22: 정령 보스 애니메이션 연동 - WaterSpirit 프리팹에 연결된 애니메이션 에셋을 SpiritController/공격 상태 로직과 연동한다

**Goal:** 물의 정령 보스가 상태(Idle/Move/Charge/Repel/Clone/Ranged/Stealth/Hit/Groggy/Death)에 맞는 애니메이션을 재생하고, 2단계 진입 시 Stage2 오버라이드 컨트롤러로 교체되어 2단계용 스프라이트가 재생된다. 로직·상태머신의 기존 동작은 회귀 없이 유지된다.
**Requirements**: TBD
**Depends on:** Phase 16
**Plans:** 6/6 plans complete
**Already done (에셋 단계, 2026-10-01, Unity CLI):** 시트 10종 균일 격자 재슬라이스(PPU 600, 피벗=콜라이더 중심), `Assets/Enemy/WaterSpirit/Animations/` 에 클립 19개 + `WaterSpirit.controller`(Bool: Move/Groggy, Trigger: Charge/Repel/Clone/Ranged/Stealth/Hit/Death) + `WaterSpirit_Stage2.overrideController`, 프리팹 Animator 연결·틴트 흰색 초기화. 투사체/이펙트 스프라이트는 범위 외.
**Remaining scope:** SpiritController 및 공격 상태의 `Anim.SetTrigger/SetBool` 호출 연동(WaterMonster 패턴 참고), 2단계 진입 시 `runtimeAnimatorController` 교체, Play 모드 검증.
**Constraint 변경:** v2.0 "애니메이션 제외" 제약의 예외 페이즈(STATE.md의 'v3.0+ 연동 예정' 항목을 앞당김).

Plans:
- [x] TBD (run /gsd:plan-phase 22 to break down) (completed 2026-10-01)

### Phase 23: 맵 기믹 상태 저장 헬퍼 (MapGimmickState)
**Goal:** `SaveData.MapGimmickState`(현재 스키마만 있고 쓰는 코드 없음)에 읽기/쓰기 헬퍼를 추가해, 1·2스테이지 맵 기믹의 영구 상태(퍼즐 해결, 수문, 안개 제거 등)를 세이브/로드로 유지할 수 있게 한다.
**Requirements**: TBD (plan 단계에서 정의)
**Depends on:** Phase 11, Phase 19 (SaveLoadManager 구조)
**Success Criteria** (what must be TRUE):
  1. `SetGimmick(key, bool)` / `GetGimmick(key, default)` 헬퍼가 `MapGimmickState`를 읽고 쓰며 세이브 파일에 기록된다.
  2. 값을 설정한 뒤 저장 → 재로드하면 같은 값이 남는다.
  3. 기존 `BossProgress` / `LoadData` 경로와 세이브 버전 호환이 깨지지 않는다.
**Plans:** 1 plan

Plans:
- [x] 23-01-PLAN.md — 구현 완료 (Play 검증 대기, 최종 일괄 검증)

### Phase 24: 1스테이지 진행 연결
**Goal:** 1스테이지의 진행 흐름(시작 → 하층 → 물 상승 장판 → 상층 → 워터 슬라이드 성공/실패 분기 → 징검다리 → 폭포 → 물가르기 구간 → 보상방)을 상태로 연결하고, 체크포인트와 낙하 리스폰이 진행 위치와 맞게 동작하게 한다. 기믹 자체(장판, 슬라이드, 징검다리)는 전금재 구현을 사용한다.
**Requirements**: TBD
**Depends on:** Phase 23, 전금재 1스테이지 기믹 인터페이스 (완료 여부, 상태 변경 이벤트)
**Success Criteria** (what must be TRUE):
  1. 성공 경로(장판 → 상층 → 슬라이드 성공 → 다음 구간)가 막힘 없이 통과된다.
  2. 실패 경로(슬라이드 실패 → 하층 낙하)가 하층 체크포인트로 리스폰된다.
  3. 체크포인트 저장 후 재로드하면 진행 플래그가 유지된다.
**Plans:** 1 plan

Plans:
- [x] 24-01-PLAN.md — 구현 완료 (Play 검증 대기, 최종 일괄 검증)

### Phase 25: 2-1 진행 상태 머신
**Goal:** 2-1 구역의 흐름(1 → 2 → 3 → 4 → 5 → 6)과 석등 퍼즐 상태를 연결한다. 5번 전투 종료 후 석판 조사가 가능해지고, 석등 퍼즐 해결 여부에 따라 6번에서 2-2 진입이 허용되거나 차단된다. 안개 제거는 영구 상태로 유지된다.
**Requirements**: TBD
**Depends on:** Phase 23, 석판 힌트용 "지정 구역 적 전멸" 이벤트 (전투 담당)
**Success Criteria** (what must be TRUE):
  1. 5번 전투 전에는 석판을 조사할 수 없고, 전투 종료 후에는 조사할 수 있다.
  2. 석등 퍼즐 미해결 상태에서 6번의 2-2 진입이 차단되고, 해결 후에는 허용된다.
  3. 퍼즐 해결 후 지정 구역 진입 시 안개가 제거되고, 재방문하거나 재로드해도 다시 나타나지 않는다.
**Plans:** 1 plan

Plans:
- [x] 25-01-PLAN.md — 구현 완료 (Play 검증 대기, 최종 일괄 검증)

### Phase 26: 2-2 진행 상태 머신
**Goal:** 2-2 구역의 흐름(1 → 2 → 3 → 4 → 5 → 6 → 7 → 6 → 5 → 8 → 9 → 1)을 수문, 물길, 폭포, 석판 상태와 연결한다. 7번에서 8번으로 직접 갈 수 없고, 5번에서 물길을 바꾼 뒤에만 8번에 접근할 수 있다.
**Requirements**: TBD
**Depends on:** Phase 23, Phase 27 (레버·수문·폭포 구현)
**Success Criteria** (what must be TRUE):
  1. 7번에서 8번으로 직접 이동이 차단되고, 7 → 6 → 5 회귀 경로가 동작한다.
  2. 물길 변경 전에는 8번에 진입할 수 없고, 변경 후에는 진입할 수 있다.
  3. 폭포가 멈추기 전에는 석판에 접근할 수 없고, 석판 조사 후에만 9번으로 진행된다.
  4. 9번에서 1번으로 돌아갈 수 있다.
**Plans:** 1 plan

Plans:
- [x] 26-01-PLAN.md — 구현 완료 (Play 검증 대기, 최종 일괄 검증)

### Phase 27: 2스테이지 기믹 구현
**Goal:** 2스테이지 기믹을 구현한다: 석등 퍼즐(대형 석등 3개, ON/OFF), 석판 힌트 UI, 망원경(정적 관측 화면), 물레방아·상승 장치, 나무 몬스터 변신(2초 연속 체류), 레버·물길 A/B 전환, 수문·폭포 정지. 기획상 가고일은 별도 몬스터가 아니라 잡몹 나무다.
**Requirements**: TBD
**Depends on:** Phase 23, Phase 25, Phase 26 (상태 머신 인터페이스)
**Success Criteria** (what must be TRUE):
  1. 석등 3개를 각각 ON/OFF로 전환할 수 있고, 정답 패턴과 일치하면 퍼즐 해결 플래그가 저장된다.
  2. 석판은 지정 구역 적 전멸 후에만 힌트를 보여주고, 닫은 뒤 다시 열 수 있다.
  3. 나무 몬스터는 플레이어가 트리거 구역에 2초 이상 연속으로 머물 때만 변신하고, 2초 전 이탈 시 타이머가 초기화된다.
  4. 레버 조작으로 물길 A/B가 서로 전환되고, 수문 조작으로 지정된 폭포가 멈춘다.
**Plans:** 6 plans

Plans:
- [x] 27-01~06-PLAN.md — 기믹 컴포넌트 구현 완료 (Play 검증 대기, 최종 일괄 검증)

### Phase 28: 리소스 통합 및 1~2스테이지 통합 테스트
**Goal:** 노민기의 아트 상태 세트(기본/작동/비활성/변화/상호작용)를 플래그 상태에 연결하고, 시작 → 1 → 2-1 → 2-2 → 9 → 1 전체 경로를 끊김 없이 완주하도록 통합한다. 막히는 버그를 수정하고 세이브/로드 후 상태 유지를 확인한다.
**Requirements**: TBD
**Depends on:** Phase 24, 25, 26, 27, 노민기 아트 리소스
**Success Criteria** (what must be TRUE):
  1. 플래그가 바뀔 때마다 오브젝트 비주얼이 대응하는 상태로 전환된다.
  2. 시작부터 1스테이지 → 2-1 → 2-2 → 9 → 1까지 1회 완주가 가능하다.
  3. 세이브/로드 후 모든 진행 플래그가 유지된다.
  4. 플레이 가능 마일스톤 기준일은 2026-11-30이다 (일정표 상세 기준).
**Plans:** 1 plan

Plans:
- [x] 28-01-PLAN.md — 구현 완료 (Play 검증 대기, 최종 일괄 검증)

## Backlog

### Phase 29: WaterMonster 3스테이지 보스 재구현 - 기획 문서 기준 페이즈(70/50/30%)·그로기·웅덩이 시스템·패턴 개편

**Goal:** WaterMonster 가 기획 문서대로 동작한다 — HP 70/50/30% 에서 전환 전 그로기를 거쳐 2페이즈/3페이즈/3페이즈 강화로 넘어가고, 페이즈별 누적 패턴 풀(1·2페이즈 단일 사용, 3페이즈 겹침)과 웅덩이 시스템(생성/이동/폭발/마시기/제거)이 애니메이터 트리거 12종과 1:1 로 연결된다(클립·컨트롤러 제작 제외).
**Requirements**: D-01 ~ D-13 (29-CONTEXT.md 결정)
**Depends on:** Phase 8
**Plans:** 6 plans

Plans:
- [x] 29-01-PLAN.md — 기반: 트리거 이름표/안전 호출, 패턴 실행 추적, 페이즈 모델 + 전환 전 그로기, 자가 HP 소모 비활성, BattleArea 분리 (wave 1)
- [x] 29-02-PLAN.md — 공격 패턴 사양화: 솟아오르기/점프/물 확산 폭발(신규)/감옥/감옥→전체(트리거 분리)/색깔 감옥 견고화/파도 좌측 먼저 (wave 2)
- [x] 29-03-PLAN.md — 웅덩이 시스템 기반: 런타임 생성, 2페이즈 초기 생성, 마시기/공격 제거, 지정 폭발 API (wave 2)
- [x] 29-04-PLAN.md — 웅덩이 패턴 3종 + WaterTeleportState 재구성(빈 대상 루프/HP 소모 제거) (wave 3)
- [x] 29-05-PLAN.md — WaterMonsterCombatState: 누적 후보, 단일/겹침 규칙, 쿨다운 배율 1회 적용, 보스 보유 패턴 이력 (wave 4)
- [ ] 29-06-PLAN.md — TestScene Unity CLI 실측 P1~P12, Check.md/SSOT 갱신, 시각 확인 + Open Decisions 승인 체크포인트 (wave 5)

### Phase 30: 2스테이지 기믹 보완 - 씬 진입·게이트·안개·석판·UI·나무 몬스터·보물상자 수문 연결

**Goal:** 기획서(주창은 2스테이지 기믹 2-1~2-8) 기준으로 Phase 27 기믹과 Phase 25/26 상태 머신을 실제 `2 stage` 씬에서 끝까지 플레이 가능하게 연결한다. 미구현·미연결 목록은 `30-GAPS.md`.
**Requirements**: TBD
**Depends on:** Phase 27, Phase 28 (코드 의존성 — 번호상 이전 phase 29 와는 무관)
**Success Criteria** (what must be TRUE):
  1. 게임 흐름 안에서 `2 stage` 씬에 진입할 수 있고(빌드 등록 + 진입 경로), 2-1 → 2-2 이동이 실제로 일어난다.
  2. 2-1: 지정 구역 적을 모두 처치해야 석판 힌트가 열리고, 힌트 UI 에 정답 패턴이 보이며 닫고 다시 열 수 있다.
  3. 2-1: 퍼즐 해결 후 안개 구역에 들어가면 안개가 영구 제거되고, 그 뒤에만 숨겨진 2-2 진입 경로를 쓸 수 있다.
  4. 망원경이 정적 관측 이미지를 보여주고 닫으면 게임으로 돌아온다.
  5. 나무 몬스터가 2초 체류 후 실제로 싸울 수 있는 적으로 변신한다.
  6. 물레방아 가동 중 플레이어가 상승 장치를 타고 위 구역으로 이동할 수 있다.
  7. 2-2: 9 → 1 복귀 경로가 맵에 존재하고, 보물상자 수문은 제거 후 영구 삭제된다(물길 제어 수문과 별개).
**Plans:** 0 plans

Plans:
- [ ] TBD (run /gsd:plan-phase 30 to break down)
