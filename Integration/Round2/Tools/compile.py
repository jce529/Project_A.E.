from pathlib import Path
import subprocess
HERE=Path(__file__).resolve().parent
A=Path(r'D:\Projeect_A.E_Merged')
UNITY=Path(r'C:\Program Files\Unity\Hub\Editor\6000.6.9f1\Editor\Data')
DOTNET=UNITY/'NetCoreRuntime/dotnet.exe'
CSC=UNITY/'DotNetSdk/sdk/8.0.318/Roslyn/bincore/csc.dll'
RSP=next((A/'Library/Bee/artifacts').glob('*/Assembly-CSharp.rsp')).parent
def compile(name,editor=False):
    options=['-target:library','-nologo','-langversion:9.0','-utf8output','-out:"'+str(HERE/(name+'.dll'))+'"']
    missing=[]
    for line in (RSP/(name+'.rsp')).read_text(encoding='utf-8-sig').splitlines():
        if line.startswith(('-define:','-unsafe','-nostdlib','-nullable:','-nowarn:')):options.append(line)
        if not line.startswith(('-r:','-reference:')):continue
        raw=line.split(':',1)[1].strip('"').replace('6000.3.10f1','6000.6.9f1')
        p=Path(raw)
        if not p.is_absolute():p=A/p
        if editor and p.name in ('Assembly-CSharp.dll','Assembly-CSharp.ref.dll'):p=HERE/'Assembly-CSharp.dll'
        if not p.exists() and p.name in ('UnityEditor.InAppPurchasingModule.dll','UnityEditor.LevelPlayModule.dll','UnityEngine.ShaderRuntimeModule.dll','UnityEngine.SharedInternalsModule.dll','UnityEngine.VRModule.dll'):continue
        if not p.exists():missing.append(str(p))
        else:options.append('-r:"'+str(p)+'"')
    newton=next(Path(r'D:\Projeect_A.E\Projeect_A.E\Library\PackageCache').glob('com.unity.nuget.newtonsoft-json@*/Runtime/Newtonsoft.Json.dll'))
    options.append('-r:"'+str(newton)+'"')
    sources=[p for p in (Path(r'D:\Projeect_A.E_Merged_20261121')/'Assets').rglob('*.cs') if ('Editor' in p.relative_to(Path(r'D:\Projeect_A.E_Merged_20261121')).parts)==editor]
    options.extend('"'+str(p)+'"' for p in sources)
    if missing:print('MISSING',missing);return 2
    rsp=HERE/(name+'.rsp');rsp.write_text('\n'.join(options),encoding='utf-8-sig')
    cp=subprocess.run([str(DOTNET),str(CSC),'-preferreduilang:en-US','@'+str(rsp)],capture_output=True)
    output=cp.stdout.decode('utf-8',errors='replace')+cp.stderr.decode('utf-8',errors='replace')
    (HERE/(name+'.compile.log')).write_text(output,encoding='utf-8')
    print(name,len(sources),'sources, exit',cp.returncode)
    print('\n'.join(l for l in output.splitlines() if 'error ' in l)[:12000])
    return cp.returncode
status=compile('Assembly-CSharp')
if status==0:status=compile('Assembly-CSharp-Editor',True)
raise SystemExit(status)
