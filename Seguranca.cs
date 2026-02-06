using System.Text;
using System.Security.Cryptography;
using System.Globalization;

namespace fets_2025;

public static class Seguranca
{
  /// <summary>
  /// Gera uma senha randômica.
  /// </summary>
  /// <returns>A senha.</returns>
  /// <param name="Tamanho">Tamanho que a senha deve ter.</param>
  /// <param name="Numero">Informa se inclui números na senha.</param>
  /// <param name="Maiuscula">Informa se inclui letras maiúsculas na senha.</param>
  /// <param name="Minuscula">Informa se inclui letras minúsculas na senha.</param>
  /// <param name="Especiais">Informa se inclui caracteres especiais na senha.</param>
  public static string GeraSenha(int Tamanho = 8, bool Numero = true, bool Maiuscula = true, bool Minuscula = true, bool Especiais = false)
  {
    string erros = "";
    const string numeros = "0123456789";
    const string maiusculas = "ABCDEFGHJKLMNOPQRSTUVWXYZ";
    const string minusculas = "abcdefghijkmnopqrstuvwxyz";
    const string especiais = "!@#$%&*+-?.,<>}{][=";
    string caracteresPermitidos = "";
    if (Numero) caracteresPermitidos += numeros;
    if (Maiuscula) caracteresPermitidos += maiusculas;
    if (Minuscula) caracteresPermitidos += minusculas;
    if (Especiais) caracteresPermitidos += especiais;

    if (caracteresPermitidos.Length == 0) erros += "Nenhuma opção de caracter foi definida." + Environment.NewLine;
    if (Tamanho <= 0) erros += "A senha gerada deve ter pelo menos um caractere." + Environment.NewLine;
    if (erros.Length > 0) throw new Exception(erros);

    char[] chars = new char[Tamanho];
    Random rd = new();
    for (int i = 0; i < Tamanho; i++)
      chars[i] = caracteresPermitidos[rd.Next(0, caracteresPermitidos.Length)];

    return new string(chars);
  }


  /// <summary>
  /// Executa uma simples criptografia de dados com retorno.
  /// </summary>
  /// <param name="Cadeia">Cadeia de caracteres a ser criptografada.</param>
  /// <returns>Cadeia de caracter criptografada.</returns>
  public static string CriptografaSimples(string Cadeia)
  {
    byte[] raw = Encoding.UTF8.GetBytes(Cadeia);
    byte fator;
    while ((fator = Convert.ToByte(GeraSenha(1, true, false, false, false))) == 0) { }
    bool comp = fator == 1 || fator == 5 || fator == 8;

    for (int x = 0; x < raw.Length; x++)
      raw[x] = Convert.ToByte(x % 2 == (comp ? 1 : 0) ? raw[x] + fator : raw[x] - fator);

    fator += 105;
    return string.Concat(fator.ToString("x").AsSpan(1, 1), Convert.ToBase64String(raw), fator.ToString("x").AsSpan(0, 1));
  }

  /// <summary>
  /// Decriptografa uma cadeia de caracteres previamente criptografada.
  /// </summary>
  /// <param name="Cadeia">Cadeia criptografada.</param>
  /// <returns>Cadeia decriptografada.</returns>
  public static string DecriptografaSimples(string Cadeia)
  {
    if (Cadeia.Length < 2) throw new Exception("Decripto: Cadeia de caracteres inválida.");

    byte[] raw = Convert.FromBase64String(Cadeia[1..^1]);
    byte fator = Convert.ToByte(int.Parse(string.Concat(Cadeia.AsSpan(Cadeia.Length - 1), Cadeia.AsSpan(0, 1)), NumberStyles.HexNumber) - 105);
    bool comp = fator == 1 || fator == 5 || fator == 8;

    for (int x = 0; x < raw.Length; x++)
      raw[x] = Convert.ToByte(x % 2 == (comp ? 1 : 0) ? raw[x] - fator : raw[x] + fator);

    return Encoding.UTF8.GetString(raw);
  }


  /// <summary>
  /// Gera uma sequência de 32 caraceres para criptografar em mão única uma cadeia qualquer.
  /// </summary>
  /// <param name="Cadeia">Cadeia de caracateres a ser criptografada.</param>
  /// <returns>Cadeia de caracteres criptografada.</returns>
  public static string CriptografaMD5(string? Cadeia)
  {
    Cadeia ??= "";

    MD5 md5 = MD5.Create();
    byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(Cadeia);
    byte[] hash = md5.ComputeHash(inputBytes);
    System.Text.StringBuilder sb = new();
    for (int i = 0; i < hash.Length; i++)
      sb.Append(hash[i].ToString("X2"));
    return sb.ToString();
  }


}

/// <summary>
/// Gerenciamento de usuário, senha e token codificados.
/// </summary>
public class CodificacaoUsuarioSenha
{
  /// <summary>
  /// Opcional, token a ser codificado.
  /// </summary>
  public string? Token { get; set; }
  /// <summary>
  /// User Id
  /// </summary>
  public string UserId { get; set; } = "";
  /// <summary>
  /// Senha
  /// </summary>
  public string Senha { get; set; } = "";

  /// <summary>
  /// Decodifica usuário, senha e token trazendo as propriedades.
  /// Criado 06/09/2022
  /// </summary>
  /// <param name="Codigo">Código criptografado a ser decodificado.</param>
  public void DecodificaUsuarioSenhaToken(string Codigo)
  {
    string r;
    string[] rt;
    int i;
    byte[] chars = Encoding.UTF8.GetBytes(Codigo);

    for (i = 0; i < chars.Length; i++)
    {
      chars[i] = (byte)(i % 2 != 0 ? chars[i] + 1 : chars[i] - 1);
    }
    r = Encoding.UTF8.GetString(chars);

    if (!Verificacao.IsBase64String(r)) throw new Exception("Codificação inválida.");
    byte[] bytes = Convert.FromBase64String(r);
    string dcp = Encoding.UTF8.GetString(bytes, 0, bytes.Length);
    if (dcp.IndexOf('\t') < 0) throw new Exception("Valor codificado inválido.");
    rt = dcp.Split('\t');
    UserId = rt[0].TrimEnd();
    Senha = rt[1].TrimEnd();
    if (rt.Length > 2)
      Token = rt[2].TrimEnd();
  }
  /// <summary>
  /// Codifica o usuário/senha (ou token) da instância retornando o string.
  /// Criado 06/09/2022
  /// </summary>
  /// <returns>String codificada.</returns>
  public string CodificaUsuarioSenha()
  {
    string fnt = UserId.Trim() + "\t" + Senha.Trim() + (string.IsNullOrEmpty(Token) ? "" : "\t" + Token.Trim());
    fnt = Convert.ToBase64String(Encoding.UTF8.GetBytes(fnt));
    byte[] ar = Encoding.UTF8.GetBytes(fnt);
    int i;

    for (i = 0; i < ar.Length; i++)
      ar[i] = (byte)(i % 2 == 0 ? ar[i] + 1 : ar[i] - 1);

    return Encoding.UTF8.GetString(ar, 0, ar.Length);
  }

  /// <summary>
  /// Cria uma instância baseado num código recebido.
  /// </summary>
  /// <param name="Codigo">Código codificado.</param>
  /// <returns>Instância.</returns>
  public static CodificacaoUsuarioSenha DecodificacaoUsuarioSenhaToken(string Codigo)
  {
    CodificacaoUsuarioSenha ret = new();
    ret.DecodificaUsuarioSenhaToken(Codigo);
    return ret;
  }
}