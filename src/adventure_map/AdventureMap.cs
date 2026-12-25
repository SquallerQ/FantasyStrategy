using Godot;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;

public partial class AdventureMap : Node
{
  private TileMapLayer _ground;
  private AStarGrid2D _pathfinder;
  private readonly Dictionary<Vector2I, MapObject> _mapObjects = new();
  private readonly Dictionary<Vector2I, MapObject> _interactionPoints = new();
  private PlayerResources _playerResources;

  private static readonly Vector2I[] NeighborDirections =
  {
        Vector2I.Up,
        Vector2I.Right,
        Vector2I.Down,
        Vector2I.Left
    };

  public override void _Ready()
  {
    _ground = GetParent().GetNode<TileMapLayer>("Ground");

    _playerResources = GetParent().GetNode<PlayerResources>("PlayerResources");

    SetupPathfinder();
    RegisterMapObjects();
  }
  private void SetupPathfinder()
  {
    _pathfinder = new AStarGrid2D();

    _pathfinder.Region = _ground.GetUsedRect();
    _pathfinder.CellSize = Vector2.One;
    _pathfinder.DiagonalMode = AStarGrid2D.DiagonalModeEnum.Never;

    _pathfinder.Update();

    foreach (Vector2I cell in _ground.GetUsedCells())
    {
      if (!IsTerrainWalkable(cell))
      {
        _pathfinder.SetPointSolid(cell, true);
      }
      else
      {
        _pathfinder.SetPointWeightScale(cell, GetMovementCost(cell));
      }
    }

    Rect2I region = _pathfinder.Region;

    for (int x = region.Position.X; x < region.End.X; x++)
    {
      for (int y = region.Position.Y; y < region.End.Y; y++)
      {
        Vector2I cell = new Vector2I(x, y);

        if (_ground.GetCellSourceId(cell) == -1)
          _pathfinder.SetPointSolid(cell, true);
      }
    }
  }

  private bool IsTerrainWalkable(Vector2I cell)
  {
    TileData tileData = _ground.GetCellTileData(cell);

    if (tileData == null)
      return false;

    return tileData.GetCustomData("walkable").AsBool();
  }
  public bool IsWalkable(Vector2I cell)
  {
    if (!IsTerrainWalkable(cell))
      return false;

    if (_mapObjects.TryGetValue(cell, out MapObject mapObject))
    {
      if (mapObject.BlocksMovement)
      {
        bool isInteractionPoint = mapObject.HasInteraction && mapObject.InteractionCell == cell;
        return isInteractionPoint;
      }
    }
    return true;
  }

  public int GetMovementCost(Vector2I cell)
  {
    TileData tileData = _ground.GetCellTileData(cell);

    if (tileData == null || !IsTerrainWalkable(cell))
      return int.MaxValue;

    return Mathf.Max(1, tileData.GetCustomData("movement_cost").AsInt32());
  }
  public Vector2I[] FindPath(Vector2I startCell, Vector2I targetCell)
  {
    if (!IsWalkable(startCell) || !IsWalkable(targetCell))
      return System.Array.Empty<Vector2I>();

    return _pathfinder.GetIdPath(startCell, targetCell).ToArray();
  }

  public int GetPathCost(Vector2I[] path)
  {
    if (path.Length == 0)
      return int.MaxValue;

    int totalCost = 0;

    for (int i = 1; i < path.Length; i++)
    {
      totalCost += GetMovementCost(path[i]);
    }

    return totalCost;
  }

  public MapObject GetMapObject(Vector2I cell)
  {
    _mapObjects.TryGetValue(cell, out MapObject mapObject);

    return mapObject;
  }

  public Vector2I[] FindAttackPath(Vector2I startCell, NeutralArmy target)
  {
    Vector2I[] bestPath = System.Array.Empty<Vector2I>();

    int bestCost = int.MaxValue;

    foreach (Vector2I direction in NeighborDirections)
    {
      Vector2I candidateCell = target.AnchorCell + direction;

      if (!IsWalkable(candidateCell))
        continue;

      Vector2I[] path = FindPath(startCell, candidateCell);

      if (path.Length == 0)
        continue;

      int cost = GetPathCost(path);

      if (cost < bestCost)
      {
        bestCost = cost;
        bestPath = path;
      }
    }

    return bestPath;
  }

