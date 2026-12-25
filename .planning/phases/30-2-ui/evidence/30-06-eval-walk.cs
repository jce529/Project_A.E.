// 30-06 이동 확인 드라이버. SX,SY=시작 위치, TX=목표 x, WANT=CurrentTarget 이름, PRESS=도착 시 상호작용, LIMIT=초. 시작 배치 뒤에는 순간이동 없이 OnMoveEvent/OnJumpEvent/OnInteractEvent 만 쓴다.
// 사다리 확인은 같은 드라이버에서 이동 입력만 (0,1), 점프 없음.
var bf=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic; var pl=UnityEngine.GameObject.FindGameObjectWithTag("Player"); var rb=pl.GetComponent<UnityEngine.Rigidbody2D>(); var pi=pl.GetComponent<PlayerInteraction>();
System.Action<string,object[]> ev=(n,a)=>{var d=(System.Delegate)typeof(InputHandler).GetField(n,bf).GetValue(InputHandler.Instance); if(d!=null)d.DynamicInvoke(a);};
var sp=new UnityEngine.Vector2(SX,SY); rb.position=sp; rb.linearVelocity=UnityEngine.Vector2.zero; pl.transform.position=sp; float t0=UnityEngine.Time.time, lastX=SX, lastT=t0, tx=TX; int jumps=0; string trace=""; float nextLog=t0; 
UnityEditor.SessionState.SetString("walk","running");
UnityEditor.EditorApplication.CallbackFunction cb=null; cb=()=>{ try{ if(!UnityEngine.Application.isPlaying||pl==null){ UnityEditor.EditorApplication.update-=cb; UnityEditor.SessionState.SetString("walk","ENDED scene="+UnityEngine.SceneManagement.SceneManager.GetActiveScene().name+" jumps="+jumps+" "+trace); return;}
 float n=UnityEngine.Time.time; float x=pl.transform.position.x; var tgt=pi.CurrentTarget as UnityEngine.MonoBehaviour; string tn=tgt?tgt.name:"-";
 if(n>=nextLog){ trace+="("+x.ToString("F1")+","+pl.transform.position.y.ToString("F1")+")"; nextLog=n+1.5f; }
 bool hit=tn=="WANT"; if(hit||n-t0>LIMIT){ ev("OnMoveEvent",new object[]{UnityEngine.Vector2.zero}); UnityEditor.EditorApplication.update-=cb; UnityEditor.SessionState.SetString("walk","DONE hit="+hit+" time="+(n-t0).ToString("F2")+" pos="+pl.transform.position.ToString("F2")+" target="+tn+" jumps="+jumps+" "+trace); if(hit&&PRESS) ev("OnInteractEvent",new object[0]); return; }
 if(UnityEngine.Mathf.Abs(x-lastX)>0.05f){lastX=x;lastT=n;} else if(n-lastT>0.5f){ ev("OnJumpEvent",new object[0]); jumps++; lastT=n; }
 ev("OnMoveEvent",new object[]{new UnityEngine.Vector2(UnityEngine.Mathf.Sign(tx-x),0)}); }catch(System.Exception e){ UnityEditor.EditorApplication.update-=cb; UnityEditor.SessionState.SetString("walk","EXC "+e.Message+" "+trace);} };
UnityEditor.EditorApplication.update+=cb; return "started";
