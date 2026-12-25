using System;

public class Army
{
  public const int MaxSlots = 7;

  private readonly UnitStack[] _slots = new UnitStack[MaxSlots];

  public bool IsEmpty => GetOccupiedSlotCount() == 0;

  public bool IsFull => GetOccupiedSlotCount() == MaxSlots;

  public Army(ArmyDefinition definition)
  {
    if (definition == null)
      throw new ArgumentNullException(nameof(definition));

    if (definition.Stacks.Count > MaxSlots)
    {
      throw new ArgumentException("Army contains too many stacks");
    }

    for (int i = 0; i < definition.Stacks.Count; i++)
    {
      UnitStack stack = definition.Stacks[i];

      if (stack == null)
        continue;

      if (stack.Definition == null || stack.Count <= 0)
      {
        throw new ArgumentException($"Invalid unit stack in slot {i}");
      }

      _slots[i] = (UnitStack)stack.Duplicate();
    }
  }

  public UnitStack GetStack(int slotIndex)
  {
    if (slotIndex < 0 || slotIndex >= MaxSlots)
    {
      throw new ArgumentOutOfRangeException(nameof(slotIndex));
    }

    return _slots[slotIndex];
  }

  public int GetOccupiedSlotCount()
  {
    int count = 0;

    foreach (UnitStack stack in _slots)
    {
      if (stack != null)
        count++;
    }

    return count;
  }

  public int GetTotalUnitCount()
  {
    int count = 0;

    foreach (UnitStack stack in _slots)
    {
      if (stack != null)
        count += stack.Count;
    }

    return count;
  }

  public bool SwapStacks(int firstIndex, int secondIndex)
  {
    if (firstIndex < 0 || firstIndex >= MaxSlots)
      return false;

    if (secondIndex < 0 || secondIndex >= MaxSlots)
      return false;

    if (firstIndex == secondIndex)
      return false;

    UnitStack temporary = _slots[firstIndex];

    _slots[firstIndex] = _slots[secondIndex];

    _slots[secondIndex] = temporary;

    return true;
  }
}
