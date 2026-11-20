from pathlib import Path
import subprocess, zipfile, json, hashlib, re
H=Path(__file__).resolve().parent
M=Path(r'D:\Projeect_A.E_Merged'); O=Path(r'D:\Projeect_A.E_Merged_20261121')
BASE='34306e3f7305a4d3f9b457282291bb94a515b7a6'
def git(*a):return subprocess.run(['git','-c','safe.directory=*','-C',str(M),*a],capture_output=True,check=True).stdout
def norm(d):
 try:return d.decode('utf-8-sig').replace('\r\n','\n').encode('utf8')
 except UnicodeDecodeError:return d.decode('cp949',errors='replace').replace('\r\n','\n').encode('utf8')
if not O.exists():
 git('worktree','add','--no-checkout','-b','codex/merge-zip-2026-11-21',str(O),'HEAD')
 c=subprocess.run(['robocopy',str(M),str(O),'/E','/MT:32','/R:1','/W:1','/NFL','/NDL','/NJH','/NJS','/NP','/XJ','/XD','.git','Temp','Logs','UserSettings'],capture_output=True)
 if c.returncode>=8:raise RuntimeError(c.stdout.decode(errors='replace'))
 subprocess.run(['git','-c','safe.directory=*','-C',str(O),'read-tree','HEAD'],check=True)
 print('COPIED',flush=True)
phase=O/'.planning/phases/30-zip-integration';phase.mkdir(parents=True,exist_ok=True)
(phase/'30-PLAN.md').write_text('''# Phase 30: ZIP + existing integration

1. Preserve both source projects; create isolated branch and output. Verify source hashes.
2. Merge Assets by GUID and common Git ancestor; retain integrated player, dialogue, atomic saves and compatibility. Add incoming inventory, audio, stage progress, boss mechanics. Resolve text and serialized conflicts explicitly.
3. Retain compatible Unity 6000.6 embedded packages. Archive incoming planning and source manifests for provenance.
4. Compile all runtime/editor scripts. Verify missing scripts/GUIDs, build scenes, save migration, inventory, input gates, audio pool, progress flags, bosses, and scene smoke in Unity.
5. Record exact scope, controls, validation and remaining manual checks; commit isolated branch.
''',encoding='utf8')
with zipfile.ZipFile(r'D:\Project_A.E.--.zip') as z:
 inc={n.split('/',1)[1]:z.read(n) for n in z.namelist() if '/' in n and not n.endswith('/')}
 arc=O/'Integration/Round2/Incoming';arc.mkdir(parents=True,exist_ok=True)
 for p,d in inc.items():
  if p.startswith(('.planning/','Packages/')) or p in ('AGENTS.md',):
   f=arc/p;f.parent.mkdir(parents=True,exist_ok=True);f.write_bytes(d)
entries={p.decode():meta.split()[2].decode() for e in git('ls-tree','-r','-z',BASE,'--','Assets','ProjectSettings').split(b'\0') if e for meta,p in [e.split(b'\t',1)]}
proc=subprocess.Popen(['git','-c','safe.directory=*','-C',str(M),'cat-file','--batch'],stdin=subprocess.PIPE,stdout=subprocess.PIPE)
base={}
for p,oid in entries.items():
 proc.stdin.write((oid+'\n').encode());proc.stdin.flush();head=proc.stdout.readline().split();size=int(head[2]);base[p]=proc.stdout.read(size);proc.stdout.read(1)
proc.stdin.close();proc.wait()
gm=json.loads((H/'guidmaps.json').read_text(encoding='utf8'))
moves={v[0]:gm['zip'][k][0] for k,v in gm['current'].items() if k in gm['zip'] and v!=gm['zip'][k]}
for old,new in moves.items():
 for suffix in ('','.meta'):
  a=O/(old+suffix);b=O/(new+suffix)
  if a.is_file() and not b.exists():b.parent.mkdir(parents=True,exist_ok=True);a.rename(b)
decisions=[];conflicts=[]
text_ext={'.cs','.unity','.prefab','.asset','.controller','.overrideController','.anim','.meta','.json','.inputactions','.mat','.physicsMaterial2D','.shader','.cginc','.hlsl','.shadergraph','.txt','.md','.scenetemplate','.mixer'}
for p,b in inc.items():
 if not p.startswith(('Assets/','ProjectSettings/')):continue
 f=O/p;a=f.read_bytes() if f.is_file() else None
 old=next((k for k,v in moves.items() if v==p),p);c=base.get(old)
 if a==b:continue
 textual=f.suffix in text_ext
 na=norm(a) if a is not None and textual else a;nb=norm(b) if textual else b;nc=norm(c) if c is not None and textual else c
 if na==nb:continue
 if a is None:result=b;decision='incoming-added'
 elif nc==nb:continue
 elif na==nc:result=b;decision='incoming-updated'
 elif c is not None and textual:
  tmp=H/'merge-temp';tmp.mkdir(exist_ok=True)
  for name,data in [('current',na),('base',nc),('incoming',nb)]: (tmp/name).write_bytes(data)
  r=subprocess.run(['git','merge-file','-p',str(tmp/'current'),str(tmp/'base'),str(tmp/'incoming')],capture_output=True)
  if r.returncode==0:result=r.stdout;decision='three-way'
  else:
   conflict=H/'conflicts'/p;conflict.parent.mkdir(parents=True,exist_ok=True);conflict.write_bytes(r.stdout)
   conflicts.append(p);continue
 else:
  conflicts.append(p);continue
 f.parent.mkdir(parents=True,exist_ok=True);f.write_bytes(result);decisions.append({'path':p,'decision':decision})
(H/'conflicts.json').write_text(json.dumps(conflicts,ensure_ascii=False,indent=2),encoding='utf8')
(H/'decisions.json').write_text(json.dumps(decisions,ensure_ascii=False,indent=2),encoding='utf8')
print('MERGED',len(decisions),'CONFLICTS',len(conflicts),flush=True)
for p in conflicts:print(p,flush=True)
