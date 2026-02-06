using System.Text;
using System.Text.RegularExpressions;

namespace fets_2025;

public static class Formatacao
{
  #region TRATAMENTO NÚMEROS
  public enum FormatoDecimal
  {
    Brasil,
    EUA
  }

  /// <summary>
  /// Retorna o sexo por extenso.
  /// </summary>
  /// <remarks>
  /// Criado 09/07/2023
  /// </remarks>
  /// <param name="Sexo">Sexo a ser avaliado.</param>
  /// <returns>Sexo por extenso.</returns>
  public static string SexoExtenso(char Sexo)
  {
    return Sexo switch
    {
      'M' => "Masculino",
      'F' => "Feminino",
      'J' => "Jurídico",
      _ => "Outros",
    };
    ;
  }

  /// <summary>
  /// Traz um string somente com os números inteiros provenientes.
  /// </summary>
  /// <param name="Valor">Valor a ser filtrado</param>
  /// <returns>String de número inteiro limpo.</returns>
  public static string NumeroInteiroLimpo(string Valor)
  {
    string v = NumeroInteiro(Valor);

    if (v == "0")
      v = "";

    return v;
  }

  /// <summary>
  /// Traz um string somente com os números inteiros provenientes, trazendo 0 caso não haja nada.
  /// </summary>
  /// <param name="Valor">Valor a ser filtrado</param>
  /// <returns>String de número inteiro limpo.</returns>
  public static string NumeroInteiro(string Valor)
  {
    string ret;
    char c;
    bool neg;
    int x;

    if (Valor == null)
      return ("");

    if (Valor.Length > 0)
      neg = (Valor[..1] == "-");
    else
      return "0";

    ret = "";

    for (x = 0; x <= Valor.Length - 1; x++)
    {
      c = Convert.ToChar(Valor.Substring(x, 1));
      if ((c >= '0') && (c <= '9'))
        ret += c;
    }

    if (neg)
      ret = "-" + ret;

    if (ret.Length == 0)
      ret = "0";

    return (ret);
  }



  /// <summary>
  /// Limpa o lixo de uma cadeia de caracteres retornando apenas o que faz parte do número decimal, com o separador de decimal especificado.
  /// </summary>
  /// <param name="Valor">Número a ser limpo.</param>
  /// <param name="Separator">Separador decimal , ou .</param>
  /// <returns>Cadeia de números limpa.</returns>
  public static string NumeroDecimal(string Valor, string Separador)
  {
    bool flag, neg;
    int x;
    string s, t;


    neg = false;

    if (Valor == null)
      return ("");
    if (Valor.Length > 0)
    {
      neg = (Valor[..1] == "-");
      if (Valor[..1] == Separador)
        Valor = "0" + Valor;
    }

    flag = true;
    s = "";

    for (x = Valor.Length - 1; x >= 0; x--)
    {
      t = Valor.Substring(x, 1);
      if (t == "," || t == ".")
        t = Separador;

      if (((Convert.ToChar(t) >= '0') && (Convert.ToChar(t) <= '9')) || t == Separador && flag)
      {
        s = t.ToString() + s;
        if (t == Separador)
          flag = false;
      }
    }

    if (neg)
      s = "-" + s;

    if (s.Length == 0)
      s = "0";

    return (s);
  }

  /// <summary>
  /// Formata um número de acordo com o formato de separador desejado.
  /// </summary>
  /// <param name="Valor">Valor a ser formatado.</param>
  /// <param name="Separador">Formato do separador.</param>
  /// <returns>Valor formatado.</returns>
  public static string NumeroDecimal(string Valor, FormatoDecimal Separador)
  {
    string s;

    if (Separador == FormatoDecimal.Brasil)
      s = ",";
    else
      s = ".";

    return NumeroDecimal(Valor, s);
  }

  /// <summary>
  /// Formata um número float de acordo com o formato de separador desejado.
  /// </summary>
  /// <param name="Valor">Valor a ser formatado.</param>
  /// <param name="Separador">Formato do separador.</param>
  /// <returns>Valor formatado.</returns>
  public static string NumeroDecimal(float Valor, FormatoDecimal Separador)
  {
    return NumeroDecimal(Valor.ToString(), Separador);
  }
  /// <summary>
  /// Formata um número float de acordo com o formato de separador desejado.
  /// </summary>
  /// <param name="Valor">Valor a ser formatado.</param>
  /// <param name="Separador">Formato do separador.</param>
  /// <returns>Valor formatado.</returns>
  public static string NumeroDecimal(double Valor, FormatoDecimal Separador)
  {
    return NumeroDecimal(Valor.ToString(), Separador);
  }

