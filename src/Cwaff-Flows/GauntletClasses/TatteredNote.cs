namespace CwaffingTheGungy;

public class TatteredNote : CwaffPassive
{
  public static string ItemName         = "Tattered Note";
  public static string ShortDescription = "...";
  public static string LongDescription  = "The note reads:\n\n\"Abandon a bested titan's Token. Destroy it whence it is offered once more. Conquer the grand trials, and great riches will be yours.\"";
  public static string Lore             = "";

  public static void Init()
  {
    PassiveItem item = Lazy.SetupPassive<TatteredNote>(ItemName, ShortDescription, LongDescription, Lore, hideFromAmmonomicon: true);
    item.quality = ItemQuality.COMMON;
    item.UsesCustomCost = true;
    item.CustomCost = 1;
  }
}

/// <summary>Handle dynamically placing the Tattered Note onto the shop table</summary>
[HarmonyPatch]
internal static class ShopSubsidiaryZoneHandleSetupPatch
{
    private const float _TATTERED_NOTE_SPAWN_CHANCE = 0.01f;

    private static bool _TriedToFillSlot = false;

    private static void ClearEmptySlotData() => _TriedToFillSlot = false;

    [HarmonyPatch(typeof(ShopSubsidiaryZone), nameof(ShopSubsidiaryZone.HandleSetup), typeof(BaseShopController), typeof(RoomHandler), typeof(List<GameObject>), typeof(List<ShopItemController>))]
    [HarmonyILManipulator]
    private static void ShopSubsidiaryZoneHandleSetupPatchIL(ILContext il)
    {
        ILCursor cursor = new ILCursor(il);
        cursor.CallPrivate(typeof(ShopSubsidiaryZoneHandleSetupPatch), nameof(ClearEmptySlotData)); // reset _TriedToFillSlot
        if (!cursor.TryGotoNext(MoveType.After,
          instr => instr.MatchLdloc(4),
          instr => instr.MatchAdd()
          ))
            return;

        cursor.Emit(OpCodes.Ldarg_0); // ShopSubsidiaryZone this
        cursor.Emit(OpCodes.Ldarg_3); // List<GameObject> shopItemObjects
        cursor.CallPrivate(typeof(ShopSubsidiaryZoneHandleSetupPatch), nameof(FillInEmptySlotWithTatteredNote));
    }

    private static int FillInEmptySlotWithTatteredNote(int slot, ShopSubsidiaryZone zone, List<GameObject> shopItemObjects)
    {
      if (_TriedToFillSlot || !zone.IsShopRoundTable || shopItemObjects[slot] != null)
        return slot;
      _TriedToFillSlot = true;
    #if !DEBUG
      if (CustomTrackedStats.CLEARED_GAUNTLET.Get() > 0)
        return slot; // don't spawn if we've already cleared the gauntlet
      if (UnityEngine.Random.value > _TATTERED_NOTE_SPAWN_CHANCE)
        return slot;
    #endif
      // Lazy.DebugConsoleLog($"filling slot {slot}");
      shopItemObjects[slot] = Lazy.Pickup<TatteredNote>().gameObject;
      return slot;
    }
}
