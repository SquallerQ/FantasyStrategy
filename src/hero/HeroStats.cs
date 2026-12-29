public class HeroStats
{
  public int Attack { get; private set; } = 1;

  public int Defense { get; private set; } = 1;

  public int SpellPower { get; private set; } = 1;

  public int Knowledge { get; private set; } = 1;

  public int Level { get; private set; } = 1;

  public int Experience { get; private set; } = 0;

  public int CurrentLevelExperience => GetRequiredExperience(Level);

  public int NextLevelExperience => GetRequiredExperience(Level + 1);

  public int ExperienceToNextLevel => NextLevelExperience - Experience;

  public static int GetRequiredExperience(int level)
  {
    if (level <= 1)
      return 0;

    return 500 * level * (level - 1);
  }

  public void AddExperience(int amount)
  {
    if (amount <= 0)
      return;

    Experience += amount;

    while (Experience >= NextLevelExperience)
    {
      LevelUp();
    }
  }

  private void LevelUp()
  {
    Level++;

    switch ((Level - 2) % 4)
    {
      case 0:
        Attack++;
        break;

      case 1:
        Defense++;
        break;

      case 2:
        SpellPower++;
        break;

      case 3:
        Knowledge++;
        break;
    }
  }
}
