namespace GradeBook.Shared;

/// <summary>One page of rows, plus how many rows matched in total.</summary>
public record PagedResult<T>(List<T> Items, int TotalCount);