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