  /// <summary>
  /// Formata um número decimal de acordo com o formato de separador desejado.
  /// </summary>
  /// <param name="Valor">Valor a ser formatado.</param>
  /// <param name="Separador">Formato do separador.</param>
  /// <returns>Valor formatado.</returns>
  public static string NumeroDecimal(decimal Valor, FormatoDecimal Separador)
  {
    return NumeroDecimal(Valor.ToString(), Separador);
  }

  /// <summary>
  /// Formata um número de acordo com o número de casas decimais desejadas.
  /// </summary>
  /// <param name="Valor">Número a ser formatado.</param>
  /// <param name="Separador">Separador decimal.</param>
  /// <param name="Decimais">Quantidade de casas decimais.</param>
  /// <returns>Cadeia de caracteres formatadas.</returns>
  public static string NumeroDecimal(string Valor, string Separador, int Decimais)
  {
    if (Valor.Length == 0)
      return "";
    if (Decimais == 0)
      return Valor;

    string valor = NumeroDecimal(Valor, Separador);

    int pontocorte = valor.IndexOf(Separador, 0);
    if (pontocorte == -1)
    {
      pontocorte = valor.Length;
      valor += Separador + "0";
    }
    string inteiro = valor[..pontocorte];
    string dec = valor[(pontocorte + 1)..].PadRight(Decimais, '0');
    if (dec.Length > Decimais)
      dec = dec[..Decimais];

    return inteiro + Separador + dec;

  }

  /// <summary>
  /// Formata um número de acordo com o número de casas decimais desejadas.
  /// </summary>
  /// <param name="Valor">Número a ser formatado.</param>
  /// <param name="Separador">Separador decimal.</param>
  /// <param name="Decimais">Quantidade de casas decimais.</param>
  /// <returns>Cadeia de caracteres formatadas.</returns>
  public static string NumeroDecimal(string Valor, FormatoDecimal Separador, int Decimais)
  {
    string separador;

    if (Separador == FormatoDecimal.Brasil)
      separador = ",";
    else
      separador = ".";


    return NumeroDecimal(Valor, separador, Decimais);
  }

  /// <summary>
  /// Formata um número float de acordo com o número de casas decimais desejadas.
  /// </summary>
  /// <param name="Valor">Número a ser formatado.</param>
  /// <param name="Separador">Separador decimal.</param>
  /// <param name="Decimais">Quantidade de casas decimais.</param>
  /// <returns>Cadeia de caracteres formatadas.</returns>
  public static string NumeroDecimal(decimal Valor, FormatoDecimal Separador, int Decimais)
  {
    return NumeroDecimal(Valor.ToString(), Separador, Decimais);
  }

  /// <summary>
  /// Formata um número float de acordo com o número de casas decimais desejadas.
  /// </summary>
  /// <param name="Valor">Número a ser formatado.</param>
  /// <param name="Separador">Separador decimal.</param>
  /// <param name="Decimais">Quantidade de casas decimais.</param>
  /// <returns>Cadeia de caracteres formatadas.</returns>
  public static string NumeroDecimal(float Valor, FormatoDecimal Separador, int Decimais)
  {
    return NumeroDecimal(Valor.ToString(), Separador, Decimais);
  }/// <summary>
   /// Formata um número float de acordo com o número de casas decimais desejadas.
   /// </summary>
   /// <param name="Valor">Número a ser formatado.</param>
   /// <param name="Separador">Separador decimal.</param>
   /// <param name="Decimais">Quantidade de casas decimais.</param>
   /// <returns>Cadeia de caracteres formatadas.</returns>
  public static string NumeroDecimal(double Valor, FormatoDecimal Separador, int Decimais)
  {
    return NumeroDecimal(Valor.ToString(), Separador, Decimais);
  }


  /// <summary>
  /// Formata um número de acordo com o formato de separador desejado.
  /// </summary>
  /// <param name="Valor">Valor a ser formatado.</param>
  /// <param name="Separador">Valor formatado.</param>
  /// <returns></returns>
  public static string NumeroDecimal(decimal Valor, string Separador)
  {
    return NumeroDecimal(Valor.ToString(), Separador);
  }

  #endregion


  #region DOCUMENTOS
  /// <summary>
  /// Realiza uma limpeza de pontos, traços e outros caracteres do número de documento.
  /// </summary>
  /// <returns>Número a ser limpo.</returns>
  /// <param name="Documento">Documento limpo.</param>
  public static string LimpaDocumento(string Documento)
  {
    return Regex.Replace(Documento.TrimEnd(), @"[^0-9a-zA-Z]+", "").ToUpper();
  }

