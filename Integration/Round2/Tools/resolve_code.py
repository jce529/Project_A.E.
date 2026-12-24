from pathlib import Path
import re,json
H=Path(__file__).resolve().parent
def read(label,p):
 d=(H/label/p).read_bytes()
 try:return d.decode('utf-8-sig').replace('\r\n','\n')
 except:return d.decode('cp949',errors='replace').replace('\r\n','\n')
def write(p,s):
 f=H/'resolved'/p;f.parent.mkdir(parents=True,exist_ok=True);f.write_text(s,encoding='utf8',newline='\n')
def conflicts(s,which):
 return re.sub(r'^<<<<<<<[^\n]*\n(.*?)^=======\n(.*?)^>>>>>>>[^\n]*\n',lambda m:m[which],s,flags=re.M|re.S)
for r in json.loads((H/'code-preview.json').read_text()):
 p=r['path'];s=read('preview',p)
 if r['status']=='conflict':
  if p.endswith('AudioManager.cs'):s=read('snapshots/zip',p)
  elif p.endswith('EnvironmentManager.cs'):
   s=conflicts(s,2)
   s=s.replace('        AudioManager.Instance?.RegisterBgmSource(bgmSource);\n','').replace('    private void OnDestroy() => AudioManager.Instance?.UnregisterBgmSource(bgmSource);\n','')
  elif p.endswith('InputHandler.cs'):
   s=read('snapshots/current',p)
   s=s.replace('    public event Action OnSkillQEvent;','    public event Action OnSkillQEvent;\n    public event Action OnInventoryEvent;')
   s=s.replace('    private InputAction skillQAction;','    private InputAction skillQAction;\n    private InputAction inventoryAction;')
   s=s.replace('        LoadBindingOverrides();','        inventoryAction = playerMap.FindAction("Inventory", false);\n\n        LoadBindingOverrides();',1)
   for op in ('+=','-='):
    line=f'        if (skillQAction != null) skillQAction.performed {op} HandleSkillQPerformed;'
    s=s.replace(line,line+f'\n        if (inventoryAction != null) inventoryAction.performed {op} HandleInventoryPerformed;')
   s=s.replace('    public void SaveBindingOverrides()', '    private void HandleInventoryPerformed(InputAction.CallbackContext context) => OnInventoryEvent?.Invoke();\n\n    public void SaveBindingOverrides()')
  elif p.endswith('WaterPuddle.cs'):
   s=read('snapshots/current',p)
   s=s.replace('        public bool isDestructible = true;','        public bool isDestructible = true;\n        public float SpawnTime { get; private set; }\n        public float Age => Time.time - SpawnTime;\n        [SerializeField] private bool _removableByPlayerAttack = true;\n        private void OnEnable() => SpawnTime = Time.time;')
   s=s.replace('        private void OnTriggerEnter2D(Collider2D other)\n        {','''        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_removableByPlayerAttack && isDestructible && other.GetComponentInParent<PlayerAttackDamager>() != null)
            {
                if (PuddlePool.Instance != null) PuddlePool.Instance.Return(this);
                else OnReturnToPool();
                return;
            }''')
  elif p.endswith('PuddleExplosionController.cs'):
   s=re.sub(r'^<<<<<<<[^\n]*\n(.*?)^=======\n(.*?)^>>>>>>>[^\n]*\n',lambda m:m[1]+m[2],s,flags=re.M|re.S)
  else:s=conflicts(s,1)
 if p.endswith('PuddlePool.cs'):
  s=s.replace('            if (puddlePrefab == null) { Debug.LogError', '            if (puddlePrefab == null) puddlePrefab = Resources.Load<GameObject>("WaterPuddle");\n            if (puddlePrefab == null) { Debug.LogError')
 if p.endswith('PlayerController.cs'):
  s=s.replace('[RequireComponent(typeof(PlayerInteraction))]','[RequireComponent(typeof(PlayerInteraction), typeof(Inventory))]')
 if p.endswith('AudioManager.cs'):
  s=s.replace('    private void Awake()', '''    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => Instance = null;
    private void OnDestroy() { if (Instance == this) Instance = null; }
    private void Start() => LoadVolumes();

    private void Awake()''',1)
 write(p,s)
print('Resolved code',len(list((H/'resolved').rglob('*.cs'))))
