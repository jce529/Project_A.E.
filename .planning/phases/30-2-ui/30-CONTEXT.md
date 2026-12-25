# Phase 30: 2스테이지 기믹 보완 - Context

**Gathered:** 2026-12-17
**Status:** Ready for planning

<domain>
## Phase Boundary

Phase 27 기믹 10종과 Phase 25/26 진행 상태 머신을 실제 `Assets/Scenes/2 stage/2 stage.unity` 에서 1 stage → 2-1 → 2-2 끝까지 플레이 가능하게 연결·보완한다. 대상은 `30-GAPS.md` 의 A1~A4, B1~B3, C1~C3, D1~D3 이며, 기준은 ROADMAP Phase 30 Success Criteria 1~7 이다. 새 기믹·보상 시스템·정식 아트 제작은 범위 밖이다.

**역할 분담(2026-12-17 총괄 지시):** 별도 세션 stage2-layout(브랜치 `claude/stage2-layout-*`)이 `2 stage.unity` 화이트박스 지형과 MapProgress 오브젝트의 위치·크기를 도식(`.planning/design/AquaEclipse_스테이지_도식화.md`)대로 다시 잡는다. Phase 30 은 스크립트·이벤트 연결·UI·적 연결만 맡는다.
- **D-00a:** Phase 30 실행(execute)은 stage2-layout 작업이 병합된 뒤에 한다. 모든 씬/프리팹 수정 plan 의 선행 조건으로 적는다.
- **D-00b:** Phase 30 plan 에 오브젝트 좌표·크기 지정을 넣지 않는다. 새로 필요한 오브젝트(스폰 포인트, 숨은 경로 차단체, 루프백 복귀 지점, 잡몹, 보물상자 수문·상자, 06 환경 토글 대상)는 레이아웃 세션이 잡은 구역 앵커의 자식으로 로컬 원점에 두거나, 레이아웃 쪽에 이미 있는 오브젝트를 참조해 연결한다. 위치가 없으면 실행 중 총괄에 요청한다.
- **D-00c (앵커 이름, 총괄 확정):** 모두 `2 stage` 씬 루트 `Anchors_Phase30` 아래. 2-1: `A21_SpawnFromStage1`, `A21_HiddenPath06`(안개 차단벽 자리), `A21_LoopbackReturn`, `A21_TabletEnemyArea05`(자식 `Spawn1`·`Spawn2`·`Spawn3`), `A21_TreeMonster`. 2-2: `A22_Portal09`, `A22_Arrival01`, `A22_Zone06EnvChange`, `A22_TreasureFloodgate`, `A22_TreasureChest`. 좌표 목록은 stage2-layout SUMMARY 에 기록된다.
- **D-00d (D-00b 예외, 2026-12-17 사용자 승인):** 배치 결과(9ebddf2d 병합) 앵커는 빈 오브젝트라 콜라이더가 없다. Phase 30 이 앵커 자체에 고정 크기 BoxCollider2D 를 붙인다(offset 0, 앵커 위치·스케일 불변): `A21_HiddenPath06` 단단한 (2,4), `A22_TreasureFloodgate` 단단한 (1,2), `A22_TreasureChest`·`A22_Portal09` 트리거 (1,2).
- **D-00e (D-00b 예외, 2026-12-17 사용자 승인):** `A22_Zone06EnvChange` 에 자식이 없어 Phase 30 이 임시 시각 오브젝트 2개를 만든다: `Env_Default`(수면, 반투명 파랑 4×1, 물길 기본 상태에서 보임), `Env_Changed`(드러난 길, 갈색 4×0.5, 물길 변경 후 보임). 콜라이더 없음, 정식 연출은 기획·배치 확정 후 교체.
- 에디터 버전은 30-02 체크포인트에서 사용자가 고른다(씬은 6000.6.11f1 로 저장, 커밋된 ProjectVersion 은 6000.3.10f1).

</domain>

<decisions>
## Implementation Decisions

### 진입 경로 (A1, SC1)
- **D-01:** `1 stage.unity` 의 기존 끝 포탈(`SignpostPortal`, 현재 `nextSceneName: 1 stage` / `spawnPointName: 1 stage start`)을 `2 stage` 로 돌리고, `2 stage` 씬에 대응 스폰 포인트를 둔다. `2 stage` 를 `ProjectSettings/EditorBuildSettings.asset` 에 등록한다.
- **D-02:** 메인 체크아웃에 `1 stage.unity` 미커밋 변경이 있다. 이 worktree 의 `1 stage.unity` 변경은 포탈 필드 2개(+필요 시 없음)로 최소화하고, 병합 시 충돌 가능성을 SUMMARY 에 명시한다.

