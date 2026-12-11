namespace CwaffingTheGungy;

public class GauntletGrandEntranceController : MonoBehaviour
{
  private const float _ARCH_OFFSET = 18.0f - 0.5f; // 18 tiles above bottom, 0.5 tiles for the stairs to join up

  internal static Vector2 _RoomWarpPoint;
  internal static List<Material> _ShaderMats;

  private bool _entered = false;

  internal static void UpdateShaders(float count, float spacing, float width, float speed, float strength, float sentitivity)
  {
    foreach (Material mat in _ShaderMats)
    {
      mat.SetFloat("_StrobeCount",   count);
      mat.SetFloat("_StrobeSpacing", spacing);
      mat.SetFloat("_StrobeWidth",   width);
      mat.SetFloat("_StrobeSpeed",   speed);
      mat.SetFloat("_Strength",      strength);
      mat.SetFloat("_Sensitivity",   sentitivity);
    }
  }

  private void Start()
  {
    RoomHandler room = base.transform.position.GetAbsoluteRoom();
    if (room == null)
      return;

    _RoomWarpPoint = new Vector2(room.area.UnitCenter.x, room.area.UnitBottom + 2f);
    Lazy.DebugConsoleLog($"GauntletGrandEntranceController spawned at {_RoomWarpPoint} in room {(room.GetRoomName() ?? "none")}");

    // set up floor facade
    tk2dSprite floorFacade = new GameObject().AddComponent<tk2dSprite>();
    floorFacade.SetSprite(GauntletDungeon._GauntletCollection, GauntletDungeon._GauntletEntranceFacadeSpriteId);
    floorFacade.PlaceAtPositionByAnchor(new Vector2(_RoomWarpPoint.x, room.area.UnitBottom), Anchor.LowerCenter);
    floorFacade.gameObject.SetLayerRecursively(LayerMask.NameToLayer("BG_Critical"));
    floorFacade.UpdateZDepth();
    floorFacade.usesOverrideMaterial = true;
    floorFacade.renderer.material.shader = CwaffShaders.GauntletEntranceStrobeShader;

    // set up entrance archway
    float archY = room.area.UnitBottom + _ARCH_OFFSET;
    tk2dSprite archway = new GameObject().AddComponent<tk2dSprite>();
    archway.IsPerpendicular = true;
    archway.SetSprite(GauntletDungeon._GauntletCollection, GauntletDungeon._GauntletEntranceArchSpriteId);
    archway.PlaceAtPositionByAnchor(new Vector2(_RoomWarpPoint.x, archY), Anchor.LowerCenter);
    archway.HeightOffGround = -20.0f;
    archway.gameObject.SetLayerRecursively(LayerMask.NameToLayer("FG_Critical"));
    archway.UpdateZDepth();
    archway.usesOverrideMaterial = true;
    archway.renderer.material.shader = CwaffShaders.GauntletEntranceStrobeShader;

    // add the strobing effects
    _ShaderMats = [floorFacade.renderer.material, archway.renderer.material];
    foreach (Material mat in _ShaderMats)
    {
      mat.SetFloat("_StrobeCount", 0.5f);
      mat.SetFloat("_StrobeSpacing", 0.75f);
      mat.SetFloat("_StrobeWidth", 1.0f);
      mat.SetFloat("_StrobeSpeed", 2.0f);
      mat.SetFloat("_Strength", 2.0f);
      mat.SetFloat("_Sensitivity", 0.01f);
    }

    // set up the ladder
    tk2dSprite tallLadderSprite = new GameObject().AddComponent<tk2dSprite>();
    tallLadderSprite.IsPerpendicular = true;
    tallLadderSprite.SetSprite(VFX.Collection, VFX.Collection.GetSpriteIdByName("gauntlet_tall_ladder"));
    tallLadderSprite.PlaceAtPositionByAnchor(_RoomWarpPoint, Anchor.LowerCenter);
    tallLadderSprite.gameObject.SetLayerRecursively(LayerMask.NameToLayer("FG_Critical"));
    tallLadderSprite.UpdateZDepth();
    tallLadderSprite.usesOverrideMaterial = true;
    GauntletLadderInteractable gix = tallLadderSprite.gameObject.AddComponent<GauntletLadderInteractable>();
    gix.outbound = false;
    gix.height = 10.0f;
    room.RegisterInteractable(gix);
    tallLadderSprite.usesOverrideMaterial = true;
    // let the tall lader fade out near the top using the sprite's alpha channel
    tallLadderSprite.renderer.material.shader = ShaderCache.Acquire("Brave/Internal/SimpleAlphaFadeUnlit");
    tallLadderSprite.renderer.material.SetFloat("_Fade", 1.0f);

    // set up decor
    for (int i = 0; i < 8; ++i)
    {
      tk2dSpriteAnimator animator = GauntletDungeon.GauntletDimBrazierPrefab.Instantiate(
          _RoomWarpPoint + new Vector2(((i % 2) == 0 ? -4.5f : 4.5f) - 1.0f, 2.0f + 4.0f * (i / 2)))
        .GetComponent<tk2dSpriteAnimator>();
      animator.Play(animator.DefaultClip, 5.0f * UnityEngine.Random.value, -1f, true);
    }

    // set up entrance trigger and invisible walls
    float floorLeft = _RoomWarpPoint.x - 6.0f;
    float floorRight = _RoomWarpPoint.x + 6.0f;
    float roomBottom = room.area.UnitBottom;
    SpeculativeRigidbody entranceTrigger = Lazy.PlaceInvisibleWall(bottomLeft: new Vector2(floorLeft,  archY + 1.0f), topRight: new Vector2(floorRight, archY + 2.0f));
    entranceTrigger.PrimaryPixelCollider.IsTrigger = true;
    entranceTrigger.OnTriggerCollision += EnterTheGauntlet;

    Lazy.PlaceInvisibleWall(bottomLeft: new Vector2(floorLeft,  archY + 2.0f), topRight: new Vector2(floorRight, archY + 3.0f));
    Lazy.PlaceInvisibleWall(bottomLeft: new Vector2(floorLeft,  archY), topRight: new Vector2(floorLeft + 4.0f, archY + 1.0f));
    Lazy.PlaceInvisibleWall(bottomLeft: new Vector2(floorRight - 4.0f,  archY), topRight: new Vector2(floorRight, archY + 1.0f));
    Lazy.PlaceInvisibleWall(bottomLeft: new Vector2(floorLeft - 1f,  roomBottom), topRight: new Vector2(floorLeft, archY));
    Lazy.PlaceInvisibleWall(bottomLeft: new Vector2(floorRight,  roomBottom), topRight: new Vector2(floorRight + 1.0f, archY));
  }

