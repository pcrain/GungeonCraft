namespace CwaffingTheGungy;

public class GauntletChallengeController : MonoBehaviour
{
  public static GauntletChallengeController Instance {
    get {
      if (!_Instance)
        _Instance = new GameObject("GauntletChallengeControllerInstance").AddComponent<GauntletChallengeController>();
      return _Instance;
    }
  }

  private static GauntletChallengeController _Instance;

  private GauntletPath _activeChallenge = GauntletPath.NONE;

  public void BeginChallenge(GauntletPath challenge)
  {
    if (this._activeChallenge != GauntletPath.NONE)
      EndChallenge();
    this._activeChallenge = challenge;
    Lazy.DebugLog($"beginning gauntlet challenge {this._activeChallenge}");
    switch (this._activeChallenge)
    {
      case GauntletPath.ACUITY:
      {
        StaticReferenceManager.ProjectileAdded -= MakeEnemyProjectilesInvisible;
        StaticReferenceManager.ProjectileAdded += MakeEnemyProjectilesInvisible;
        CwaffEvents.OnBankBulletOwnerAssigned -= MakeEnemyProjectilesInvisible;
        CwaffEvents.OnBankBulletOwnerAssigned += MakeEnemyProjectilesInvisible;
        break;
      }
      default:
      {
        Lazy.DebugWarn("attempted to initiate an unknown gauntlet challenge, whoops");
        break;
      }
    }
  }

  public void EndChallenge()
  {
    Lazy.DebugLog($"ending gauntlet challenge {this._activeChallenge}");
    switch (this._activeChallenge)
    {
      case GauntletPath.ACUITY:
      {
        StaticReferenceManager.ProjectileAdded -= MakeEnemyProjectilesInvisible;
        CwaffEvents.OnBankBulletOwnerAssigned -= MakeEnemyProjectilesInvisible;
        break;
      }
      default:
      {
        break;
      }
    }
  }

  private void MakeEnemyProjectilesInvisible(Projectile p)
  {
    if (p && p.Owner is not PlayerController)
      p.gameObject.GetOrAddComponent<EnemyProjectileHider>();
  }

  private void Start()
  {
    if (_Instance == null)
      _Instance = this;
    else if (_Instance != this)
    {
      Lazy.DebugWarn("attempted to create a GauntletChallengeController while one was already active, whoops");
      UnityEngine.Object.Destroy(base.gameObject);
      return;
    }
  }

  private void Update()
  {

  }

  private void OnDestroy()
  {

  }

  private class EnemyProjectileHider : MonoBehaviour
  {
    private bool _wasRendering = false;
    private Projectile _proj;
    private tk2dBaseSprite _sprite;
    private Renderer _renderer;

    private void Start()
    {
      this._proj = base.gameObject.GetComponent<Projectile>();
      if (!this._proj)
      {
        UnityEngine.Object.Destroy(this);
        return;
      }
      Lazy.DebugConsoleLog($"proj cretaed");
      this._sprite = this._proj.sprite;
      if (this._sprite)
      {
        this._wasRendering = true;
        this._renderer = this._sprite.renderer;
        this._renderer.enabled = false;
      }
    }

    private void Update()
    {
      if (this._renderer.enabled)
      {
        this._wasRendering = true;
        this._renderer.enabled = false;
      }
    }

    private void DoCleanup()
    {
      if (this._wasRendering && this._renderer)
        this._renderer.enabled = true;
    }

    private void OnDisable()
    {
      DoCleanup();
      UnityEngine.Object.Destroy(this);
    }

    private void OnDestroy()
    {
      DoCleanup();
    }
  }
}
