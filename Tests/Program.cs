using TrabalhoTaffeV2.Logic;

int falhas = 0;
void Checar(bool ok, string caso)
{
    if (!ok) { falhas++; Console.WriteLine($"FALHOU: {caso}"); }
}
bool Perto(double? a, double b) => a is double x && Math.Abs(x - b) < 0.001;

Checar(Calculos.TryNum("1,5", out var v1) && v1 == 1.5, "vírgula decimal");
Checar(Calculos.TryNum("1.5", out var v2) && v2 == 1.5, "ponto decimal");
Checar(!Calculos.TryNum("", out _) && !Calculos.TryNum(null, out _), "vazio/nulo inválido");

Checar(Calculos.FaixaEtaria(17) == "Menor de idade", "17 é menor");
Checar(Calculos.FaixaEtaria(18) == "Adulto", "18 é adulto");
Checar(Calculos.FaixaEtaria(69) == "Adulto", "69 é adulto");
Checar(Calculos.FaixaEtaria(70) == "Idoso", "70 é idoso");
Checar(Calculos.FaixaEtaria(-1) == "Idade inválida", "idade negativa");

Checar(Perto(Calculos.Calcular("+", 2, 3), 5), "soma");
Checar(Perto(Calculos.Calcular("−", 2, 3), -1), "subtração");
Checar(Perto(Calculos.Calcular("×", 2, 3), 6), "multiplicação");
Checar(Perto(Calculos.Calcular("÷", 6, 3), 2), "divisão");
Checar(Calculos.Calcular("÷", 1, 0) is null, "divisão por zero");
Checar(Perto(Calculos.Calcular("^", 2, 10), 1024), "potência");
Checar(Perto(Calculos.Calcular("%", 50, 200), 100), "porcentagem");

Checar(Perto(Calculos.CelsiusParaFahrenheit(100), 212), "100°C = 212°F");
Checar(Perto(Calculos.FahrenheitParaCelsius(32), 0), "32°F = 0°C");

Checar(Perto(Calculos.Imc(70, 1.75), 22.857), "IMC em metros");
Checar(Perto(Calculos.Imc(70, 175), 22.857), "IMC em centímetros");
Checar(Calculos.ClassificarImc(24.95) == "Peso saudável", "24,95 ainda é saudável (o original pulava 24,9-25)");
Checar(Calculos.ClassificarImc(17) == "Abaixo do peso", "abaixo do peso");
Checar(Calculos.ClassificarImc(31) == "Obesidade", "obesidade");

Checar(Calculos.TipoCaractere("A") == "É uma vogal", "vogal maiúscula");
Checar(Calculos.TipoCaractere("é") == "É uma vogal", "vogal acentuada");
Checar(Calculos.TipoCaractere("b") == "É uma consoante", "consoante");
Checar(Calculos.TipoCaractere("7") == "É um número", "número");
Checar(Calculos.TipoCaractere("") == "—", "vazio não quebra (o original dava crash)");

var (desc, final) = Calculos.Desconto(200, 15);
Checar(Perto(desc, 30) && Perto(final, 170), "desconto e valor final");

var tab = Calculos.Tabuada(7);
Checar(tab.Count == 10 && tab[0] == "7 × 1 = 7" && tab[9] == "7 × 10 = 70", "tabuada do 7");
Checar(Calculos.Tabuada(int.MaxValue)[9].EndsWith("21474836470"), "tabuada sem estouro");

Checar(Perto(Calculos.MediaNotas(7, 8, 9, 10), 8.5), "média de notas");
Checar(Calculos.MediaNotas(7, 8, 9, 11) is null, "nota acima de 10");
Checar(Calculos.MediaNotas(7, 8, 9, -1) is null, "nota negativa");

Console.WriteLine(falhas == 0 ? "Todos os testes passaram." : $"{falhas} teste(s) falharam.");
return falhas == 0 ? 0 : 1;
