# 📚 Meus Aprendizados: Classe Abstrata e Encapsulamento em C#

Este projeto foi desenvolvido para unir dois pilares muito importantes da Programação Orientada a Objetos (POO) em C#: o uso de **classes abstratas** (`abstract`) combinado com boas práticas de **encapsulamento**.

## 🎯 Objetivo do Projeto

Entender como criar classes base que servem apenas de modelo (não podendo ser instanciadas diretamente) e como proteger os dados internos dessa estrutura, expondo apenas o que é seguro e necessário para as classes filhas e para o restante do sistema.

## 🧠 Conceitos que Aprendi

### 1. Classes e Métodos Abstratos (`abstract`)
* **Classe Base Modelo:** Aprendi que uma classe marcada como `abstract` não pode ter objetos criados diretamente a partir dela com `new`. Ela existe para ser herdada.
* **Contratos com Métodos Abstratos:** Criei métodos abstratos (sem corpo/implementação na classe base) para obrigar todas as classes derivadas a implementarem suas próprias versões daquele comportamento usando `override`.

### 2. Encapsulamento na Hierarquia
* **Modificadores de Acesso:** Pratiquei a diferença entre `private` (visível apenas dentro da própria classe), `protected` (visível na classe base e nas classes que a herdam) e `public`.
* **Proteção de Estado:** Garanti que atributos sensíveis da classe abstrata não fossem alterados livremente de fora, controlando o acesso por meio de métodos ou propriedades específicas.

## 🛠️ Tecnologias Utilizadas
- **Linguagens:** C#, SQL
- **Framework:** .NET Framework 4.8.1 (Windows Forms)
- **Banco de Dados:** MySQL
- **Ferramentas e Versionamento:** Visual Studio, Git e GitHub

## 👨‍💻 Autor
**Kaique Batista Ferreira**  
- GitHub: [@kaiquebatista007-ops](https://github.com)
- LinkedIn: www.linkedin.com/in/kaique-batista-94a5a9308