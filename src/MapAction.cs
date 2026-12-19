
using Godot;

public class MapAction
{
  public MapActionType Type { get; }

  public Vector2I TargetCell { get; }

  public Vector2I[] Path { get; }

  public NeutralArmy AttackTarget { get; }

  public MapAction(MapActionType type, Vector2I targetCell, Vector2I[] path, NeutralArmy attackTarget = null)
  {
    Type = type;
    TargetCell = targetCell;
    Path = path;
    AttackTarget = attackTarget;
  }
}
