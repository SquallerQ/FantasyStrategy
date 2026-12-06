using Godot;

public partial class HUD : CanvasLayer
{
  private Hero _hero;
  private TurnManager _turnManager;

  private Label _dayLabel;
  private Label _movementLabel;
  private Button _endTurnButton;
  private PlayerResources _playerResources;

  private Label _goldLabel;
  private Label _woodLabel;
  private Label _oreLabel;
  private Label _experienceLabel;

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

    _experienceLabel = GetNode<Label>("VBoxContainer/ExperienceLabel");
    _hero.ExperienceChanged += UpdateExperience;
    UpdateExperience(_hero.Experience);

    _turnManager.DayChanged += UpdateDay;

    _hero.MovementPointsChanged += UpdateMovementPoints;

    _endTurnButton.Pressed += OnEndTurnPressed;

    UpdateDay(_turnManager.CurrentDay);

    UpdateMovementPoints(
        _hero.MovementPoints,
        _hero.MaxMovementPoints
    );

    _playerResources = GetParent().GetNode<PlayerResources>("PlayerResources");

    _goldLabel = GetNode<Label>("VBoxContainer/GoldLabel");
    _woodLabel = GetNode<Label>("VBoxContainer/WoodLabel");
    _oreLabel = GetNode<Label>("VBoxContainer/OreLabel");

    _playerResources.ResourcesChanged += UpdateResources;

    UpdateResources();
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
    _playerResources.ResourcesChanged -= UpdateResources;
    _hero.ExperienceChanged -= UpdateExperience;
  }
  private void UpdateResources()
  {
    int gold = _playerResources.GetAmount(ResourceType.Gold);
    int wood = _playerResources.GetAmount(ResourceType.Wood);
    int ore = _playerResources.GetAmount(ResourceType.Ore);

    _goldLabel.Text = $"Gold: {gold}";
    _woodLabel.Text = $"Wood: {wood}";
    _oreLabel.Text = $"Ore: {ore}";
  }
  private void UpdateExperience(int experience)
  {
    _experienceLabel.Text = $"Experience: {experience}";
  }
}
