namespace CwaffingTheGungy;

public static class GauntletHelpers
{
    public static bool IsInGauntlet(this GameManager gm)
    {
      return gm && gm.Dungeon is Dungeon dungeon && dungeon.name.StartsWith(GauntletDungeon.INTERNAL_NAME);
    }

    public static bool IsBuildingGauntlet(this LoopFlowBuilder builder)
    {
      return (builder.m_flow != null && builder.m_flow.name != null && builder.m_flow.name.Contains(GauntletDungeon.INTERNAL_NAME));
    }

    public static void SetUpConduitGunShaders(this tk2dBaseSprite sprite, bool visible, Color accentColor, Color conduitColor, float timeOffset = 0.0f)
    {
        sprite.usesOverrideMaterial = true;
        Material mat = sprite.renderer.material;
        mat.shader = CwaffShaders.ConduitGunShader;
        mat.SetColor("_EmissiveColor", accentColor);
        mat.SetColor("_ConduitColor", conduitColor);
        mat.SetFloat("_StrobeSpacing", sprite.GetBounds().size.x + 1.25f);
        mat.SetFloat("_StrobeWidth", 0.75f);
        mat.SetFloat("_StrobeInterval", GauntletPedestal._STROBE_INTERVAL);
        mat.SetFloat("_TimeOffset", timeOffset);
        if (visible)
        {
          mat.SetFloat("_EmissionPower", 200.0f);
          mat.SetFloat("_Visible", 1f);
        }
        else
        {
          mat.SetFloat("_EmissionPower", 20.0f);
          mat.SetFloat("_Visible", 0f);
        }
    }

    public static void SetUpConduitConnectorMaterial(this tk2dBaseSprite connector, Color conduitColor)
    {
      connector.SetUpConduitGunShaders(false, Color.white, conduitColor);
      Material connectorMat = connector.renderer.material;
      connectorMat.SetFloat("_IsOverlay", 1f);
      connectorMat.SetFloat("_BlackIsTransparent", 1f);
      connectorMat.SetFloat("_RotateOverlay", 1f);
      connectorMat.SetFloat("_StrobeInterval", 0.2f);
      connectorMat.SetFloat("_StrobeSpacing", 4.0f);
      connectorMat.SetFloat("_StrobeWidth", 2.0f);
      connectorMat.SetFloat("_OverlayVisibility", 0.0f);
      connectorMat.SetTexture("_CircuitTexture", CwaffShaders.CircuitTexture);
    }

    internal static Color _CurrentGauntletShaderColor;

    internal static void ApplyGauntletShaderInternal(this tk2dBaseSprite sprite)
    {
        sprite.usesOverrideMaterial = true;
        float width = sprite.GetBounds().size.x;
        Material mat = sprite.renderer.material;
        mat.shader = CwaffShaders.ConduitGunShader;
        mat.SetFloat("_Visible", 1.0f);
        mat.SetFloat("_IsOverlay", 1f);
        mat.SetFloat("_OverlayVisibility", 0.125f);
        mat.SetFloat("_StrobeSpacing", width * 2);
        mat.SetFloat("_StrobeWidth", width * 1.25f);
        mat.SetFloat("_StrobeInterval", 1.25f);
        mat.SetFloat("_EmissionPower", 5.0f);
        mat.SetFloat("_TimeOffset", 2f * UnityEngine.Random.value);
        mat.SetTexture("_CircuitTexture", CwaffShaders.CircuitTexture);
        mat.SetColor("_ConduitColor", _CurrentGauntletShaderColor);
    }

    internal static void ApplyGauntletShaderInternal(this tk2dBaseSprite sprite, GauntletPath? overridePath)
    {
      if (!overridePath.HasValue)
      {
        sprite.ApplyGauntletShaderInternal();
        return;
      }
      Color oldColor = _CurrentGauntletShaderColor;
      _CurrentGauntletShaderColor = GauntletPathData.Data[(int)overridePath.Value].conduitColor;
      sprite.ApplyGauntletShaderInternal();
      _CurrentGauntletShaderColor = oldColor;
    }

    public static void ApplyGauntletShader(this AIActor enemy, GauntletPath path)
    {
      _CurrentGauntletShaderColor = GauntletPathData.Data[(int)path].conduitColor;
      enemy.ApplyShader(includeHands: true, includeGun: true, shaderFunc: ApplyGauntletShaderInternal);
      enemy.StartCoroutine(DelayedOutline(enemy.sprite));
      static IEnumerator DelayedOutline(tk2dBaseSprite sprite)
      {
        yield return null; // avoids a bug where the initial wave of enemies in a room don't have outlines
        SpriteOutlineManager.AddOutlineToSprite(sprite, Color.black);
      }
    }

    public static void DuplicitousAfterImageTrail(this tk2dBaseSprite sprite, Vector2 start, Vector2 end,
      Anchor anchor = Anchor.LowerCenter, Texture2D optionalPalette = null, GauntletPath? overridePath = null)
    {
      const float LIFETIME = 0.5f;

      float spriteWidth = sprite.GetBounds().size.x;
      Vector2 delta = end - start;
      float mag = delta.magnitude;
      int numSprites = Mathf.FloorToInt(mag / spriteWidth);
      Vector2 gap = delta / numSprites;
      for (int i = 0; i < numSprites; ++i)
      {
        float alpha = (float)(i + 1) / numSprites;
        tk2dBaseSprite newSprite = sprite.DuplicateInWorld(optionalPalette: optionalPalette, copyShader: true, purelyVisual: true);
        newSprite.ApplyGauntletShaderInternal(overridePath);
        newSprite.PlaceAtPositionByAnchor(start + i * gap, anchor);
        // NOTE: this fixes the trails being slightly washed out in high lighting, but can also look stupid if the offset is wrong,
        //       and the correct offset varies from sprite to sprite
        // SpriteOutlineManager.AddOutlineToSprite(newSprite, Color.black, zOffset: 1.5f);
        newSprite.StartCoroutine(Flicker(newSprite, alpha * LIFETIME, alpha));
      }

      static IEnumerator Flicker(tk2dBaseSprite sprite, float fadeTime, float startAlpha)
      {
          Material mat = sprite.renderer.material;
          // mat.SetFloat("_EmissionPower", 0.0f);
          for (float timer = fadeTime; timer >= 0; timer -= BraveTime.DeltaTime)
          {
              mat.SetFloat(CwaffVFX._FadeId, (timer / fadeTime) * startAlpha);
              yield return null;
          }
          sprite.ReturnDupedSprite();
          yield break;
      }
    }

    public static float GauntletRewardWeightFromQuality(this PickupObject pickup)
    {
      return (pickup.quality) switch // TODO: tweak these numbers
      {
        ItemQuality.S => 0.1f,
        ItemQuality.A => 0.2f,
        ItemQuality.B => 0.3f,
        ItemQuality.C => 0.6f,
        ItemQuality.D => 1.0f,
        _ => 1.0f,
      };
    }
}
