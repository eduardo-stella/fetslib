using System.Text.RegularExpressions;

namespace fets_2025;

public static class Verificacao
{
  /// <summary>
  /// Verifica se o telefone passado é válido.
  /// </summary>
  /// <param name="telefone">Telefone a ser verificado.</param>
  /// <param name="obrigatorio">Informa se é obrigatório o preenchimento.</param>
  /// <returns>Avaliação.</returns>
  public static bool IsTelefone(string telefone, bool obrigatorio = true)
  {
    int t = Formatacao.NumeroInteiroLimpo(telefone).Length;
    return (t >= 10 && t <= 11) || (!obrigatorio && t == 0);
  }

  public static bool IsPlaca(string placa)
  {
    string p = Formatacao.SoLetraNumero(placa).ToUpper();

    return p.Length == 7;
  }


  public static bool IsBase64String(string s)
  {
    if (string.IsNullOrEmpty(s)) return false;
    s = s.Trim();
    return (s.Length % 4 == 0) && Regex.IsMatch(s, @"^[a-zA-Z0-9\+/]*={0,3}$", RegexOptions.None);

  }


  /// <summary>
  /// Verifica se a cadeia de caracteres passada é um CEP válido.
  /// </summary>
  /// <param name="Value">Cadeia a ser testada.</param>
  /// <returns>Verdadeiro caso a cadeia passada seja um CEP válido.</returns>
  public static bool IsCEP(string Value, bool Obrigatorio = true)
  {
    string tmp = Formatacao.NumeroInteiroLimpo(Value);
    return (tmp.Length == 8 || (!Obrigatorio && tmp.Length == 0));
  }

  /// <summary>
  /// Verifica se a cadeia de caracteres passada é um e-mail válido.
  /// </summary>
  /// <param name="Valor">Cadeia a ser verificada.</param>
  /// <returns>Verdadeiro caso seja um e-mail válido.</returns>
  public static bool IsEmail(string EMail, bool Obrigatorio = true)
  {
    const string caracteresvalidos = "abcdefghijklmnopqrstuvxwyzABCDEFGHIJKLMNOPQRSTUVXWYZ0123456789@.-_";

    if (string.IsNullOrEmpty(EMail) && !Obrigatorio)
      return true;

    // Varre o e-mail a procura de caracteres que não fazem parte dos válidos.
    foreach (char c in EMail)
      if (!caracteresvalidos.Contains(c)) return false;

    // Verificações finais
    return EMail.Count(c => c == '@') == 1 && EMail.Any(c => c == '.') && EMail.Length > 6 && !EMail.Any(c => c == '\n');
  }



  /// <summary>
  /// Verifica se a cadeia de caracteres passada representa um URL válido.
  /// </summary>
  /// <param name="Valor">Cadeia a ser verificada.</param>
  /// <returns>Verdadeiro caso seja um URL válido.</returns>
  public static bool IsURL(string Valor)
  {
    return (Valor.IndexOf("http://") > -1 && Valor.IndexOf(".") > -1 && Valor.Length > 7);
  }


  /// <summary>
  /// Verifica se é um CNPJ ou CPF válido.
  /// </summary>
  /// <returns>Validade do documento.</returns>
  /// <param name="CNPJCPF">Cnpj / cpf a ser analisado.</param>
  /// <param name="Obrigatorio">Informa se é obrigatório o preenchimento.</param>
  public static bool IsCNPJCPF(string CNPJCPF, bool Obrigatorio = true)
  {
    string v = Formatacao.NumeroInteiroLimpo(CNPJCPF.Trim());
    if (!Obrigatorio && v.Length == 0) return true;

    return v.Length switch
    {
      14 => IsCNPJ(v),
      11 => IsCPF(v),
      _ => false,
    };
  }