### 2-1 → 2-2 이동과 숨겨진 경로 (A2, C1, SC1·SC3)
- **D-03:** `CanEnterStage22()` 는 퍼즐 해결 + 안개 제거 둘 다 요구한다.
- **D-04:** 안개가 남아 있는 동안 숨겨진 2-2 진입 경로를 충돌체로 물리적으로 막고, 안개 제거 시(및 로드 시 이미 제거된 상태면 시작 시) 해제한다.
- **D-05:** `Stage21Stage22Gate.onAllowed`/`onBlocked` 에 실제 동작을 연결한다. 2-1 과 2-2 는 같은 씬(`2 stage`)에 있으므로 씬 로드가 아니라 씬 내 이동/차단 해제다(구체 방식은 Claude 재량).
- **D-06:** 안개 제거 트리거(`Stage21AreaTrigger.removesFog=true`)를 안개 구역에 최소 1개 켠다.

### 석판 대상 적 (A3, B3, SC2·SC5)
- **D-07:** 임시 일반 잡몹 프리팹 1종을 `Assets/Enemy/Monster_Alpha/Script/enemy.cs`(HP 상속, 원거리) 기반으로 만든다. 플레이어가 공격해 처치할 수 있어야 한다.
- **D-08:** 이 프리팹을 2-1 석판 지정 구역에 여러 개 배치하고 `StoneTabletHint.areaEnemies` 에 연결한다.
- **D-09:** 같은 프리팹을 나무 몬스터의 변신 결과(`TreeMonsterTransform.monsterObject`)로 재사용한다(“기존 나무 잡몹” = 이 잡몹).

### 아트 (B1, B2, B3, SC2·SC4·SC5)
- **D-10:** 노민기 리소스를 기다리지 않는다. 임시 이미지/텍스트로 동작시키고, 각 이미지는 Inspector 의 Sprite 필드 하나로 교체 가능하게 둔다.
- **D-11:** 힌트 패널(2-1·2-2 석판)과 관측 패널(망원경)은 Canvas + 이미지 + 닫기 버튼을 갖춘다. 2-1 힌트 이미지에는 정답 패턴(T/F/T)이 보여야 한다. 닫기는 버튼과 기존 Pause 입력 둘 다 유효, 닫으면 게임으로 복귀하고 다시 열 수 있다.

### 석등 재조작 (C2)
- **D-12:** 해결 후에도 석등 ON/OFF 조작을 허용한다. 해결 플래그(`s2.a.lantern.solved`)와 안개 제거는 되돌리지 않는다(기획 문구 준수). 현재 `LanternSwitch.Locked=true` 동작을 바꾼다.

### 보물상자 수문 (C3, SC7)
- **D-13:** 물길 제어 수문과 별개의 보물상자 수문을 추가한다. 1회 제거 후 영구 삭제(신규 키 예: `s2.b.chestgate.removed`, `Gimmick2Store` 경유), 로드 시 제거 상태 복원.
- **D-14:** 수문 뒤에 임시 보물상자를 둔다. 열기 가능, 열린 상태 영구 저장. 보상 내용은 연결하지 않는다.

### 실측 (D1~D3, SC6·SC7)
- **D-15:** 마지막 plan 은 Unity CLI(`unity command eval` 등) 기반 실측 검증 plan 이다. 상승 장치 탑승(D1), 9→1 복귀 경로 존재(D2), 7번 구역 수문·차단벽 위치(D3)를 확인하고, 실측에서 나온 결함은 `/gsd:debug` 절차로 처리한다.
- **D-16:** 실측은 Unity 에디터가 필요하다. 이 worktree 는 메인 체크아웃과 Unity 버전(ProjectVersion 6000.6.11f1 업그레이드 미커밋)·씬 변경이 다르므로, 실행 단계에서 에디터를 띄우기 전에 그 차이를 사용자에게 먼저 알린다.

### 도식에서 추가된 요구사항 (2026-12-17 2차 논의)
- **D-17:** 2-1 루프백: 안개 제거 전 06(안개 속 포탈) 구역에 들어가면 짧은 페이드 아웃 후 기존 구간 복귀 지점(02 고목 또는 05 근처, 레이아웃 앵커)으로 이동, 페이드 인. 패널티 없음. 안개 제거 후에는 동작하지 않고 06 포탈이 2-2 로 보낸다(D-03·D-04 와 한 세트).
- **D-18:** 2-2 06 재방문 환경 변화: `s2.b.waterway.changed` 값에 따라 06 구역 환경 오브젝트를 켜고 끄는 단순 토글 스크립트(로드 시 상태 복원). 대상 오브젝트 배치는 stage2-layout 몫.
- **D-19:** 2-2 09→01 귀환은 일방향 포탈(되돌아가는 포탈 없음).
- **D-20:** 2-2 레버 물길 A=6쪽(초기, 1차), B=8쪽으로 해석한다. 핵심 퍼즐 순서 "7 수문 잠금 → 8 폭포 차단 → 5 물길 변경 → 8 석판 노출"은 현재 코드(5→8 은 물길 변경 후, 08 석판은 `s2.b.waterfall.stopped` 후)와 일치하므로 코드 변경 없이 D 실측에서 확인한다.

