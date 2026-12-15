using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Scripts.GameComponents;

public class FogManager
{
    private ISprite PlayerSprite;
    private Effect FogOfWarEffect;
    private Color[] ExploredPixels = [];
    private float Radius;
    private float FadeWidth;
    private bool LeaveTrail = false;
    private List<Vector2> RevealPositions = [];
    #nullable enable
    private int ToggleableCount = 0;
    private const int MaxToggleables = 50;
    private readonly Vector2[] ToggleablePositions = new Vector2[MaxToggleables]; 
    private float ToggleableRadius;
    private Texture2D? ExploredMask;
    private Vector2? LastRecordedPosition;
    private bool LightsOn;

    public void Init(ISprite playerSprite, Effect fogOfWarEffect, bool leaveTrail, List<Vector2> revealPositions, List<Vector2> toggleablePositions)
    {
        PlayerSprite = playerSprite;
        LastRecordedPosition = null;
        FogOfWarEffect = fogOfWarEffect;
        LeaveTrail = leaveTrail;
        RevealPositions = revealPositions;
        ExploredMask = null;
        Radius = 85f;
        ToggleableRadius = 60f;
        if(PlayerSprite != null) {
            Radius *= PlayerSprite.Scale;
            ToggleableRadius *= PlayerSprite.Scale;
        }
        FadeWidth = Radius/3f;
        ToggleLightedPositions(toggleablePositions, false);
    }

    public void Update(ISprite playerSprite)
    {
        PlayerSprite = playerSprite;
    }

    public void Draw(SpriteBatch sb)
    {
        if(PlayerSprite == null) return;

        var viewport = sb.GraphicsDevice.Viewport;
        if(ExploredMask == null)
        {
            ExploredMask = new Texture2D(sb.GraphicsDevice, viewport.Width, viewport.Height);
            ExploredPixels = new Color[viewport.Width * viewport.Height];
            ExploredMask.SetData(ExploredPixels);
            foreach (var position in RevealPositions)
                RevealPosition(position, viewport.Width, viewport.Height); 
        }
        if (LeaveTrail) RevealPosition(PlayerSprite.CurrentPosition, viewport.Width, viewport.Height);
        FogOfWarEffect.Parameters["ExploredTexture"].SetValue(ExploredMask);
        FogOfWarEffect.Parameters["PlayerPosition"].SetValue(PlayerSprite.CurrentPosition);
        FogOfWarEffect.Parameters["ScreenSize"].SetValue(new Vector2(viewport.Width, viewport.Height));
        FogOfWarEffect.Parameters["Radius"].SetValue(Radius);
        FogOfWarEffect.Parameters["FadeWidth"].SetValue(FadeWidth);

        // toggleable parameters
        FogOfWarEffect.Parameters["ToggleablePositions"].SetValue(ToggleablePositions);
        FogOfWarEffect.Parameters["ToggleableCount"].SetValue(ToggleableCount);
        FogOfWarEffect.Parameters["ToggleableRadius"].SetValue(ToggleableRadius);

        sb.End();

        sb.Begin(SpriteSortMode.FrontToBack, BlendState.AlphaBlend, effect: FogOfWarEffect);
        sb.Draw(
        ExploredMask,
        new Rectangle(0, 0, viewport.Width, viewport.Height),
        null,
        Color.Black,
        0f,
        Vector2.Zero,
        SpriteEffects.None,
        0.95f);
        sb.End();

        sb.Begin(SpriteSortMode.FrontToBack);
    }

    /*
    Toggles "light" on or off at specified positions
    */
    public void ToggleLightedPositions(List<Vector2> togglePositions, bool lightsOn)
    {
        ToggleableCount = 0;
        if (!lightsOn) {
            LightsOn = false;
            return;
        }

        LightsOn = true;
        foreach (var pos in togglePositions)
        {
            ToggleablePositions[ToggleableCount] = pos;
            ToggleableCount++;
            if(ToggleableCount > MaxToggleables) break;
        }
    }
    public void ResetExploredArea()
    {
        ExploredMask = null;
        LastRecordedPosition = null;
    }

    public void ResizeFog(List<Vector2> revealPositions, List<Vector2> togglePositions)
    {
        ExploredMask?.Dispose();
        ExploredMask = null;
        LastRecordedPosition = null;
        Radius = 85f;
        ToggleableRadius = 60f;
        if(PlayerSprite != null) {
            Radius *= PlayerSprite.Scale;
            ToggleableRadius *= PlayerSprite.Scale;
        }
        FadeWidth = Radius/3f;
        RevealPositions = revealPositions;
        ToggleLightedPositions(togglePositions, LightsOn);
    }

    private void RevealPosition(Vector2 center, int width, int height)
    {
        if (LastRecordedPosition == center) return;

        int left = Math.Max(0, (int)(center.X - Radius - FadeWidth));
        int right = Math.Min(width - 1, (int)(center.X + Radius + FadeWidth));
        int top = Math.Max(0, (int)(center.Y - Radius - FadeWidth));
        int bottom = Math.Min(height - 1, (int)(center.Y + Radius + FadeWidth));

        for (int y = top; y <= bottom; y++)
        {
            for (int x = left; x <= right; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center);
                float visibility = 1f - MathHelper.Clamp((distance - Radius) / FadeWidth, 0f, 1f);

                int index = y * width + x;
                byte value = (byte)(visibility * 255);

                if (value > ExploredPixels[index].R)
                    ExploredPixels[index] = new Color(value, value, value, (byte)255);
            }
        }

        ExploredMask.SetData(ExploredPixels);
        LastRecordedPosition = center;
    }
}