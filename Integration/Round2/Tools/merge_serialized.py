from pathlib import Path
import re,subprocess,json,zipfile
H=Path(__file__).resolve().parent;M=Path(r'D:\Projeect_A.E_Merged');O=Path(r'D:\Projeect_A.E_Merged_20261121')
BASE='34306e3f7305a4d3f9b457282291bb94a515b7a6'
def text(d):return d.decode('utf-8-sig').replace('\r\n','\n')
def docs(s):
 matches=list(re.finditer(r'^--- !u!(\d+) &(-?\d+)[^\n]*\n',s,re.M))
 return {m[2]:s[m.start():matches[i+1].start() if i+1<len(matches) else len(s)] for i,m in enumerate(matches)}
def resolve(s):
 def pick(m):
  a,b=m[1],m[2]
  if all(not l.strip() or re.match(r'\s*- (component:|\{fileID:)',l) for l in (a+b).splitlines()):return a+''.join(l+'\n' for l in b.splitlines() if l not in a.splitlines())
  return a
 return re.sub(r'^<<<<<<<[^\n]*\n(.*?)^=======\n(.*?)^>>>>>>>[^\n]*\n',pick,s,flags=re.M|re.S)
with zipfile.ZipFile(r'D:\Project_A.E.--.zip') as z:inc={n.split('/',1)[1]:z.read(n) for n in z.namelist() if '/' in n and not n.endswith('/')}
report=[]
for p in ['Assets/Player.prefab','Assets/Scenes/1 stage.unity','Assets/Scenes/2 stage/2 stage.unity','Assets/Scenes/Tutorial Map.unity']:
 a=text((M/p).read_bytes());b=text(inc[p]);c=text(subprocess.run(['git','-c','safe.directory=*','-C',str(M),'show',BASE+':'+p],capture_output=True,check=True).stdout)
 aa,bb,cc=docs(a),docs(b),docs(c)
 def key(s):
  g=re.search(r'^  m_GameObject: \{fileID: (-?\d+)\}',s,re.M);script=re.search(r'^  m_Script: .*guid: (\w+)',s,re.M)
  return (g[1],script[1]) if g and script else None
 keys={key(v):k for k,v in aa.items() if key(v) and k not in cc}
 renames={k:keys[key(v)] for k,v in bb.items() if k not in cc and key(v) in keys and k!=keys[key(v)]}
 for old,new in renames.items():b=re.sub(r'(fileID: )'+re.escape(old)+r'(?=[},\s])',r'\g<1>'+new,b)
 bb=docs(b)
 for old,new in renames.items():bb.pop(old,None)
 result={};counts={}
 tmp=H/'serialized-temp';tmp.mkdir(exist_ok=True)
 for oid in dict.fromkeys([*aa,*bb]):
  av,bv,cv=aa.get(oid),bb.get(oid),cc.get(oid)
  if bv is None:rv=av;why='retain-current'
  elif av is None:rv=bv;why='incoming-object'
  elif av==bv or bv==cv:rv=av;why='current'
  elif av==cv:rv=bv;why='incoming'
  elif bv.startswith('--- !u!1839735485 ') or '\nTilemap:\n' in bv:rv=bv;why='incoming-tilemap'
  elif cv:
   for n,s in [('a',av),('b',bv),('c',cv)]:(tmp/n).write_text(s,encoding='utf8')
   r=subprocess.run(['git','merge-file','-p',str(tmp/'a'),str(tmp/'c'),str(tmp/'b')],capture_output=True)
   rv=resolve(r.stdout.decode('utf8').replace('\r\n','\n'));why='object-three-way' if not r.returncode else 'object-resolved'
  else:rv=av;why='current-added-object'
  result[oid]=rv;counts[why]=counts.get(why,0)+1
 s='%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n'+''.join(result.values())
 (O/p).write_text(s,encoding='utf8',newline='\n')
 report.append({'path':p,'objects_current':len(aa),'objects_incoming':len(bb),'result':len(result),'deduplicated_components':renames,'decisions':counts})
jsonpath=O/'Integration/Round2/serialized-merge.json';jsonpath.write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf8')
# Merge input maps and bindings by stable action/binding ID instead of conflicting array offsets.
p='Assets/InputSystem_Actions.inputactions';a=json.loads(text((M/p).read_bytes()));b=json.loads(text(inc[p]))
for bm in b['maps']:
 am=next((x for x in a['maps'] if x['name']==bm['name']),None)
 if am is None:a['maps'].append(bm);continue
 for kind in ('actions','bindings'):
  ids={x['id'] for x in am[kind]}
  am[kind].extend(x for x in bm[kind] if x['id'] not in ids)
(O/p).write_text(json.dumps(a,ensure_ascii=False,indent=4)+'\n',encoding='utf8')
print(json.dumps(report,ensure_ascii=False,indent=2))
