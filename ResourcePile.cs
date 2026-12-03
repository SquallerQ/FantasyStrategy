using Godot;

public partial class ResourcePile : MapObject
{
  [Export]
  public ResourceType Type { get; set; } = ResourceType.Gold;

  [Export]
  public int Amount { get; set; } = 500;

  [Export]
  public Texture2D Icon { get; set; }

  public override void _Ready()
  {
    Sprite2D sprite = GetNode<Sprite2D>("Sprite2D");

    sprite.Texture = Icon;
  }
  public override void Interact(PlayerResources resources)
  {
    
    resources.AddResource(Type, Amount);

    GD.Print($"Collected {Amount} {Type}");

    QueueFree();
  }
}
