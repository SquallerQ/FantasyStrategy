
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
  }
}
