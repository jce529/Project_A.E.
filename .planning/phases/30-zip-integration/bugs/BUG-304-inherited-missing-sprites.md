# BUG-304: 원본에 없는 배경·구형 에셋 참조

- 심각도: P2 (일부 배경/보관 에셋 표시)
- 상태: 확인됨 — 미해결
- 발견: 2026-11-21 Phase 30 GUID 정적 검사와 Unity AssetDatabase 대조
- 영향: 활성 씬의 back3 SpriteRenderer, 일부 비활성 구형 컨트롤러/애니메이션/Renderer2D 설정.

재현: Tutorial Map 씬의 back3 SpriteRenderer.m_Sprite가 GUID f641d972592a1a943bef1c6f1ecbd754를 참조하나 에셋 메타가 없다. 다른 정규 씬에도 같은 참조가 있다. 두 입력 프로젝트의 GUID 목록에 해당 에셋이 없으며 공통 Git 기준에도 메타가 없다. 새 병합에서 삭제한 에셋이 아니다.

전체 정적 검사에서 해석되지 않는 GUID는 21종이며, 나머지는 주로 보관 컨트롤러·구형 애니메이션·미사용 Renderer2D 설정이다. 구체적 경로는 Integration/Round2/static-audit.json, guid-editor-verification.txt 참조. GUID를 임의의 그림으로 치환하지 않았다.

기대: 아트 원본을 복구해 정확한 GUID/서브에셋 ID로 연결. 완료 조건: 실제 스프라이트 표시 확인과 참조 검사 통과. 원본 아트 제공 또는 해당 오브젝트 폐기 여부 결정이 필요하다. 수정 커밋 없음.

관련: ../30-PLAN.md, ../30-VERIFICATION.md. 16개 씬 실행·입력 검사는 통과했으나 배경 아트 완성 판정은 하지 않음.
