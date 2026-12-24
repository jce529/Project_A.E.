from pathlib import Path
import re,json,collections,hashlib
H=Path(__file__).resolve().parent;O=Path(r'D:\Projeect_A.E_Merged_20261121')
guidmap=collections.defaultdict(list)
for folder in ('Assets','Packages'):
 for p in (O/folder).rglob('*.meta'):
  m=re.search(rb'^guid: ([0-9a-f]{32})',p.read_bytes(),re.M)
  if m:guidmap[m[1].decode()].append(p.relative_to(O).as_posix()[:-5])
duplicates={g:p for g,p in guidmap.items() if len(p)>1}
missing=collections.defaultdict(list);missing_scripts=[];bad_ids=[];markers=[]
for p in (O/'Assets').rglob('*'):
 if not p.is_file() or p.suffix not in ('.unity','.prefab','.asset','.controller','.anim','.overrideController','.inputactions','.cs','.mat'):continue
 d=p.read_bytes();rel=p.relative_to(O).as_posix()
 if not (d.startswith((b'%YAML',b'\xef\xbb\xbf%YAML')) or p.suffix in ('.inputactions','.cs')):continue
 if re.search(rb'^(<<<<<<<|=======|>>>>>>>)',d,re.M):markers.append(rel)
 for g in set(re.findall(rb'guid: ([0-9a-f]{32})',d)):
  g=g.decode()
  if g not in guidmap and not g.startswith('0000000000000000'):missing[g].append(rel)
 if p.suffix in ('.unity','.prefab'):
  ids=re.findall(rb'^--- !u!\d+ &(-?\d+)',d,re.M)
  if len(ids)!=len(set(ids)):bad_ids.append(rel)
  for block in re.split(rb'(?=^--- !u!)',d,flags=re.M):
   if block.startswith(b'--- !u!114 ') and re.search(rb'm_Script: \{fileID: 0\}',block):
    missing_scripts.append({'path':rel,'head':block[:500].decode('utf8',errors='replace')})
report={'duplicate_guids':duplicates,'unresolved_guids':dict(missing),'zero_script_references':missing_scripts,'duplicate_object_ids':bad_ids,'conflict_markers':markers}
(O/'Integration/Round2/static-audit.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf8')
print('duplicates',len(duplicates),'unresolved GUIDs',len(missing),'zero scripts',len(missing_scripts),'duplicate object IDs',len(bad_ids),'markers',len(markers))
for k in ('duplicate_guids','unresolved_guids','zero_script_references','duplicate_object_ids','conflict_markers'):print(k,json.dumps(report[k],ensure_ascii=False)[:5000])
