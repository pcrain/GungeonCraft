namespace CwaffingTheGungy;

public class GauntletPedestal : MonoBehaviour, IPlayerInteractable
{
    internal const float _STROBE_INTERVAL = 1.7f;

    private const float _BASE_SCALE = 0.1f;
    private const float _PEDESTAL_FUDGE_OFFSET = 2f / 16f;
    private const float _INDEX_OFFSET = 0.1f;
    private const float _HOVER_RATE = 2.0f * Mathf.PI / _STROBE_INTERVAL;

    private static Material _ScreenTransitionMaterial = null;
    private static bool _InteractedWithAnyPedestals = false;

    public string targetRoom;
    public int index;

    private RoomHandler _room;
    private SpeculativeRigidbody _body;
    private tk2dSprite _sprite;
    private tk2dSprite _gunSprite;
    private tk2dSprite _conduitSprite;
    private tk2dSprite _conduitOrbSprite;
    private tk2dSprite _conduitLargeOrbSprite;
    private Vector2 _baseContentsPosition;
    private bool _isInMainHub;
    private bool _pathCompleted;
    private GauntletPathData _gpd;
    private GauntletPedestal _pairedPedestal;
    private List<GameObject> _connectors;

    private void Start()
    {
      // reset for new floor
      _InteractedWithAnyPedestals = false;

      this._body = base.gameObject.GetComponent<SpeculativeRigidbody>();
      this._sprite = base.gameObject.GetComponent<tk2dSprite>();
      this._baseContentsPosition = this._sprite.WorldTopCenter.Quantize(C.PIXEL_SIZE);
      this._room = this._baseContentsPosition.GetAbsoluteRoom();
      this._sprite.renderer.material.shader = CwaffShaders.PlayerShader; // make it completely unlit

      this._isInMainHub = !this.targetRoom.Contains("hub");

      this._gpd = GauntletPathData.Data[this.index];

      string pathLower = this._gpd.pathName.ToLowerInvariant();
      this._gunSprite = Lazy.SpriteObject(VFX.Collection, VFX.Collection.GetSpriteIdByName($"gun_{pathLower}_vfx"));
      this._gunSprite.gameObject.transform.position = this._baseContentsPosition;
      this._gunSprite.gameObject.transform.parent = base.transform;
      this._gunSprite.HeightOffGround = 8f;
      this.ActivateConduit(!this._isInMainHub);

      if (this._isInMainHub)
      {
        SetUpMainHubPedestal();
        Commands._OnDebugKeyPressed += DebugActivateConduit;
      }

      List<GauntletPedestal> unpairedPedestals = GauntletChallengeController.Instance._unpairedPedestals;
      if (unpairedPedestals.Find(p => p.index == this.index) is GauntletPedestal match)
      {
        this._pairedPedestal = match;
        match._pairedPedestal = this;
        unpairedPedestals.Remove(match);
      }
      else
        unpairedPedestals.Add(this);
    }

    private void OnDestroy()
    {
      Commands._OnDebugKeyPressed -= DebugActivateConduit;
    }

    private void DebugActivateConduit()
    {
      this.ActivateConduit(true);
    }

    private void SetUpMainHubPedestal()
    {
      const float CENTER_OFFSET = 2.5f;

      this._conduitSprite = Lazy.SpriteObject(VFX.Collection, VFX.Collection.GetSpriteIdByName("conduit"));
      this._conduitSprite.gameObject.SetLayerRecursively(LayerMask.NameToLayer("BG_Critical"));
      Vector2 startPos = this._room.area.Center;
      Vector2 endPos = this._sprite.WorldCenter;
      Vector2 delta = endPos - startPos;
      float angle = delta.ToAngle();
      startPos += angle.ToVector(CENTER_OFFSET);
      float scale = (delta.magnitude - CENTER_OFFSET) / 16.0f;
      this._conduitSprite.transform.eulerAngles = new(0.0f, 0.0f, angle);
      this._conduitSprite.transform.localScale = new(scale, scale, 1.0f);
      this._conduitSprite.PlaceAtRotatedPositionByAnchor(startPos, Anchor.MiddleLeft);
      this._conduitSprite.HeightOffGround = 7f;
      this._conduitSprite.UpdateZDepth();
      Material conduitMat = MakeSpriteConduity(this._conduitSprite);
      conduitMat.SetFloat("_StrobeInterval", _STROBE_INTERVAL);

      for (int i = 1; i <= 2; ++i)
      {
        tk2dSprite sprite = Lazy.SpriteObject(VFX.Collection, VFX.Collection.GetSpriteIdByName("conduit_orb"));
        sprite.gameObject.SetLayerRecursively(LayerMask.NameToLayer("BG_Critical"));
        if (i == 1)
        {
          sprite.PlaceAtRotatedPositionByAnchor(startPos, Anchor.MiddleCenter);
        }
        else
        {
          sprite.scale = new Vector3(2.0f, 2.0f, 1f);
          sprite.PlaceAtRotatedPositionByAnchor(endPos, Anchor.MiddleCenter);
        }
        Material orbMat = MakeSpriteConduity(sprite);
        orbMat.SetColor("_BaseColor", Color.black);
        orbMat.SetFloat("_StrobeWidth", 0.375f);
        orbMat.SetFloat("_AmpThreshold", 0.5f);
        orbMat.SetFloat("_AmpStrength", 1.0f);
        orbMat.SetFloat("_StrobeInterval", _STROBE_INTERVAL);
        if (i == 1)
          this._conduitOrbSprite = sprite;
        else
          this._conduitLargeOrbSprite = sprite;
      }
    }