  public static string CNAE(string Valor)
  {
    Valor = Formatacao.NumeroInteiroLimpo(Valor);

    if (Valor.Length == 7)
      return Valor[..2] + "." + Valor.Substring(2, 2) + "-" + Valor.Substring(4, 1) + "-" + Valor.Substring(5, 2);
    else
      return Valor;
  }

  /// <summary>
  /// Retorna o CEP no formato 99999-999
  /// </summary>
  /// <param name="Valor">CEP a ser processado.</param>
  /// <returns>CEP no formato 99999-999</returns>
  public static string CEP(string Valor)
  {
    string x = NumeroInteiroLimpo(Valor);

    if (x.Length == 8)
      return string.Concat(x.AsSpan(0, 5), "-", x.AsSpan(x.Length - 3, 3));
    else
      return x;
  }

  /// <summary>
  /// Formata um número de telefone.
  /// </summary>
  /// <param name="Valor">Numero de telefone a ser formatado.</param>
  /// <returns>Numero de telefone no formato (xx) xxxx-xxxx.</returns>
  public static string Telefone(string Valor)
  {
    if (!Verificacao.IsTelefone(Valor))
      return "";

    string v = Formatacao.NumeroInteiroLimpo(Valor);

    if (v.Length == 10)
      return ("(" + Valor[..2] + ") " + Valor.Substring(2, 4) + "-" + Valor.Substring(6, 4));
    else
      return "(" + Valor[..2] + ") " + Valor.Substring(2, 1) + "." + Valor.Substring(3, 4) + "-" + Valor.Substring(7, 4);
  }

  /// <summary>
  /// Gera um telefone de 11 dígitos trucando possíveis anomalias.
  /// Criado em 05/05/2022
  /// </summary>
  /// <param name="Telefone">Telefone a ser formatado.</param>
  /// <returns>Telefone limpo.</returns>
  public static string AcertaTelefone(string Telefone)
  {
    if (Telefone == null) return "";
    Telefone = Formatacao.NumeroInteiroLimpo(Telefone);
    if (Telefone.Length < 10) return "";
    if (Telefone.Length > 11) Telefone = Telefone[..11];
    return Telefone;
  }


  /// <summary>
  /// Formata um CNPJ ou CPF no seu formato correspondente, dependendo do tamanho.
  /// </summary>
  /// <param name="Valor">CNPJ / CPF a ser processado.</param>
  /// <returns>Valor no formato 99.999.999/9999-99 ou 999.999.999-99.</returns>
  public static string CNPJCPF(string Valor)
  {
    string doc = NumeroInteiroLimpo(Valor);

    return doc.Length switch
    {
      14 => doc[..2] + "." + doc.Substring(2, 3) + "." + doc.Substring(5, 3) + "/" +
                doc.Substring(8, 4) + "-" + doc.Substring(doc.Length - 2, 2),
      11 => doc[..3] + "." + doc.Substring(3, 3) + "." + doc.Substring(6, 3) + "-" +
                doc.Substring(doc.Length - 2, 2),
      _ => (doc),
    };
  }

  /// <summary>
  /// Retorna uma classificação fiscal (NCM) no formato 9999.99.99.
  /// </summary>
  /// <param name="Valor">Valor a ser formatado.</param>
  /// <returns>Valor formatado.</returns>
  public static string NCM(string Valor)
  {
    string doc = NumeroInteiroLimpo(Valor);

    if (doc.Length != 8) return "";

    return doc[..4] + "." + doc.Substring(4, 2) + "." + doc[..^2];
  }
  /// <summary>
  /// Formata um número de inscrição estadual. 999.999.999.999
  /// </summary>
  /// <param name="Valor">Número a ser formatado.</param>
  /// <returns>Número formatado.</returns>
  public static string IE(string Valor)
  {
    string doc = NumeroInteiroLimpo(Valor);

    if (doc.Length == 12)
      return doc[..3] + "." + doc.Substring(3, 3) + "." + doc.Substring(6, 3) + "." + doc.Substring(9, 3);

    return doc;
  }


  /// <summary>
  /// Formata um valor de acordo com placa de veículo.
  /// </summary>
  /// <param name="placa">Placa a ser formatada.</param>
  /// <returns>Placa formatada AAA-9999.</returns>
  public static string Placa(string placa)
  {
    placa = SoLetraNumero(placa);
    if (!Verificacao.IsPlaca(placa))
      return placa;

    return string.Concat(placa[..3].ToUpper(), "-", placa.AsSpan(3));
  }

  #endregion


