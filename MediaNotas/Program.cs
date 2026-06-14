List<int> notas = new List<int>();

Console.Write("Digite a primeira nota: ");
notas.Add(Convert.ToInt32(Console.ReadLine()));

Console.Write("Digite a segunda nota: ");
notas.Add(Convert.ToInt32(Console.ReadLine()));

Console.Write("Digite a terceira nota: ");
notas.Add(Convert.ToInt32(Console.ReadLine()));

Console.WriteLine("Média = " + (notas[0] + notas[1] + notas[2]) / 3);

