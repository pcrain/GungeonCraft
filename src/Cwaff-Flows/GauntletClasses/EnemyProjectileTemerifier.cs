namespace CwaffingTheGungy;

// REFACTOR: two lines of code and this can just apply any arbitrary shader
public class EnemyProjectileTemerifier : MonoBehaviour
{
  private Projectile _proj;
  private tk2dBaseSprite _sprite;
  private Shader _oldShader;
  private Material _mat;

  private void Start()
  {
    this._proj = base.gameObject.GetComponent<Projectile>();
    if (!this._proj)
    {
      UnityEngine.Object.Destroy(this);
      return;
    }
    this._sprite = this._proj.sprite;
    if (this._sprite)
    {
      this._sprite.usesOverrideMaterial = true;
      this._mat = this._sprite.renderer.material;
      this._oldShader = this._mat.shader;
      this._mat.shader = CwaffShaders.GauntletStrongBulletShader;
    }
  }

  private void Update()
  {
    if (this._mat && this._mat.shader != CwaffShaders.GauntletStrongBulletShader)
      this._mat.shader = CwaffShaders.GauntletStrongBulletShader;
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
