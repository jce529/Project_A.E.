# 2026-11-21 프로젝트 병합 결과

두 원본은 보존했다. 실행할 프로젝트는 `D:\Projeect_A.E_Merged_20261121`이며 Unity `6000.6.9f1`을 사용한다.

| 항목 | 위치/선택 |
|---|---|
| 새 입력 | `D:\Project_A.E.--.zip` 내부 `Project_A.E.--/` |
| 이전 통합본 | `D:\Projeect_A.E_Merged` |
| 새 브랜치 | `codex/merge-zip-2026-11-21` (로컬) |
| Git 원격 | `https://github.com/jce529/Project_A.E..git` |
| 출처/해시 | `Integration/Round2/provenance.json` |
| 패키지 | 기존 통합본의 임베디드 패키지 유지. ZIP의 낮은 버전/에디터 보조 패키지는 덮어쓰지 않음 |

이 프로젝트는 이전 저장소의 별도 Git worktree이다. 프로젝트 파일과 브랜치는 분리되며 Git 메타데이터는 이전 통합본의 `.git`을 공유한다. 이번 작업에서는 GitHub에 추가 push하지 않았다.

## 합쳐진 콘텐츠

| 영역 | 통합 결과 |
|---|---|
| 플레이어 | 기존 애니메이션 기반 콤보·대화·상호작용 우선순위·달리기/대시·HUD 호환 유지 |
| 인벤토리 | 20칸, 칸당 99개, 월드 아이템 획득, 런타임 UI·획득 알림, Tab 열기/닫기 |
| 저장 | 기존 원자적 쓰기/백업 + 버전 3 아이템 수량·맵 진행 플래그 + 자동저장 |
| 오디오 | 중앙 AudioManager, 16개 보이스 풀, BGM/SFX/UI 믹서, 씬 BGM 채택/로컬 중복 재생 방지 |
| 맵 | 새 1/2스테이지 타일맵·월드 아이템과 진행 기믹 소스·프리팹·실험용 추가 씬 보존 |
| 보스 | Spirit 애니메이션/이펙트 개편, WaterMonster 70/50/30% 구조·패턴·웅덩이 시스템 반영 |
| 이전 콘텐츠 | 대화 포함 기존 튜토리얼과 파트원 A 1스테이지를 별도 변형 씬으로 보존 |

같은 GUID로 이동한 배경/타일 37종은 새 `_Unused` 경로로 이동해 참조를 유지했다. 씬/프리팹은 객체 ID 단위, 입력은 액션/바인딩 ID 단위로 병합했다.

## 열어볼 씬

- 기본 진입: `Assets/Scenes/MainMenu.unity` → 새 `Tutorial Map.unity`.
- 기존 대화 튜토리얼: `Assets/Scenes/IntegrationVariants/Tutorial Map - Previous Integration.unity`.
- 이전 A 1스테이지: `Assets/Scenes/IntegrationVariants/1 stage - Partner A.unity`.
- 신규 기믹 시연: `Assets/Scenes/MapProgress_Stage1Progress.unity`, `MapProgress_Stage21Progress.unity`, `MapProgress_Stage22Progress.unity`. 이 3개는 빌드에서 비활성화한 추가 실험 씬이며 본 맵에 자동 합성하지 않았다.

ZIP의 Phase 28 기록에도 본 맵 배치/위치·슬라이드 이벤트·체크포인트·적 연결·일부 씬 전환이 수동 대기로 남아 있다. 해당 설계 미완성 부분을 완성된 메인 진행 경로로 판정하지 않았다. 원본 계획/증거는 `Integration/Round2/Incoming/.planning/`에 보존했다.

## 기본 키

| 행동 | 키 |
|---|---|
| 이동 / 점프 | WASD / Space |
| 달리기 / 대시 | Shift 유지 / Shift 누르기 또는 X |
| 기본 공격 | 마우스 왼쪽 또는 F |
| 상호작용 | F — 가까운 상호작용 대상이 있으면 상호작용 우선 |
| 스킬 | Q / E / R |
| 회복 | 숫자 1 |
| 인벤토리 | Tab — 열린 동안 게임 입력 차단 |
| 메뉴 / 인벤토리 닫기 | Esc — 인벤토리에서 누르면 패널만 닫고 플레이 복귀 |

리바인딩 설정은 기존과 같은 액션/바인딩 ID를 유지하며 신규 Inventory 액션을 추가했다.

## 검증 결과

- 런타임 238개, 에디터 14개 스크립트 컴파일 오류 0.
- 16개 씬 각각 120프레임, 게임 실행 오류 0. 모든 게임 씬의 플레이어·인벤토리·영속 매니저 확인.
- 실제 가상 키보드 Tab → Inventory 상태/timeScale=0/게임 입력 차단, Esc → Playing/timeScale=1 복귀 확인.
- 물 상태 500회 변경, 대화/메뉴 중첩 입력 차단, 상호작용·리바인딩 회귀 통과.
- 인벤토리 스택·초과 시 원자성·삭제 범위, V2 빈 아이템 저장 읽기와 V3 버전 승격, 아이템/진행 플래그 JSON 왕복 통과.
- 별도 임시 경로의 원자 저장 교체/백업 통과. 사용자 실제 저장 파일에는 테스트 쓰기를 하지 않음.
- 오디오 싱글턴·16개 풀+BGM·믹서 그룹·씬 BGM 채택 통과.
- 보스 70/50% 그로기 후 전환, 30% HP 소모 없는 강화, 풀 중복 반환·재사용·나이 초기화·BattleArea 분리·2페이즈 재활성화 통과.
- GUID 중복 0, 객체 ID 중복 0, 0번 스크립트 참조 0, 충돌 표시 0. Unity에서 전체 검증 씬의 MissingScript 0.
- 이전 통합본 2,200개, ZIP 내부 2,237개 소스 파일의 해시 변경 0.

최종 실행 로그: `Integration/Round2/unity-verification-6.log`. 항목별 결과는 같은 폴더의 `*-verification.txt`와 `scene-migration.txt` 참조.

## 남아 있는 원본/환경 확인 사항

- [BUG-304](../../.planning/phases/30-zip-integration/bugs/BUG-304-inherited-missing-sprites.md): 두 원본에 없는 일부 배경 스프라이트와 구형 보관 에셋 참조. 활성 씬의 `back3` 배경 포함. 임의의 그림으로 바꾸지 않았다.
- 기존 BUG-014: Unity Editor Search 시작 예외. 정확히 해당 에디터 스택만 게임 오류 집계에서 분리했고 `editor-environment.txt`에 전문을 남겼다.
- 신규 보스 전체 전투의 연출/난이도, 인벤토리의 최종 아트/한글 글꼴, 본 맵의 신규 기믹 배치는 수동 확인 대상이다. 자동 실행 통과는 해당 시각적 완성도 판정이 아니다.

## 출처 기록

`Incoming/`은 새 입력의 계획·문서·작업 규칙·패키지 선언 보관본이다. 기존 계획 번호와 버그 ID 충돌을 피하기 위해 활성 Phase 30에서 통합 검증을 관리했다. `decisions.json`, `serialized-merge.json`, `conflicts.json`은 병합 결정 및 최초 충돌 목록이며 모든 충돌은 코드/씬으로 해결했다.
