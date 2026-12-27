
using Godot;

public partial class SplitStackDialog : ConfirmationDialog
{
  [Signal]
  public delegate void SplitConfirmedEventHandler(int amount);

  private Label _unitNameLabel;
  private Label _sourceLabel;
  private Label _targetLabel;

  private HSlider _amountSlider;
  private SpinBox _amountSpinBox;

  private int _totalCount;

  public override void _Ready()
  {
    _unitNameLabel = GetNode<Label>("VBoxContainer/UnitNameLabel");
    _sourceLabel = GetNode<Label>("VBoxContainer/Counts/SourceLabel");
    _targetLabel = GetNode<Label>("VBoxContainer/Counts/TargetLabel");
    _amountSlider = GetNode<HSlider>("VBoxContainer/AmountSlider");
    _amountSpinBox = GetNode<SpinBox>("VBoxContainer/AmountSpinBox");

    GetOkButton().Text = "Split";

    _amountSlider.ValueChanged += OnAmountChanged;
    _amountSpinBox.ValueChanged += OnAmountChanged;

    Confirmed += OnConfirmed;
  }

  public void Open(string unitName, int totalCount)
  {
    if (totalCount < 2)
      return;

    _totalCount = totalCount;

    _unitNameLabel.Text = unitName;

    _amountSlider.MinValue = 1;
    _amountSlider.MaxValue = totalCount - 1;

    _amountSpinBox.MinValue = 1;
    _amountSpinBox.MaxValue = totalCount - 1;

    int initialAmount = totalCount / 2;

    OnAmountChanged(initialAmount);

    PopupCentered();
  }

  private void OnAmountChanged(double value)
  {
    int amount = (int)value;

    _amountSlider.SetValueNoSignal(amount);
    _amountSpinBox.SetValueNoSignal(amount);

    _sourceLabel.Text = $"Source: {_totalCount - amount}";
    _targetLabel.Text = $"Target: {amount}";
  }

  private void OnConfirmed()
  {
    int amount = (int)_amountSlider.Value;
    EmitSignal(SignalName.SplitConfirmed, amount);
  }

  public override void _ExitTree()
  {
    _amountSlider.ValueChanged -= OnAmountChanged;
    _amountSpinBox.ValueChanged -= OnAmountChanged;

    Confirmed -= OnConfirmed;
  }
}
