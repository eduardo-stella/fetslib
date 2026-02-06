namespace fets_2025;

public class Faixa
{
  public class Data
  {
    public Data() { }

    public Data(DateOnly Inicio, DateOnly Fim)
    {
      this.inicio = Inicio.ToDateTime(TimeOnly.MinValue);
      this.fim = Fim.ToDateTime(TimeOnly.MaxValue);
    }

    private DateTime inicio;
    private DateTime fim;

    public required DateTime Inicio { get => inicio; set => inicio = Utilitarios.InicioDia(value); }
    public required DateTime Fim { get => fim; set => fim = Utilitarios.FimDia(value); }
  }

  public class DataHora
  {
    public required DateTime Inicio { get; set; }
    public required DateTime Fim { get; set; }
  }
}