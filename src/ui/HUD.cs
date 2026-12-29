using Godot;

public partial class HUD : CanvasLayer
{
  private Hero _hero;

  private TurnManager _turnManager;

  private PlayerResources _playerResources;

  private Label _dayLabel;

  private Label _movementLabel;

  private Label _goldLabel;

  private Label _woodLabel;

  private Label _oreLabel;

  private Label _experienceLabel;
  private Label _levelLabel;
  private Label _attackLabel;
  private Label _defenseLabel;
  private Label _spellPowerLabel;
  private Label _knowledgeLabel;
  private ProgressBar _experienceBar;

  private Button _endTurnButton;

  private Button _armyButton;

  private ArmyPanel _armyPanel;

  public override void _Ready()
  {
    _hero = GetParent().GetNode<Hero>("Hero");

    _turnManager = GetParent().GetNode<TurnManager>("TurnManager");

    _playerResources = GetParent().GetNode<PlayerResources>("PlayerResources");

    _dayLabel = GetNode<Label>("VBoxContainer/DayLabel");

    _movementLabel = GetNode<Label>("VBoxContainer/MovementLabel");

    _goldLabel = GetNode<Label>("VBoxContainer/GoldLabel");

    _woodLabel = GetNode<Label>("VBoxContainer/WoodLabel");

    _oreLabel = GetNode<Label>("VBoxContainer/OreLabel");

    _experienceLabel = GetNode<Label>("VBoxContainer/ExperienceLabel");

    _endTurnButton = GetNode<Button>("VBoxContainer/EndTurnButton");

    _armyButton = GetNode<Button>("VBoxContainer/ArmyButton");

    _armyPanel = GetNode<ArmyPanel>("ArmyPanel");

    _levelLabel = GetNode<Label>("VBoxContainer/LevelLabel");

    _attackLabel = GetNode<Label>("VBoxContainer/AttackLabel");

    _defenseLabel = GetNode<Label>("VBoxContainer/DefenseLabel");

    _spellPowerLabel = GetNode<Label>("VBoxContainer/SpellPowerLabel");

    _knowledgeLabel = GetNode<Label>("VBoxContainer/KnowledgeLabel");

    _experienceBar = GetNode<ProgressBar>("VBoxContainer/ExperienceBar");

    _turnManager.DayChanged += UpdateDay;

    _hero.MovementPointsChanged += UpdateMovementPoints;

    _hero.ExperienceChanged += UpdateExperience;

    _playerResources.ResourcesChanged += UpdateResources;

    _endTurnButton.Pressed += OnEndTurnPressed;

    _armyButton.Pressed += OnArmyPressed;

    UpdateDay(_turnManager.CurrentDay);

    UpdateMovementPoints(_hero.MovementPoints, _hero.MaxMovementPoints);

    UpdateResources();

    UpdateExperience(_hero.Experience);
  }

  private void UpdateDay(int day)
  {
    _dayLabel.Text = $"Day {day}";
  }

  private void UpdateMovementPoints(int current, int maximum)
  {
    _movementLabel.Text = $"Movement: {current}/{maximum}";
  }

  private void UpdateResources()
  {
    _goldLabel.Text = $"Gold: {_playerResources.GetAmount(ResourceType.Gold)}";
    _woodLabel.Text = $"Wood: {_playerResources.GetAmount(ResourceType.Wood)}";
    _oreLabel.Text = $"Ore: {_playerResources.GetAmount(ResourceType.Ore)}";
  }
  private void UpdateExperience(int experience)
  {
    HeroStats stats = _hero.Stats;

    _levelLabel.Text = $"Level: {stats.Level}";

    _experienceLabel.Text = $"Experience: {experience}/{stats.NextLevelExperience}";

    _attackLabel.Text = $"Attack: {stats.Attack}";

    _defenseLabel.Text = $"Defense: {stats.Defense}";

    _spellPowerLabel.Text = $"Spell Power: {stats.SpellPower}";

    _knowledgeLabel.Text = $"Knowledge: {stats.Knowledge}";

    _experienceBar.MinValue = stats.CurrentLevelExperience;

    _experienceBar.MaxValue = stats.NextLevelExperience;

    _experienceBar.Value = stats.Experience;
  }


  private void OnEndTurnPressed()
  {
    if (_hero.IsMoving)
      return;

    _turnManager.EndTurn();
  }

  private void OnArmyPressed()
  {
    if (_hero.IsMoving)
      return;

    _armyPanel.Open(_hero.Army);
  }

  public override void _ExitTree()
  {
    _turnManager.DayChanged -= UpdateDay;

    _hero.MovementPointsChanged -= UpdateMovementPoints;

    _hero.ExperienceChanged -= UpdateExperience;

    _playerResources.ResourcesChanged -= UpdateResources;

    _endTurnButton.Pressed -= OnEndTurnPressed;

    _armyButton.Pressed -= OnArmyPressed;
  }
}
