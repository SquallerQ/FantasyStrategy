using Godot;
using System.Threading.Tasks;

public partial class Mine : MapObject
{
  [Export]
  public ResourceType Type { get; set; } = ResourceType.Gold;

  [Export]
  public int DailyIncome { get; set; } = 1000;

  [Export]
  public Texture2D Icon { get; set; }

  [Export]
  private TurnManager _turnManager;

  private PlayerResources _owner;
  private Sprite2D _flag;

  public bool IsCaptured => _owner != null;
  public override bool BlocksMovement => true;
  public override bool RequiresStop => true;

  public override void _Ready()
  {
    Sprite2D sprite = GetNode<Sprite2D>("Sprite2D");

    sprite.Texture = Icon;

    _flag = GetNode<Sprite2D>("Flag");

    _flag.Visible = IsCaptured;

    _turnManager.DayChanged += OnDayChanged;
  }

  public override Task InteractAsync(PlayerResources resources, Hero hero)
  {
    if (_owner == resources)
      return Task.CompletedTask;

    _owner = resources;

    _flag.Visible = true;

    GD.Print($"Captured {Type} mine");

    return Task.CompletedTask;
  }

  private void OnDayChanged(int day)
  {
    if (_owner == null)
      return;

    _owner.AddResource(Type, DailyIncome);

    GD.Print($"Mine produced {DailyIncome} {Type}");
  }

  public override void _ExitTree()
  {
    if (_turnManager != null)
      _turnManager.DayChanged -= OnDayChanged;
  }
}
