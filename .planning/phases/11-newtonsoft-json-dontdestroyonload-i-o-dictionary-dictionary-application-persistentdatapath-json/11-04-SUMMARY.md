# 11-04 Summary — 훅·정적 회귀 및 Play 모드 검증

완료. 2026-09-10 비보스 저장/로드/새게임 실측에 이어 2026-12-17 Unity CLI 로 남은 항목을 실측했다.
- 체크포인트 저장 시 체력 Max 회복, 세이브 파일에 현재 Health 미기록, 로드 시 체력·하트 UI 복원 — 통과
- 저장 파일 없을 때 `LoadGame` 경고만 출력, 씬 전환 없음 — 통과
- 보스 격파 자동 저장: TutorialBoss(Group A), WaterSpirit·WaterMonster(Group B) 기록, 분신은 저장 안 함, 씬/스폰포인트 유지 — 통과 (WoodBoss 는 Phase 13 에서 삭제되어 대상 아님)

상세: [VERIFY-2026-12-17.md](../../VERIFY-2026-12-17.md)
