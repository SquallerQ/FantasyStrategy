
using Godot;
using System.Threading.Tasks;

public partial class TreasureChest : MapObject
{
  [Export]
  public int GoldReward { get; set; } = 1500;

  [Export]
  public int ExperienceReward { get; set; } = 1000;

  [Export]
  private RewardDialog _rewardDialog;

  public override bool RequiresStop => true;

  public override async Task InteractAsync(PlayerResources resources, Hero hero)
  {
    bool chooseGold = await _rewardDialog.ChooseRewardAsync(
        GoldReward,
        ExperienceReward
    );

    if (chooseGold)
    {
      resources.AddResource(
          ResourceType.Gold,
          GoldReward
      );
    }
    else
    {
      hero.AddExperience(ExperienceReward);
    }

    QueueFree();
  }
}
