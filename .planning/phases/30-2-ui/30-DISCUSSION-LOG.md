# Phase 30: 2스테이지 기믹 보완 - Discussion Log

> **Audit trail only.** Do not use as input to planning, research, or execution agents.
> Decisions are captured in CONTEXT.md — this log preserves the alternatives considered.

**Date:** 2026-12-17
**Phase:** 30-2-ui
**Areas discussed:** 진입 위치, 석판 대상 적, 아트, 석등 재조작, 보물상자 수문, 숨겨진 경로

---

## 진입 위치
| Option | Selected |
|---|---|
| 1 stage 끝 포탈 대상 변경 + 빌드 등록 | ✓ |
| 1 stage 에 새 포탈 추가 | |
| 빌드 등록만, 포탈은 나중 | |

## 석판 대상 적
| Option | Selected |
|---|---|
| enemy.cs 기반 일반 잡몹 1종, 나무 잡몹에도 재사용 | ✓ |
| 석판용·나무용 별도 프리팹 | |
| 적 대신 플래그 조건 | |

## 아트
| Option | Selected |
|---|---|
| 임시 이미지, Sprite 필드로 교체 가능 | ✓ |
| 노민기 리소스 대기 | |

## 석등 재조작 (C2)
| Option | Selected |
|---|---|
| 조작 허용, 해결 상태 유지 | ✓ |
| 현재처럼 잠금 | |

## 보물상자 수문 (C3)
| Option | Selected |
|---|---|
| 수문 + 임시 상자(열림 저장, 보상 없음) | ✓ |
| 수문만 | |
| 수문 + 상자 + 보상 | |

## 숨겨진 경로 (C1)
| Option | Selected |
|---|---|
| 차단 충돌체 + 게이트 조건에 안개 제거 추가 | ✓ |
| 게이트 조건만 | |

## Claude's Discretion
- 2-1→2-2 씬 내 이동 방식, 차단 충돌체 형태, 임시 잡몹 수치, 패널 레이아웃, 9→1 경로 보완 방식

## Deferred Ideas
- 보물상자 보상, 정식 아트 교체, 적 종류 분리

---

# 2차 논의 (스테이지 도식 반영, 2026-12-17)

총괄 지시: 기준 자료 `.planning/design/AquaEclipse_스테이지_도식화.md` 추가, 위치·크기는 stage2-layout 세션 몫, Phase 30 실행은 레이아웃 병합 후.

## 2-1 루프백 (06 정답 없이 진입)
| Option | Selected |
|---|---|
| 페이드 후 복귀 지점 텔레포트 | ✓ |
| 텔레포트만 | |
| 보류 | |

## 2-1 02 고목 약한 보상
| Option | Selected |
|---|---|
| 보류 | ✓ |
| 임시 상자 재사용 | |

## 2-2 08 석판 ↔ 02 석상 연결
| Option | Selected |
|---|---|
| 미정, 보류 | ✓ |
| 석판 읽으면 석상 반응 | |

## 2-2 06 재방문 환경 변화
| Option | Selected |
|---|---|
| 물길 플래그 기반 단순 토글 | ✓ |
| 보류 | |

자동 정리(질문 없음): 06 포탈 안개 가림 = 기존 D-03/D-04, 09→01 일방향, 레버 A=6/B=8, 핵심 퍼즐 순서는 현재 코드와 일치 → 실측 확인.
