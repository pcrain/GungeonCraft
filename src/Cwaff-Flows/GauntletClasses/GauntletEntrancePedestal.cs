namespace CwaffingTheGungy;

public class GauntletEntrancePedestal : MonoBehaviour
{
  private const int _NUM_HITS = 4;

  private int _masterRoundId           = -1;
  private tk2dSprite _sprite           = null;
  private SpeculativeRigidbody _body   = null;
  private RoomHandler _room            = null;
  private RewardPedestal _rw           = null;
  private MajorBreakable _breakable    = null;
  private tk2dSpriteAnimator _animator = null;
  private Vector2 _startPos            = default;

  private void Start()
  {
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
    this._animator = base.gameObject.GetComponent<tk2dSpriteAnimator>();

    base.transform.position = new Vector2(this._room.area.Center.x, this._room.area.UnitTop - 2.0f);
    this._body.Reinitialize();
    this._startPos = base.transform.position;

    this._rw.m_room = this._room;
    this._rw.UsesSpecificItem = true;
    this._rw.SpecificItemId = this._masterRoundId;
    this._rw.SpawnsTertiarySet = false;
    this._sprite.usesOverrideMaterial = true;
    this._sprite.renderer.material.shader = CwaffShaders.PlayerShader;
    this._room.RegisterInteractable(this._rw);
    this._rw.DetermineContents(GameManager.Instance.BestActivePlayer);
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
    GameManager.Instance.StartCoroutine(WarpPlayersToGauntlet());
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

  private void Update()
  {
    if (!this._animator.IsPlaying("crumbling"))
      return;
    float xOff = (2f * C.PIXEL_SIZE) * Mathf.Sin(200f * BraveTime.ScaledTimeSinceStartup);
    base.transform.position = this._startPos + new Vector2(xOff, 0.0f).Quantize(C.PIXEL_SIZE);
    this._sprite.usesOverrideMaterial = true;
    this._sprite.renderer.material.shader = CwaffShaders.PlayerShader;
  }
}
