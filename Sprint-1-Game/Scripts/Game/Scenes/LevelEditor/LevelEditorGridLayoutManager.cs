using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Scripts.Game;

public class LevelEditorGridLayoutManager
{
    private LevelContext LevelContext;
    private int LevelAreaWidth;
    private int LevelAreaHeight;
    private int OffsetX = 160;
    private int OffsetY = 160;

    public void Init(int HUDBoundary)
    {
        LevelAreaWidth = HUDBoundary - OffsetX;
        LevelAreaHeight = 720 - OffsetY;
    }
    public void LevelLayout(LevelContext context)
    {
        LevelContext = context;
        float levelWidthPx = LevelContext.LevelWidth * LevelContext.RawSpriteWidthPx;
        float levelHeightPx = LevelContext.LevelHeight * LevelContext.RawSpriteHeightPx;
        ScaleLevel(levelWidthPx, levelHeightPx);
        SetLevelOffset(levelWidthPx, levelHeightPx);
    }
    private void SetLevelOffset(float levelWidthPx, float levelHeightPx)
    {
        LevelContext.PuzzleOffsetX = OffsetX + (int)Math.Floor((LevelAreaWidth - levelWidthPx * LevelContext.GridScale) / 2f);
        LevelContext.PuzzleOffsetY = OffsetY + (int)Math.Floor((LevelAreaHeight - levelHeightPx * LevelContext.GridScale) / 2f);;
    }
    private void ScaleLevel(float levelWidthPx, float levelHeightPx)
    {
        float scaleX = LevelAreaWidth/ levelWidthPx;
        float scaleY = LevelAreaHeight / levelHeightPx;
        LevelContext.GridScale = Math.Min(scaleX, scaleY);
    }
}