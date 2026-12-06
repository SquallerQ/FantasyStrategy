using Godot;
using System.Threading.Tasks;

public partial class GoldPile : MapObject
{
  [Export]
  public int Amount { get; set; } = 500;

  public override void _Draw()
  {
    DrawCircle(new Vector2(-7, 3), 6, Colors.Goldenrod);
    DrawCircle(new Vector2(7, 3), 6, Colors.Goldenrod);
    DrawCircle(new Vector2(0, -4), 6, Colors.Gold);

    DrawCircle(new Vector2(-7, 2), 3, Colors.Khaki);
    DrawCircle(new Vector2(7, 2), 3, Colors.Khaki);
    DrawCircle(new Vector2(0, -5), 3, Colors.Khaki);
  }

  public override Task InteractAsync(PlayerResources resources, Hero hero)
  {
    resources.AddResource(ResourceType.Gold, Amount);

    GD.Print($"Collected {Amount} gold");

    QueueFree();

    return Task.CompletedTask;
  }
}