    private Material MakeSpriteConduity(tk2dSprite sprite)
    {
      sprite.usesOverrideMaterial = true;
      Color emissiveColor = this._gpd.conduitColor;
      Color baseColor = new Color(_BASE_SCALE * emissiveColor.r, _BASE_SCALE * emissiveColor.g, _BASE_SCALE * emissiveColor.b);
      Material mat = sprite.renderer.material;
      mat.shader = CwaffShaders.ConduitShader;
      mat.SetTexture("_NoiseTex", CwaffShaders.NoiseTexture);
      mat.SetColor("_EmissiveColor", emissiveColor);
      mat.SetColor("_BaseColor", baseColor);
      mat.SetFloat("_AmpStrength", 25.0f);
      mat.SetFloat("_TimeOffset", this.index * _INDEX_OFFSET);
      mat.SetFloat("_EmissionStrength", 0.0f);
      mat.SetFloat("_BlackIsTransparent", 1.0f);
      return mat;
    }

    private static readonly Vector2 _BASE_REWARD_OFFSET = new Vector2(0.0f, 1.0f);
    private void SetUpRewardPedestal()
    {
      const float SPREAD = 180f;
      const float BASE_DIR = 270f;
      const float BASE_RADIUS = 8f;

      this._connectors = new();

      int numPedestals = GauntletChallengeController.Instance.NumRewardChoicesForCurrentPath();
      int slots = (numPedestals + 2);
      float gap = SPREAD / (slots - 1);
      float startAngle = -0.5f * SPREAD + gap;

      Vector2 basePos = base.gameObject.GetComponent<tk2dSprite>().WorldBottomCenter.Quantize(0.0625f) + _BASE_REWARD_OFFSET;
      for (int i = 0; i < numPedestals; ++i)
      {
        Vector2 offset = (BASE_DIR + startAngle).ToVector(BASE_RADIUS).Quantize(0.0625f);
        GameObject rewardPedestalObject = UnityEngine.Object.Instantiate(
          GauntletDungeon.GauntletRewardPedestalPrefab, basePos + offset, Quaternion.identity);
        tk2dSprite pedestalSprite = rewardPedestalObject.GetComponent<tk2dSprite>();
        pedestalSprite.SetUpConduitGunShaders(true, Color.white, this._gpd.conduitColor);
        Material pedestalMat = rewardPedestalObject.GetComponent<tk2dSprite>().renderer.material;
        float width = pedestalSprite.GetCurrentSpriteDef().GetBounds().size.x;
        pedestalMat.SetFloat("_BaseEmission", 0.1f);
        pedestalMat.SetFloat("_EmissionPower", 100.0f);
        pedestalMat.SetFloat("_StrobeWidth", width);
        pedestalMat.SetFloat("_StrobeSpacing", width);
        RewardPedestal rewardPedestal = rewardPedestalObject.GetComponent<RewardPedestal>();
        rewardPedestal.m_room = this._room;
        rewardPedestalObject.AddComponent<YouMayChooseOnlyOne>().Setup(this);
        rewardPedestal.m_room.RegisterInteractable(rewardPedestal);
        rewardPedestal.specRigidbody.enabled = true;

        // rewardPedestal.DetermineContents(GameManager.Instance.PrimaryPlayer);
        rewardPedestal.contents = this._gpd.resolvedLootPool.SelectByWeight().GetComponent<PickupObject>();
        GameObject displayObject = new GameObject("Display Sprite");
        displayObject.transform.parent = rewardPedestal.spawnTransform;
        tk2dBaseSprite displaySprite = rewardPedestal.m_itemDisplaySprite = tk2dSprite.AddComponent(displayObject, rewardPedestal.contents.sprite.Collection, rewardPedestal.contents.sprite.spriteId);
        SpriteOutlineManager.AddOutlineToSprite(displaySprite, Color.black, 0.1f, 0.05f);
        rewardPedestal.sprite.AttachRenderer(displaySprite);
        displaySprite.HeightOffGround = 0.25f;
        displaySprite.depthUsesTrimmedBounds = true;
        displaySprite.PlaceAtPositionByAnchor(rewardPedestal.spawnTransform.position, tk2dBaseSprite.Anchor.LowerCenter);
        displaySprite.transform.position = displaySprite.transform.position.Quantize(0.0625f);
        rewardPedestal.sprite.UpdateZDepth();

        tk2dTiledSprite connector = UnityEngine.Object.Instantiate(GauntletDungeon.PedestalConnectorPrefab, basePos, Quaternion.identity)
          .GetComponent<tk2dTiledSprite>();
        connector.renderer.enabled = true;
        connector.dimensions = new Vector2(C.PIXELS_PER_TILE * BASE_RADIUS, 8.0f);
        connector.transform.position = basePos;
        connector.transform.rotation = (BASE_DIR + startAngle).EulerZ();
        connector.ForceRotationRebuild();
        connector.UpdateZDepth();
        connector.SetUpConduitGunShaders(false, Color.white, this._gpd.conduitColor);
        Material connectorMat = connector.renderer.material;
        connectorMat.SetFloat("_IsOverlay", 1f);
        connectorMat.SetFloat("_BlackIsTransparent", 1f);
        connectorMat.SetFloat("_RotateOverlay", 1f);
        connectorMat.SetFloat("_StrobeInterval", 0.2f);
        connectorMat.SetFloat("_StrobeSpacing", 4.0f);
        connectorMat.SetFloat("_StrobeWidth", 2.0f);
        connectorMat.SetFloat("_OverlayVisibility", 0.0f);
        connectorMat.SetTexture("_CircuitTexture", CwaffShaders.CircuitTexture);
        connector.gameObject.SetLayerRecursively(LayerMask.NameToLayer("BG_Critical"));
        this._connectors.Add(connector.gameObject);

        startAngle += gap;
      }
    }

