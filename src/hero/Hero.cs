using Godot;
using System.Threading.Tasks;

public partial class Hero : Node2D
{
  [Signal]
  public delegate void MovementPointsChangedEventHandler(int current, int maximum);

  [Signal]
  public delegate void ExperienceChangedEventHandler(int experience);

  [Export]
  private int _maxMovementPoints = 10;

  [Export]
  private ArmyDefinition _startingArmy;

  private int _movementPoints;

  private TileMapLayer _ground;
  private Vector2I _currentCell;
  private AdventureMap _map;

  private bool _isMoving;

  private PathPreview _pathPreview;

  private MapAction _selectedAction;

  private TurnManager _turnManager;

  public Army Army { get; private set; }

  public int MovementPoints => _movementPoints;

  public int MaxMovementPoints => _maxMovementPoints;

  public bool IsMoving => _isMoving;

  public HeroStats Stats { get; } = new HeroStats();

  public int Experience => Stats.Experience;

  public int Level => Stats.Level;

  public override void _Ready()
  {
    _ground = GetParent().GetNode<TileMapLayer>("Ground");

    _map = GetParent().GetNode<AdventureMap>("AdventureMap");

    _pathPreview = GetParent().GetNode<PathPreview>("PathPreview");

    _turnManager = GetParent().GetNode<TurnManager>("TurnManager");

    _turnManager.DayChanged += OnDayChanged;

    _movementPoints = _maxMovementPoints;

    Army = new Army(_startingArmy);

    Vector2 localPosition = _ground.ToLocal(GlobalPosition);

    _currentCell = _ground.LocalToMap(localPosition);

    MoveToCell(_currentCell);
  }

  public override void _ExitTree()
  {
    _turnManager.DayChanged -= OnDayChanged;
  }

  public void AddExperience(int amount)
  {
    if (amount <= 0)
      return;

    int previousLevel = Stats.Level;

    Stats.AddExperience(amount);

    EmitSignal(SignalName.ExperienceChanged, Stats.Experience);

    GD.Print($"Hero experience: {Stats.Experience}");

    if (Stats.Level > previousLevel)
    {
      GD.Print($"Hero level: {Stats.Level}");

      GD.Print($"Attack: {Stats.Attack}");
      GD.Print($"Defense: {Stats.Defense}");
      GD.Print($"Spell Power: {Stats.SpellPower}");
      GD.Print($"Knowledge: {Stats.Knowledge}");
    }
  }


  private void OnDayChanged(int day)
  {
    RestoreMovementPoints();
    ClearSelectedPath();
  }

  private void NotifyMovementPointsChanged()
  {
    EmitSignal(
        SignalName.MovementPointsChanged,
        _movementPoints,
        _maxMovementPoints
    );
  }

  public void RestoreMovementPoints()
  {
    if (_isMoving)
      return;

    _movementPoints = _maxMovementPoints;

    NotifyMovementPointsChanged();
  }

  public override void _UnhandledInput(InputEvent @event)
  {
    if (@event is InputEventMouseButton mouseEvent)
    {
      if (!mouseEvent.Pressed || _isMoving)
        return;

      if (mouseEvent.ButtonIndex == MouseButton.Left)
      {
        Vector2 mousePosition = GetGlobalMousePosition();
        Vector2 localPosition = _ground.ToLocal(mousePosition);
        Vector2I targetCell = _ground.LocalToMap(localPosition);

        SelectDestination(targetCell);
      }
      else if (mouseEvent.ButtonIndex == MouseButton.Right)
      {
        ClearSelectedPath();
      }

      return;
    }

    if (@event is not InputEventKey keyEvent)
      return;

    if (_isMoving)
      return;

    if (!keyEvent.Pressed || keyEvent.Echo)
      return;

    Vector2I direction = Vector2I.Zero;

    if (Input.IsActionJustPressed("move_up"))
      direction = Vector2I.Up;
    else if (Input.IsActionJustPressed("move_down"))
      direction = Vector2I.Down;
    else if (Input.IsActionJustPressed("move_left"))
      direction = Vector2I.Left;
    else if (Input.IsActionJustPressed("move_right"))
      direction = Vector2I.Right;

    if (direction != Vector2I.Zero)
    {
      ClearSelectedPath();
      TryMoveToCell(_currentCell + direction);
    }
  }

