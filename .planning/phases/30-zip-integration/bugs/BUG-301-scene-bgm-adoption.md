# BUG-301: 중앙 오디오 전환 시 씬 BGM 교체와 중복 재생

- 심각도: P1 (플레이 연결/재사용 실패)
- 상태: 해결됨
- 발견: 2026-11-21, Phase 30 병합 정적 검토/Unity 실행
- 영향: 새 통합본과 ZIP의 관련 기능. 원본 프로젝트 파일은 수정하지 않음.

## 증상·재현·원인
신규 AudioManager.SetEnvironmentState는 같은 상태를 즉시 반환하고 기존 BGM 클립을 한 번만 채운다. 씬 이동 후 같은 환경이면 새 클립이 반영되지 않고, 씬 로컬 AudioSource 재생도 중지하지 않는다.

## 기대 결과와 수정 방향
EnvironmentManager.Start에서 직렬화된 bgmSource 또는 같은 객체의 AudioSource를 AdoptSceneBgm으로 전달한다. 중앙 소스가 클립을 교체하고 로컬 소스는 중지한다.

## 완료 조건과 증거
서로 다른 씬 클립 채택, 로컬 소스 중지 및 기존 환경 필터 유지. Round2Verification/new-services-verification.txt.

관련 계획: ../30-PLAN.md. 관련 검증: ../30-VERIFICATION.md.
수정 커밋 및 최종 재검증: 검증 완료 후 이 문서에 기록.

해결 검증: 2026-11-21. unity-verification-6.log, boss-verification.txt, scene-migration.txt, new-services-verification.txt. 16개 씬 × 120프레임 오류 0; Tab/Esc 상태 전환 검사 포함.

정확한 수정 커밋: `8f027ce953c65aade4b75db77a6dbf416806d94e`. 재검증: `Integration/Round2/unity-verification-6.log`, 16개 씬 오류 0.
