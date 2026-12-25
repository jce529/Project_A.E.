# Phase 30 재개 메모 (2026-12-17 일시 정지)

## 완료
- discuss·plan 완료, plan 6개 사용자 승인. 30-01(C# 스크립트) 실행 완료(0064931e·9176a125·9d5a6727, SUMMARY 379c90e9).
- stage2-layout 병합(9ebddf2d). D-00d(앵커 콜라이더)·D-00e(06 환경 임시 오브젝트) 반영(83e14e20·3b90b9bc).
- 30-02 Task 1: 사용자가 에디터 6000.6.11f1 선택(`evidence/30-02-editor-confirm.txt`, 미커밋).
- 6000.6 컴파일 차단 해소: GetInstanceID → GetEntityId 3곳(41f39905, 사용자 승인).

## 워킹트리 미커밋 상태 (의도적으로 커밋 안 함)
- 6000.6 에디터가 자동으로 바꾼 파일: `ProjectSettings/ProjectVersion.txt`, `Packages/manifest.json`·`packages-lock.json`, `EditorBuildSettings.asset`(`m_UseUCBPForAssetBundles` 줄 삭제), `PackageManagerSettings.asset`, 일부 `.psb.meta`, `URP GlobalSettings`, `.vscode/settings.json`, 새 ProjectSettings 2개, `*.slnx`.
- `com.unity.ai.assistant` 패키지를 이 worktree 에서만 제거(6000.6 UAC0020 분석기 오류로 컴파일 차단, 메인 체크아웃 manifest 에도 없음).
- `.planning/phases/30-2-ui/evidence/30-02-editor-confirm.txt`

## 다음에 할 일
1. 사용자 확인 후 `unity open <worktree> --editor-version 6000.6.11f1`. 첫 실행은 임포트가 오래 걸림(503 Server Busy 동안 대기).
2. `unity command --project-path <worktree> eval` 로 `Stage2FadeTeleport` 타입 존재 + `EditorUtility.scriptCompilationFailed == false` 확인. 실패 시 `dotnet build Assembly-CSharp.csproj`(에디터가 생성한 csproj)로 오류 확인.
3. 30-02 Task 2(빌드 설정·1 stage 포탈 2줄, YAML 직접 수정)와 Task 3(Phase30Wiring21) 을 Codex(gpt-5.6-sol, medium)에 위임. 커밋 pathspec 은 plan 의 files 만, 위 미커밋 파일은 제외. 주의: EditorBuildSettings.asset 은 에디터가 이미 한 줄 바꿔 둔 상태라 Task 2 커밋 때 그 줄 변경을 포함할지 확인.
4. 이어서 30-03 → 30-04 → 30-05 → 30-06. 모두 끝나고 사용자 검증 완료 후 총괄(local_79f0fa19-…)에 보고.
- 에디터는 메인 체크아웃 것과 함께 켜져 있어도 `--project-path` 로 구분 가능. 54MB png 임포트 크래시 주의.
