string senha = "";
while (senha != "1234")
{
    Console.Write("Digite a senha: ");
    senha = Console.ReadLine() ?? "";
    if (senha != "1234")
    {
        Console.WriteLine("Senha incorreta. Tente novamente.");
    }
}
Console.WriteLine("Senha correta.");

