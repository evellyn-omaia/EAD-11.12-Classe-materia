using EAD__11._12;

Console.Write("Digite o nome do aluno: ");
string nomeAluno = Console.ReadLine();


List<Materia> materiasLista = new List<Materia>()
{
    new Materia { Nome = "Português" },
    new Materia { Nome = "Matemática" },
    new Materia { Nome = "Geografia" },
    new Materia { Nome = "História" },
    new Materia { Nome = "Física" }
};


foreach (Materia m in materiasLista)
{
    Console.Write($"Digite a nota de {m.Nome}: ");
    m.Nota = double.Parse(Console.ReadLine());
}

double melhorNota = 0;
string melhoresMaterias = "";


foreach (Materia m in materiasLista)
{
    if (m.Nota > melhorNota)
    {
        melhorNota = m.Nota;
        melhoresMaterias = m.Nome;
    }
    else if (m.Nota == melhorNota)
    {
        melhoresMaterias += ", " + m.Nome;
    }
}
Console.WriteLine("");
Console.WriteLine($"Aluno: {nomeAluno}");
Console.WriteLine($"Melhor nota: {melhorNota}");
Console.WriteLine("Matéria(s) com a melhor nota: " + melhoresMaterias);
