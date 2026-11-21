namespace CwaffingTheGungy;

public class DuplicitousEnemy : MonoBehaviour
{
  private AIActor _original;
  private HealthHaver _originalHH;
  private AIActor _enemy;
  private bool _setup;

  public void Setup(AIActor original)
  {
    if (this._setup)
      return;
    this._original = original;
    this._originalHH = original.healthHaver;
    this._setup = true;
    this._enemy = base.gameObject.GetComponent<AIActor>();
    if (!this._enemy)
      return;
    this._enemy.IgnoreForRoomClear = true;
    if (this._enemy.specRigidbody)
      this._enemy.specRigidbody.AddCollisionLayerIgnoreOverride(CollisionMask.LayerToMask(CollisionLayer.Projectile));
  }

  private void Update()
  {
    if (!this._setup)
      return;
    if (GameManager.Instance.BestActivePlayer is not PlayerController player)
      return;
    if (player.IsInCombat && this._original.healthHaver && this._original.healthHaver.IsAlive)
      return;
    if (this._enemy.sprite)
      this._enemy.sprite.DuplicateInWorldAsMesh(optionalPalette: this._enemy.optionalPalette).Dissipate(time: 1.5f, amplitudeEnd: 5f, progressive: true);
    if (this._enemy.healthHaver)
      this._enemy.healthHaver.vulnerable = false;
    this._enemy.EraseFromExistence(suppressDeathSounds: true);
    UnityEngine.Object.Destroy(this);
  }
}
