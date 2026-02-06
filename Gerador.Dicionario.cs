using System.Reflection;

namespace fets_2025;

public static class Gerador
{
  public static class Dicionario
  {
    #region CAMPOS
    /// <summary>
    /// Gera uma lista com as propriedades do objeto passado.
    /// </summary>
    /// <remarks>
    /// Criado 02/07/2025
    /// </remarks>
    /// <param name="o">Objeto a ser analisado.</param>
    /// <param name="Exclusoes">String com as exclusões.</param>
    /// <param name="Adicoes">String com as adicções.</param>
    /// <returns>Lista de campos.</returns>
    public static string[] Campos(object o, string? Exclusoes = null, string? Adicoes = null) =>
      Campos(o, string.IsNullOrEmpty(Exclusoes) ? [] : Exclusoes.Split(',', StringSplitOptions.RemoveEmptyEntries),
        string.IsNullOrEmpty(Adicoes) ? [] : Adicoes.Split(',', StringSplitOptions.RemoveEmptyEntries)
        );

    /// <summary>
    /// Gera uma lista com as propriedades do objeto passado.
    /// </summary>
    /// <remarks>
    /// Criado 02/07/2025
    /// </remarks>
    /// <param name="o">Objeto a ser analisado.</param>
    /// <param name="Exclusoes">Exclusões a serem apreciadas.</param>
    /// <param name="Adicoes">Adições não inclusas.</param>
    /// <returns>Array com os campos.</returns>
    public static string[] Campos(object o, string[]? Exclusoes = null, string[]? Adicoes = null)
    {
      List<string> r = [];
      Exclusoes ??= [];
      Adicoes ??= [];

      for (int x = 0; x < Exclusoes.Length; x++) Exclusoes[x] = Exclusoes[x].ToUpper();

      Type tipo = o.GetType();
      PropertyInfo[] propriedades = tipo.GetProperties();

      foreach (PropertyInfo p in propriedades)
        if (!Exclusoes.Contains(p.Name.ToUpper()))
          r.Add(p.Name);

      foreach (string p in Adicoes)
        r.Add(p);

      return [.. r];
    }
    #endregion

    #region SIMPLES
    /// <summary>
    /// Converte um objeto qualquer em um dicionário contendo nome do campo e valor.
    /// </summary>
    /// <remarks>
    /// Criado 21/03/2023
    /// Alterado 04/07/2025 - Criado possibilidade de inserção adicional de dados
    /// </remarks>
    /// <param name="Objeto">Objeto a ser convertido.</param>
    /// <param name="Exclusoes">Exclusões a serem desconsideradas.</param>
    /// <param name="Adicionais">Campos e valores adicionais.</param>
    /// <returns>Dicionário contendo chaves e valores.</returns>
    public static Dictionary<string, object?> Simples(object Objeto, string[]? Exclusoes = null, Dictionary<string, object?>? Adicionais = null)
    {
      Dictionary<string, object?> ret = [];

      Exclusoes ??= [];
      Adicionais ??= [];
      for (int x = 0; x < Exclusoes.Length; x++) Exclusoes[x] = Exclusoes[x].ToUpper();

      Type tipo = Objeto.GetType();
      PropertyInfo[] propriedades = tipo.GetProperties();

      // Varre o objeto em busca das propriedades
      foreach (PropertyInfo p in propriedades)
        if (!Exclusoes.Contains(p.Name.ToUpper()))
          ret.Add(p.Name, p.GetValue(Objeto));

      // Adiciona os dados do dicionário
      foreach (KeyValuePair<string, object?> kvp in Adicionais)
        ret.Add(kvp.Key, kvp.Value);


      return ret;
    }

    /// <summary>
    /// Converte um objeto qualquer em um dicionário contendo nome do campo e valor.
    /// Versão string
    /// </summary>
    /// <remarks>
    /// Criado 14/04/2023
    /// Alterado 04/07/2025 - Criado possibilidade de inserção adicional de dados
    /// </remarks>
    /// <param name="Objeto">Objeto e a ser convertido.</param>
    /// <param name="Exclusoes">Exclusões a serem desconsideradas.</param>
    /// <param name="Adicionais">Campos e valores adicionais.</param>
    /// <returns>Dicionário contendo chaves e valores.</returns>
    public static Dictionary<string, object?> Simples(object Objeto, string? Exclusoes = null, Dictionary<string, object?>? Adicionais = null)
    {
      string[] exc = (Exclusoes ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries);
      return Simples(Objeto, exc, Adicionais);
    }
    #endregion

    #region VARIOS
    /// <summary>
    /// Converte uma lista de qualqer objeto em dicionários contendo nome do campo e valor.
    /// </summary>
    /// <remarks>
    /// Criado 14/04/2023
    /// Alterado 04/07/2025 - Adicionado o sistema de adições.
    /// </remarks>
    /// <param name="Objetos">Lista de objetos a serem convertidos.</param>
    /// <param name="Exclusoes">Lista de campos que devem ser ignorados.</param>
    /// <param name="Adicoes">Adições de dados, deve estar no mesmo índice dos objetos.</param>
    /// <returns>Lista de dicionários contendo chaves e valores.</returns>
    public static List<Dictionary<string, object?>> Lista(object[] Objetos, string? Exclusoes = null, Dictionary<string, object?>[]? Adicoes = null)
    => Lista(Objetos, (Exclusoes ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries), Adicoes);



    /// <summary>
    /// Converte uma lista de qualqer objeto em dicionários contendo nome do campo e valor.
    /// </summary>
    /// <remarks>
    /// Criado 21/03/2023
    /// Alterado 04/07/2025 - Adicionado o sistema de adições.
    /// </remarks>
    /// <param name="Objetos">Lista de objetos a serem convertidos.</param>
    /// <param name="Exclusoes">Lista de campos que devem ser ignorados.</param>
    /// <param name="Adicoes">Adições de dados, deve estar no mesmo índice dos objetos.</param>
    /// <returns>Lista de dicionários contendo chaves e valores.</returns>
    public static List<Dictionary<string, object?>> Lista(object[] Objetos, string[] Exclusoes, Dictionary<string, object?>[]? Adicoes = null)
    {
      if (Adicoes != null)
        if (Objetos.Length != Adicoes.Length) throw new Exception("O número de objetos e o de adições difere.");

      List<Dictionary<string, object?>> lista = [];
      int x;

      for (x = 0; x < Objetos.Length; x++)
        lista.Add(Simples(Objetos[x], Exclusoes, Adicoes?[x]));

      return lista;
    }
    #endregion
  }
}