  /// <summary>
  /// Verifica se a cadeia de caracteres passada é um CNPJ válido, testando inclusive o dígito verificador.
  /// </summary>
  /// <remarks>
  /// Alterado em 06/08/2025 - Inclusão de dígitos alfanuméricos.
  /// </remarks>
  /// <param name="CNPJ">CNPJ a ser testado.</param>
  /// <param name="Obrigatorio">Informa se o preenchimento é obrigatório.</param>
  /// <returns>Verdadeiro caso a cadeia passada seja um CNPJ válido.</returns>
  public static bool IsCNPJ(string CNPJ, bool Obrigatorio = true)
  {
    CNPJ = Formatacao.SoLetraNumero(CNPJ.ToUpper());
    if (!Obrigatorio && CNPJ.Length == 0) return true;
    if (CNPJ.Length != 14) return false;

    int Digito1, Digito2;
    string Digito;



    Digito = CNPJ[^2..]; // Pega os dois últimos dígitos
    CNPJ = CNPJ[..12];   // Pega os 12 primeiros dígitos

    /*
      Digito 1

      Sequencia de cálculo do segundo dígito:
      543298765432
    */

    Digito1 = ((ValorDigitoCNPJ(CNPJ[0]) * 5) + (ValorDigitoCNPJ(CNPJ[1]) * 4) +
    (ValorDigitoCNPJ(CNPJ[2]) * 3) + (ValorDigitoCNPJ(CNPJ[3]) * 2) +
    (ValorDigitoCNPJ(CNPJ[4]) * 9) + (ValorDigitoCNPJ(CNPJ[5]) * 8) +
    (ValorDigitoCNPJ(CNPJ[6]) * 7) + (ValorDigitoCNPJ(CNPJ[7]) * 6) +
    (ValorDigitoCNPJ(CNPJ[8]) * 5) + (ValorDigitoCNPJ(CNPJ[9]) * 4) +
    (ValorDigitoCNPJ(CNPJ[10]) * 3) + (ValorDigitoCNPJ(CNPJ[11]) * 2)) % 11;
    Digito1 = (Digito1 < 2) ? 0 : (11 - Digito1);

    /*
      Digito2

      Sequencia de cálculo do segundo dígito:
      6543298765432

      Obs: Adiciona-se o Digito1 ao final do Cnpj passado
    */
    Digito2 = ((ValorDigitoCNPJ(CNPJ[0]) * 6) + (ValorDigitoCNPJ(CNPJ[1]) * 5) +
    (ValorDigitoCNPJ(CNPJ[2]) * 4) + (ValorDigitoCNPJ(CNPJ[3]) * 3) +
    (ValorDigitoCNPJ(CNPJ[4]) * 2) + (ValorDigitoCNPJ(CNPJ[5]) * 9) +
    (ValorDigitoCNPJ(CNPJ[6]) * 8) + (ValorDigitoCNPJ(CNPJ[7]) * 7) +
    (ValorDigitoCNPJ(CNPJ[8]) * 6) + (ValorDigitoCNPJ(CNPJ[9]) * 5) +
    (ValorDigitoCNPJ(CNPJ[10]) * 4) + (ValorDigitoCNPJ(CNPJ[11]) * 3) +
    (Digito1 * 2)) % 11;
    Digito2 = (Digito2 < 2) ? 0 : (11 - Digito2);


    return (Digito1.ToString() + Digito2.ToString()) == Digito;
  }

  private static short ValorDigitoCNPJ(char Digito) => (short)((byte)Digito - 48);





  /// <summary>
  /// Verifica se a cadeia de caracteres passada é um CPF válido, testando inclusive o dígito verificador.
  /// </summary>
  /// <param name="CPF">CPF a ser testado.</param>
  /// <param name="Obrigatorio">Informa se é obrigatório o preenchimento.</param>
  /// <returns>Verdadeiro caso a cadeia passada seja um CPF válido.</returns>
  public static bool IsCPF(string CPF, bool Obrigatorio = true)
  {
    CPF = Formatacao.NumeroInteiroLimpo(CPF);
    if (!Obrigatorio && CPF.Length == 0) return true;

    int digito1, digito2;
    string digito;

    if (CPF.Length != 11)
      return false;

    digito = CPF.Substring(9, 2);
    CPF = CPF[..9];

    /*
      digito 1

      Sequencia de cálculo do primeiro digito
      123456789
    */
    digito1 = ((Convert.ToInt16(CPF[..1])) + (Convert.ToInt16(CPF.Substring(1, 1)) * 2) +
    (Convert.ToInt16(CPF.Substring(2, 1)) * 3) + (Convert.ToInt16(CPF.Substring(3, 1)) * 4) +
    (Convert.ToInt16(CPF.Substring(4, 1)) * 5) + (Convert.ToInt16(CPF.Substring(5, 1)) * 6) +
    (Convert.ToInt16(CPF.Substring(6, 1)) * 7) + (Convert.ToInt16(CPF.Substring(7, 1)) * 8) +
    (Convert.ToInt16(CPF.Substring(8, 1)) * 9)) % 11;
    digito1 = (digito1 == 10) ? 0 : digito1;

    /*
      digito 2

      Sequencia de cálculo do segundo dígito
      0123456789
      Adiciona-se o Dígito1 ao final do cálculo
    */
    digito2 = ((Convert.ToInt16(CPF.Substring(1, 1)) * 1) + (Convert.ToInt16(CPF.Substring(2, 1)) * 2) +
    (Convert.ToInt16(CPF.Substring(3, 1)) * 3) + (Convert.ToInt16(CPF.Substring(4, 1)) * 4) +
    (Convert.ToInt16(CPF.Substring(5, 1)) * 5) + (Convert.ToInt16(CPF.Substring(6, 1)) * 6) +
    (Convert.ToInt16(CPF.Substring(7, 1)) * 7) + (Convert.ToInt16(CPF.Substring(8, 1)) * 8) +
    (digito1 * 9)) % 11;
    digito2 = (digito2 == 10) ? 0 : digito2;

    return ((digito1.ToString() + digito2.ToString()) == digito);
  }


