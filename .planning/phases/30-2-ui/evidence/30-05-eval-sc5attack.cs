// 30-05 SC5-attack: same real-attack procedure as 30-05-eval-sc2b.cs, target = A21_TreeMonster/TempMob (no direct damage call).
// mode=face: place player beside target at attackDistance and raise OnMoveEvent toward it.
// mode=release: raise OnMoveEvent(0,0). mode=attack: raise OnBasicAttackEvent, return target health.
var bf = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
UnityEngine.GameObject target = TARGET_EXPR;
var player = UnityEngine.GameObject.FindGameObjectWithTag("Player");
var atk = player.GetComponent<PlayerAttack>();
System.Func<string, System.Delegate> ev = n => (System.Delegate)typeof(InputHandler).GetField(n, bf).GetValue(InputHandler.Instance);
string mode = "MODE";
if (target == null) return "target=destroyed";
var hp = target.GetComponent<HP>();
if (mode == "face") {
  float side = -1f;
  var rb = player.GetComponent<UnityEngine.Rigidbody2D>();
  var pos = new UnityEngine.Vector2(target.transform.position.x + side * atk.attackDistance, target.transform.position.y);
  rb.position = pos; rb.linearVelocity = UnityEngine.Vector2.zero; player.transform.position = pos;
  var d = ev("OnMoveEvent"); if (d != null) d.DynamicInvoke(new UnityEngine.Vector2(-side, 0f));
  return "faced health=" + hp.Health + " dist=" + atk.attackDistance + " cd=" + atk.attackCooldown + "/" + atk.combo3Cooldown;
}
if (mode == "release") { var d = ev("OnMoveEvent"); if (d != null) d.DynamicInvoke(UnityEngine.Vector2.zero); return "released flipX=" + player.GetComponent<UnityEngine.SpriteRenderer>().flipX; }
if (mode == "check") return "health=" + hp.Health;
var a = ev("OnBasicAttackEvent"); a.DynamicInvoke();
return "pressed health=" + hp.Health;
