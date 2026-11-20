from pathlib import Path
import subprocess,json
H=Path(__file__).resolve().parent;M=Path(r'D:\Projeect_A.E_Merged')
def norm(d):
 try:return d.decode('utf-8-sig').replace('\r\n','\n').encode('utf8')
 except:return d.decode('cp949',errors='replace').replace('\r\n','\n').encode('utf8')
out=[];tmp=H/'preview-temp';tmp.mkdir(exist_ok=True)
for b in (H/'snapshots/zip').rglob('*.cs'):
 p=b.relative_to(H/'snapshots/zip').as_posix();a=M/p
 if not a.exists() or norm(a.read_bytes())==norm(b.read_bytes()):continue
 r=subprocess.run(['git','-c','safe.directory=*','-C',str(M),'show','34306e3f7305a4d3f9b457282291bb94a515b7a6:'+p],capture_output=True)
 if r.returncode:status='no-base';merged=norm(a.read_bytes())
 else:
  for n,d in [('current',a.read_bytes()),('base',r.stdout),('incoming',b.read_bytes())]:(tmp/n).write_bytes(norm(d))
  r=subprocess.run(['git','merge-file','-p',str(tmp/'current'),str(tmp/'base'),str(tmp/'incoming')],capture_output=True)
  status='conflict' if r.returncode else 'merged';merged=r.stdout
 f=H/'preview'/p;f.parent.mkdir(parents=True,exist_ok=True);f.write_bytes(merged)
 out.append({'path':p,'status':status})
(H/'code-preview.json').write_text(json.dumps(out,indent=2),encoding='utf8')
print(json.dumps(out,indent=2))
