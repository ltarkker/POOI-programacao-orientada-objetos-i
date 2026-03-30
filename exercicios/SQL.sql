Create table Cliente(
id_cliente int primary key identity(1,1),
Nome varchar(255),
Sobrenome varchar(255),
Email varchar(255),
);

Create table Produto(
id_produto int primary key identity(1,1),
Nome varchar(255),
Preco decimal(10,2),
Stock int
);

Create table Venda(
id_venda int primary key identity(1,1),
id_cliente int FOREIGN KEY references Cliente(id_cliente),
id_produto int FOREIGN KEY references Produto(id_produto),
quantidade int,
data_venda date
);