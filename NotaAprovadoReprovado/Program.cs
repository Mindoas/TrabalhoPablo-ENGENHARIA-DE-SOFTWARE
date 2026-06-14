Console.Write("Digite a nota do aluno: ");
int nota = Convert.ToInt32(Console.ReadLine());
if (nota >= 70){
    Console.WriteLine("O aluno foi aprovado.");
}
else if (nota >= 50 && nota <= 69){
    Console.WriteLine("O aluno esta de recuperação.");
}
else{
    Console.WriteLine("O aluno foi reprovado.");
}
