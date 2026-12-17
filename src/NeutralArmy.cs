using Godot;
using System.Threading.Tasks;

public partial class NeutralArmy : MapObject
{
  [Export]
  private ArmyDefinition _startingArmy;

  [Export]
  private Texture2D _icon;

  private Label _countLabel;

  public Army Army { get; private set; }

  public override bool BlocksMovement => true;

  public override bool HasInteraction => false;

  public override bool RequiresStop => true;

  public override void _Ready()
  {
    Army = new Army(_startingArmy);

    Sprite2D sprite = GetNode<Sprite2D>("Sprite2D");

    sprite.Texture = _icon;

    _countLabel = GetNode<Label>("CountLabel");

    UpdateCountLabel();
  }

  private void UpdateCountLabel()
  {
    _countLabel.Text = Army.GetTotalUnitCount().ToString();
  }

  public override Task InteractAsync(PlayerResources resources, Hero hero)
  {
    return Task.CompletedTask;
  }
}
