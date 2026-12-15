using System.Dynamic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Scripts.GameComponents;

public interface ISprite
{
    public Texture2D Texture { get; set; }
    public Vector2 CurrentPosition { get; set; }
    public Rectangle CurrentRegion { get; set; }
    public Color Color { get; set; }
    public float Rotation { get; set; }
    public Vector2 Origin => new Vector2(CurrentRegion.Width / 2, CurrentRegion.Height / 2);
    public float Scale { get; set; }
    public SpriteEffects Effects { get; set; }
    public float LayerDepth { get; set; }

    public int Duration { get; set; }
    public string IdleName { get; set; }
    public bool IsFinished { get; }
    void Update(int dtMs);
    void Draw(SpriteBatch sb);
    void SetState(string name);
    void SetTargetPosition(Vector2 position);
    StaticSprite ConvertToStatic(string name);
    AnimatedSprite ConvertToAnimated(string name);
    void ResizeSprite(float ratio, float oldOffsetX, float oldOffsetY, float newOffsetX, float newOffsetY);

}