  private void EnterTheGauntlet(SpeculativeRigidbody specRigidbody, SpeculativeRigidbody sourceSpecRigidbody, CollisionData collisionData)
  {
    if (this._entered)
      return;
    if (!specRigidbody || specRigidbody.gameObject.GetComponent<PlayerController>() is not PlayerController pc)
      return;
    this._entered = true;
    CwaffRunData.Instance.wentToGauntlet = true;
    GameManager.Instance.StartCoroutine(WalkIntoTheGauntlet(pc));
  }

  private static IEnumerator WalkIntoTheGauntlet(PlayerController player)
  {
    const float ANIM_TIME = 0.5f;
    const float FADE_TIME = 0.5f;

    // GameUIRoot.Instance.HideCoreUI(string.Empty);
    // GameUIRoot.Instance.PauseMenuPanel.GetComponent<PauseMenuController>().ForceHideMetaCurrencyPanel();
    player.ToggleGunRenderers(false, "doorway");
    player.ToggleHandRenderers(false, "doorway");
    player.specRigidbody.Velocity = Vector2.zero;
    player.CurrentInputState = PlayerInputState.NoInput;
    PlayerController otherPlayer = GameManager.Instance.GetOtherPlayer(player);
    if (otherPlayer)
    {
      otherPlayer.specRigidbody.Velocity = Vector2.zero;
      otherPlayer.CurrentInputState = PlayerInputState.NoInput;
    }
    player.ToggleShadowVisiblity(false);
    player.QueueSpecificAnimation("doorway");
    float elapsed = 0f;
    while (elapsed < ANIM_TIME)
    {
      elapsed += BraveTime.DeltaTime;
      player.specRigidbody.Velocity = Vector2.up * 1.0f;
      yield return null;
    }
    player.ToggleRenderer(false, "doorway");
    Pixelator.Instance.FadeToBlack(FADE_TIME, false);
    yield return new WaitForSeconds(FADE_TIME + 0.5f);
    player.m_handlingQueuedAnimation = false;
    player.ToggleGunRenderers(true, "doorway");
    player.ToggleHandRenderers(true, "doorway");
    player.ToggleRenderer(true, "doorway");
    player.CurrentInputState = PlayerInputState.AllInput;
    if (otherPlayer)
      otherPlayer.CurrentInputState = PlayerInputState.AllInput;
    GameManager.Instance.LoadCustomLevel(GauntletDungeon.INTERNAL_NAME);
    yield break;
  }
}
