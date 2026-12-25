---
phase: 30
plan: 04
status: complete
completed: 2026-12-24
editor: 6000.6.11f1
commits: [4e7feba2]
---

# 30-04 SUMMARY — 2-2 연결

## 결과
- `Assets/Editor/Stage2/Phase30Wiring22.cs`(Codex 작성, `Tools/Phase30/Wire 2-2`)를 에디터에서 2회 실행. 1회차: 콜라이더 3개 추가, 임시 env 자식 생성, `done (envChanged=1, envDefault=1)`. 2회차: `done` 만 출력, 씬 추가 변경 없음(멱등).
- A22_TreasureFloodgate: TreasureFloodgate(gate=self), BoxCollider2D 단단함 (1,2). FloodgateWaterfall 은 건드리지 않음.
- A22_TreasureChest: TreasureChest, BoxCollider2D 트리거 (1,2). 보상 없음(D-14).
- A22_Zone06EnvChange: Stage22WaterwayEnvToggle, lever = 씬의 유일한 WaterwayLever.
- A22_Portal09: Stage2FadeTeleport target=A22_Arrival01, fade=Phase30_UI/Fade, interactable, BoxCollider2D 트리거 (1,2). 역방향 포탈 없음.

## 실제 사용한 env 토글 매핑
앵커 자식이 0개였으므로 D-00e 임시 자식을 만들었다.
- activeWhenDefault = [Env_Default] (물이 찬 상태, 색 (0.2,0.45,0.8,0.6), localScale (4,1,1))
- activeWhenChanged = [Env_Changed] (드러난 길, 색 (0.55,0.45,0.3,1), localScale (4,0.5,1))
- 둘 다 localPosition 0, 콜라이더 없음.

## Acceptance
| 항목 | 결과 |
|---|---|
| TreasureFloodgate 1 / TreasureChest 1 / Stage22WaterwayEnvToggle 1 / Stage2FadeTeleport 3 | PASS |
| eval: Portal09 → A22_Arrival01, interactable, 역방향 0 | PASS |
| eval: lever 연결, changed 1 + default 1 | PASS |
| 기존 오브젝트 위치 변경 없음 | PASS — 삭제 줄은 Zone06 앵커의 빈 `m_Children: []` 1줄뿐 |
| 위치·크기 값 | D-00d 콜라이더 (1,2) ×3, D-00e Env localScale 2개만. plan 의 "localScale/.size 0건" 문구는 두 예외 이전 문구 |

## 메모
- 런타임 동작(수문 제거 저장, env 복원, 포탈 도착)은 30-06.
