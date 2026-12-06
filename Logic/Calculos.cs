using System.Globalization;

namespace TrabalhoTaffeV2.Logic;

// Regras dos exercícios, sem nada de interface, para poder testar (ver Tests/Program.cs).
public static class Calculos
{
    // Aceita "1,5" e "1.5": o teclado numérico do Android nem sempre mostra a vírgula.
    public static bool TryNum(string texto, out double valor) =>
        double.TryParse(texto?.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out valor);

    public static string FaixaEtaria(int idade) => idade switch
    {
        < 0 or > 130 => "Idade inválida",
        <= 17 => "Menor de idade",
        <= 69 => "Adulto",
        _ => "Idoso",
    };

    // null = operação impossível (divisão por zero)
    public static double? Calcular(string op, double a, double b) => op switch
    {
        "+" => a + b,
        "−" => a - b,
        "×" => a * b,
        "÷" => b == 0 ? null : a / b,
        "^" => Math.Pow(a, b),
        "%" => a * b / 100,
        _ => null,
    };

    public static double CelsiusParaFahrenheit(double c) => c * 9 / 5 + 32;
    public static double FahrenheitParaCelsius(double f) => (f - 32) * 5 / 9;

    // Altura acima de 3 só pode estar em centímetros.
    public static double Imc(double pesoKg, double altura)
    {
        if (altura > 3) altura /= 100;
        return pesoKg / (altura * altura);
    }

    public static string ClassificarImc(double imc) => imc switch
    {
        < 18.5 => "Abaixo do peso",
        < 25 => "Peso saudável",
        < 30 => "Sobrepeso",
        _ => "Obesidade",
    };

    public static string TipoCaractere(string texto)
    {
        var t = texto?.Trim() ?? "";
        if (t.Length != 1) return "—";
        char c = char.ToLowerInvariant(t[0]);
        if (char.IsDigit(c)) return "É um número";
        if ("aeiouáéíóúâêôãõà".Contains(c)) return "É uma vogal";
        if (char.IsLetter(c)) return "É uma consoante";
        return "É um símbolo";
    }

    public static (double desconto, double final) Desconto(double valor, double porcentagem)
    {
        double desconto = valor * porcentagem / 100;
        return (desconto, valor - desconto);
    }

    public static List<string> Tabuada(int n) =>
        Enumerable.Range(1, 10).Select(i => $"{n} × {i} = {(long)n * i}").ToList();

    // null = alguma nota fora de 0 a 10
    public static double? MediaNotas(params double[] notas) =>
        notas.All(n => n is >= 0 and <= 10) ? notas.Average() : null;
}
