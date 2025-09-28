using System.Security.Cryptography.X509Certificates;
using EXEMPLOEXPLORANDO.Models;


string Nome = "Edielson";
string Sobrenome = "Costa";
int Idade = 23;
Pessoa pessoa = new Pessoa(Nome, Sobrenome, Idade);

pessoa.Apresentar();


Pessoa pessoa1 = new Pessoa(Nome, Sobrenome, Idade);
pessoa1.Nome = "Iara";
pessoa1.Sobrenome = "Isabela";
pessoa1.Idade = 23;

Curso cursoIngles = new Curso();
cursoIngles.Nome = "Inglês";
cursoIngles.Alunos = new List<Pessoa>();

cursoIngles.AdicionarAluno(pessoa);
cursoIngles.AdicionarAluno(pessoa1);
cursoIngles.ListarAlunos();
