# BUG-302: Windows 줄바꿈으로 프리팹 충돌 표시 잔존

- 심각도: P1 (플레이 연결/재사용 실패)
- 상태: 해결됨
- 발견: 2026-11-21, Phase 30 병합 정적 검토/Unity 실행
- 영향: 새 통합본과 ZIP의 관련 기능. 원본 프로젝트 파일은 수정하지 않음.

## 증상·재현·원인
병합 도구가 Windows 임시 텍스트를 CRLF로 작성했고, 충돌 처리 정규식은 LF만 처리했다. Assets/Player.prefab에 충돌 표시가 남아 Unity에서 Player 프리팹이 누락으로 로드되었다. unity-verification-2.log에 누락 프리팹 오류.

## 기대 결과와 수정 방향
merge-file 출력을 LF로 정규화한 뒤 객체 단위 충돌을 해결한다. 원본에서 해당 씬/프리팹을 재생성했다.

## 완료 조건과 증거
충돌 표시 0, Player 프리팹 임포트 성공, 모든 정규 게임 씬에 PlayerController 존재. static-audit.json 및 scene-migration.txt.

관련 계획: ../30-PLAN.md. 관련 검증: ../30-VERIFICATION.md.
수정 커밋 및 최종 재검증: 검증 완료 후 이 문서에 기록.

해결 검증: 2026-11-21. unity-verification-6.log, boss-verification.txt, scene-migration.txt, new-services-verification.txt. 16개 씬 × 120프레임 오류 0; Tab/Esc 상태 전환 검사 포함.

정확한 수정 커밋: `8f027ce953c65aade4b75db77a6dbf416806d94e`. 재검증: `Integration/Round2/unity-verification-6.log`, 16개 씬 오류 0.
