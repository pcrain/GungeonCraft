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
    const float SAFE_DIST_SQR = 49.0f;
    const int MAX_RETRIES = 20;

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
    float bestSqrDist = 0.0f;
    for (int i = 0; i < MAX_RETRIES; ++i)
    {
      Vector2? maybeNewPosition = this._enemy.GetRandomPositionForActor();
      if (maybeNewPosition is not Vector2 validPosition)
        continue;
      // on the off chance we can't find a perfectly safe distance to the player, keep track of our best one
      float sqrDistToPlayer = (validPosition - oldPosition).sqrMagnitude;
      if (sqrDistToPlayer < bestSqrDist)
        continue;
      bestSqrDist = sqrDistToPlayer;
      newPosition = validPosition;
      if (sqrDistToPlayer > SAFE_DIST_SQR)
        break;
    }
    if (newPosition == oldPosition)
      return;
    this._enemy.transform.position = newPosition;
    body.Reinitialize();
    body.CorrectForWalls(andRigidBodies: true);
    Vector2 newSpritePosition = spritePosition + (newPosition - oldPosition);
    sprite.DuplicitousAfterImageTrail(spritePosition, newSpritePosition, optionalPalette: this._enemy.optionalPalette);
    base.gameObject.Play("alacritous_dash");
  }
}
