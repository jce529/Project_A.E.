from pathlib import Path
import json,hashlib,zipfile,subprocess
H=Path(__file__).resolve().parent;M=Path(r'D:\Projeect_A.E_Merged');O=Path(r'D:\Projeect_A.E_Merged_20261121');Z=Path(r'D:\Project_A.E.--.zip')
inv=json.loads((H/'inventory.json').read_text(encoding='utf8'));changed=[]
for p,v in inv['current'].items():
 f=M/p
 if not f.exists() or hashlib.sha256(f.read_bytes()).hexdigest()!=v['sha256']:changed.append(p)
zipchanged=[]
with zipfile.ZipFile(Z) as z:
 for p,v in inv['zip'].items():
  if hashlib.sha256(z.read('Project_A.E.--/'+p)).hexdigest()!=v['sha256']:zipchanged.append(p)
sha=hashlib.sha256()
with Z.open('rb') as f:
 for d in iter(lambda:f.read(1024*1024),b''):sha.update(d)
report={'source_project':str(M),'source_zip':str(Z),'zip_sha256':sha.hexdigest(),'project_files_checked':len(inv['current']),'zip_files_checked':len(inv['zip']),'changed_source_project_files':changed,'changed_zip_files':zipchanged,'base_commit':'34306e3f7305a4d3f9b457282291bb94a515b7a6','previous_integration_commit':'2ad8be5850fd89056bbb56c345c6b10d42b2b566','branch':'codex/merge-zip-2026-11-21','engine':'6000.6.9f1','incoming_engine':'6000.3.10f1','package_policy':'Keep verified embedded packages; incoming manifests archived, pipeline/assistant packages not required by gameplay code.'}
(O/'Integration/Round2/provenance.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf8')
for name in ('decisions.json','differences.json','inventory.json','conflicts.json'):
 import shutil
 shutil.copyfile(H/name,O/'Integration/Round2'/name)
print('Source project checked',len(inv['current']),'ZIP checked',len(inv['zip']),'changed',len(changed),len(zipchanged))
if changed or zipchanged:raise SystemExit(1)
