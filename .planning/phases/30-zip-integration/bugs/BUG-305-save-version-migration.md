# BUG-305: 이전 세이브 로드 후 스키마 버전 미승격
+
+- 심각도: P2 (저장 호환성/향후 마이그레이션)
+- 상태: 해결됨
+- 발견: 2026-11-21 최종 저장 계약 검토
+
+재현: V2 세이브를 역직렬화하면 SaveVersion=2가 그대로 들어온다. 새 아이템 리스트는 V3 형식으로 쓰지만 버전을 정규화하지 않으면 다시 저장해도 SaveVersion=2가 남는다. 원인은 필드 기본값 3만 바꾸고 기존 로드 값의 승격을 생략한 것이다.
+
+기대/수정: SaveData.CurrentSaveVersion 상수를 정의하고 기존 로드 정규화 함수 EnsureCollections에서 낮은 버전만 현재 버전으로 승격한다. 더 높은 버전을 낮추지 않는다.
+
+완료 조건: V2 빈 아이템 데이터 읽기와 로드 정규화 후 버전 3, V3 아이템 수량/플래그 왕복 통과. 실제 사용자 저장에는 테스트 쓰기 없음. ../30-VERIFICATION.md 및 Integration/Round2/new-services-verification.txt 참조.
+
+해결일/수정 커밋/최종 증거는 재검증 후 기록.
+
해결 검증: 2026-11-21. new-services-verification.txt의 V2 load + V3 version promotion PASS, unity-verification-6.log의 16개 씬 오류 0.

정확한 수정 커밋: `8f027ce953c65aade4b75db77a6dbf416806d94e`. 재검증: `Integration/Round2/unity-verification-6.log`, 16개 씬 오류 0.
