using Godot;

public partial class PathPreview : Node2D
{
  private TileMapLayer _ground;
  private Line2D _reachableLine;
  private Line2D _unreachableLine;

  public override void _Ready()
  {
    _ground = GetParent().GetNode<TileMapLayer>("Ground");

    _reachableLine = GetNode<Line2D>("ReachableLine");
    _unreachableLine = GetNode<Line2D>("UnreachableLine");
  }

  public void ShowPath(
      Vector2I[] path,
      int reachableIndex
  )
  {
    ClearPath();

    for (int i = 0; i < path.Length; i++)
    {
      Vector2 localPosition = _ground.MapToLocal(path[i]);
      Vector2 globalPosition = _ground.ToGlobal(localPosition);

      if (i <= reachableIndex)
      {
        _reachableLine.AddPoint(
            _reachableLine.ToLocal(globalPosition)
        );
      }

      if (i >= reachableIndex)
      {
        _unreachableLine.AddPoint(
            _unreachableLine.ToLocal(globalPosition)
        );
      }
    }
  }

  public void ClearPath()
  {
    _reachableLine.ClearPoints();
    _unreachableLine.ClearPoints();
  }
}
