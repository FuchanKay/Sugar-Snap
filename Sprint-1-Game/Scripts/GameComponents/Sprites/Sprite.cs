using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Scripts.GameComponents;

public abstract class Sprite(ITextureAtlas textureAtlas) : ISprite
{
    // DRAW VARIABLES
    protected ITextureAtlas TexAtlas => textureAtlas;
    public Texture2D Texture { get; set; }
    public Vector2 CurrentPosition { get; set; }
    protected Vector2 TargetPosition { get; set; }
    public Rectangle CurrentRegion { get; set; }
    public Color Color { get; set; } = Color.White;
    public float Rotation { get; set; } = 0f;
    public Vector2 Origin => new Vector2(CurrentRegion.Width / 2, CurrentRegion.Height / 2);
    public float Scale { get; set; }
    public SpriteEffects Effects { get; set; } = SpriteEffects.None;
    public float LayerDepth { get; set; } = 0f;

    // UPDATE VARIABLES
    public virtual int Duration { get; set; }
    protected int Elapsed;
    protected Vector2 StartPosition;
    protected readonly float Complete = 1.0f;

    public string IdleName { get; set; }
    public abstract bool IsFinished { get; protected set; }

    public abstract void Update(int dtMs);
    public abstract void SetState(string name);

    public void SetTargetPosition(Vector2 position)
    {
        TargetPosition = position;
        StartPosition = CurrentPosition;
    }

    public void Draw(SpriteBatch sb)
    {
        sb.Draw(Texture, CurrentPosition, CurrentRegion, Color, Rotation, Origin, Scale, Effects, LayerDepth);
    }

    public StaticSprite ConvertToStatic(string name)
    {
        StaticSprite staticSprite = new(textureAtlas);
        staticSprite.SetState(name);
        staticSprite.CurrentPosition = CurrentPosition;
        staticSprite.TargetPosition = TargetPosition;
        staticSprite.StartPosition = StartPosition;
        staticSprite.IdleName = IdleName;
        staticSprite.Texture = Texture;
        staticSprite.Scale = Scale;
        staticSprite.LayerDepth = LayerDepth;
        return staticSprite;
    }

    public AnimatedSprite ConvertToAnimated(string name)
    {
        AnimatedSprite animatedSprite = new(textureAtlas);
        animatedSprite.SetState(name);
        animatedSprite.CurrentPosition = CurrentPosition;
        animatedSprite.TargetPosition = TargetPosition;
        animatedSprite.StartPosition = StartPosition;
        animatedSprite.IdleName = IdleName;
        animatedSprite.Texture = Texture;
        animatedSprite.Scale = Scale;
        animatedSprite.LayerDepth = LayerDepth;
        return animatedSprite;
    }

    
    public void ResizeSprite(float ratio, float oldOffsetX, float oldOffsetY, float newOffsetX, float newOffsetY)
    {
        
        var newCurrentX = TransfromCoordinateValue(CurrentPosition.X, ratio, oldOffsetX, newOffsetX);
        var newCurrentY = TransfromCoordinateValue(CurrentPosition.Y, ratio, oldOffsetY, newOffsetY);
        var newTargetX = TransfromCoordinateValue(TargetPosition.X, ratio, oldOffsetX, newOffsetX);
        var newTargetY = TransfromCoordinateValue(TargetPosition.Y, ratio, oldOffsetY, newOffsetY);
        var newStartX = TransfromCoordinateValue(StartPosition.X, ratio, oldOffsetX, newOffsetX);
        var newStartY = TransfromCoordinateValue(StartPosition.Y, ratio, oldOffsetY, newOffsetY);

        CurrentPosition = new Vector2(newCurrentX, newCurrentY);
        TargetPosition = new Vector2(newTargetX, newTargetY);
        StartPosition = new Vector2(newStartX, newStartY);
        Scale *= ratio;
    }

    private float TransfromCoordinateValue(float value, float ratio, float oldOffset, float newOffset)
    {
        return newOffset + (value - oldOffset) * ratio;
    }
}