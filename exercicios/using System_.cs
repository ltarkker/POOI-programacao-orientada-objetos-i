using System;
using System.Collections.Generic;

// Definição da classe Produto
class Produto {
    public string Nome { get; set; }
    public int Codigo { get; set; }
    public string Descricao { get; set; }
    public decimal PrecoCusto { get; set; }
    public decimal PrecoVenda { get; set; }
    public int QuantidadeEmEstoque { get; set; }
}

// Definição da classe Cliente
class Cliente {
    public string Nome { get; set; }
    public string Endereco { get; set; }
    public string Telefone { get; set; }
    public string Email { get; set; }
}

// Definição da classe ItemPedido
class ItemPedido {
    public Produto Produto { get; set; }
    public int Quantidade { get; set; }
    public decimal ValorTotal { get; set; }
}

// Definição da classe Pedido
class Pedido {
    public DateTime Data { get; set; }
    public Cliente Cliente { get; set; }
    public List<ItemPedido> Itens { get; set; }
    public decimal ValorTotal {
        get {
            decimal total = 0;
            foreach (var item in Itens) {
                total += item.ValorTotal;
            }
            return total;
        }
    }

    public Pedido() {
        Itens = new List<ItemPedido>();
    }
}

// Exemplo de uso das classes
class Program {
    static void Main(string[] args) {
        // Criando alguns produtos
        Produto produto1 = new Produto {
            Nome = "Camiseta",
            Codigo = 1,
            Descricao = "Camiseta branca",
            PrecoCusto = 10,
            PrecoVenda = 20,
            QuantidadeEmEstoque = 50
        };

        Produto produto2 = new Produto {
            Nome = "Calça",
            Codigo = 2,
            Descricao = "Calça jeans",
            PrecoCusto = 30,
            PrecoVenda = 50,
            QuantidadeEmEstoque = 30
        };

        // Criando um cliente
        Cliente cliente = new Cliente {
            Nome = "João",
            Endereco = "Rua XYZ, 123",
            Telefone = "(11) 9999-9999",
            Email = "joao@example.com"
        };

        // Criando um pedido
        Pedido pedido = new Pedido {
            Data = DateTime.Now,
            Cliente = cliente
        };

        // Adicionando itens ao pedido
        pedido.Itens.Add(new ItemPedido {
            Produto = produto1,
            Quantidade = 2,
            ValorTotal = produto1.PrecoVenda * 2
        });

        pedido.Itens.Add(new ItemPedido {
            Produto = produto2,
            Quantidade = 1,
            ValorTotal = produto2.PrecoVenda * 1
        });

        // Exibindo informações do pedido
        Console.WriteLine($"Pedido realizado em: {pedido.Data}");
        Console.WriteLine($"Cliente: {pedido.Cliente.Nome}");
        Console.WriteLine("Produtos no pedido:");
        foreach (var item in pedido.Itens) {
            Console.WriteLine($"- {item.Produto.Nome}: Quantidade: {item.Quantidade}, Valor Total: {item.ValorTotal:C}");
        }
        Console.WriteLine($"Valor Total do Pedido: {pedido.ValorTotal:C}");
    }
}
