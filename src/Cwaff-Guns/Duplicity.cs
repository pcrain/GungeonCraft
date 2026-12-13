namespace CwaffingTheGungy;

public class Duplicity : GauntletGun
{
    public static string ItemName         = "Duplicity";
    public static string ShortDescription = "For the Cunning";
    public static string LongDescription  = "Firing leaves behind a duplicitous decoy that draws fire from nearby enemies. Decoys last for 2 seconds or until the next time the gun is fired.";
    public static string Lore             = "A reward granted to a Gungeoneer who dispelled all illusions in search of the truth.";

    protected override GauntletPath Path => GauntletPath.DUPLICITY;

    private static GameObject _DecoyPrefab = null;

    private DuplicitousDecoy _extantDecoy = null;

    public static void Init()
    {
        Lazy.SetupGun<Duplicity>(ItemName, ShortDescription, LongDescription, Lore, hideFromAmmonomicon: true)
          .SetAttributes(quality: ItemQuality.SPECIAL, gunClass: GunClass.NONE, reloadTime: 1.0f, ammo: 360, shootFps: 20, reloadFps: 12,
            dynamicBarrelOffsets: true, canAttackWhileRolling: true, fireAudio: "duplicity_fire_sound")
          .InitSpecialProjectile<DuplicityProjectile>(GunData.New(sprite: "duplicity_projectile", clipSize: 5, cooldown: 0.3f,
            angleVariance: 5.0f, shootStyle: ShootStyle.SemiAutomatic, damage: 12.5f, range: 9999f, speed: 150.0f, customClip: true));

        _DecoyPrefab = new GameObject("Duplicitous Decoy").RegisterPrefab();
        _DecoyPrefab.AddComponent<tk2dSprite>().SetSprite(VFX.Collection, VFX.Collection.GetSpriteIdByName("basic_white_material"));
        SpeculativeRigidbody body = _DecoyPrefab.AutoRigidBody();
        body.CollideWithOthers = false;
        body.CollideWithTileMap = false;
        _DecoyPrefab.AddComponent<DuplicitousDecoy>();
    }

    public override void OnPostFired(PlayerController player, Gun gun)
    {
        base.OnPostFired(player, gun);
        RefreshDecoy();
    }

    private void RefreshDecoy()
    {
      if (!this._extantDecoy)
      {
        this._extantDecoy = UnityEngine.Object.Instantiate(_DecoyPrefab).GetComponent<DuplicitousDecoy>();
        this._extantDecoy.Setup(this.PlayerOwner);
      }
      this._extantDecoy.Reposition();
    }
}

public class DuplicityProjectile : GauntletGunProjectile
{
  protected override GauntletPath Path => GauntletPath.DUPLICITY;

  public override void Start()
  {
    base.Start();
  }
}

public class DuplicitousDecoy : MonoBehaviour
{
  private const float _ATTRACT_RATE = 0.5f;
  private const float _MAX_LIFE = 2.0f;
  private const float _FADE_TIME = 0.25f;

  private static List<AIActor> _TempEnemies = new();

  private SpeculativeRigidbody _body;
  private tk2dSprite _sprite;
  private float _timer;
  private float _life;
  private PlayerController _owner;
  private bool _setup;
  private RoomHandler _room;
  private bool _lastFlipX;

  public void Setup(PlayerController owner)
  {
    this._owner = owner;
    this._body = base.gameObject.GetComponent<SpeculativeRigidbody>();
    this._body.Reinitialize();
    this._sprite = this._body.DecoupleSpriteFromCollider();
    this._sprite.SetSprite(this._owner.sprite.collection, this._owner.sprite.spriteId);
    this._sprite.ApplyGauntletShaderInternal(GauntletPath.DUPLICITY);
    SpriteOutlineManager.AddOutlineToSprite(this._sprite, Color.black);
    base.gameObject.SetLayerRecursively(LayerMask.NameToLayer("FG_Critical"));
    this._room = base.transform.position.GetAbsoluteRoom();

    this._setup = true;
    Reposition(justSpawnedIn: true);
  }

  public void Reposition(bool justSpawnedIn = false)
  {
    if (!this._setup || !this._owner)
      return;

    Vector2 oldSpritePosition = this._sprite.WorldBottomCenter;
    this._body.Position = this._owner.specRigidbody.Position;
    Vector2 newPos = this._body.Position.UnitPosition;
    this._sprite.SetSprite(this._owner.sprite.collection, this._owner.sprite.spriteId);
    this._sprite.FlipX = this._owner.sprite.FlipX;
    if (this._lastFlipX != this._sprite.FlipX)
    {
      this._lastFlipX = this._sprite.FlipX;
      if (this._lastFlipX)
        this._sprite.gameObject.transform.localPosition = new Vector3(this._sprite.GetUntrimmedBounds().size.x, 0f, 0f);
      else
        this._sprite.gameObject.transform.localPosition = Vector3.zero;
    }
    base.transform.position = newPos;
    this._room = this._body.Position.UnitPosition.GetAbsoluteRoom();
    if (!justSpawnedIn)
    {
      this._sprite.DuplicitousAfterImageTrail(oldSpritePosition, this._sprite.WorldBottomCenter, overridePath: GauntletPath.DUPLICITY);
      base.gameObject.Play("duplicitous_dash");
    }
    this._sprite.UpdateZDepth();
    Refresh();
  }

  private void Refresh()
  {
    this._timer = _ATTRACT_RATE;
    this._life = _MAX_LIFE;
    AttractNearbyEnemies();
  }

  private void AttractNearbyEnemies()
  {
    if (this._room == null)
      return;

    this._room.GetActiveEnemies(RoomHandler.ActiveEnemyType.All, ref _TempEnemies);
    for (int i = _TempEnemies.Count - 1; i >= 0; --i)
    {
      if (_TempEnemies[i].OverrideTarget == null)
        _TempEnemies[i].OverrideTarget = this._body;
    }
  }

  private void Update()
  {
    if (!this._setup)
      return;
    float dtime = BraveTime.DeltaTime;
    this._life -= dtime;
    if (this._life <= 0)
    {
      UnityEngine.Object.Destroy(base.gameObject);
      return;
    }
    if (this._life <= _FADE_TIME)
      this._sprite.renderer.material.SetFloat("_Fade", this._life / _FADE_TIME);
    this._timer -= dtime;
    if (this._timer > 0)
      return;
    this._timer = _ATTRACT_RATE;
    AttractNearbyEnemies();
  }
}
