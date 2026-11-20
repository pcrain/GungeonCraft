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
    Vector2 playerPos = GameManager.Instance.BestActivePlayer.CenterPosition;
    Vector2 newPosition = oldPosition;
    for (int i = 0; i < 10; i++)
    {
      if ((newPosition - oldPosition).sqrMagnitude > SAFE_DIST_SQR && (newPosition - playerPos).sqrMagnitude > SAFE_DIST_SQR)
        break;
      newPosition = room.GetRandomVisibleClearSpot(2, 2).ToVector2();
    }
    Vector2 spritePosition = sprite.WorldBottomCenter;
    Vector2 newSpritePosition = spritePosition + (newPosition - oldPosition);
    sprite.DuplicitousAfterImageTrail(spritePosition, newSpritePosition, optionalPalette: this._enemy.optionalPalette);
    body.Position = new Position(newPosition);
    body.CorrectForWalls();
    base.gameObject.Play("alacritous_dash");
  }
}
