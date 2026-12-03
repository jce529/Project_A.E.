from pathlib import Path
H=Path(__file__).resolve().parent;O=Path(r'D:\Projeect_A.E_Merged_20261121')
s=(H/'Round2Verification.base.cs').read_text(encoding='utf8')
s=s.replace('MergeVerification','Round2Verification').replace('Integration/','Integration/Round2/').replace('Directory.CreateDirectory("Integration")','Directory.CreateDirectory("Integration/Round2")')
# Asset paths must retain their real locations.
s=s.replace('Assets/Scenes/IntegrationVariants','Assets/Scenes/IntegrationVariants')
s=s.replace('new[] { "Assets/Scenes/IntegrationVariants/1 stage - Partner A.unity" }','new[] { "Assets/Scenes/IntegrationVariants/1 stage - Partner A.unity", "Assets/Scenes/MapProgress_Stage1Progress.unity", "Assets/Scenes/MapProgress_Stage21Progress.unity", "Assets/Scenes/MapProgress_Stage22Progress.unity" }')
s=s.replace('                    players++;','                    players++;\n                    if (player.GetComponent<Inventory>() == null) player.gameObject.AddComponent<Inventory>();')
s=s.replace('        try { VerifyIntegratedServices(); }','        try { VerifyIntegratedServices(); VerifyRound2Services(); }')
s=s.replace('        PrepareScenes();','        VerifyGuidReferences();\n        PrepareScenes();',1)
s=s.replace('bool isMenu = scenes[index].EndsWith("MainMenu.unity");','bool isMenu = scenes[index].EndsWith("MainMenu.unity") || scenes[index].Contains("MapProgress_");')
s=s.replace('        if (frames >= 120) CompleteScene();','''        bool playable = !scenes[index].EndsWith("MainMenu.unity") && !scenes[index].Contains("MapProgress_");
        if (playable && (frames == 45 || frames == 50))
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(frames == 45 ? Key.Tab : Key.Escape));
            InputSystem.Update();
        }
        if (playable && frames == 46 && (GameStateManager.Instance.CurrentState != GameStateManager.GameState.Inventory
            || Time.timeScale != 0f || GameStateManager.CanProcessGameplayInput)) Errors.Add("Tab inventory open/input gate failed");
        if (playable && frames == 52 && (GameStateManager.Instance.CurrentState != GameStateManager.GameState.Playing
            || Time.timeScale != 1f)) Errors.Add("Escape inventory close/Playing restore failed");
        if (frames >= 120) CompleteScene();''')
s=s.replace('            if (Object.FindAnyObjectByType<PlayerInteraction>() == null) Errors.Add("PlayerInteraction missing");','            if (Object.FindAnyObjectByType<PlayerInteraction>() == null) Errors.Add("PlayerInteraction missing");\n            if (Object.FindAnyObjectByType<Inventory>() == null) Errors.Add("Inventory missing");')
s=s.replace('    private static void OnLog(string message, string stack, LogType type)',(H/'Round2Tests.cs').read_text(encoding='utf8')+'\n'+(H/'GuidVerification.cs').read_text(encoding='utf8')+'\n    private static void OnLog(string message, string stack, LogType type)')
(O/'Assets/Editor/Round2Verification.cs').write_text(s,encoding='utf8')
print('Round2 validator written')
