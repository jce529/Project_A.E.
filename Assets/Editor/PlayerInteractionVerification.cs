using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using WaterMonster.Phase2;
using System.Reflection;

public static class PlayerInteractionVerification
{
    [MenuItem("Tools/Verification/Player Interaction")]
    public static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Run interaction verification in Edit mode.");
        Scene previous = SceneManager.GetActiveScene();
        if (Application.isBatchMode && string.IsNullOrEmpty(previous.path))
            previous = EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity", OpenSceneMode.Single);
        var stackField = typeof(PuddleStackManager).GetField("<Instance>k__BackingField", BindingFlags.Static | BindingFlags.NonPublic);
        var previousStack = PuddleStackManager.Instance;
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        try
        {
            stackField.SetValue(null, new GameObject("Verification puddle stack").AddComponent<PuddleStackManager>());
            var player = new GameObject("Verification player").AddComponent<PlayerInteraction>();
            player.transform.position = new Vector2(10000, 10000);
            Require(!TryNextFrame(player), "empty");
            var far = Target(player, 1.5f);
            var near = Target(player, 0.5f);
            near.gameObject.AddComponent<BoxCollider2D>();
            Physics2D.SyncTransforms();
            Require(TryNextFrame(player) && near.calls == 1 && far.calls == 0, "nearest and duplicate");
            Require(!player.TryInteract() && near.calls == 1, "same-frame dispatch is unique");
            near.eligible = false;
            Require(TryNextFrame(player) && far.calls == 1, "ineligible skipped");
            far.enabled = false;
            Require(!TryNextFrame(player), "disabled");
            far.enabled = true;
            far.transform.position = player.transform.position + Vector3.right * 3;
            Physics2D.SyncTransforms();
            Require(!TryNextFrame(player), "outside radius");
            far.gameObject.SetActive(false);
            Require(!TryNextFrame(player), "inactive");
            far.gameObject.SetActive(true);
            near.eligible = true;
            far.transform.position = near.transform.position;
            Physics2D.SyncTransforms();
            int beforeNear = near.calls, beforeFar = far.calls;
            TryNextFrame(player);
            Require(near.calls - beforeNear == (near.GetHashCode() < far.GetHashCode() ? 1 : 0)
                && far.calls - beforeFar == (far.GetHashCode() < near.GetHashCode() ? 1 : 0), "tie");
            player.enabled = false;
            Require(!TryNextFrame(player), "disabled player");
            player.enabled = true;
            beforeNear = near.calls; beforeFar = far.calls;
            TryNextFrame(player);
            Require(near.calls + far.calls == beforeNear + beforeFar + 1, "reenable single dispatch");
            player.RefreshTargetAndPrompt();
            Require(player.CurrentTarget != null, "prompt selects nearest");
            near.gameObject.SetActive(false);
            far.gameObject.SetActive(false);
            player.RefreshTargetAndPrompt();
            Require(player.CurrentTarget == null, "prompt clears missing target");
            VerifyPuddles(player);
            using (var action = new InputAction("Interact", binding: "<Keyboard>/f"))
            {
                string original = PlayerInteractionPrompt.GetBindingText(action);
                Require(!string.IsNullOrEmpty(original), "binding label");
                action.ApplyBindingOverride(0, "<Keyboard>/e");
                Require(PlayerInteractionPrompt.GetBindingText(action) != original, "rebound label");
            }
            Debug.Log("PlayerInteractionVerification PASSED");
        }
        finally
        {
            stackField.SetValue(null, previousStack);
            SceneManager.SetActiveScene(previous);
            EditorSceneManager.CloseScene(scene, true);
        }
    }

    // Each legacy assertion represents a separate input frame. The integrated
    // dispatcher additionally rejects repeated calls within one real frame.
    private static bool TryNextFrame(PlayerInteraction player)
    {
        typeof(PlayerInteraction).GetField("_lastInteractionFrame", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(player, -1);
        return player.TryInteract();
    }
    private static void VerifyPuddles(PlayerInteraction player)
    {
        // These objects belong only to the temporary scene; no save or scene transition actions run.
        var absorb = player.gameObject.AddComponent<PlayerAbsorb>();
        var water = player.gameObject.AddComponent<WaterController>();
        water.bottles.Add(new[] { 0, 0 });
        typeof(PlayerAbsorb).GetField("_waterController", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(absorb, water);
        var world = Target(player, 1f);
        var puddle = new GameObject("Verification puddle").AddComponent<WaterPuddle>();
        puddle.transform.position = player.transform.position + Vector3.right * 0.5f;
        puddle.gameObject.AddComponent<CircleCollider2D>().isTrigger = true;
        Physics2D.SyncTransforms();
        Require(TryNextFrame(player) && !puddle.isDestructible && world.calls == 0, "puddle wins one action");
        Require(water.bottles[0][0] == 1, "water recovery");
        Require(PuddleStackManager.Instance.IndestructibleCount == 1, "stack registration");
        Require(TryNextFrame(player) && world.calls == 1, "absorbed puddle skipped");
        puddle.OnReturnToPool();
        Require(puddle.isDestructible && !puddle.gameObject.activeSelf, "pool return reset");
        Require(PuddleStackManager.Instance.IndestructibleCount == 0, "pool unregister");
        puddle.gameObject.SetActive(true);
        typeof(PlayerAbsorb).GetField("_inputType", BindingFlags.NonPublic | BindingFlags.Instance)
            .SetValue(absorb, PlayerAbsorb.InputType.BasicAttack);
        Physics2D.SyncTransforms();
        Require(TryNextFrame(player) && world.calls == 2 && puddle.isDestructible, "other input does not compete");
        typeof(PlayerInteraction).GetField("_lastInteractionFrame", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(player, -1);
        typeof(PlayerAbsorb).GetMethod("TryAbsorb", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(absorb, null);
        Require(!puddle.isDestructible, "other input absorption");
        var closedPortal = new GameObject("Portal without a destination").AddComponent<SignpostPortal>();
        closedPortal.transform.position = player.transform.position;
        closedPortal.gameObject.AddComponent<BoxCollider2D>();
        Physics2D.SyncTransforms();
        Require(TryNextFrame(player) && world.calls == 3, "portal without a destination is skipped");
    }

    private static PlayerInteractionVerificationTarget Target(PlayerInteraction player, float distance)
    {
        var target = new GameObject("Verification target").AddComponent<PlayerInteractionVerificationTarget>();
        target.transform.position = player.transform.position + Vector3.right * distance;
        target.gameObject.AddComponent<CircleCollider2D>().isTrigger = true;
        return target;
    }

    private static void Require(bool condition, string scenario)
    {
        if (!condition) throw new InvalidOperationException("Interaction verification failed: " + scenario);
    }
}

public class PlayerInteractionVerificationTarget : MonoBehaviour, IPlayerInteractable
{
    public bool eligible = true;
    public int calls;
    public bool CanInteract(PlayerInteraction player) => eligible;
    public void Interact(PlayerInteraction player) => calls++;
}
