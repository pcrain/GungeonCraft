namespace CwaffingTheGungy;

public class DextrousShadow : MonoBehaviour
{
  private const float _FPS            = 60f;
  private const float _STEP           = 1f / _FPS;
  private const float _DELAY          = 2.0f;
  private const float _NUM_STEPS      = _FPS * _DELAY;
  private const float _SHOT_TIMER     = 0.6f;
  private const float _SHOT_SPEED     = 12.0f;
  private const float _FADE_TIME      = 1.0f;
  private const float _FADE_STEPS     = _FADE_TIME * _FPS;
  private const float _SPAWN_SQR_DIST = 16.0f;

  private static List<DextrousShadow> _ExtantShadows = new();
  private static GameObject _Projectile              = null;

  private bool _visible                = false;
  private PlayerController _target     = null;
  private tk2dSprite _sprite           = null;
  private tk2dSpriteAnimator _animator = null;
  private List<Vector2> _positions     = null;
  private int _step                    = 0;
  private float _nextTime              = 0.0f;
  private Vector2 _lastPos             = default;
  private float _nextShot              = 0.0f;
  private Material _mat                = null;

  public static void Create()
  {
    if (_Projectile == null)
      _Projectile = EnemyDatabase.GetOrLoadByGuid(Enemies.RedShotgunKin).bulletBank.GetBullet("default").BulletObject;
    for (int i = 0; i < GameManager.Instance.AllPlayers.Length; i++)
      Create(GameManager.Instance.AllPlayers[i]);
  }

  public static void Create(PlayerController target)
  {
    GauntletChallengeController.Instance.StartCoroutine(CreateIE(target));

    static IEnumerator CreateIE(PlayerController target)
    {
        if (!target || target.IsGhost || target.healthHaver is not HealthHaver hh || hh.IsDead)
          yield break;

        foreach (DextrousShadow extantShadow in _ExtantShadows)
          if (extantShadow._target == target)
            yield break; // already have a shadow

        // wait for the player to get sufficiently far from the entrance before spawning in
        Vector2 enterPos = target.CenterPosition;
        while (true)
        {
          if (!target || target.IsGhost || !hh || hh.IsDead)
            yield break;
          if ((target.CenterPosition - enterPos).sqrMagnitude >= _SPAWN_SQR_DIST)
          {
            // Lazy.DebugConsoleLog($"sufficiently far");
            break;
          }
          yield return null;
        }

        float now = BraveTime.ScaledTimeSinceStartup;
        DextrousShadow shadow = new GameObject("dextrous shadow").AddComponent<DextrousShadow>();
        shadow._target = target;
        shadow._positions = new List<Vector2>((int)_NUM_STEPS);
        shadow._nextTime = now + _STEP;
        shadow._sprite = shadow.gameObject.AddComponent<tk2dSprite>();
        shadow._sprite.SetSprite(target.sprite.collection, target.sprite.spriteId);
        // shadow._sprite.renderer.enabled = false;
        shadow._animator = shadow.gameObject.AddComponent<tk2dSpriteAnimator>();
        shadow._animator.sprite = shadow._sprite;
        shadow._animator.Library = shadow.gameObject.AddComponent<tk2dSpriteAnimation>();
        shadow._animator.Library.clips = target.spriteAnimator.Library.clips;
        shadow._animator.playAutomatically = true;
        shadow._sprite.ApplyGauntletShaderInternal();
        shadow._nextShot = now + _SHOT_TIMER;
        Material mat = shadow._mat = shadow._sprite.renderer.material;
        mat.SetFloat("_Visible", 0.0f);
        mat.SetFloat("_OverlayVisibility", 0.5f);
        mat.SetFloat("_Fade", 0.0f);
        shadow.gameObject.SetLayerRecursively(LayerMask.NameToLayer("BG_Critical"));
        _ExtantShadows.Add(shadow);

    }

  }

  private void OnDestroy()
  {
    _ExtantShadows.Remove(this);
    if (this._sprite)
    {
      tk2dBaseSprite dupeSprite = this._sprite.DuplicateInWorld(copyShader: true);
      dupeSprite.StartCoroutine(ShimmerOut(dupeSprite, 0.5f));
    }

    static IEnumerator ShimmerOut(tk2dBaseSprite sprite, float shimmerTime)
    {
      Vector2 basePos = sprite.WorldBottomCenter;
      Material mat = sprite.renderer.material;
      mat.SetFloat("_Fade", 1.0f);
      for (float elapsed = 0f; elapsed < shimmerTime; elapsed += BraveTime.DeltaTime)
      {
          float alpha = 1f - elapsed / shimmerTime;
          mat.SetFloat("_Fade", alpha);
          float amp = 0.25f * Ease.InQuad((1f - alpha));
          sprite.PlaceAtRotatedPositionByAnchor(basePos + new Vector2(amp * Mathf.Sin(100f * BraveTime.ScaledTimeSinceStartup), 0.0f), Anchor.LowerCenter);
          yield return null;
      }
      UnityEngine.Object.Destroy(sprite.gameObject);
    }
  }

