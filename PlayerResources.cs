
using Godot;
using System.Collections.Generic;

public partial class PlayerResources : Node
{
  [Signal]
  public delegate void ResourcesChangedEventHandler();

  private readonly Dictionary<ResourceType, int> _resources = new()
    {
        { ResourceType.Gold, 0 },
        { ResourceType.Wood, 0 },
        { ResourceType.Ore, 0 }
    };

  public int GetAmount(ResourceType type)
  {
    return _resources[type];
  }

  public void AddResource(ResourceType type, int amount)
  {
    if (amount <= 0)
      return;

    _resources[type] += amount;

    EmitSignal(SignalName.ResourcesChanged);
  }
}