  private void SelectDestination(Vector2I targetCell)
  {
    if (_isMoving)
      return;

    if (_selectedAction != null && _selectedAction.TargetCell == targetCell)
    {
      MapAction action = _selectedAction;

      ClearSelectedPath();
      ExecuteAction(action);

      return;
    }

    MapObject mapObject = _map.GetMapObject(targetCell);

    if (mapObject is NeutralArmy neutralArmy)
    {
      Vector2I[] attackPath = _map.FindAttackPath(_currentCell, neutralArmy);

      if (attackPath.Length == 0)
      {
        ClearSelectedPath();

        return;
      }

      _selectedAction = new MapAction(MapActionType.Attack, targetCell, attackPath, neutralArmy);
    }
    else
    {
      Vector2I[] path = _map.FindPath(_currentCell, targetCell);

      if (path.Length < 2)
      {
        ClearSelectedPath();

        return;
      }

      _selectedAction = new MapAction(MapActionType.Move, targetCell, path);
    }

    int reachableIndex = _map.GetReachablePathIndex(_selectedAction.Path, _movementPoints);

    _pathPreview.ShowPath(_selectedAction.Path, reachableIndex);

    GD.Print($"Selected action: {_selectedAction.Type}");
  }

  private void ClearSelectedPath()
  {
    _selectedAction = null;

    _pathPreview.ClearPath();
  }

  private async void ExecuteAction(MapAction action)
  {
    if (_isMoving)
      return;

    _isMoving = true;

    try
    {
      bool completed = await MoveAlongPath(action.Path);

      if (!completed)
        return;

      if (action.Type == MapActionType.Attack)
      {
        NeutralArmy target = action.AttackTarget;

        if (_map.CanAttack(_currentCell, target))
        {
          await target.InteractAsync(null, this);
        }
      }
    }
    finally
    {
      _isMoving = false;
    }
  }

  private async Task<bool> MoveAlongPath(Vector2I[] path)
  {
    if (path.Length == 0)
      return false;

    if (path[0] != _currentCell)
      return false;

    for (int i = 1; i < path.Length; i++)
    {
      Vector2I cell = path[i];

      if (!_map.IsWalkable(cell))
        return false;

      int cost = _map.GetMovementCost(cell);

      if (_movementPoints < cost)
      {
        GD.Print("Not enough movement points");

        return false;
      }

      Vector2 localPosition = _ground.MapToLocal(cell);

      Vector2 targetPosition = _ground.ToGlobal(localPosition);

      Tween tween = CreateTween();

      tween.TweenProperty(this, "global_position", targetPosition, 0.2);

      await ToSignal(tween, Tween.SignalName.Finished);

      _currentCell = cell;

      _movementPoints -= cost;

      NotifyMovementPointsChanged();

      bool requiresStop = await _map.InteractWithCellAsync(_currentCell, this);

      if (requiresStop)
        return false;
    }

    return true;
  }

  private void TryMoveToCell(Vector2I targetCell)
  {
    Vector2I difference = targetCell - _currentCell;

    int distance = Mathf.Abs(difference.X) + Mathf.Abs(difference.Y);

    if (distance != 1)
      return;

    if (!_map.IsWalkable(targetCell))
      return;

    MapAction action = new MapAction(MapActionType.Move, targetCell, new Vector2I[]
        {
                _currentCell,
                targetCell
        }
    );

    ExecuteAction(action);
  }

  private void MoveToCell(Vector2I cell)
  {
    Vector2 localPosition = _ground.MapToLocal(cell);

    GlobalPosition = _ground.ToGlobal(localPosition);
  }

  public override void _Draw()
  {
    DrawCircle(Vector2.Zero, 24, Colors.Gold);

    DrawCircle(Vector2.Zero, 20, Colors.RoyalBlue);
  }
}
