using Godot;

public partial class ArmyPanel : Control
{
  private const int SlotCount = 7;
  private readonly ArmySlot[] _slots = new ArmySlot[SlotCount];
  private Army _army;
  private Button _closeButton;
  private SplitStackDialog _splitDialog;

  private int _splitSourceIndex = -1;
  private int _splitTargetIndex = -1;

  public override void _Ready()
  {
    HBoxContainer slotsContainer = GetNode<HBoxContainer>("CenterContainer/PanelContainer/" + "MarginContainer/VBoxContainer/Slots");

    for (int i = 0; i < SlotCount; i++)
    {
      _slots[i] = slotsContainer.GetNode<ArmySlot>($"Slot{i}");

      _slots[i].Initialize(i);

      _slots[i].StackDropped += OnStackDropped;
    }

    _closeButton = GetNode<Button>("CenterContainer/PanelContainer/" + "MarginContainer/VBoxContainer/Header/CloseButton");

    _splitDialog = GetNode<SplitStackDialog>("SplitStackDialog");

    _closeButton.Pressed += Close;

    _splitDialog.SplitConfirmed += OnSplitConfirmed;

    Hide();
  }


  public void Open(Army army)
  {
    _army = army;
    Refresh();
    Show();
  }

  public void Close()
  {
    _splitDialog.Hide();

    _splitSourceIndex = -1;
    _splitTargetIndex = -1;

    Hide();

    _army = null;
  }
  private void OnStackDropped(int sourceIndex, int targetIndex)
  {
    if (_army == null)
      return;

    if (sourceIndex < 0 || sourceIndex >= SlotCount)
      return;

    if (targetIndex < 0 || targetIndex >= SlotCount)
      return;

    if (sourceIndex == targetIndex)
      return;

    UnitStack source = _army.GetStack(sourceIndex);

    if (source == null)
      return;

    bool isShiftPressed = Input.IsKeyPressed(Key.Shift);

    if (isShiftPressed)
    {
      if (!_army.CanSplitStack(sourceIndex, targetIndex))
        return;

      _splitSourceIndex = sourceIndex;
      _splitTargetIndex = targetIndex;

      _splitDialog.Open(source.Definition.DisplayName, source.Count);

      return;
    }

    if (_army.CanMergeStacks(sourceIndex, targetIndex))
    {
      _army.MergeStacks(sourceIndex, targetIndex);
    }
    else
    {
      _army.SwapStacks(sourceIndex, targetIndex);
    }

    Refresh();
  }

  public void Refresh()
  {
    if (_army == null)
      return;

    for (int i = 0; i < SlotCount; i++)
    {
      UnitStack stack = _army.GetStack(i);

      if (stack == null)
      {
        _slots[i].Clear();
        continue;
      }

      _slots[i].Display(
          stack.Definition.DisplayName,
          stack.Definition.Icon,
          stack.Count
      );
    }
  }

  public override void _ExitTree()
  {
    if (_closeButton != null)
      _closeButton.Pressed -= Close;

    if (GodotObject.IsInstanceValid(_splitDialog))
      _splitDialog.SplitConfirmed -= OnSplitConfirmed;

    foreach (ArmySlot slot in _slots)
    {
      if (GodotObject.IsInstanceValid(slot))
        slot.StackDropped -= OnStackDropped;
    }
  }

  private void OnSplitConfirmed(int amount)
  {
    if (_army == null)
      return;

    _army.SplitStack(_splitSourceIndex, _splitTargetIndex, amount);

    _splitSourceIndex = -1;
    _splitTargetIndex = -1;

    Refresh();
  }
}