  #region TRANSFORMAÇÃO_STRINGS
  /// <summary>
  /// Inverte uma cadeia de caracteres.
  /// </summary>
  /// <param name="Cadeia">Cadeia de caracteres a ser invertida.</param>
  /// <returns>Cadeia de caracteres invertida.</returns>
  public static string Inverte(string Cadeia)
  {
    string y = "";
    for (int x = Cadeia.Length; x != -1; x--)
      y = string.Concat(y, Cadeia.AsSpan(x, 1));

    return y;
  }
  /// <summary>
  /// Retorna um string de caracteres sempre num tamanho fixo, se necessário, trunca-o.
  /// </summary>
  /// <param name="s">String a ser formatado.</param>
  /// <param name="tamanho">Tamanho do string.</param>
  /// <param name="preenchimento">Indica o caractere de preenchimento das eventuais sobras.</param>
  /// <returns>String formatado.</returns>
  public static string StringTamanhoFixo(string s, int tamanho, char preenchimento)
  {
    string r = s;

    if (r.Length > tamanho)
      r = r[..tamanho];
    else
      r = r.PadRight(tamanho, preenchimento);

    return r;
  }
  /// <summary>
  /// Retorna um string de caracteres sempre num tamanho fixo alinhada a direita, se necessário, trunca-a.
  /// </summary>
  /// <param name="s">String a ser formatado.</param>
  /// <param name="tamanho">Tamanho do string.</param>
  /// <param name="preenchimento">Indica o caractere de preenchimento das eventuais sobras.</param>
  /// <returns>String formatado.</returns>
  public static string StringTamanhoFixoDireita(string s, int tamanho, char preenchimento)
  {
    string r = s;

    if (r.Length > tamanho)
      r = r[..tamanho];
    else
      r = r.PadLeft(tamanho, preenchimento);

    return r;
  }

  /// <summary>
  /// Retorna um string de caracteres sempre num tamanho fixo, se necessário, trunca-o.
  /// </summary>
  /// <param name="s">String a ser formatado.</param>
  /// <param name="tamanho">Tamanho do string.</param>
  /// <returns>String formatado.</returns>
  public static string StringTamanhoFixo(string s, int tamanho)
  {
    return StringTamanhoFixo(s, tamanho, ' ');
  }

  /// <summary>
  /// Retorna um string de carateres truncado em n posições, caso seja necessário.
  /// </summary>
  /// <param name="s">String a ser truncada.</param>
  /// <param name="tamanho">Tamanho da string.</param>
  /// <returns>String com tamanho máximo definido.</returns>
  public static string TruncaString(string s, int tamanho)
  {
    return StringTamanhoFixo(s, tamanho).TrimEnd();
  }
  public static string TruncaNumeroLimpo(string s, int t)
  {
    s = NumeroInteiroLimpo(s);
    if (s.Length > t) s = s[..t];
    return s;
  }

  /// <summary>
  /// Retorna apenas letras e números.
  /// </summary>
  /// <param name="Valor">String a ser tratada.</param>
  /// <returns>Valor filtrado.</returns>
  public static string SoLetraNumero(string Valor)
  {
    string r = "";
    char c;

    for (int x = 0; x < Valor.Length; x++)
    {
      c = Convert.ToChar(Valor.ToUpper().Substring(x, 1));

      if ((c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9'))
        r += c.ToString();
    }

    return r;
  }

  public static string LimpaString(string Valor)
  {
    StringBuilder r = new();
    string permitidos = "abcdefghijklmnopqrstuvxywzABCDEFGHIJKLMNOPQRSTUVXYWZ0123456789" +
      ",.;/<>:?\"'!@#$%&*()-=_+§[]{}°ºª|" +
      "áéíóúçãõàÁÉÍÓÚÇÃÕÀâêôÂÊÔäüÂÊÔÄÜ";

    foreach (char c in Valor)
      if (permitidos.Contains(c)) r.Append(c);

    return r.ToString();
  }
  public static string ConsultaIBGE(string Cadeia)
  {
    return Cadeia.ToLower()
      .Replace('á', 'a').Replace('ã', 'a').Replace('à', 'a').Replace('ä', 'a').Replace('â', 'a')
      .Replace('é', 'e').Replace('ê', 'e').Replace('ë', 'e')
      .Replace('í', 'i').Replace('ï', 'i')
      .Replace('ó', 'o').Replace('õ', 'o').Replace('ô', 'o').Replace('ö', 'o')
      .Replace('ú', 'u').Replace('ü', 'u').Replace('ù', 'u')
      .Replace(' ', '-');

  }
  #endregion
}
