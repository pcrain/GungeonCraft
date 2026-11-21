namespace CwaffingTheGungy;

public class AlacritousEnemy : MonoBehaviour
{
  private AIActor _enemy;
  private HealthHaver _hh;
  private bool _setup;
  private float _relocateHealth;
  private bool _didRelocate;

  public void Setup()
  {
    if (this._setup)
      return;
    this._enemy = base.gameObject.GetComponent<AIActor>();
    this._hh = this._enemy.healthHaver;
    if (!this._hh)
    {
      UnityEngine.Object.Destroy(this);
      return;
    }
    this._setup = true;
    this._relocateHealth = 0.5f * this._hh.currentHealth;
  }

  private void Update()
  {
    const float SAFE_DIST_SQR = 16.0f;
    if (!this._setup || this._didRelocate || this._hh.currentHealth > this._relocateHealth || this._hh.IsDead || this._enemy.IsGone)
      return;
    if (this._enemy.sprite is not tk2dSprite sprite || this._enemy.specRigidbody is not SpeculativeRigidbody body)
      return;
    this._didRelocate = true;
    Vector2 oldPosition = base.transform.position;
    RoomHandler room = oldPosition.GetAbsoluteRoom();
    if (room == null)
      return; // shouldn't happen, but you never know
    if (GameManager.Instance.BestActivePlayer is not PlayerController player)
      return;
    Vector2 playerPos = player.CenterPosition;
    Vector2 spritePosition = sprite.WorldBottomCenter;
    Vector2 newPosition = oldPosition;
    for (int i = 0; i < 5; ++i)
    {
      Vector2? maybeNewPosition = this._enemy.GetRandomPositionForActor();
      if (maybeNewPosition is not Vector2 validPosition)
        continue;
      if ((validPosition - oldPosition).sqrMagnitude < SAFE_DIST_SQR)
        continue;
      newPosition = validPosition;
      break;
    }
    if (newPosition == oldPosition)
      return;
    this._enemy.transform.position = newPosition;
    body.Reinitialize();
    Vector2 newSpritePosition = spritePosition + (newPosition - oldPosition);
    sprite.DuplicitousAfterImageTrail(spritePosition, newSpritePosition, optionalPalette: this._enemy.optionalPalette);
    base.gameObject.Play("alacritous_dash");
  }
}
