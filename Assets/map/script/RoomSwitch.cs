using UnityEngine;

public class RoomSwitch : MonoBehaviour, IPlayerInteractable
{
    public int mapToUnlock;

    private bool isAlreadyUsed;

    public bool CanInteract(PlayerInteraction player) =>
        player != null && !isAlreadyUsed && OpengameManager.instance != null;

    public void Interact(PlayerInteraction player)
    {
        if (!CanInteract(player)) return;

        var progression = OpengameManager.instance;
        switch (mapToUnlock)
        {
            case 2: progression.isMap2Open = true; break;
            case 3: progression.isMap3Open = true; break;
            case 4: progression.isMap4Open = true; break;
            case 99: progression.isBossMapOpen = true; break;
            default: return;
        }

        isAlreadyUsed = true;
        progression.CheckMap5Condition();
    }
}
