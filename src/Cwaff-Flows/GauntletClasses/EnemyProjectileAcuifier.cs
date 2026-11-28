namespace CwaffingTheGungy;

public class EnemyProjectileAcuifier : MonoBehaviour
{
  private const float _HIDE_TIME = 0.125f;

  private Projectile _proj;
  private tk2dBaseSprite _sprite;
  private Shader _oldShader;
  private Material _mat;
  private float _timer;

  private void Start()
  {
    this._proj = base.gameObject.GetComponent<Projectile>();
    if (!this._proj)
    {
      UnityEngine.Object.Destroy(this);
      return;
    }
    this._timer = _HIDE_TIME;
    this._sprite = this._proj.sprite;
    if (this._sprite)
    {
      this._sprite.usesOverrideMaterial = true;
      this._mat = this._sprite.renderer.material;
      this._oldShader = this._mat.shader;
      this._mat.shader = ShaderCache.Acquire("Brave/Internal/SimpleAlphaFadeUnlit");
      // this._mat.SetFloat(CwaffVFX._EmissivePowerId, 1.0f);
      this._mat.SetFloat(CwaffVFX._FadeId, 1.0f);
    }
    if (base.gameObject.GetComponent<ProjectileTrailRendererController>() is ProjectileTrailRendererController trail)
    {
      trail.Stop();
      if (trail.trailRenderer is TrailRenderer tr)
        tr.enabled = false;
      if (trail.customTrailRenderer is CustomTrailRenderer ctr)
      {
        ctr.Clear();
        ctr.lifeTime = 0.0f;
        ctr.emit = false;
        ctr.enabled = false;
      }
      this._proj.TrailRendererController = null;
      UnityEngine.Object.Destroy(trail);
    }
  }

  private void Update()
  {
    this._timer -= BraveTime.DeltaTime;
    if (this._timer < 0)
      this._timer = 0.0f;
    this._mat.SetFloat(CwaffVFX._FadeId, this._timer / _HIDE_TIME);
  }

  private void DoCleanup()
  {
    if (this._mat)
      this._mat.shader = this._oldShader;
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
