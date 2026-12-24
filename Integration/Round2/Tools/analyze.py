from pathlib import Path
import zipfile,json,hashlib,re,subprocess,difflib
H=Path(__file__).resolve().parent
M=Path(r'D:\Projeect_A.E_Merged');Z=Path(r'D:\Project_A.E.--.zip')
def git(*args):return subprocess.run(['git','-c','safe.directory=*','-C',str(M),*args],capture_output=True,check=True).stdout
def sha(d):return hashlib.sha256(d).hexdigest()
def text(d):
    try:return d.decode('utf-8-sig').replace('\r\n','\n')
    except UnicodeDecodeError:return d.decode('cp949',errors='replace').replace('\r\n','\n')
with zipfile.ZipFile(Z) as z:
    incoming={n.split('/',1)[1]:z.read(n) for n in z.namelist() if '/' in n and not n.endswith('/') and n.split('/',1)[1].startswith(('Assets/','ProjectSettings/'))}
current={p.relative_to(M).as_posix():p.read_bytes() for folder in ('Assets','ProjectSettings') for p in (M/folder).rglob('*') if p.is_file()}
rows=[]
for rel in sorted(current.keys()|incoming.keys()):
    a,b=current.get(rel),incoming.get(rel)
    if a==b:continue
    row={'path':rel,'current':a is not None,'zip':b is not None,'current_sha256':sha(a) if a is not None else None,'zip_sha256':sha(b) if b is not None else None}
    if rel.endswith('.cs'):
        d=H/'diffs'/rel;d.parent.mkdir(parents=True,exist_ok=True)
        d.with_suffix('.diff').write_text(''.join(difflib.unified_diff(text(a or b'').splitlines(True),text(b or b'').splitlines(True),fromfile='current/'+rel,tofile='zip/'+rel)),encoding='utf-8',newline='\n')
        for label,data in [('current',a),('zip',b)]:
            if data is not None:
                p=H/'snapshots'/label/rel;p.parent.mkdir(parents=True,exist_ok=True);p.write_bytes(data)
    rows.append(row)
(H/'differences.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8')
inv={label:{r:{'size':len(d),'sha256':sha(d)} for r,d in files.items()} for label,files in [('current',current),('zip',incoming)]}
(H/'inventory.json').write_text(json.dumps(inv,ensure_ascii=False,indent=2),encoding='utf-8')
gm={}
for label,files in [('current',current),('zip',incoming)]:
    gm[label]={}
    for rel,d in files.items():
        if not rel.endswith('.meta'):continue
        m=re.search(rb'^guid: ([0-9a-f]{32})',d,re.M)
        if m:gm[label].setdefault(m[1].decode(),[]).append(rel[:-5])
(H/'guidmaps.json').write_text(json.dumps(gm,ensure_ascii=False,indent=2),encoding='utf-8')
print('FILES',len(current),len(incoming),'DIFFERENT',len(rows),flush=True)
for row in rows:
    if row['path'].endswith(('.cs','.unity','.prefab','.asmdef')):print(('CHANGED' if row['current'] and row['zip'] else 'ZIP-ONLY' if row['zip'] else 'CURRENT-ONLY'),row['path'],flush=True)
print('DUPLICATE GUIDS',json.dumps({l:{g:p for g,p in v.items() if len(p)>1} for l,v in gm.items()},ensure_ascii=False))
revisions=git('log','--first-parent','-15','--format=%H','origin/main').decode().splitlines()
revisions+=['34306e3f7305a4d3f9b457282291bb94a515b7a6']
scores=[]
for rev in dict.fromkeys(revisions):
    tree=git('ls-tree','-r','-z',rev,'--','Assets')
    entries={p.decode('utf-8'):meta.split()[2].decode() for e in tree.split(b'\0') if e for meta,p in [e.split(b'\t',1)]}
    matches=0;total=0
    for rel,d in incoming.items():
        if not rel.endswith('.cs') or rel not in entries:continue
        total+=1;data=text(d).encode('utf-8'); oid=hashlib.sha1(b'blob '+str(len(data)).encode()+b'\0'+data).hexdigest()
        if oid==entries[rel]:matches+=1
    scores.append({'rev':rev,'same_scripts':matches,'shared_scripts':total})
(H/'base-scores.json').write_text(json.dumps(scores,indent=2),encoding='utf-8')
print('BASE SCORES',json.dumps(scores),flush=True)
