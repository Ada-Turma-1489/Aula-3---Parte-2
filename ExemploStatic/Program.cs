
namespace ExemploStatic
{
    class Escola
    {
        public static List<Aluno> Alunos { get; set; } = new();
    }

    class Aluno
    {
        public string Nome { get; set; }
        public static string Escola { get; set; } = "Ada Tech";
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            var aluno1 = new Aluno();
            aluno1.Nome = "João";

            var aluno2 = new Aluno();
            aluno2.Nome = "Maria";

            Escola.Alunos.Add(aluno1);
            Escola.Alunos.Add(aluno2);

            PrintAluno(aluno1);
            PrintAluno(aluno2);
        }

        private static void PrintAluno(Aluno aluno)
        {
            Console.WriteLine($"Nome: {aluno.Nome}");
            Console.WriteLine($"Escola: {Aluno.Escola}");
        }
    }
}
