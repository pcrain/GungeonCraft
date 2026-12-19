namespace CwaffingTheGungy;

public class GauntletEntrancePedestal : MonoBehaviour
{
  private const int _NUM_HITS = 4;

  internal static Vector2 _RoomReturnPoint;

  private int _masterRoundId           = -1;
  private tk2dSprite _sprite           = null;
  private SpeculativeRigidbody _body   = null;
  private RoomHandler _room            = null;
  private RewardPedestal _rw           = null;
  private MajorBreakable _breakable    = null;
  private tk2dSpriteAnimator _animator = null;
  private Vector2 _startPos            = default;
  private bool _indestructible         = false;

  private GameObject _ladderObject     = new();

  private void Start()
  {
    // place the facade
    tk2dSprite facadeSprite = new GameObject().AddComponent<tk2dSprite>();
    facadeSprite.SetSprite(GauntletDungeon._GauntletCollection, GauntletDungeon._GauntletEntranceLadderRoomSpriteId);
    facadeSprite.PlaceAtPositionByAnchor(base.transform.position.GetAbsoluteRoom().area.Center + new Vector2(0.0f, 0.5f), Anchor.MiddleCenter);
    facadeSprite.gameObject.SetLayerRecursively(LayerMask.NameToLayer("BG_Critical"));

    // set up the pedestal itself
    if (CwaffRunData.Instance.masteryRoundAbandoned < 0)
      Lazy.DebugConsoleLog($"attempting to spawn a gauntlet entrance with an invalid round...this should never happen, tell pretzel!");
    else
      Lazy.DebugConsoleLog($"spawning gauntlet entrance with round id {CwaffRunData.Instance.masteryRoundAbandoned}");
    Setup(CwaffRunData.Instance.masteryRoundAbandoned);
    CwaffRunData.Instance.masteryRoundAbandoned = -1;
  }

  public void Setup(int masterRoundId)
  {
    this._masterRoundId = masterRoundId;
    if (this._masterRoundId == -1)
      this._masterRoundId = (int)Items.MasterRound5;

    // REFACTOR: most of this can be moved to the prefab setup
    this._sprite = base.gameObject.GetComponent<tk2dSprite>();
    this._body = base.gameObject.GetComponent<SpeculativeRigidbody>();
    this._room = base.transform.position.GetAbsoluteRoom();
    this._rw = base.gameObject.GetComponent<RewardPedestal>();
    this._breakable = base.gameObject.GetComponent<MajorBreakable>();
    this._breakable.MinHits = _NUM_HITS;
    this._breakable.HitPoints = _NUM_HITS;
    this._breakable.MaxHitPoints = _NUM_HITS;
    this._breakable.TemporarilyInvulnerable = false;
    this._breakable.OnBreak += this.OnBreak;
    this._breakable.OnDamaged += this.OnDamaged;
    this._animator = base.gameObject.GetComponent<tk2dSpriteAnimator>();

    base.transform.position = new Vector2(this._room.area.Center.x, this._room.area.UnitTop - 4.5f);
    this._body.Reinitialize();
    this._startPos = base.transform.position;
    Lazy.DebugConsoleLog($"gauntlet entrance ladder spawned at {this._startPos}");

    this._rw.m_room = this._room;
    this._rw.UsesSpecificItem = true;
    this._rw.SpecificItemId = this._masterRoundId;
    this._rw.SpawnsTertiarySet = false;
    this._sprite.usesOverrideMaterial = true;
    this._sprite.renderer.material.shader = CwaffShaders.PlayerShader;
    this._room.RegisterInteractable(this._rw);

    // this._rw.DetermineContents(GameManager.Instance.BestActivePlayer); // NOTE: can't use this directly or the item spawn sound effect plays on floor load
    // manually set up display item sprite without the VFX spawn animation poof from DetermineContents()
    this._rw.contents = PickupObjectDatabase.GetById(this._rw.SpecificItemId);
    GameObject displaySpriteObject = new GameObject("Display Sprite");
    displaySpriteObject.transform.parent = this._rw.spawnTransform;
    tk2dBaseSprite displaySprite = this._rw.m_itemDisplaySprite = tk2dSprite.AddComponent(displaySpriteObject, this._rw.contents.sprite.Collection, this._rw.contents.sprite.spriteId);
    SpriteOutlineManager.AddOutlineToSprite(displaySprite, Color.black, 0.1f, 0.05f);
    this._rw.sprite.AttachRenderer(displaySprite);
    displaySprite.HeightOffGround = 0.25f;
    displaySprite.depthUsesTrimmedBounds = true;
    displaySprite.PlaceAtPositionByAnchor(this._rw.spawnTransform.position, tk2dBaseSprite.Anchor.LowerCenter);
    displaySprite.transform.position = displaySprite.transform.position.Quantize(0.0625f);
    this._rw.sprite.UpdateZDepth();
  }