### Claude's Discretion
- 2-1→2-2 씬 내 이동 방식(텔레포트 vs 차단벽 해제), 숨겨진 경로 차단 충돌체의 형태와 배치.
- 임시 잡몹 수치(HP·사거리·발사 주기)와 배치 수.
- 패널 UI 레이아웃, 임시 이미지 제작 방법.
- 9→1 복귀 경로가 없을 때의 보완 방식(포탈/통로).

</decisions>

<canonical_refs>
## Canonical References

**Downstream agents MUST read these before planning or implementing.**

### 스테이지 도식 (기준 자료)
- `.planning/design/AquaEclipse_스테이지_도식화.md` §2스테이지 2-1, §2스테이지 2-2 — 구간 번호(01~06 / 01~09), 진행 흐름, 루프백, 일방향 귀환, 핵심 퍼즐 순서

### Phase 30 범위
- `.planning/phases/30-2-ui/30-GAPS.md` — 기획서 대조 미구현·미연결 목록(A/B/C/D)과 정상 구현 확인 목록
- `.planning/ROADMAP.md` §Phase 30 — Success Criteria 1~7

### 선행 phase
- `.planning/phases/27-stage2-gimmicks/27-CONTEXT.md` — 기믹 공통 가정(A1~A10: IPlayerInteractable, Gimmick2Store, 키 규칙 s2.a/s2.b, Changed 이벤트, HP.OnDeath)
- `.planning/phases/27-stage2-gimmicks/27-SUMMARY.md` 와 27-0N-SUMMARY — Inspector 연결 목록
- `.planning/phases/25-stage21-progress-state-machine/25-CONTEXT.md`, `25-01-SUMMARY.md` — 2-1 상태 머신, 게이트, 안개
- `.planning/phases/26-stage22-progress-state-machine/26-CONTEXT.md`, `26-01-SUMMARY.md` — 2-2 순서 규칙, 차단벽
- `.planning/phases/28-integration/28-CONTEXT.md` — 통합 결과

### 실측 도구
- 메모리 `feedback_unity_cli_over_mcp` — Unity CLI `unity command eval`(리플렉션), console 게임 로그, capture_game_view

</canonical_refs>

<code_context>
## Existing Code Insights

### Reusable Assets
- `Assets/map/script/Stage2/*` — 기믹 10종(LanternSwitch/LanternPuzzle, StoneTabletHint, Telescope, TreeMonsterTransform, WaterWheel/RisingLift, WaterwayLever, FloodgateWaterfall, Gimmick2Store)
- `Assets/Stage2/Script/*` — Stage21Progress, Stage21AreaTrigger, Stage21FogController, Stage21Stage22Gate
- `Assets/Script/Stage22/*` — Stage22Progress, Stage22ProgressMachine, Stage22ZoneTrigger, Stage22Gate
- `Assets/map/script/SignpostPortal.cs` — `nextSceneName` + `spawnPointName` 씬 전환 포탈
- `Assets/Enemy/Monster_Alpha/Script/enemy.cs` + `bullet.prefab` — 임시 잡몹 기반
- `FloodgateWaterfall` — 보물상자 수문의 영구 저장 패턴 참고

### Established Patterns
- 영구 상태는 `Gimmick2Store` 한 곳 경유, 키 소문자 `s2.a.*` / `s2.b.*`
- 상태 변경 시 `event Action<bool> Changed`, 로드 상태는 Start 에서 이벤트 없이 적용
- 적 사망은 `HP.OnDeath` 구독, 파괴(null)는 사망 간주

### Integration Points
- `Assets/Prefabs/MapProgress/Stage21Progress.prefab` (`/Stage22Gate`, `/StoneTablet`, `/AreaTriggers/*`, `HintPanel`, `ViewPanel`, `Monster`)
- `Assets/Prefabs/MapProgress/Stage22Progress.prefab` (Gate_5to8/8to9/7to8, 7번 구역 수문)
- `Assets/Scenes/2 stage/2 stage.unity` — 두 프리팹 모두 배치됨(2-1·2-2 같은 씬)
- `Assets/Scenes/1 stage.unity` 끝 포탈, `ProjectSettings/EditorBuildSettings.asset`

</code_context>

<specifics>
## Specific Ideas

- 계획 묶음 순서: A(연결) → B(UI·아트) → C(동작 차이) → D(Unity CLI 실측).
- 임시 아트라도 2-1 힌트 이미지에서 정답 패턴(T/F/T)이 읽혀야 한다.

</specifics>

<deferred>
## Deferred Ideas

- 보물상자 실제 보상(아이템·재화) 연결 — 보상 시스템 phase
- 노민기 정식 아트(힌트·관측 이미지, 나무 잡몹) 교체 — 리소스 도착 시 Sprite 필드 교체만
- 석판 지정 구역 적과 나무 잡몹을 별도 몬스터로 분리 — 필요 시 후속
- 2-1 02 고목 내부 약한 보상 — 보상 시스템 phase
- 2-2 08 석판 정보와 02 거대한 석상의 연결 내용 — 기획 미정, 기획 확정 후
- 오브젝트 위치·크기, 지형 — stage2-layout 세션

</deferred>

---

*Phase: 30-2-ui*
*Context gathered: 2026-12-17*
