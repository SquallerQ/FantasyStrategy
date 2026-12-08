using Godot;
using System.Threading.Tasks;

public abstract partial class MapObject : Node2D
{
  public virtual bool RequiresStop => false;
  public virtual bool BlocksMovement => false;

  public abstract Task InteractAsync(PlayerResources resources, Hero hero);
}