  public bool CanAttack(Vector2I heroCell, NeutralArmy target)
  {
    if (!GodotObject.IsInstanceValid(target))
      return false;

    if (target.IsQueuedForDeletion())
      return false;

    if (GetMapObject(target.AnchorCell) != target)
      return false;

    Vector2I difference = target.AnchorCell - heroCell;

    int distance = Mathf.Abs(difference.X) + Mathf.Abs(difference.Y);

    return distance == 1;
  }

  public int GetReachablePathIndex(Vector2I[] path, int movementPoints)
  {
    if (path.Length == 0)
      return -1;

    int reachableIndex = 0;
    int remainingPoints = movementPoints;

    for (int i = 1; i < path.Length; i++)
    {
      int cost = GetMovementCost(path[i]);

      if (remainingPoints < cost)
        break;

      remainingPoints -= cost;
      reachableIndex = i;
    }

    return reachableIndex;
  }

  private void UpdateCellWalkability(Vector2I cell)
  {
    bool walkable = IsWalkable(cell);

    _pathfinder.SetPointSolid(cell, !walkable);
  }

  private void RegisterMapObjects()
  {
    Node2D mapObjects = GetParent().GetNode<Node2D>("MapObjects");

    foreach (Node child in mapObjects.GetChildren())
    {
      if (child is not MapObject mapObject)
        continue;

      Vector2 localPosition = _ground.ToLocal(mapObject.GlobalPosition);

      Vector2I anchorCell = _ground.LocalToMap(localPosition);

      RegisterMapObject(mapObject, anchorCell);
    }
  }


  private void RegisterMapObject(MapObject mapObject, Vector2I anchorCell)
  {
    HashSet<Vector2I> occupiedCells = new();

    foreach (Vector2I offset in mapObject.Footprint)
    {
      occupiedCells.Add(anchorCell + offset);
    }

    Vector2I interactionCell = anchorCell + mapObject.InteractionOffset;

    HashSet<Vector2I> cellsToValidate = new HashSet<Vector2I>(occupiedCells);

    if (mapObject.HasInteraction)
      cellsToValidate.Add(interactionCell);

    foreach (Vector2I cell in cellsToValidate)
    {
      if (!IsTerrainWalkable(cell))
      {
        GD.PushError($"Invalid cell {cell} for {mapObject.Name}");
        return;
      }

      if (_mapObjects.ContainsKey(cell) || _interactionPoints.ContainsKey(cell))
      {
        GD.PushError($"Cell {cell} is already occupied");
        return;
      }
    }

    mapObject.AnchorCell = anchorCell;

    foreach (Vector2I cell in occupiedCells)
    {
      _mapObjects.Add(cell, mapObject);
    }

    if (mapObject.HasInteraction)
    {
      _interactionPoints.Add(interactionCell, mapObject);
    }

    mapObject.GlobalPosition = _ground.ToGlobal(_ground.MapToLocal(anchorCell));

    foreach (Vector2I cell in cellsToValidate)
    {
      UpdateCellWalkability(cell);
    }
  }

  private void UnregisterMapObject(MapObject mapObject)
  {
    HashSet<Vector2I> occupiedCells = new();

    foreach (Vector2I offset in mapObject.Footprint)
    {
      occupiedCells.Add(mapObject.AnchorCell + offset);
    }

    foreach (Vector2I cell in occupiedCells)
    {
      _mapObjects.Remove(cell);
    }

    if (mapObject.HasInteraction)
    {
      _interactionPoints.Remove(mapObject.InteractionCell);
      occupiedCells.Add(mapObject.InteractionCell);
    }

    foreach (Vector2I cell in occupiedCells)
    {
      UpdateCellWalkability(cell);
    }
  }
  public async Task<bool> InteractWithCellAsync(Vector2I cell, Hero hero)
  {
    if (!_interactionPoints.TryGetValue(cell, out MapObject mapObject))
    {
      return false;
    }

    bool requiresStop = mapObject.RequiresStop;

    await mapObject.InteractAsync(_playerResources, hero);

    if (mapObject.IsQueuedForDeletion())
      UnregisterMapObject(mapObject);

    return requiresStop;
  }
}
