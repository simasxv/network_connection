# Projeto NetworkConnection

Classe em C# para gerenciar conexões entre elementos e verificar conexão entre eles.

## Tecnologias Utilizadas

- C#
- .NET

## Exemplo

```csharp
var network = new Network(8);

network.Connect(1, 2);
network.Connect(2, 6);
network.Connect(2, 4);
network.Connect(5, 8);

bool connected = network.Query(1, 6); // true
int level = network.LevelConnection(1, 4); // 2
```

> This is a challenge by [Coodesh](https://coodesh.com/)
