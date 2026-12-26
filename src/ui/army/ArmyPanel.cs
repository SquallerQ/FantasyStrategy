using Godot;

public partial class ArmyPanel : Control
{
  private const int SlotCount = 7;
  private readonly ArmySlot[] _slots = new ArmySlot[SlotCount];
  private Army _army;
  private Button _closeButton;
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
    _closeButton.Pressed += Close;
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

    if (_army.GetStack(sourceIndex) == null)
      return;

    _army.SwapStacks(sourceIndex, targetIndex);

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

    foreach (ArmySlot slot in _slots)
    {
      if (GodotObject.IsInstanceValid(slot))
        slot.StackDropped -= OnStackDropped;
    }
  }
}