    public void RemoveConnectors()
    {
      if (this._connectors == null)
        return;
      foreach (GameObject connector in this._connectors)
        UnityEngine.Object.Destroy(connector);
      this._connectors.Clear();
    }

    private void ActivateConduit(bool visible)
    {
      this._gunSprite.SetUpConduitGunShaders(visible,
        accentColor: this._gpd.color, conduitColor: this._gpd.conduitColor, timeOffset: this.index * 0.1f);
      if (visible)
      {
        this._gunSprite.IsPerpendicular = true;
        SpriteOutlineManager.AddOutlineToSprite(this._gunSprite, Color.black, zOffset: 0.1f);
      }
      if (visible)
      {
        if (this._conduitSprite)
          this._conduitSprite.renderer.material.SetFloat("_EmissionStrength", 10.0f);
        if (this._conduitOrbSprite)
          this._conduitOrbSprite.renderer.material.SetFloat("_EmissionStrength", 10.0f);
        if (this._conduitLargeOrbSprite)
          this._conduitLargeOrbSprite.renderer.material.SetFloat("_EmissionStrength", 10.0f);
      }
    }

    private void MarkPathCompleted()
    {
      this.ActivateConduit(true);
      this._pathCompleted = true;
      // this._room.DeregisterInteractable(this);
    }

    private void Update()
    {
      float y = (0.125f * Mathf.Sin((this.index * _INDEX_OFFSET) + _HOVER_RATE * BraveTime.ScaledTimeSinceStartup)).Quantize(C.PIXEL_SIZE);
      this._gunSprite.PlaceAtPositionByAnchor(this._baseContentsPosition + new Vector2(0.0f, y), Anchor.LowerCenter);
      this._gunSprite.m_transform.position = this._gunSprite.m_transform.position.Quantize(C.PIXEL_SIZE);
      this._gunSprite.UpdateZDepth();
    }

