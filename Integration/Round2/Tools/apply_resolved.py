from pathlib import Path
import zipfile,shutil,uuid,re,json
H=Path(__file__).resolve().parent;M=Path(r'D:\Projeect_A.E_Merged');O=Path(r'D:\Projeect_A.E_Merged_20261121')
for p in (H/'resolved').rglob('*.cs'):
 f=O/p.relative_to(H/'resolved');f.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,f)
# Tutorial scenes have independently rebuilt hierarchies. Keep each as an intact scene.
variant=O/'Assets/Scenes/IntegrationVariants/Tutorial Map - Previous Integration.unity'
shutil.copyfile(M/'Assets/Scenes/Tutorial Map.unity',variant)
guid=uuid.uuid5(uuid.NAMESPACE_URL,'projectae:round2:previous-tutorial').hex
variant.with_name(variant.name+'.meta').write_text('fileFormatVersion: 2\nguid: '+guid+'\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n',encoding='utf8')
with zipfile.ZipFile(r'D:\Project_A.E.--.zip') as z:
 (O/'Assets/Scenes/Tutorial Map.unity').write_bytes(z.read('Project_A.E.--/Assets/Scenes/Tutorial Map.unity'))
 (O/'Integration/Round2/Incoming/Assets').mkdir(parents=True,exist_ok=True)
 (O/'Integration/Round2/Incoming/Assets/SaveSystem-Check.md').write_bytes(z.read('Project_A.E.--/Assets/SaveSystem/Check.md'))
settings=O/'ProjectSettings/EditorBuildSettings.asset';s=settings.read_text(encoding='utf-8-sig')
for p in [variant]+list((O/'Assets/Scenes').glob('MapProgress_*.unity')):
 rel=p.relative_to(O).as_posix()
 if rel in s:continue
 g=re.search(r'^guid: (\w+)',p.with_name(p.name+'.meta').read_text(),re.M)[1]
 pos=s.index('  m_configObjects:')
 s=s[:pos]+f'  - enabled: {1 if p==variant else 0}\n    path: {rel}\n    guid: {g}\n'+s[pos:]
settings.write_text(s,encoding='utf8',newline='\n')
# Existing serialized player objects do not gain RequireComponent automatically.
p=O/'Assets/Player/Script/PlayerController.cs';s=p.read_text(encoding='utf8')
s=s.replace('        if (GetComponent<PlayerInteraction>() == null) gameObject.AddComponent<PlayerInteraction>();','        if (GetComponent<PlayerInteraction>() == null) gameObject.AddComponent<PlayerInteraction>();\n        if (GetComponent<Inventory>() == null) gameObject.AddComponent<Inventory>();')
p.write_text(s,encoding='utf8')
# Central BGM must adopt the entering scene's clip and stop the old scene-local source.
p=O/'Assets/Script/AudioManager.cs';s=p.read_text(encoding='utf8')
s=s.replace('    public void SetEnvironmentState(EnvironmentState state)', '''    public void AdoptSceneBgm(AudioSource source)
    {
        if (source == null || source == bgmSource) return;
        var clip = source.clip;
        source.Stop();
        source.playOnAwake = false;
        if (clip == null || bgmSource == null) return;
        if (bgmSource.clip != clip) bgmSource.clip = clip;
        if (!bgmSource.isPlaying) bgmSource.Play();
    }

    public void SetEnvironmentState(EnvironmentState state)''')
p.write_text(s,encoding='utf8')
p=O/'Assets/Script/EnvironmentManager.cs';s=p.read_text(encoding='utf8')
s=s.replace('    public WaterController waterController;','    public WaterController waterController;\n    [SerializeField] private AudioSource bgmSource;')
s=s.replace('    private void Start()\n    {','    private void Start()\n    {\n        AudioManager.Instance?.AdoptSceneBgm(bgmSource != null ? bgmSource : GetComponent<AudioSource>());')
p.write_text(s,encoding='utf8')
# Reconnect only missing scripts whose exact serialized managed type is known.
restored=[]
for p in list((O/'Assets').rglob('*.unity'))+list((O/'Assets').rglob('*.prefab')):
 s=p.read_text(encoding='utf-8-sig');new=re.sub(r'(  m_Script: )\{fileID: 0\}(\n  m_Name:[^\n]*\n  m_EditorClassIdentifier: Assembly-CSharp::UIPanelProperties)',r'\1{fileID: 11500000, guid: b5e17df526692ac4291a71a3c48e2f1e, type: 3}\2',s)
 if new!=s:p.write_text(new,encoding='utf8');restored.append(p.relative_to(O).as_posix())
(O/'Integration/Round2/restored-panel-scripts.json').write_text(json.dumps(restored,ensure_ascii=False,indent=2),encoding='utf8')
print('Applied code, scene variants, input, BGM adoption and known panel scripts:',len(restored))
