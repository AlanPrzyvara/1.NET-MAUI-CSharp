<div align="center">

<img src="Resources/Images/logo.jpg" alt="Logo do app" width="120" style="border-radius: 24px" />

# AlanProject MAUI

**10 exercícios clássicos de programação em um app mobile feito com .NET MAUI e C#.**

[![.NET](https://img.shields.io/badge/.NET-11-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![.NET MAUI](https://img.shields.io/badge/.NET%20MAUI-app-512BD4?logo=dotnet&logoColor=white)](https://learn.microsoft.com/dotnet/maui/)
[![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![Android](https://img.shields.io/badge/Android-7.0%2B-3DDC84?logo=android&logoColor=white)](#-download)
[![Licença](https://img.shields.io/github/license/AlanPrzyvara/1.NET-MAUI-CSharp)](LICENSE)

[**⬇️ Baixar APK**](https://github.com/AlanPrzyvara/1.NET-MAUI-CSharp/releases/latest)

</div>

---

## 📱 Telas

<div align="center">

| Login | Início | Calculadora | Temperatura |
|:---:|:---:|:---:|:---:|
| <img src="docs/screenshots/login.png" width="180" /> | <img src="docs/screenshots/home.png" width="180" /> | <img src="docs/screenshots/calculadora.png" width="180" /> | <img src="docs/screenshots/temperatura.png" width="180" /> |

| IMC | Descontos | Adivinhe o número | Tabuada |
|:---:|:---:|:---:|:---:|
| <img src="docs/screenshots/imc.png" width="180" /> | <img src="docs/screenshots/descontos.png" width="180" /> | <img src="docs/screenshots/sorteio.png" width="180" /> | <img src="docs/screenshots/tabuada.png" width="180" /> |

</div>

## ✨ Exercícios

| | Exercício | O que faz |
|:---:|---|---|
| 🎂 | Faixa etária | Classifica a idade em menor de idade, adulto ou idoso |
| 🧮 | Calculadora | Soma, subtração, multiplicação, divisão, potência e porcentagem |
| 🌡️ | Temperatura | Converte °C ⇄ °F nos dois sentidos |
| ⚖️ | IMC | Calcula o índice de massa corporal (altura em metros ou centímetros) |
| 🔤 | Vogal ou consoante | Diz se o caractere é vogal, consoante, número ou símbolo |
| 🏷️ | Descontos | Mostra quanto você paga e quanto economiza |
| 🎲 | Adivinhe o número | Jogo com 3 chances para acertar um número de 0 a 9 |
| 👥 | Média de idade | Adicione idades uma a uma e veja a média |
| ✖️ | Tabuada | Tabuada de 1 a 10 de qualquer número |
| 📝 | Média de notas | Média de 4 notas de 0 a 10 |

Além disso, o app tem **login e cadastro** (só em memória: nada é salvo) e um **modo visitante**.

## 🚀 Versão 2.0

O projeto nasceu no 2º período da faculdade (primeira versão publicada em 2024). A versão 2.0 é uma reformulação completa:

- **Interface nova:** tema escuro em roxo, cartões arredondados e tela inicial em grade.
- **Resultados ao vivo:** tudo é recalculado enquanto você digita, sem botão "Calcular".
- **Fluxo mais curto:** o app abre direto no login, criar a conta já faz login, há modo visitante e os erros aparecem na própria tela, sem pop-ups.
- **Bugs corrigidos:** o desconto mostrava só o valor final, o sorteio nunca sorteava o 9, campos vazios travavam o app, a divisão por zero não era tratada, o IMC entre 24,9 e 25 caía em "obeso" e os acentos apareciam quebrados.
- **Mais leve e rápido:** o APK passou de 134 MB (Debug) para 29 MB (Release), e a abertura caiu de ~3,1 s para ~0,3 s.
- **Código organizado:** as regras ficam separadas da interface, em `Logic/Calculos.cs`, com testes automatizados.
- **.NET 11:** migrado do .NET 7, que não tem mais suporte.

> A versão original continua preservada no histórico do repositório.

## ⬇️ Download

Baixe o `.apk` da [última release](https://github.com/AlanPrzyvara/1.NET-MAUI-CSharp/releases/latest) e abra no celular. O Android vai pedir permissão para instalar apps de fontes desconhecidas. Requer Android 7.0 ou superior.

## 🛠️ Como rodar

Pré-requisitos: [.NET 11 SDK](https://dotnet.microsoft.com/download) e o workload do MAUI para Android.

```bash
dotnet workload install maui-android

# Rodar no celular conectado (USB ou adb via Wi-Fi)
dotnet build TaffeMAUI.csproj -t:Run -f net11.0-android -p:TargetFrameworks=net11.0-android

# Gerar o APK de release (sai em bin/Release/net11.0-android/publish/)
dotnet publish TaffeMAUI.csproj -c Release -f net11.0-android -p:TargetFrameworks=net11.0-android
```

### Testes

As regras dos exercícios (conversões, IMC, médias etc.) têm testes que rodam sem celular:

```bash
cd Tests
dotnet run
```

## 📂 Estrutura

```
├── Logic/Calculos.cs        # regras dos exercícios (sem interface, testável)
├── Controls/Campo.cs        # componente rótulo + campo reaproveitado nas telas
├── Pages/
│   ├── LoginPage            # login, cadastro e visitante
│   ├── HomePage             # grade de exercícios (e lista que gera as rotas)
│   └── Exercicios/          # uma página por exercício
├── Resources/Styles/        # cores e estilos do tema
└── Tests/                   # testes da lógica
```

## 👤 Autor

Feito por **Alan Przyvara**, estudante de Análise e Desenvolvimento de Sistemas, para praticar o desenvolvimento de apps com interface visual em .NET MAUI.

[![GitHub](https://img.shields.io/badge/GitHub-AlanPrzyvara-181717?logo=github)](https://github.com/AlanPrzyvara)