  private void ShimmerIn(float alpha)
  {
    float amp = 0.25f * Ease.InQuad((1f - alpha));
    this._mat.SetFloat("_Fade", alpha);
    this._sprite.PlaceAtRotatedPositionByAnchor(this._positions[0] + new Vector2(amp * Mathf.Sin(100f * BraveTime.ScaledTimeSinceStartup), 0.0f), Anchor.LowerCenter);
  }

  private void ShadowStep()
  {
    int prevStep = this._step;
    this._step = (this._step + 1) % (int)_NUM_STEPS;
    this._nextTime += _STEP;
    Vector2 targetPos = this._target.sprite.WorldBottomCenter;

    int numSteps = this._positions.Count;
    if (numSteps <= prevStep)
    {
      int stepsToGo = (int)_NUM_STEPS - numSteps;
      if (stepsToGo <= (int)_FADE_STEPS)
      {
        float alpha = 1f - (stepsToGo / _FADE_STEPS);
        ShimmerIn(alpha);
      }
      this._positions.Add(targetPos);
      return;
    }

    if (!this._visible)
    {
      this._visible = true;
      this._mat.SetFloat("_Fade", 1.0f);
    }

    Vector2 newPos = this._positions[prevStep];

    float angleToPlayer = (targetPos - base.transform.position.XY()).ToAngle();
    bool moved = this._lastPos != newPos;
    string anim = GetShadowAnimationName(moved, angleToPlayer);
    this._sprite.FlipX = Mathf.Abs(angleToPlayer.Clamp180()) > 90f;
    this._animator.PlayIfNotPlaying(anim);
    this._sprite.PlaceAtRotatedPositionByAnchor(newPos, Anchor.LowerCenter);
    this._lastPos = newPos;
    this._positions[prevStep] = targetPos;
  }

  private void Update()
  {
    if (!this._target || !this._target.IsInCombat || this._target.healthHaver is not HealthHaver hh || !hh.IsAlive || this._target.IsGhost || !this._target.sprite)
    {
      UnityEngine.Object.Destroy(base.gameObject);
      return;
    }

    float now = BraveTime.ScaledTimeSinceStartup;
    while (now > this._nextTime)
      ShadowStep();
    if (!this._visible || !this._sprite)
      return;

    // make movement a bit less jittery
    float smooth = 1f - ((this._nextTime - now) / _STEP);
    this._sprite.PlaceAtRotatedPositionByAnchor(Vector2.Lerp(this._lastPos, this._positions[this._step], smooth), Anchor.LowerCenter);

    // collide with player if they're close enough // NOTE: disabled for now because it's more annoying than it needs to be
    // if (targetDelta.sqrMagnitude < 0.5f)
    //   hh.ApplyDamage(0.5f, Vector2.zero, "Dextrous Shadow", damageTypes: CoreDamageTypes.None, damageCategory: DamageCategory.Unstoppable,
    //     ignoreInvulnerabilityFrames: true);

    // shoot the player depending on the shot clock
    if (now >= this._nextShot)
    {
      this._nextShot = now + _SHOT_TIMER;
      if (!Lazy.DeterminePerfectAngleToShootAt(this._sprite.WorldCenter, this._target.sprite.WorldCenter, this._target.Velocity.ZeroIfNan(), _SHOT_SPEED, out float perfectAngle, out float t, adjustForTurboMode: true))
      {
        Vector2 targetDelta = this._target.sprite.WorldBottomCenter - this._sprite.WorldBottomCenter;
        perfectAngle = targetDelta.ToAngle();
      }
      Projectile newProj = SpawnManager.SpawnProjectile(_Projectile, this._sprite.WorldCenter, perfectAngle.EulerZ()).GetComponent<Projectile>();
      newProj.SetSpeed(_SHOT_SPEED);
      newProj.IgnoreTileCollisionsFor(0.25f);
    }
  }

  private static string GetShadowAnimationName(bool moved, float gunAngle)
  {
    string animName = string.Empty;
    float num = 155f;
    float num2 = 25f;
    float num3 = 120f;
    float num4 = 60f;
    float num5 = -60f;
    float num6 = -120f;
    bool facingUp = gunAngle <= num && gunAngle >= num2;
    if (!moved)
    {
      if (facingUp)
      {
        if (gunAngle < num3 && gunAngle >= num4)
          animName = "idle_backward";
        else
          animName = "idle_bw";
      }
      else if (gunAngle <= num5 && gunAngle >= num6)
        animName = "idle_forward";
      else
        animName = "idle";
    }
    else if (facingUp)
    {
      animName = "run_right_bw";
      if (gunAngle < num3 && gunAngle >= num4)
        animName = "run_up";
    }
    else
    {
      animName = "run_right";
      if (gunAngle <= num5 && gunAngle >= num6)
        animName = "run_down";
    }
    return animName;
  }
}
