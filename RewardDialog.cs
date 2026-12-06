using Godot;
using System.Threading.Tasks;

public partial class RewardDialog : AcceptDialog
{
  private TaskCompletionSource<bool> _choice;

  public override void _Ready()
  {
    GetOkButton().Text = "Gold";

    AddButton("Experience", true, "experience");

    Confirmed += OnGoldSelected;
    CustomAction += OnCustomAction;
    Canceled += OnGoldSelected;
  }

  public Task<bool> ChooseRewardAsync(
      int gold,
      int experience
  )
  {
    _choice = new TaskCompletionSource<bool>();

    DialogText =
        $"You have discovered a treasure chest.\n\n" +
        $"Gold: {gold}\n" +
        $"Experience: {experience}";

    PopupCentered();

    return _choice.Task;
  }

  private void OnGoldSelected()
  {
    CompleteChoice(true);
  }

  private void OnCustomAction(StringName action)
  {
    if (action == "experience")
      CompleteChoice(false);
  }

  private void CompleteChoice(bool chooseGold)
  {
    Hide();

    _choice?.TrySetResult(chooseGold);
  }

  public override void _ExitTree()
  {
    Confirmed -= OnGoldSelected;
    CustomAction -= OnCustomAction;
    Canceled -= OnGoldSelected;

    _choice?.TrySetCanceled();
  }
}
