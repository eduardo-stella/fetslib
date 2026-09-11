namespace fets_2025;

/// <summary>
/// Extension methods para manipulação de strings.
/// </summary>
/// <remarks>
/// Criado em 22/07/2026.
/// </remarks>
public static class StringExtensions
{
  /// <summary>
  /// Trunca uma string para um tamanho máximo especificado.
  /// </summary>
  /// <remarks>
  /// Criado em 22/07/2026.
  /// </remarks>
  /// <param name="value">String a ser truncada.</param>
  /// <param name="maxLength">Tamanho máximo da string.</param>
  /// <returns>String truncada se exceder o tamanho máximo; caso contrário, retorna a string original.</returns>
  public static string Truncar(this string value, int maxLength)
  {
    if (string.IsNullOrEmpty(value)) return value;
    return value.Length <= maxLength ? value : value[..maxLength];
  }
  /// <summary>
  /// Verifica se o comprimento da string está entre os valores mínimo e máximo especificados.
  /// </summary>
  /// <remarks>
  /// Criado em 22/07/2026.
  /// </remarks>
  /// <param name="value">String a ser verificada.</param>
  /// <param name="minLength">Comprimento mínimo da string.</param>
  /// <param name="maxLength">Comprimento máximo da string.</param>
  /// <returns>True se o comprimento da string estiver entre os valores mínimo e máximo; caso contrário, false.</returns>
  public static bool IsBetween(this string value, int minLength, int maxLength)
  {
    if (string.IsNullOrEmpty(value)) return false;
    return value.Length >= minLength && value.Length <= maxLength;
  }
}

public static class DateTimeExtensions
{
  /// <summary>
  /// Converte um DateTime para o formato de data brasileira (dd/MM/yyyy).
  /// </summary>
  /// <remarks>
  /// Criado em 22/07/2026.
  /// </remarks>
  /// <param name="dateTime">Data a ser formatada.</param>
  /// <returns>String representando a data no formato brasileiro.</returns>
  public static string ToBrazilianDateFormat(this DateTime dateTime) => dateTime.ToString("dd/MM/yyyy");

  /// <summary>
  /// Verifica se um DateTime está entre duas datas especificadas.
  /// </summary>
  /// <remarks>
  /// Criado em 22/07/2026.
  /// </remarks>
  /// <param name="dateTime">Data a ser verificada.</param>
  /// <param name="startDate">Data de início do intervalo.</param>
  /// <param name="endDate">Data de término do intervalo.</param>
  /// <returns>True se a data estiver entre as datas especificadas; caso contrário, false.</returns>
  public static bool IsBetween(this DateTime dateTime, DateTime startDate, DateTime endDate)
  {
    return dateTime >= startDate && dateTime <= endDate;
  }
}

/// <summary>
/// Extensões matemáticas para arredondamento de valores.
/// </summary>
/// <remarks>
/// Criado em 22/07/2026.
/// </remarks>
public static class MathExtensions
{
  /// <summary>
  /// Arredonda um valor decimal para cima, utilizando o padrão comercial (AwayFromZero).
  /// </summary>
  /// <param name="Valor">Valor a ser arredondado.</param>
  /// <param name="CasasDecimais">Número de casas decimais (padrão: 2).</param>
  /// <returns>Valor arredondado.</returns>
  public static decimal ArredondarMeioPraCima(this decimal Valor, int CasasDecimais = 2)
  {
    return Math.Round(Valor, CasasDecimais, MidpointRounding.AwayFromZero);
  }
  /// <summary>
  /// Arredonda um valor double para cima, utilizando o padrão comercial (AwayFromZero).
  /// </summary>
  /// <param name="Valor">Valor a ser arredondado.</param>
  /// <param name="CasasDecimais">Número de casas decimais (padrão: 2).</param>
  /// <returns>Valor arredondado.</returns>
  public static double ArredondarMeioPraCima(this double Valor, int CasasDecimais = 2)
  {
    return Math.Round(Valor, CasasDecimais, MidpointRounding.AwayFromZero);
  }
}