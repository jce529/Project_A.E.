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