    private static void StartMusic()
    {
      GameManager.Instance.DungeonMusicController.LoopMusic(musicName: "gauntlet_music",
        loopPoint: 155970, rewindAmount: (155970 - 5570));
    }

    private void TakeGun(PlayerController interactor)
    {
      LootEngine.GivePrefabToPlayer(Lazy.Pickup<Ferocity>().gameObject, interactor); // TODO: add actual reward guns
      interactor.StartCoroutine(DoFancyWarp(interactor, interactor.transform.position, leavingGauntlet: true));
    }

    public void Interact(PlayerController interactor)
    {
      if (this._pathCompleted)
      {
        interactor.HandleChoiceDialogue(
          optionA         : "Do nothing",
          optionB         : $"Take [color #{ColorUtility.ToHtmlStringRGB(this._gpd.conduitColor)}]{this._gpd.pathName}[/color] (leave the Gauntlet)",
          optionACallback : (p) => {},
          optionBCallback : (p) => TakeGun(p),
          sprite          : this._sprite
        );
        return;
      }
      foreach (RoomHandler room in GameManager.Instance.Dungeon.data.rooms)
      {
        if (room.GetRoomName() != this.targetRoom)
          continue;
        if (!this._isInMainHub && this._pairedPedestal)
          this._pairedPedestal.MarkPathCompleted();
        interactor.StartCoroutine(DoFancyWarp(interactor, room.area.Center + new Vector2(-0.75f, 0.0f)));
        return;
      }
      Lazy.DebugConsoleLog($"could not find warp target");
    }

    internal static IEnumerator DoGauntletTransition(bool leavingGauntlet, Vector2 destination = default)
    {
      const float WARP_TIME = 0.85f;
      const float LEAVE_TIME = 1.25f;

      foreach (PlayerController player in GameManager.Instance.AllPlayers)
        player.SetInputOverride(GauntletChallengeController._GAUNTLET_WARP_REASON);

      if (!_ScreenTransitionMaterial)
        _ScreenTransitionMaterial = new Material(CwaffShaders.ScreenWiggleShader);
      if (Pixelator.HasInstance)
          Pixelator.Instance.RegisterAdditionalRenderPass(_ScreenTransitionMaterial);
      _ScreenTransitionMaterial.SetFloat("_Speed", 100.0f);
      _ScreenTransitionMaterial.SetFloat("_Tearing", 0.0f);
      _ScreenTransitionMaterial.SetFloat("_Distortion", 0.0f);
      _ScreenTransitionMaterial.SetFloat("_Brightness", 1.0f);
      GameManager.Instance.gameObject.Play("gauntlet_warp_sound");

      bool didWarp = false;
      float warpTime = leavingGauntlet ? LEAVE_TIME : WARP_TIME;
      for (float elapsed = 0f; elapsed < warpTime; elapsed += BraveTime.DeltaTime)
      {
          float percentDone = elapsed / warpTime;
          if (leavingGauntlet)
            _ScreenTransitionMaterial.SetFloat("_Brightness", Mathf.Clamp01(2f - (2f * percentDone)));
          else if (percentDone < 0.5f)
            percentDone *= 2f;
          else
          {
            if (!didWarp)
            {
              didWarp = true;
              foreach (PlayerController player in GameManager.Instance.AllPlayers)
                player.WarpToPoint(destination); // TODO: verify this works when player is dead
              if (!leavingGauntlet && !_InteractedWithAnyPedestals)
              {
                StartMusic();
                _InteractedWithAnyPedestals = true;
              }
            }
            percentDone *= (1f - percentDone) * 2f;
          }
          float ease = Ease.InOutQuad(percentDone);
          _ScreenTransitionMaterial.SetFloat("_Amplitude", 0.5f * ease);
          yield return null;
      }

      foreach (PlayerController player in GameManager.Instance.AllPlayers)
        player.ClearInputOverride(GauntletChallengeController._GAUNTLET_WARP_REASON);
    }

