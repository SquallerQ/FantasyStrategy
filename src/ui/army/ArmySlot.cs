using Godot;

public partial class ArmySlot : PanelContainer
{
  [Signal]
  public delegate void StackDroppedEventHandler(int sourceIndex, int targetIndex);
  private TextureRect _unitIcon;
  private Label _nameLabel;
  private Label _countLabel;
  private bool _hasUnit;
  public int SlotIndex { get; private set; } = -1;
  public override void _Ready()
  {
    _unitIcon = GetNode<TextureRect>("MarginContainer/VBoxContainer/UnitIcon");
    _nameLabel = GetNode<Label>("MarginContainer/VBoxContainer/NameLabel");
    _countLabel = GetNode<Label>("MarginContainer/VBoxContainer/CountLabel");
    Clear();
  }

  public void Initialize(int index)
  {
    SlotIndex = index;
  }

  public void Display(string unitName, Texture2D icon, int count)
  {
    _unitIcon.Texture = icon;
    _nameLabel.Text = unitName;
    _countLabel.Text = count.ToString();

    _hasUnit = true;
  }

  public void Clear()
  {
    _unitIcon.Texture = null;
    _nameLabel.Text = "Empty";
    _countLabel.Text = "";

    _hasUnit = false;
  }

  public override Variant _GetDragData(Vector2 atPosition)
  {
    if (!_hasUnit || SlotIndex < 0)
      return default;

    TextureRect preview = new TextureRect();

    preview.Texture = _unitIcon.Texture;

    preview.ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize;

    preview.StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered;

    preview.Size = new Vector2(80, 80);

    preview.MouseFilter = MouseFilterEnum.Ignore;

    SetDragPreview(preview);

    return SlotIndex;
  }

  public override bool _CanDropData(Vector2 atPosition, Variant data)
  {
    if (data.VariantType != Variant.Type.Int)
      return false;

    int sourceIndex = data.AsInt32();

    return sourceIndex >= 0 && sourceIndex < 7 && sourceIndex != SlotIndex && SlotIndex >= 0;
  }

  public override void _DropData(Vector2 atPosition, Variant data)
  {
    if (!_CanDropData(atPosition, data))
      return;

    int sourceIndex = data.AsInt32();

    EmitSignal(SignalName.StackDropped, sourceIndex, SlotIndex);
  }
}
