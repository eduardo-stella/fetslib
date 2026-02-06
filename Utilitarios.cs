using System.Reflection;

namespace fets_2025;

public static class Utilitarios
{
  /// <summary>
  /// Faz uma reflexão sobre qual tipo de dado o parâmetro é e retorna o tamanho alocado.
  /// </summary>
  /// <remarks>
  /// Criado 09/10/2023
  /// </remarks>
  /// <param name="Dado">Dado a ser analizado.</param>
  /// <returns>Tamanho alocado.</returns>
  public static int Tamanho(object? Dado)
  {
    if (Dado == null) return 0;

    Type tp = Dado.GetType();
    // string
    if (tp == typeof(string)) return ((string)Dado).Length;
    if (tp == typeof(char)) return 1;
    // Números
    if (tp == typeof(byte) || tp == typeof(sbyte)) return 1;
    if (tp == typeof(short) || tp == typeof(ushort)) return 2;
    if (tp == typeof(int) || tp == typeof(uint)) return 4;
    if (tp == typeof(long) || tp == typeof(ulong)) return 8;
    // Datas e horas
    if (tp == typeof(DateTime)) return 8;
    if (tp == typeof(DateOnly)) return 4;
    if (tp == typeof(TimeOnly)) return 2;
    // Dados vetoriais
    if (tp == typeof(byte[])) return ((byte[])Dado).Length;
    if (tp == typeof(sbyte[])) return ((sbyte[])Dado).Length;
    if (tp == typeof(short[])) return ((short[])Dado).Length;
    if (tp == typeof(ushort[])) return ((ushort[])Dado).Length;
    if (tp == typeof(int[])) return ((int[])Dado).Length;
    if (tp == typeof(uint[])) return ((uint[])Dado).Length;
    if (tp == typeof(long[])) return ((long[])Dado).Length;
    if (tp == typeof(ulong[])) return ((ulong[])Dado).Length;
    if (tp == typeof(DateTime[])) return ((DateTime[])Dado).Length;
    if (tp == typeof(DateOnly[])) return ((DateOnly[])Dado).Length;
    if (tp == typeof(TimeOnly[])) return ((TimeOnly[])Dado).Length;

    return 0;
  }
  /// <summary>
  /// Retorna a data do início do dia.
  /// </summary>
  /// <remarks>
  /// Criado 09/10/2023
  /// </remarks>
  /// <param name="Data">Data a ser processada.</param>
  /// <returns>Data com o final 00:00:00</returns>
  public static DateTime? InicioDia(DateTime? Data)
  {
    if (Data == null) return null;
    return InicioDia((DateTime)Data);
  }
  /// <summary>
  /// Retorna a data/hora do fim do dia.
  /// </summary>
  /// <remarks>
  /// Criado 09/10/2023
  /// </remarks>
  /// <param name="Data">Data a ser processada.</param>
  /// <returns>Data com o final 23:59:59</returns>
  public static DateTime? FimDia(DateTime? Data)
  {
    if (Data == null) return null;
    return FimDia((DateTime)Data);
  }
  public static DateTime InicioDia(DateTime Data)
  {
    return new DateTime(Data.Year, Data.Month, Data.Day);
  }
  public static DateTime FimDia(DateTime Data)
  {
    return new DateTime(Data.Year, Data.Month, Data.Day, 23, 59, 59);
  }
  public static DateTime? InicioMes(DateTime? Data)
  {
    if (Data == null) return null;
    return InicioMes((DateTime)Data);
  }
  public static DateTime? FimMes(DateTime? Data)
  {
    if (Data == null) return null;
    return FimMes((DateTime)Data);
  }
  public static DateTime InicioMes(DateTime Data)
  {
    return new DateTime(Data.Year, Data.Month, 1);
  }
  public static DateTime FimMes(DateTime Data)
  {
    DateTime data = Data.AddMonths(1);
    data = new DateTime(data.Year, data.Month, 1, 23, 59, 59);
    return data.AddDays(-1);
  }

  /// <summary>
  /// Tenta extrair de uma cadeia de caracteres o primeiro e-mail de uma lista desordenada.
  /// Criado 20/03/2023
  /// </summary>
  /// <param name="Cadeia">Cadeia de caracteres a ser analizada.</param>
  /// <returns>Primeiro e-mail encontrado.</returns>
  public static string PrimeiroEmail(string Cadeia)
  {
    Cadeia = Cadeia.Trim();
    int pos = Cadeia.IndexOf(';', StringComparison.CurrentCulture);
    if (pos < 0) pos = Cadeia.IndexOf(',', StringComparison.CurrentCulture);
    if (pos < 0) pos = Cadeia.IndexOf(' ', StringComparison.CurrentCulture);
    if (pos < 0) pos = Cadeia.IndexOf('\\', StringComparison.CurrentCulture);
    if (pos < 0) pos = Cadeia.IndexOf('/', StringComparison.CurrentCulture);
    if (pos < 0) pos = Cadeia.IndexOf('\n', StringComparison.CurrentCulture);  // ENTER
    if (pos < 0) pos = Cadeia.IndexOf('\t', StringComparison.CurrentCulture);  // TAB
    if (pos < 0) return Cadeia;

    return Cadeia[..pos];
  }




  /// <summary>
  /// Retorna a extensão de um arquivo passado baseado na última vírgula.
  /// </summary>
  /// <remarks>
  /// Criado em 12/08/2023
  /// </remarks>
  /// <param name="Arquivo">Arquivo a ser analisado</param>
  /// <returns>Extensão do arquivo em letras minúsculas.</returns>
  public static string ExtensaoArquivo(string Arquivo)
  {
    if (Arquivo.IndexOf('.') < 0) return "";
    if (Arquivo[^1] == '.') return "";

    return Arquivo[(Arquivo.LastIndexOf('.') + 1)..].ToLower();
  }
}