  private void OnBreak()
  {
    this._animator.Play("crumbling");
    this._body.enabled = false;
    base.gameObject.SetLayerRecursively(LayerMask.NameToLayer("BG_Critical"));
    Transform shadow = base.transform.Find("Pedestal_Shadow");
    if (shadow)
    {
      shadow.parent = null;
      UnityEngine.Object.Destroy(shadow.gameObject);
    }
    GameManager.Instance.MainCameraController.DoScreenShake(new ScreenShakeSettings(0.5f, 12f, 0.35f, 0f), null);
    base.gameObject.Play("gauntlet_pedestal_crumble_sound");

    if (!this._rw || this._rw.pickedUp)
      return;

    UnityEngine.Object.Destroy(this._rw.m_itemDisplaySprite.gameObject);
    this._room.DeregisterInteractable(this._rw);

    // spawn entrance ladder interactable
    this._ladderObject = new GameObject("gauntlet_ladder_entrance");
    this._ladderObject.transform.position = this._startPos;
    tk2dSprite ladderSprite = this._ladderObject.AddComponent<tk2dSprite>();
    ladderSprite.SetSprite(VFX.Collection, VFX.Collection.GetSpriteIdByName("gauntlet_ladder"));
    ladderSprite.PlaceAtPositionByAnchor(this._startPos, Anchor.MiddleCenter);
    this._ladderObject.transform.position = this._ladderObject.transform.position.Quantize(C.PIXEL_SIZE);
    ladderSprite.HeightOffGround = -3.0f;
    ladderSprite.UpdateZDepth();
    this._ladderObject.SetLayerRecursively(LayerMask.NameToLayer("FG_Nonsense"));
    _RoomReturnPoint = ladderSprite.WorldCenter;
    GauntletLadderInteractable gix = this._ladderObject.AddComponent<GauntletLadderInteractable>();
    gix.outbound = true;
    gix.height = 2.0f;
    this._room.RegisterInteractable(gix);
  }

  private void OnDamaged(float damage)
  {
    base.gameObject.Play("rubble_damage_sound");
    GameManager.Instance.MainCameraController.DoScreenShake(new ScreenShakeSettings(0.1f, 12f, 0.35f, 0f), null);
  }

  private void Update()
  {
    if (!this._indestructible && this._rw && this._rw.pickedUp)
    {
      this._breakable.TemporarilyInvulnerable = true;
      this._indestructible = true;
    }
    if (!this._animator.IsPlaying("crumbling"))
      return;
    float xOff = (2f * C.PIXEL_SIZE) * Mathf.Sin(200f * BraveTime.ScaledTimeSinceStartup);
    base.transform.position = this._startPos + new Vector2(xOff, 0.0f).Quantize(C.PIXEL_SIZE);
    this._sprite.usesOverrideMaterial = true;
    this._sprite.renderer.material.shader = CwaffShaders.PlayerShader;
  }
}

public class GauntletLadderInteractable : MonoBehaviour, IPlayerInteractable
{
    public bool outbound = false;
    public float height = 0.0f;

    private tk2dSprite _sprite;

    public void Interact(PlayerController interactor)
    {
      Vector2 destination = this.outbound
        ? GauntletGrandEntranceController._RoomWarpPoint
        : GauntletEntrancePedestal._RoomReturnPoint;
      GameManager.Instance.StartCoroutine(WarpToPoint(interactor, destination));
    }

    private static IEnumerator WarpToPoint(PlayerController p, Vector2 position)
    {
      p.usingForcedInput = true;
      Pixelator.Instance.FadeToBlack(0.1f, false);
      yield return new WaitForSeconds(0.15f);
      p.ForceStopDodgeRoll();
      p.WarpToPointAndBringCoopPartner(position, doFollowers: true);
      GameManager.Instance.MainCameraController.ForceToPlayerPosition(p);
      yield return new WaitForSeconds(0.05f);
      Pixelator.Instance.FadeToBlack(0.1f, true);
      p.usingForcedInput = false;
    }

    private static IEnumerator WarpPlayersToGauntlet()
    {
      if (GameManager.Instance.DungeonMusicController is DungeonFloorMusicController dfmc && dfmc.m_coreMusicEventID > 0)
      {
        AkSoundEngine.StopPlayingID(dfmc.m_coreMusicEventID, 0, AkCurveInterpolation.AkCurveInterpolation_Constant);
        dfmc.m_coreMusicEventID = 0;
      }
      foreach (PlayerController player in GameManager.Instance.AllPlayers)
        player.SetInputOverride(GauntletChallengeController._GAUNTLET_WARP_REASON);
      yield return new WaitForSeconds(1.0f);
      yield return GameManager.Instance.StartCoroutine(GauntletPedestal.DoGauntletTransition(leavingGauntlet: true));
      CwaffRunData.Instance.wentToGauntlet = true;
      GameManager.Instance.LoadCustomLevel(GauntletDungeon.INTERNAL_NAME);
    }

    private void Start()
    {
      this._sprite = base.gameObject.GetComponent<tk2dSprite>();
    }

    public void OnEnteredRange(PlayerController interactor)
    {
      SpriteOutlineManager.AddOutlineToSprite(this._sprite, Color.white, this.height);
      this._sprite.UpdateZDepth();
    }

    public void OnExitRange(PlayerController interactor)
    {
      SpriteOutlineManager.RemoveOutlineFromSprite(this._sprite);
    }

    public string GetAnimationState(PlayerController interactor, out bool shouldBeFlipped)
    {
      shouldBeFlipped = false;
      return string.Empty;
    }

    public float GetDistanceToPoint(Vector2 point)
    {
      if (!this._sprite)
        return 999f;
      return Vector2.Distance(point, this._sprite.WorldBottomCenter);
    }

    public float GetOverrideMaxDistance() => 1.25f;
}