    private IEnumerator DoFancyWarp(PlayerController interactor, Vector2 destination, bool leavingGauntlet = false)
    {
      GauntletChallengeController.Instance.EndChallenge();
      if (leavingGauntlet)
      {
        if (GameManager.Instance.DungeonMusicController is DungeonFloorMusicController dfmc && dfmc.m_coreMusicEventID > 0)
        {
          AkSoundEngine.StopPlayingID(dfmc.m_coreMusicEventID, 0, AkCurveInterpolation.AkCurveInterpolation_Constant);
          dfmc.m_coreMusicEventID = 0;
        }
      }

      yield return GameManager.Instance.StartCoroutine(DoGauntletTransition(
        leavingGauntlet: leavingGauntlet, destination: destination));

      if (leavingGauntlet)
      {
        GameManager.Instance.LoadNextLevel();
        yield break;
      }

      if (Pixelator.HasInstance)
          Pixelator.Instance.DeregisterAdditionalRenderPass(_ScreenTransitionMaterial);

      if (this._isInMainHub)
      {
        GauntletChallengeController.Instance.BeginChallenge(this._gpd.path);
        if (this._pairedPedestal)
          this._pairedPedestal.SetUpRewardPedestal();
        FloorToolbox.ShowCustomLevelName($"Path of {this._gpd.pathName}", this._gpd.pathSubtitle);
      }
      yield break;
    }

    public void OnEnteredRange(PlayerController interactor)
    {
      SpriteOutlineManager.AddOutlineToSprite(this._sprite, Color.white, 1f);
      this._sprite.UpdateZDepth();
    }

    public void OnExitRange(PlayerController interactor)
    {
      SpriteOutlineManager.AddOutlineToSprite(this._sprite, Color.black, 1f);
    }

    public string GetAnimationState(PlayerController interactor, out bool shouldBeFlipped)
    {
      shouldBeFlipped = false;
      return string.Empty;
    }

    public float GetDistanceToPoint(Vector2 point)
    {
      if (!this._body)
        return 999f;
      return Vector2.Distance(point, point.ClosestPointOnCollider(this._body.PrimaryPixelCollider));
    }

    public float GetOverrideMaxDistance() => 2f;
}

public class YouMayChooseOnlyOne : MonoBehaviour
{
  private static List<YouMayChooseOnlyOne> _Actives = new();
  private static List<YouMayChooseOnlyOne> _Candidates = new();

  private int index = -1;
  private tk2dSpriteAnimator _animator;
  private Vector2 _startPos;
  private GauntletPedestal _parent;

  public void Setup(GauntletPedestal parent)
  {
    this._parent = parent;
    this.index = this._parent.index;
    this._animator = base.gameObject.GetComponent<tk2dSpriteAnimator>();
    this._startPos = base.transform.position;
    SpriteOutlineManager.AddOutlineToSprite(base.gameObject.GetComponent<tk2dSprite>(), Color.black, 1f);
    _Actives.Add(this);
  }

  private void Update()
  {
    if (!this._animator.IsPlaying("crumbling"))
      return;
    float xOff = (2f * C.PIXEL_SIZE) * Mathf.Sin(200f * BraveTime.ScaledTimeSinceStartup);
    base.transform.position = this._startPos + new Vector2(xOff, 0.0f).Quantize(C.PIXEL_SIZE);
  }

  public void OneHasBeenChosen()
  {
    _Candidates.Clear();
    foreach (YouMayChooseOnlyOne ymcoo in _Actives)
      if (ymcoo != this && ymcoo.index == this.index)
        _Candidates.Add(ymcoo);
    foreach (YouMayChooseOnlyOne ymcoo in _Candidates)
    {
      ymcoo._animator.Play("crumbling");
      if (ymcoo.gameObject.GetComponent<RewardPedestal>() is RewardPedestal rw)
      {
        RoomHandler room = ymcoo.gameObject.transform.position.GetAbsoluteRoom();
        room.DeregisterInteractable(rw);
        if (rw.m_registeredIconRoom != null)
          Minimap.Instance.DeregisterRoomIcon(rw.m_registeredIconRoom, rw.minimapIconInstance);
        UnityEngine.Object.Destroy(rw.m_itemDisplaySprite.gameObject);
      }
      ymcoo.gameObject.GetComponent<SpeculativeRigidbody>().enabled = false;
      ymcoo.gameObject.SetLayerRecursively(LayerMask.NameToLayer("BG_Critical"));
      Transform shadow = ymcoo.transform.Find("Pedestal_Shadow");
      shadow.parent = null;
      UnityEngine.Object.Destroy(shadow.gameObject);
    }
    _Candidates.Clear();
    base.gameObject.Play("gauntlet_pedestal_crumble_sound");
    this._parent.RemoveConnectors();
    GameManager.Instance.MainCameraController.DoScreenShake(new ScreenShakeSettings(0.5f, 12f, 0.35f, 0f), null);
  }

  private void OnDestroy()
  {
    _Actives.Remove(this);
  }
}
