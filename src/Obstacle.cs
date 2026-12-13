using Godot;
using System.Threading.Tasks;

public partial class Obstacle : MapObject
{
  public override bool BlocksMovement => true;
  public override bool HasInteraction => false;
  public override Task InteractAsync(PlayerResources resources, Hero hero)
  {
    return Task.CompletedTask;
  }
}
