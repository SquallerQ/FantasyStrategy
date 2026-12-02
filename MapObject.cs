using Godot;

public abstract partial class MapObject : Node2D
{
  public abstract void Interact(PlayerResources resources);
}