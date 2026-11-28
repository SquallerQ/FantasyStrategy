using Godot;

public partial class HUD : CanvasLayer
{
  private Hero _hero;
  private TurnManager _turnManager;

  private Label _dayLabel;
  private Label _movementLabel;
  private Button _endTurnButton;

  public override void _Ready()
  {
    _hero = GetParent().GetNode<Hero>("Hero");
    _turnManager = GetParent().GetNode<TurnManager>("TurnManager");

    _dayLabel = GetNode<Label>("VBoxContainer/DayLabel");

    _movementLabel = GetNode<Label>(
        "VBoxContainer/MovementLabel"
    );

    _endTurnButton = GetNode<Button>(
        "VBoxContainer/EndTurnButton"
    );

    _turnManager.DayChanged += UpdateDay;

    _hero.MovementPointsChanged += UpdateMovementPoints;

    _endTurnButton.Pressed += OnEndTurnPressed;

    UpdateDay(_turnManager.CurrentDay);

    UpdateMovementPoints(
        _hero.MovementPoints,
        _hero.MaxMovementPoints
    );
  }

  private void UpdateDay(int day)
  {
    _dayLabel.Text = $"Day {day}";
  }

  private void UpdateMovementPoints(int current, int maximum)
  {
    _movementLabel.Text = $"Movement: {current}/{maximum}";
  }

  private void OnEndTurnPressed()
  {
    if (_hero.IsMoving)
      return;

    _turnManager.EndTurn();
  }

  public override void _ExitTree()
  {
    _turnManager.DayChanged -= UpdateDay;

    _hero.MovementPointsChanged -= UpdateMovementPoints;

    _endTurnButton.Pressed -= OnEndTurnPressed;
  }
}
