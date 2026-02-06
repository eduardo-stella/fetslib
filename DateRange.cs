namespace fets_2025;

public struct DateRange
{
  public DateRange(DateTime Begin, DateTime End)
  {
    this.Begin = Begin;
    this.End = End;
  }

  public DateRange(DateOnly Begin, DateOnly End)
  {
    this.begin = Begin.ToDateTime(TimeOnly.MinValue);
    this.end = End.ToDateTime(TimeOnly.MaxValue);
  }

  private DateTime begin;
  private DateTime end;

  public required DateTime Begin { readonly get => begin; set => begin = Utilitarios.InicioDia(value); }
  public required DateTime End { readonly get => end; set => end = Utilitarios.FimDia(value); }
}