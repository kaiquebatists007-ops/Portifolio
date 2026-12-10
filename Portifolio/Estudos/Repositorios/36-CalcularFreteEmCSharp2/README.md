# 📚 Meus Aprendizados: Cálculo de Frete em C# (Evolução e Refatoração)

Nesta segunda versão do projeto de cálculo de frete (`CalcularFreteEmCSharp2`), o foco foi melhorar a estrutura do código anterior, aplicando melhores práticas de organização e divisão de responsabilidades.

## 🎯 Objetivo do Projeto

Refatorar a lógica inicial do cálculo de frete para tornar o código mais limpo, legível, reutilizável e fácil de dar manutenção.

## 🧠 Conceitos que Aprendi

### 1. Separação de Responsabilidades
* Em vez de deixar toda a lógica concentrada no método `Main`, dividi o problema em métodos menores ou classes específicas responsáveis apenas pelo cálculo.
* Entendi na prática como isolar regras de negócio facilita futuras alterações nas taxas de frete sem quebrar a interface com o usuário.

### 2. Validação e Tratamento de Dados
* Aprimorei a segurança da entrada de dados (usando abordagens como `TryParse` ou validações preventivas) para evitar que entradas inválidas quebrem o programa.

### 3. Uso do Tipo `decimal` para Valores Monetários
* Reforcei a importância de usar `decimal` em vez de `double` ou `float` ao lidar com dinheiro, garantindo maior precisão nos cálculos financeiros.

## 🛠️ Tecnologias Utilizadas
- **Linguagens:** C#, SQL
- **Framework:** .NET Framework 4.8.1 (Windows Forms)
- **Banco de Dados:** MySQL
- **Ferramentas e Versionamento:** Visual Studio, Git e GitHub

## 👨‍💻 Autor
**Kaique Batista Ferreira**  
- GitHub: [@kaiquebatista007-ops](https://github.com)
- LinkedIn: www.linkedin.com/in/kaique-batista-94a5a9308