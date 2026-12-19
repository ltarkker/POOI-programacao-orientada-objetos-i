# 🧱 POOI — Programação Orientada a Objetos — Introdução

| Campo | Informação |
|---|---|
| **Curso** | CTeSP em Redes e Sistemas Informáticos |
| **Instituição** | ISTEC Porto |
| **Ano Letivo** | 2023/2024 |
| **Semestre** | 2.º Semestre |
| **Unidade Curricular** | Programação Orientada a Objetos — Introdução |
| **Docente** | Prof. Gonçalo Nogueira |
| **Estudante** | Gonçalo Lopes Fernandes |
| **Número de Aluno** | 2022148 |
| **Nota Final** | 12 — Doze valores |

---

## 📖 Sobre esta UC

Unidade curricular de introdução à Programação Orientada a Objetos (POO) com C#. Foram abordados os conceitos fundamentais do paradigma OO — classes, objetos, atributos, métodos, os 4 pilares (encapsulamento, herança, polimorfismo, abstração) — bem como diagramas de classes UML, relacionamentos entre classes (associação, agregação, composição), desenvolvimento de aplicações web com ASP.NET Core Blazor Server e integração com bases de dados SQL Server via Entity Framework.

---

## 📁 Estrutura do Repositório

```
POOI-programacao-orientada-objetos-i/
├── exercicios/                                        # Exercícios práticos (7 itens)
│   ├── Captura de ecrã 2024-04-15 163125.png          # Screenshot — Blazor app (Home)
│   ├── Captura de ecrã 2024-04-15 163149.png          # Screenshot — Blazor app (Weather)
│   ├── Class Diagram0.asta                            # Diagrama de classes UML (Astah)
│   ├── hghg                                           # Ficheiro auxiliar
│   ├── Program.cs                                     # ASP.NET Core Blazor Server — Program.cs
│   ├── SQL.sql                                        # Criação de tabelas Cliente, Produto, Venda
│   └── using System_.cs                               # Sistema de pedidos — classes Produto, Cliente, Pedido, ItemPedido
├── material/                                          # Material de aula (2 itens)
│   ├── Aula 2 - POOI.pdf                             # Exercícios — diagramas de classes e relacionamentos UML
│   └── Trabalho aula 1 - POOI.pdf                    # Trabalho — POO vs Programação Estruturada, 4 pilares
├── notas/                                             # Pauta e avaliação (1 item)
│   └── ISTEC - Página2.pdf                            # Pauta final — Exame: 11 | Avaliação Contínua: 16 | Total: 12
└── README.md
```

---

## ✅ Trabalhos Realizados

### Trabalho Aula 1 — POO vs Programação Estruturada
**Aluno:** Gonçalo Fernandes · Nº 148 | **Data:** 12/04/2024

Trabalho teórico cobrindo os fundamentos da POO:

| Tema | Conteúdo |
|---|---|
| POO vs Estruturada | Diferenças entre os dois paradigmas |
| Linguagens OO | Java, Python, C++, C#, Ruby |
| Encapsulamento | Agrupar dados e métodos numa unidade (objeto), restringindo acesso direto |
| Herança | Classe filho herda atributos e métodos da classe pai |
| Polimorfismo | Objetos de diferentes classes respondem ao mesmo método de formas diferentes |
| Abstração | Focar nos aspetos essenciais, ignorando detalhes irrelevantes |
| Classe | Modelo para criar objetos — define atributos e métodos |
| Atributo | Variável associada a uma classe ou objeto |
| Método | Função associada a uma classe — define comportamento |
| Objeto | Instância de uma classe com dados e comportamento |
| Evento | Ocorrência detetável e processável num programa (ex.: clique do rato) |

---

### Exercícios Aula 2 — Diagramas de Classes e Relacionamentos UML

**Exercício 1 — Diagrama de Classes e Relacionamentos**

Definição e exemplos em C# dos relacionamentos UML:

| Relacionamento | Descrição | Exemplo |
|---|---|---|
| Herança | Subclasse herda de superclasse | `Carro : Veiculo`, `Moto : Veiculo` |
| Associação | Relação entre duas classes independentes | `Proprietario` → `List<Veiculo>` |
| Agregação | Todo composto por partes (partes existem independentemente) | `Concessionaria` → `List<Veiculo>` |
| Composição | Todo composto por partes (partes destruídas com o todo) | `Veiculo` → `Motor`, `Roda`, `Carroceria` |

**Exercício 2 — Sistema de Loja (Design de Classes)**

Modelação de um sistema com 4 classes: `Produto`, `Cliente`, `Pedido` e `ItemPedido`, incluindo atributos, métodos e relacionamentos (1:N e M:N).

---

### Projeto Prático — Aplicação ASP.NET Core Blazor Server

Desenvolvimento de uma aplicação web **EndToEnd** em C# com:

| Componente | Tecnologia |
|---|---|
| Framework | ASP.NET Core Blazor Server |
| Autenticação | ASP.NET Identity com `IdentityUser` |
| Base de dados | SQL Server via Entity Framework (`ApplicationDbContext`) |
| Páginas | Home, Counter, Weather (dados meteorológicos tabulares) |
| URL local | `https://localhost:7069` |

**Ficheiros associados:**
- `Program.cs` — configuração de serviços (DI), middleware e pipeline HTTP
- `SQL.sql` — script de criação de 3 tabelas: `Cliente`, `Produto`, `Venda` (com FK)
- `using System_.cs` — implementação completa do sistema de pedidos (classes `Produto`, `Cliente`, `ItemPedido`, `Pedido`) com cálculo de valor total

---

## 🧠 Temas Abordados na UC

| Tema | Conteúdo |
|---|---|
| Paradigma OO | Programação Orientada a Objetos vs Programação Estruturada |
| 4 Pilares da POO | Encapsulamento, Herança, Polimorfismo, Abstração |
| Classes e Objetos | Definição, instanciação, atributos, métodos, construtores |
| Diagramas UML | Diagramas de classes com Astah |
| Relacionamentos | Herança, Associação, Agregação, Composição |
| C# | Propriedades (`get`/`set`), `List<T>`, `foreach`, `decimal`, construtores com `: base()` |
| ASP.NET Core | Blazor Server, Razor Pages, Entity Framework, Identity |
| SQL Server | Criação de tabelas, chaves primárias (`IDENTITY`), chaves estrangeiras (`FOREIGN KEY`) |

---

## 📬 Contacto

**Gonçalo Fernandes** · [goncalo.fernandes.2022148@my.istec.pt](mailto:goncalo.fernandes.2022148@my.istec.pt)

---

*CTeSP em Redes e Sistemas Informáticos · ISTEC Porto · 2023/2024*
