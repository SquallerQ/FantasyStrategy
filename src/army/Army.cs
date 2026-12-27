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
  public bool CanMergeStacks(int sourceIndex, int targetIndex)
  {
    if (sourceIndex < 0 || sourceIndex >= MaxSlots)
      return false;

    if (targetIndex < 0 || targetIndex >= MaxSlots)
      return false;

    if (sourceIndex == targetIndex)
      return false;

    UnitStack source = _slots[sourceIndex];
    UnitStack target = _slots[targetIndex];

    if (source == null || target == null)
      return false;

    return source.Definition.Id == target.Definition.Id;
  }

  public bool MergeStacks(int sourceIndex, int targetIndex)
  {
    if (!CanMergeStacks(sourceIndex, targetIndex))
      return false;

    UnitStack source = _slots[sourceIndex];
    UnitStack target = _slots[targetIndex];

    target.Count += source.Count;

    _slots[sourceIndex] = null;

    return true;
  }

  public bool CanSplitStack(int sourceIndex, int targetIndex)
  {
    if (sourceIndex < 0 || sourceIndex >= MaxSlots)
      return false;

    if (targetIndex < 0 || targetIndex >= MaxSlots)
      return false;

    if (sourceIndex == targetIndex)
      return false;

    UnitStack source = _slots[sourceIndex];

    if (source == null || source.Count < 2)
      return false;

    return _slots[targetIndex] == null;
  }

  public bool SplitStack(int sourceIndex, int targetIndex, int amount)
  {
    if (!CanSplitStack(sourceIndex, targetIndex))
      return false;

    UnitStack source = _slots[sourceIndex];

    if (amount <= 0 || amount >= source.Count)
      return false;

    UnitStack newStack = new UnitStack
    {
      Definition = source.Definition,
      Count = amount
    };

    source.Count -= amount;

    _slots[targetIndex] = newStack;

    return true;
  }
}
