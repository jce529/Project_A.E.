# BUG-303: 2페이즈 이후 보스 재활성화 시 웅덩이 시스템 미복구

- 심각도: P1 (플레이 연결/재사용 실패)
- 상태: 해결됨
- 발견: 2026-11-21, Phase 30 병합 정적 검토/Unity 실행
- 영향: 새 통합본과 ZIP의 관련 기능. 원본 프로젝트 파일은 수정하지 않음.

## 증상·재현·원인
WaterMonsterPuddleSystem.Unbind는 IsActive=false 및 풀을 비운다. Bind는 현재 보스 페이즈를 복구하지 않고 향후 PhaseEntered 이벤트만 기다린다. 2페이즈 보스를 비활성화했다 다시 켜면 기존 페이즈가 유지되어 이벤트가 오지 않는다.

## 기대 결과와 수정 방향
Bind에서 이미 2페이즈 이상인 보스에 대해 현재 페이즈 상태를 적용한다. 초기 1페이즈 바인딩과 중복 Bind는 그대로 유지한다.

## 완료 조건과 증거
2페이즈 진입→보스 off→on→시스템 활성 및 초기 웅덩이 3개 복구. 중복 Bind 스폰 없음. boss-verification.txt.

관련 계획: ../30-PLAN.md. 관련 검증: ../30-VERIFICATION.md.
수정 커밋 및 최종 재검증: 검증 완료 후 이 문서에 기록.

해결 검증: 2026-11-21. unity-verification-6.log, boss-verification.txt, scene-migration.txt, new-services-verification.txt. 16개 씬 × 120프레임 오류 0; Tab/Esc 상태 전환 검사 포함.

정확한 수정 커밋: `8f027ce953c65aade4b75db77a6dbf416806d94e`. 재검증: `Integration/Round2/unity-verification-6.log`, 16개 씬 오류 0.
