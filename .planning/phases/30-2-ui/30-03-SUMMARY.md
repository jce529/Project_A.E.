---
phase: 30
plan: 03
status: complete
completed: 2026-12-24
editor: 6000.6.11f1
commits: [c907eeb9]
---

# 30-03 SUMMARY — 석판 힌트·망원경 패널

## 결과
- `Assets/Editor/Stage2/Phase30PanelBuilder.cs`(Codex 작성, `Tools/Phase30/Build Panels`) 를 에디터에서 2회 실행 → 2회 모두 `built` 3줄, missing/에러 없음.
- 교체된 패널: Stage21Progress `StoneTablet/HintPanel`(●   ○   ● / ON   OFF   ON), `Telescope/ViewPanel`(관측 이미지 임시), Stage22Progress `StoneTablet/HintPanel`(2-2 석판 임시).
- 각 패널: RectTransform + ScreenSpaceOverlay Canvas(sortingOrder 50) + CanvasScaler 1920×1080, Dim, Art(Image + Stage2PanelArt), Art/Placeholder(LegacyRuntime.ttf Text), CloseButton → owner `Close()` 영구 리스너 1개, 기본 비활성. owner 의 `hintPanel`/`viewPanel` 필드가 새 패널을 가리킴.

## Acceptance
| 항목 | 결과 |
|---|---|
| Stage21: Stage2PanelArt 2 / Close 2 / CloseButton 2 | PASS |
| Stage22: Stage2PanelArt 1 / Close 1 | PASS |
| 옛 Transform 전용 패널 fileID 0건, 패널 이름 각 1개 | PASS |
| eval 3줄 OK (Canvas·RectTransform·Art·버튼 타깃·비활성·필드 재연결·자식 1개) | PASS |
| 변경 파일: 프리팹 2개 + 빌더 .cs/.meta | PASS |
| 2 stage 씬에 패널 오버라이드 없음(`HintPanel\|ViewPanel` 0건) | 씬 변경 불필요 |

## 메모
- 정식 아트 교체: 각 패널 Art 오브젝트의 Stage2PanelArt.sprite 에 할당.
- 화면 확인(capture)과 버튼·Pause 로 열고 닫고 다시 열기는 30-05.
- 실행 중 이 worktree 에디터가 정상 종료돼 있어(로그상 정상 shutdown) 같은 명령으로 다시 열었다.