  /// <summary>
  /// Verifica se a cadeia de caracteres passada é um estado brasileiro válido.
  /// </summary>
  /// <param name="UF">Cadeia de caracteres a ser testada.</param>
  /// <param name="obrigatorio">Informa se é obrigatório o preenchimento.</param>
  /// <returns>Verdadeiro caso seja um estado válido.</returns>
  public static bool IsUF(string UF, bool obrigatorio = true)
  {
    if (!obrigatorio && UF.Length == 0)
      return true;

    string Estados;
    string[] arr;
    int x;

    Estados = "SP;RJ;ES;MG;RS;SC;PR;MS;MT;GO;TO;DF;BA;PE;SE;AL;PI;MA;PA;AM;AC;RO;AP;";
    arr = Estados.Split(';');

    for (x = 0; x < arr.Length; x++)
      if (UF.ToUpper() == arr[x])
        return (true);

    return (false);
  }




  /// <summary>
  /// Verifica se a string passada é uma data.
  /// </summary>
  /// <param name="Data">String a ser verificada.</param>
  /// <returns>Booleando indicando resultado.</returns>
  public static bool IsDate(string Data)
  {
    return DateTime.TryParse(Data, out _);
  }

  /// <summary>
  /// Verifica se a cadeira de carateres está preenchida e se está dentro dos tamanhos passados.
  /// Criada em 02/09/2022
  /// </summary>
  /// <param name="Cadeia">Cadeia de caracteres a ser analisada.</param>
  /// <param name="TamanhoMinimo">Tamanho mínimo da cadeia.</param>
  /// <param name="TamanhoMaximo">Tamanho máximo da cadeia.</param>
  /// <returns>Se é válida.</returns>
  public static bool IsValidString(string Cadeia, int TamanhoMinimo, int TamanhoMaximo)
  {
    if (String.IsNullOrEmpty(Cadeia)) return false;

    return Cadeia.Length >= TamanhoMinimo && Cadeia.Length <= TamanhoMaximo;
  }
  #region BETWEEN
  /// <summary>
  /// Verifica se o valor passado está dentro de uma faixa.
  /// </summary>
  /// <param name="Value">Valor a ser testado.</param>
  /// <param name="Minimum">Limite mínimo da faixa.</param>
  /// <param name="Maximum">Limite máximo da faixa.</param>
  /// <returns>Verdadeiro caso o valor passado esteja dentro da faixa especificada.</returns>
  public static bool IsBetween(int Value, int Minimum, int Maximum)
  {
    return (Value >= Minimum && Value <= Maximum);
  }

  /// <summary>
  /// Verifica se o valor passado está dentro de uma faixa.
  /// </summary>
  /// <param name="Value">Valor a ser testado.</param>
  /// <param name="Minimum">Limite mínimo da faixa.</param>
  /// <param name="Maximum">Limite máximo da faixa.</param>
  /// <returns>Verdadeiro caso o valor passado esteja dentro da faixa especificada.</returns>
  public static bool IsBetween(DateTime Value, DateTime Minimum, DateTime Maximum)
  {
    return (Value >= Minimum && Value <= Maximum);
  }

  /// <summary>
  /// Verifica se o valor passado está dentro de uma faixa.
  /// </summary>
  /// <param name="Value">Valor a ser testado.</param>
  /// <param name="Minimum">Limite mínimo da faixa.</param>
  /// <param name="Maximum">Limite máximo da faixa.</param>
  /// <returns>Verdadeiro caso o valor passado esteja dentro da faixa especificada.</returns>
  public static bool IsBetween(byte Value, byte Minimum, byte Maximum)
  {
    return (Value >= Minimum && Value <= Maximum);
  }

  /// <summary>
  /// Verifica se o valor passado está dentro de uma faixa.
  /// </summary>
  /// <param name="Value">Valor a ser testado.</param>
  /// <param name="Minimum">Limite mínimo da faixa.</param>
  /// <param name="Maximum">Limite máximo da faixa.</param>
  /// <returns>Verdadeiro caso o valor passado esteja dentro da faixa especificada.</returns>
  public static bool IsBetween(float Value, float Minimum, float Maximum)
  {
    return Value >= Minimum && Value <= Maximum;
  }

  /// <summary>
  /// Verifica se o valor passado está dentro de uma faixa.
  /// </summary>
  /// <param name="Value">Valor a ser testado.</param>
  /// <param name="Minimum">Limite mínimo da faixa.</param>
  /// <param name="Maximum">Limite máximo da faixa.</param>
  /// <returns>Verdadeiro caso o valor passado esteja dentro da faixa especificada.</returns>
  public static bool IsBetween(decimal Value, decimal Minimum, decimal Maximum)
  {
    return Value >= Minimum && Value <= Maximum;
  }

  /// <summary>
  /// Verifica se o valor passado está dentro de uma faixa.
  /// </summary>
  /// <param name="Value">Valor a ser testado.</param>
  /// <param name="Minimum">Limite mínimo da faixa.</param>
  /// <param name="Maximum">Limite máximo da faixa.</param>
  /// <returns>Verdadeiro caso o valor passado esteja dentro da faixa especificada.</returns>

  public static bool IsBetween(long Value, long Minimun, long Maximum)
  {
    return Value >= Minimun && Value <= Maximum;
  }

  #endregion
}
