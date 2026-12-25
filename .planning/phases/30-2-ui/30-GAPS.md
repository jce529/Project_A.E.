# Phase 30 — 2스테이지 기믹 미구현·미연결 목록

2026-12-17 총괄 세션이 기획서(주창은 2스테이지 기믹 2-1~2-8)를 코드와 `Assets/Prefabs/MapProgress/Stage21Progress.prefab`·`Stage22Progress.prefab`에 대조한 결과다.
프리팹은 Unity 에디터에서 직접 열어 확인했고, 플레이 검증은 하지 않았다.

## A. 진행이 막히는 문제 (연결 작업)

| # | 기획 | 현재 상태 | 위치 |
|---|---|---|---|
| A1 | 2스테이지 진입 | `Assets/Scenes/2 stage/2 stage.unity`가 빌드 설정에 없다. 어느 씬에도 `nextSceneName: 2 stage` 포탈이 없다. 2 stage의 포탈은 `1 stage`로만 간다. | `ProjectSettings/EditorBuildSettings.asset` |
| A2 | 2-1 → 2-2 진입 | `Stage21Stage22Gate`의 `onAllowed`/`onBlocked` 리스너가 0개다. 조건을 만족해도 아무 일이 일어나지 않는다. | Stage21Progress.prefab `/Stage22Gate` |
| A3 | 2-1 석판: 적 전멸 후 힌트 | `StoneTabletHint.areaEnemies`가 비어 있고 `requiredFlagKey`도 비어 있어 영구 잠금 상태다(`Start()`의 "둘 다 없으면 잠금 유지"). 프로젝트에는 배치된 일반 적 프리팹도 없다(`Assets/Enemy/Monster_Alpha/Prefab`에는 bullet만 있음). `Stage2Events.RaiseAreaCleared`를 호출하는 곳도 없다. | Stage21Progress.prefab `/StoneTablet` |
| A4 | 퍼즐 해결 후 안개 구역 진입 시 안개 제거 | `Stage21AreaTrigger` 6개 모두 `removesFog=false`다. 안개 제거 트리거가 없다. | Stage21Progress.prefab `/AreaTriggers/*` |

## B. 기능은 있으나 내용이 빈 것 (UI·아트)

| # | 기획 | 현재 상태 |
|---|---|---|
| B1 | 석판 힌트를 이미지·UI로 표시, 닫으면 복귀 (2-1 석판, 2-2 석판) | `HintPanel`이 Transform만 있는 빈 오브젝트다. Canvas·이미지·닫기 버튼이 없다. 닫기는 Pause 입력 구독만 있다. |
| B2 | 망원경 정적 관측 이미지 | `ViewPanel`이 빈 오브젝트다. 이미지와 닫기 버튼이 없다. |
| B3 | 나무 몬스터가 "기존 나무 잡몹"으로 변신 | `Monster`가 SpriteRenderer(흰 네모)뿐이라 적 컴포넌트가 없다. 프로젝트에 나무 잡몹 프리팹이 존재하지 않는다. |

## C. 기획과 동작이 다른 것

| # | 기획 | 현재 구현 |
|---|---|---|
| C1 | 안개가 제거되면 숨겨진 2-2 진입 경로를 쓸 수 있다 | `Stage21Progress.CanEnterStage22()`가 퍼즐 해결 여부(`IsLanternSolved`)만 본다. 안개(`Fog`)는 충돌체가 없어 길을 막지 않는다. |
| C2 | 해결 후 석등을 다시 조작해도 해결 상태 유지 | 해결 시 `LanternSwitch.Locked=true`가 돼 석등을 더 조작할 수 없다(상태 유지는 충족, 재조작은 불가). |
| C3 | 보물상자 접근용 수문: 제거 후 영구 삭제 (물길 제어 수문과 별개) | 코드가 없다. |

## D. 코드는 있으나 실측 필요

| # | 기획 | 확인할 것 |
|---|---|---|
| D1 | 물레방아 작동 중 상승 장치로 위 구역 이동 | `RisingLift`가 `Update`에서 `transform.position`을 `MoveTowards`로 옮긴다. 플레이어가 실제로 타고 올라가는지(미끄러짐·관통) 확인해야 한다. |
| D2 | 9 → 1 복귀 | `Stage22Progress.Check`는 9→1을 허용한다. 실제 맵에 9번에서 1번으로 가는 길이나 포탈이 있는지 확인해야 한다. |
| D3 | 2-2 순서(1-2-3-4-5-6-7-6-5-8-9) | 규칙과 차단벽(Gate_5to8 / 8to9 / 7to8)은 연결돼 있다. 7번 구역에 수문이 실제로 놓였는지, 블로커가 실제 통로를 막는지 확인해야 한다. |

## 정상 구현 확인됨

- 석등 3개 개별 ON/OFF, 정답(T/F/T) 일치 판정, `s2.a.lantern.solved` 저장
- 안개 영구 제거 로직(`Stage21Progress.TryRemoveFog`, `Stage21FogController` 시작 시 복원)
- 레버 물길 A/B 전환(초기 A) 및 저장
- 수문으로 폭포 정지 및 저장, 2-2 석판은 폭포 정지 후에만 열림(`requiredFlagKey=s2.b.waterfall.stopped`)
- 나무 몬스터 2초 연속 체류 타이머, 이탈 시 초기화

## 사용자 결정이 필요한 항목 (discuss 단계)

1. 2스테이지 진입 위치: 1 stage 끝 포탈, 메인 흐름 중 어디에서 들어가는가
2. 2-1 석판의 "지정 구역 적": 어떤 적을 쓰는가(현재 일반 적 프리팹 없음). 나무 잡몹과 같은 적인가
3. 힌트·관측 이미지와 나무 잡몹 아트: 노민기 리소스를 기다릴지, 임시 이미지로 갈지
4. C2: 해결 후 석등 조작을 허용할지(기획 문구), 지금처럼 잠글지
5. C3: 보물상자 수문과 보물상자를 이번 phase 범위에 넣을지
