namespace fets_2025;

public static class Conversao
{
  public static byte ParaByte(object? Valor) => Convert.ToByte(Formatacao.NumeroInteiro(Valor!.ToString() ?? "0"));

  public static short ParaInt16(object? Valor) => Convert.ToInt16(Formatacao.NumeroInteiro(Valor!.ToString() ?? "0"));

  public static int ParaInt32(object? Valor) => Convert.ToInt32(Formatacao.NumeroInteiro(Valor!.ToString() ?? "0"));

  public static long ParaInt64(object? Valor) => Convert.ToInt64(Formatacao.NumeroInteiro(Valor!.ToString() ?? "0"));

  public static string? ParaBase64(byte[]? Origem, bool RetornaNulo = false)
  {
    bool nl = RetornaNulo && Origem == null;
    if (Origem != null) nl = nl || Origem.Length == 0;
    return nl ? null : Convert.ToBase64String(Origem!);
  }

  public static byte[]? DeBase64(string? Origem, bool RetornaNulo = false)
  {
    if (string.IsNullOrEmpty(Origem))
      return RetornaNulo ? null : Array.Empty<byte>();
    return Verificacao.IsBase64String(Origem) ? Convert.FromBase64String(Origem) : (RetornaNulo ? null : Array.Empty<byte>());
  }

  public static byte[] Stream2ByteArray(Stream entrada)
  {
    MemoryStream ms = new();
    entrada.CopyTo(ms);
    return ms.ToArray();
  }

  #region DICTIONARY_ARRAY
  public static Dictionary<short, byte> Array2Dictionary(short[][] Dados)
  {
    Dictionary<short, byte> ret = new();

    for (int c = 0; c < Dados.Length; c++)
      ret.Add(Dados[c][0], Convert.ToByte(Dados[c][1]));

    return ret;
  }

  #endregion
}