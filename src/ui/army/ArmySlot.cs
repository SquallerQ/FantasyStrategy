using Godot;

public partial class ArmySlot : PanelContainer
{
  private TextureRect _unitIcon;
  private Label _nameLabel;
  private Label _countLabel;
  public override void _Ready()
  {
    _unitIcon = GetNode<TextureRect>("MarginContainer/VBoxContainer/UnitIcon");
    _nameLabel = GetNode<Label>("MarginContainer/VBoxContainer/NameLabel");
    _countLabel = GetNode<Label>("MarginContainer/VBoxContainer/CountLabel");
    Clear();
  }

  public void Display(string unitName, Texture2D icon, int count)
  {
    _unitIcon.Texture = icon;
    _nameLabel.Text = unitName;
    _countLabel.Text = count.ToString();
  }

  public void Clear()
  {
    _unitIcon.Texture = null;
    _nameLabel.Text = "Empty";
    _countLabel.Text = "";
  }
}
