#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

[InitializeOnLoad]
public static class Round2Verification
{
    private const string Pending = "ProjectAE.Round2Verification.Pending";
    private static readonly List<string> Results = new List<string>();
    private static readonly HashSet<string> Errors = new HashSet<string>();
    private static readonly HashSet<string> EditorEnvironment = new HashSet<string>();
    private static string[] scenes;
    private static int index = -1, frames, lastFrame, failures;
    private static double deadline;
    private static Keyboard keyboard;
    static Round2Verification() => EditorApplication.playModeStateChanged += OnState;

    [MenuItem("Tools/Integration/Round2/Prepare and Verify Merged Project")]
    public static void Run()
    {
        Directory.CreateDirectory("Integration/Round2");
        VerifyGuidReferences();
        PrepareScenes();
        PlayerInteractionVerification.Run();
        File.WriteAllText("Integration/Round2/interaction-verification.txt", "PASS nearest/eligible targets, duplicate colliders, same-frame dispatch, radius, inactive targets, pooled puddles, custom absorption, puzzle locks and rebound key labels.\n");
        VerifyStorage();
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SessionState.SetBool(Pending, true);
        EditorApplication.EnterPlaymode();
    }

    private static void PrepareScenes()
    {
        var report = new List<string>();
        string[] paths = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path)
            .Concat(new[] { "Assets/Scenes/IntegrationVariants/1 stage - Partner A.unity", "Assets/Scenes/MapProgress_Stage1Progress.unity", "Assets/Scenes/MapProgress_Stage21Progress.unity", "Assets/Scenes/MapProgress_Stage22Progress.unity" }).ToArray();
        var animator = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Player/Animation/PlayerAnim.controller");
        var healthBar = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/에셋/PlayerHealthBar.prefab");
        var waterBar = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/에셋/WaterBar.prefab");
        var bossAnimator = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Enemy/Tutorial/TutorialBoss/Resource/Anim/TutorialBoss.controller");
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" }))
        {
            string prefabPath = AssetDatabase.GUIDToAssetPath(guid);
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (asset == null || asset.GetComponentInChildren<TutorialBoss.TutorialBossController>(true) == null) continue;
            var prefab = PrefabUtility.LoadPrefabContents(prefabPath);
            try
            {
                foreach (var boss in prefab.GetComponentsInChildren<TutorialBoss.TutorialBossController>(true))
                    EnsureTutorialAnimator(boss, bossAnimator);
                PrefabUtility.SaveAsPrefabAsset(prefab, prefabPath);
            }
            finally { PrefabUtility.UnloadPrefabContents(prefab); }
        }
        foreach (string path in paths)
        {
            Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            int players = 0, missing = 0, managers = 0;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                    missing += GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);
                foreach (InputHandler service in root.GetComponentsInChildren<InputHandler>(true))
                    if (service.GetComponentInParent<PersistentManagers>() == null) { Object.DestroyImmediate(service); managers++; }
                foreach (GameStateManager service in root.GetComponentsInChildren<GameStateManager>(true))
                    if (service.GetComponentInParent<PersistentManagers>() == null) { Object.DestroyImmediate(service); managers++; }
                foreach (PlayerController player in root.GetComponentsInChildren<PlayerController>(true))
                {
                    players++;
                    if (player.GetComponent<Inventory>() == null) player.gameObject.AddComponent<Inventory>();
                    if (player.GetComponent<PlayerInteraction>() == null) player.gameObject.AddComponent<PlayerInteraction>();
                    if (player.GetComponent<PlayerInteractionPrompt>() == null) player.gameObject.AddComponent<PlayerInteractionPrompt>();
                    Animator playerAnimator = player.GetComponent<Animator>();
                    if (playerAnimator != null && animator != null) playerAnimator.runtimeAnimatorController = animator;
                    var attack = player.GetComponent<PlayerAttack>();
                    if (attack != null)
                    {
                        attack.waterController = player.GetComponent<WaterController>();
                        attack.playerStats = player.GetComponent<PlayerStats>();
                        attack.playerAnimator = player.GetComponent<PlayerAnimator>();
                    }
                }
                foreach (var boss in root.GetComponentsInChildren<TutorialBoss.TutorialBossController>(true))
                    EnsureTutorialAnimator(boss, bossAnimator);
            }
            var canvas = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .FirstOrDefault(c => c.renderMode != RenderMode.WorldSpace);
            foreach (var ui in Object.FindObjectsByType<PlayerHealthUI>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (ui.healthBarPrefab == null && ui.heartsParent == null) ui.healthBarPrefab = healthBar;
                if (ui.canvasParent == null && canvas != null) ui.canvasParent = canvas.transform;
            }
            foreach (var ui in Object.FindObjectsByType<PlayerWaterUI>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (ui.waterBarPrefab == null && ui.bottlesParent == null) ui.waterBarPrefab = waterBar;
                if (ui.canvasParent == null && canvas != null) ui.canvasParent = canvas.transform;
                if (ui.waterController == null) ui.waterController = Object.FindAnyObjectByType<WaterController>();
            }
            foreach (var ui in Object.FindObjectsByType<WaterUIController>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (ui.bottleSlot == null) ui.bottleSlot = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Player/Resourcess/BottleSlot.prefab");
            report.Add(path + ": players=" + players + ", missingScripts=" + missing + ", centralizedManagers=" + managers);
            if (missing > 0) throw new InvalidOperationException("Missing scripts in " + path + ": " + missing);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
        AssetDatabase.SaveAssets();
        File.WriteAllLines("Integration/Round2/scene-migration.txt", report);
    }

    private static void EnsureTutorialAnimator(TutorialBoss.TutorialBossController boss, RuntimeAnimatorController controller)
    {
        var animator = boss.GetComponent<Animator>();
        if (animator == null) animator = boss.gameObject.AddComponent<Animator>();
        if (animator.runtimeAnimatorController == null) animator.runtimeAnimatorController = controller;
    }

    private static void VerifyStorage()
    {
        string folder = Path.GetFullPath("Integration/Round2/VerificationTemp");
        Directory.CreateDirectory(folder);
        string path = Path.Combine(folder, "atomic-save.json");
        AtomicFile.WriteAllText(path, "{\"version\":1}");
        AtomicFile.WriteAllText(path, "{\"version\":2}");
        if (File.ReadAllText(path) != "{\"version\":2}" || !File.ReadAllText(path + ".bak").Contains(":1"))
            throw new InvalidOperationException("Atomic save replacement/backup failed");
        File.Delete(path);
        File.Delete(path + ".bak");
        File.WriteAllText("Integration/Round2/storage-verification.txt", "PASS atomic replacement and previous-file backup; isolated test path; player saves untouched\n");
    }

    private static void OnState(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(Pending, false)) return;
        SessionState.SetBool(Pending, false);
        // Editor Search can throw in unrelated startup delay callbacks. Use the
        // next editor update so that failure cannot consume our one-shot runner.
        EditorApplication.update += BeginOnNextUpdate;
    }

    private static void BeginOnNextUpdate()
    {
        if (!EditorApplication.isPlaying || EditorApplication.isCompiling) return;
        EditorApplication.update -= BeginOnNextUpdate;
        Begin();
    }

    private static void Begin()
    {
        try { VerifyIntegratedServices(); VerifyRound2Services(); }
        catch (Exception e)
        {
            File.WriteAllText("Integration/Round2/service-verification.txt", "FAIL " + e);
            EditorApplication.Exit(1);
            return;
        }
        scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path)
            .Concat(new[] { "Assets/Scenes/IntegrationVariants/1 stage - Partner A.unity", "Assets/Scenes/MapProgress_Stage1Progress.unity", "Assets/Scenes/MapProgress_Stage21Progress.unity", "Assets/Scenes/MapProgress_Stage22Progress.unity" }).ToArray();
        var settings = Object.Instantiate(InputSystem.settings);
        settings.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
        settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        InputSystem.settings = settings;
        keyboard = InputSystem.AddDevice<Keyboard>();
        Application.logMessageReceived += OnLog;
        EditorApplication.update += Tick;
        NextScene();
    }

    private static void VerifyIntegratedServices()
    {
        var rows = new List<string>();
        var go = new GameObject("Integration water verification");
        var water = go.AddComponent<WaterController>();
        water.AddBottle(5);
        water.UseBottle(100);
        if (water.TotalWater != 0 || water.Capacity != 5) throw new Exception("Water consumption bounds");
        water.RecoveryCorruptedWater();
        water.UseBottle(1);
        water.RecoveryWater();
        if (water.corruptedwaterCounter() != 0 || water.waterCounter() != 1) throw new Exception("Pure-water refill retained contamination");
        var random = new System.Random(42);
        for (int i = 0; i < 500; i++)
        {
            int action = random.Next(3);
            if (action == 0) water.UseBottle(random.Next(8));
            else if (action == 1) water.RecoveryWater();
            else water.RecoveryCorruptedWater();
            int count = water.bottles.Count(b => b[0] == 1);
            if (water.TotalWater != count) throw new Exception("Water cache mismatch at " + i);
        }
        Object.DestroyImmediate(go);
        rows.Add("PASS water bounds, clean refill and cache consistency across 500 mutations");

        var dialogueObject = new GameObject("Integration dialogue verification");
        dialogueObject.SetActive(false);
        var dialogue = dialogueObject.AddComponent<DialogueManager>();
        var json = new TextAsset("{\"dialogues\":[{\"speakerName\":\"Test\",\"dialogueText\":\"Test\",\"isEnd\":true,\"jumpToIndex\":-1}]}");
        dialogue.dialogueJsonData = json;
        dialogueObject.SetActive(true);
        dialogue.StartDialogue(0);
        if (!DialogueManager.AnyDialogueActive || GameStateManager.CanProcessGameplayInput) throw new Exception("Dialogue input gate");
        GameStateManager.Instance.SetState(GameStateManager.GameState.Paused);
        dialogue.EndDialogue();
        if (Time.timeScale != 0f) throw new Exception("Dialogue end unpaused menu");
        GameStateManager.Instance.SetState(GameStateManager.GameState.Playing);
        if (!GameStateManager.CanProcessGameplayInput) throw new Exception("Gameplay did not resume");
        Object.DestroyImmediate(dialogueObject);
        Object.DestroyImmediate(json);
        rows.Add("PASS dialogue/menu overlap and input resume");

        var data = new SaveData { SceneName = "Tutorial Map", SpawnPointName = "Checkpoint" };
        data.BossProgress["TutorialBoss"] = true;
        var restored = Newtonsoft.Json.JsonConvert.DeserializeObject<SaveData>(Newtonsoft.Json.JsonConvert.SerializeObject(data));
        if (restored.SceneName != data.SceneName || !restored.BossProgress["TutorialBoss"] || restored.SaveVersion != data.SaveVersion)
            throw new Exception("Save schema round trip");
        rows.Add("PASS original save schema, checkpoint and boss-progress JSON round trip");

        InputHandler input = InputHandler.Instance;
        if (input == null || input.inputActions == null) throw new Exception("Persistent input bootstrap");
        var actionToRebind = input.inputActions.FindAction("Player/Interact");
        if (actionToRebind == null) throw new Exception("Interaction action missing");
        string original = input.inputActions.SaveBindingOverridesAsJson();
        string previousSettings = SaveLoadManager.CurrentSettings.InputBindingsJson;
        actionToRebind.ApplyBindingOverride(0, "<Keyboard>/j");
        input.SaveBindingOverrides();
        input.inputActions.RemoveAllBindingOverrides();
        input.LoadBindingOverrides();
        if (!actionToRebind.bindings[0].effectivePath.EndsWith("/j")) throw new Exception("Settings binding restoration");
        input.inputActions.RemoveAllBindingOverrides();
        input.inputActions.LoadBindingOverridesFromJson(original);
        SaveLoadManager.CurrentSettings.InputBindingsJson = previousSettings;
        rows.Add("PASS shared-input rebinding and settings restoration without disk writes");
        File.WriteAllLines("Integration/Round2/service-verification.txt", rows);
    }

    private static void VerifyRound2Services()
    {
        var rows = new List<string>();
        var go = new GameObject("Round2 inventory test");
        go.AddComponent<PlayerInteraction>();
        var inventory = go.AddComponent<Inventory>();
        var item = Resources.LoadAll<ItemData>("Items").FirstOrDefault();
        if (item == null) throw new Exception("Item Resources missing");
        if (!inventory.TryAddItem(item, 100) || inventory.GetSlot(0).count != 99 || inventory.GetSlot(1).count != 1)
            throw new Exception("Inventory stacking");
        if (inventory.TryAddItem(item, 1981) || inventory.GetSlot(0).count != 99 || inventory.GetSlot(1).count != 1)
            throw new Exception("Inventory overflow must be atomic");
        if (!inventory.RemoveItem(0, 99) || !inventory.GetSlot(0).IsEmpty || inventory.RemoveItem(-1, 1))
            throw new Exception("Inventory removal bounds");
        var data = new SaveData();
        data.Items.Add(new ItemSaveEntry { itemId = item.Id, count = 100 });
        data.MapGimmickState["s1.slide.success"] = true;
        var copy = Newtonsoft.Json.JsonConvert.DeserializeObject<SaveData>(Newtonsoft.Json.JsonConvert.SerializeObject(data));
        var old = Newtonsoft.Json.JsonConvert.DeserializeObject<SaveData>("{\"SaveVersion\":2,\"SceneName\":\"1 stage\",\"Items\":[]}");
        if (copy.SaveVersion != 3 || copy.Items[0].itemId != item.Id || copy.Items[0].count != 100
            || !copy.MapGimmickState["s1.slide.success"] || old.Items.Count != 0 || old.SceneName != "1 stage")
            throw new Exception("V3 item/flag roundtrip or V2 compatibility");
        var manager = SaveLoadManager.Instance;
        int originalVersion = manager.Data.SaveVersion;
        manager.Data.SaveVersion = old.SaveVersion;
        typeof(SaveLoadManager).GetMethod("EnsureCollections", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(manager, null);
        if (manager.Data.SaveVersion != SaveData.CurrentSaveVersion) throw new Exception("V2 schema version promotion");
        manager.Data.SaveVersion = originalVersion;
        var snapshot = new Dictionary<string, bool>(manager.Data.MapGimmickState);
        manager.SetGimmick(" S1.SLIDE.SUCCESS ", true);
        if (!manager.GetGimmick("s1.slide.success")) throw new Exception("Flag normalization");
        manager.SetGimmick(Stage22Progress.KeyWaterwayChanged, false);
        manager.SetGimmick(Stage22Progress.KeyTabletRead, false);
        if (Stage22Progress.Check(Stage22Zone.Z5, Stage22Zone.Z8) != Stage22Block.WaterwayNotChanged
            || Stage22Progress.Check(Stage22Zone.Z7, Stage22Zone.Z8) != Stage22Block.NotAdjacent
            || Stage22Progress.Check(Stage22Zone.Z8, Stage22Zone.Z9) != Stage22Block.TabletNotRead)
            throw new Exception("Stage22 progression locks");
        manager.SetGimmick(Stage22Progress.KeyWaterwayChanged, true);
        manager.SetGimmick(Stage22Progress.KeyTabletRead, true);
        if (!Stage22Progress.CanMove(Stage22Zone.Z5, Stage22Zone.Z8)
            || !Stage22Progress.CanMove(Stage22Zone.Z8, Stage22Zone.Z9)
            || !Stage22Progress.CanMove(Stage22Zone.Z9, Stage22Zone.Z1)) throw new Exception("Stage22 unlocked progression");
        manager.Data.MapGimmickState.Clear();
        foreach (var pair in snapshot) manager.Data.MapGimmickState[pair.Key] = pair.Value;
        Object.DestroyImmediate(go);
        rows.Add("PASS 20-slot/99-stack inventory, atomic overflow, removal bounds, V2 load + V3 version promotion and item+flag JSON roundtrip");
        rows.Add("PASS normalized gimmick keys and Stage22 locked/unlocked/loop transitions; memory restored, disk untouched");
        var audio = AudioManager.Instance;
        if (audio == null || Object.FindObjectsByType<AudioManager>(FindObjectsSortMode.None).Length != 1)
            throw new Exception("Central audio bootstrap/uniqueness");
        var pool = (Array)typeof(AudioManager).GetField("pool", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(audio);
        if (pool == null || pool.Length != 16 || audio.GetComponentsInChildren<AudioSource>().Length != 17)
            throw new Exception("Audio pool size/source count");
        var sources = audio.GetComponentsInChildren<AudioSource>();
        if (audio.GetMixerGroup(AudioCategory.BGM) == null || audio.GetMixerGroup(AudioCategory.SFX) == null
            || audio.GetMixerGroup(AudioCategory.UI) == null) throw new Exception("Audio mixer routing");
        var sourceGO = new GameObject("Round2 scene BGM");
        var source = sourceGO.AddComponent<AudioSource>();
        var clip = AudioClip.Create("Round2 silent BGM", 44100, 1, 44100, false);
        source.clip = clip;
        audio.AdoptSceneBgm(source);
        if (source.isPlaying || source.playOnAwake || !sources.Any(x => x.clip == clip))
            throw new Exception("Central BGM adoption/duplicate prevention");
        foreach (var pooled in sources) if (pooled.clip == clip) { pooled.Stop(); pooled.clip = null; }
        Object.DestroyImmediate(sourceGO); Object.DestroyImmediate(clip);
        rows.Add("PASS persistent audio singleton, 16 pooled voices + BGM source, mixer routing and scene BGM adoption");
        if (InputHandler.Instance.inputActions.FindAction("Player/Inventory") == null)
            throw new Exception("Inventory input action missing");
        GameStateManager.Instance.SetState(GameStateManager.GameState.Inventory);
        if (GameStateManager.CanProcessGameplayInput || Time.timeScale != 0f) throw new Exception("Inventory input gate");
        GameStateManager.Instance.SetState(GameStateManager.GameState.Playing);
        rows.Add("PASS Inventory action and common gameplay input/time gate");
        File.WriteAllLines("Integration/Round2/new-services-verification.txt", rows);
        VerifyBossLifecycle();
    }

    private static void VerifyBossLifecycle()
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Enemy/WaterMonster/WaterMonster.prefab");
        var go = Object.Instantiate(prefab);
        var boss = go.GetComponent<WaterMonsterController>();
        var system = WaterMonster.Phase2.WaterMonsterPuddleSystem.Ensure(boss);
        var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
        typeof(WaterMonsterController).GetField("_groggyDuration", flags).SetValue(boss, 0f);
        typeof(WaterMonsterController).GetField("_phaseTransitionDuration", flags).SetValue(boss, 0f);
        var hp = typeof(WaterMonsterStats).GetField("_currentHealth", flags);
        var evaluate = typeof(WaterMonsterController).GetMethod("EvaluatePhaseThresholds", flags);
        hp.SetValue(boss.WaterStats, boss.WaterStats.MaxHealth * 0.69f);
        evaluate.Invoke(boss, null);
        if (boss.CurrentPhase != 1 || !(boss.CurrentState is WaterMonsterGroggyState))
            throw new Exception("70% threshold must enter groggy before phase2");
        boss.CurrentState.Execute(boss);
        if (!system.IsActive || WaterMonster.Phase2.PuddlePool.Instance.ActiveCount != 3)
            throw new Exception("WaterMonster phase2 initial puddles");
        var pool = WaterMonster.Phase2.PuddlePool.Instance;
        var first = pool.GetAllActive()[0];
        pool.Return(first); pool.Return(first);
        var reused = pool.Get(Vector2.zero);
        if (pool.ActiveCount != 3 || !reused.isDestructible || reused.Age > 0.1f)
            throw new Exception("Puddle double-return/reuse/reset");
        var area = boss.BattleAreaBounds;
        if (area != null && area.transform.IsChildOf(boss.transform)) throw new Exception("Boss BattleArea not detached");
        go.SetActive(false);
        if (pool.ActiveCount != 0 || system.IsActive || (area != null && area.gameObject.activeSelf))
            throw new Exception("Boss disable cleanup");
        go.SetActive(true);
        system.Bind(boss);
        if (!system.IsActive || pool.ActiveCount != 3 || (area != null && !area.gameObject.activeSelf))
            throw new Exception("Phase2 boss reactivation did not restore puddles");
        system.Bind(boss);
        if (pool.ActiveCount != 3) throw new Exception("Duplicate Bind spawned extra puddles");
        hp.SetValue(boss.WaterStats, boss.WaterStats.MaxHealth * 0.49f);
        evaluate.Invoke(boss, null);
        if (boss.CurrentPhase != 2 || !(boss.CurrentState is WaterMonsterGroggyState))
            throw new Exception("50% threshold must enter groggy before phase3");
        boss.CurrentState.Execute(boss);
        hp.SetValue(boss.WaterStats, boss.WaterStats.MaxHealth * 0.29f);
        float before = boss.WaterStats.CurrentHealth;
        evaluate.Invoke(boss, null);
        if (boss.CurrentPhase != 3 || !boss.IsEnraged || boss.WaterStats.CurrentHealth != before)
            throw new Exception("30% empowerment or unexpected HP cost");
        Object.DestroyImmediate(go);
        Object.DestroyImmediate(system.gameObject);
        File.WriteAllText("Integration/Round2/boss-verification.txt", "PASS WaterMonster 70/50% groggy-before-transition, 30% empowerment without HP cost; initial puddles, double-return, reuse/age reset, detached BattleArea, disable cleanup, phase2 reactivation and idempotent Bind.\n");
    }

    private static void VerifyGuidReferences()
    {
        var report = Newtonsoft.Json.Linq.JObject.Parse(File.ReadAllText("Integration/Round2/static-audit.json"));
        var rows = new List<string>();
        var active = new HashSet<string>(AssetDatabase.GetDependencies(EditorBuildSettings.scenes.Where(x => x.enabled).Select(x => x.path).ToArray(), true));
        foreach (var pair in (Newtonsoft.Json.Linq.JObject)report["unresolved_guids"])
        {
            string resolved = AssetDatabase.GUIDToAssetPath(pair.Key);
            string[] refs = pair.Value.ToObject<string[]>();
            rows.Add(pair.Key + (string.IsNullOrEmpty(resolved)
                ? " UNRESOLVED; active dependency=" + refs.Any(active.Contains) + "; refs=" + string.Join(", ", refs)
                : " RESOLVED " + resolved));
        }
        File.WriteAllLines("Integration/Round2/guid-editor-verification.txt", rows);
    }

    private static void OnLog(string message, string stack, LogType type)
    {
        // This installed editor has a Search index startup bug, outside the
        // player assemblies. Record its exact stack separately; retain every
        // gameplay error in the scene failure count.
        if (type == LogType.Exception && stack.Contains("UnityEditor.Search.SearchDatabase")
            && stack.Contains("UnityEditor.Search.SearchInit.IndexationOnStartup"))
        {
            EditorEnvironment.Add(message + "\n" + stack);
            return;
        }
        if (type == LogType.Exception || type == LogType.Error || type == LogType.Assert) Errors.Add(message + "\n" + stack);
    }
    private static void NextScene()
    {
        index++;
        if (index >= scenes.Length) { Finish(); return; }
        Errors.Clear(); frames = 0; lastFrame = -1;
        deadline = EditorApplication.timeSinceStartup + 90;
        Time.timeScale = 1f;
        try { EditorSceneManager.LoadSceneInPlayMode(scenes[index], new LoadSceneParameters(LoadSceneMode.Single)); }
        catch (Exception e) { Errors.Add(e.ToString()); CompleteScene(); }
    }
    private static void Tick()
    {
        if (index < 0 || index >= scenes.Length) return;
        if (EditorApplication.timeSinceStartup > deadline) { Errors.Add("Scene timeout"); CompleteScene(); return; }
        if (Time.frameCount == lastFrame) return;
        lastFrame = Time.frameCount;
        frames++;
        Key[] keys = frames >= 10 && frames < 30 ? new[] { Key.D } : frames == 35 ? new[] { Key.Space } : Array.Empty<Key>();
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
        InputSystem.Update();
        bool playable = !scenes[index].EndsWith("MainMenu.unity") && !scenes[index].Contains("MapProgress_");
        if (playable && (frames == 45 || frames == 50))
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(frames == 45 ? Key.Tab : Key.Escape));
            InputSystem.Update();
        }
        if (playable && frames == 46 && (GameStateManager.Instance.CurrentState != GameStateManager.GameState.Inventory
            || Time.timeScale != 0f || GameStateManager.CanProcessGameplayInput)) Errors.Add("Tab inventory open/input gate failed");
        if (playable && frames == 52 && (GameStateManager.Instance.CurrentState != GameStateManager.GameState.Playing
            || Time.timeScale != 1f)) Errors.Add("Escape inventory close/Playing restore failed");
        if (frames >= 120) CompleteScene();
    }
    private static void CompleteScene()
    {
        bool isMenu = scenes[index].EndsWith("MainMenu.unity") || scenes[index].Contains("MapProgress_");
        if (InputHandler.Instance == null) Errors.Add("Shared InputHandler missing");
        if (GameStateManager.Instance == null) Errors.Add("Shared GameStateManager missing");
        if (SaveLoadManager.Instance == null) Errors.Add("SaveLoadManager missing");
        if (!isMenu)
        {
            if (Object.FindAnyObjectByType<PlayerController>() == null) Errors.Add("PlayerController missing");
            if (Object.FindAnyObjectByType<PlayerAttack>() == null) Errors.Add("PlayerAttack missing");
            if (Object.FindAnyObjectByType<WaterController>() == null) Errors.Add("WaterController missing");
            if (Object.FindAnyObjectByType<PlayerInteraction>() == null) Errors.Add("PlayerInteraction missing");
            if (Object.FindAnyObjectByType<Inventory>() == null) Errors.Add("Inventory missing");
        }
        if (Object.FindObjectsByType<InputHandler>(FindObjectsSortMode.None).Length != 1) Errors.Add("InputHandler is not unique");
        if (Object.FindObjectsByType<GameStateManager>(FindObjectsSortMode.None).Length != 1) Errors.Add("GameStateManager is not unique");
        if (Errors.Count > 0) failures++;
        string row = (Errors.Count == 0 ? "PASS " : "FAIL ") + scenes[index] + ": " + frames + " frames; " + Errors.Count + " errors";
        Results.Add(row); Results.AddRange(Errors);
        Debug.Log("MERGE_SCENE " + row);
        NextScene();
    }
    private static void Finish()
    {
        EditorApplication.update -= Tick;
        Application.logMessageReceived -= OnLog;
        if (keyboard != null) InputSystem.RemoveDevice(keyboard);
        string report = string.Join("\n", Results) + "\nFailures: " + failures;
        File.WriteAllText("Integration/Round2/play-verification.txt", report);
        File.WriteAllText("Integration/Round2/editor-environment.txt", EditorEnvironment.Count == 0
            ? "No editor environment exceptions captured.\n" : string.Join("\n", EditorEnvironment));
        Debug.Log("MERGE_VERIFICATION_COMPLETE\n" + report);
        EditorApplication.Exit(failures == 0 ? 0 : 1);
    }
}
#endif
