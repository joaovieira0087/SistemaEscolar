using SistemaEscolar.SistemaEscolar;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEscolar
{
    public class Program
    {
        static void Main(string[] args)
        {
            List<Professor> listaProfessor = new List<Professor>();
            RegrasBasicas regrasBasicas = new RegrasBasicas();
            int op = 0;
            bool ProfessorAdicionado = false;
            int CargaHorariaSemanal = 0;
            int Idade = 0;
            double Salario = 0.0;
            string Email = null;
            DateTime RegistroProfessor = DateTime.Now;


            while (op != 5)
            {
                
                Console.WriteLine("1 - Cadastrar Professor");
                Console.WriteLine("2 - Lista Professor");
                Console.WriteLine("3 - Excluir Professor");
                Console.WriteLine("4 - Editar Professor");
                Console.WriteLine("5 - Editar Campos específicos Professor");
                Console.WriteLine("6 - Sair");
                Console.WriteLine(regrasBasicas.Espacamento());
                Console.Write("Opção: ");
                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 1:
                        Console.Clear();
                        Console.Write("nome: ");
                        string Nome = Console.ReadLine();
                        Console.WriteLine(regrasBasicas.Espacamento());
                        Console.Write("Diciplina: ");
                        string Diciplina = Console.ReadLine();
                        Console.WriteLine(regrasBasicas.Espacamento());
                        Console.Write("Idade: ");
                        Idade = int.Parse(Console.ReadLine());
                        Console.WriteLine(regrasBasicas.Espacamento());
                        Console.Write("Salario: ");
                        Salario = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                        Console.WriteLine(regrasBasicas.Espacamento());
                        Console.WriteLine("Você prencheu as informações obrigatorias");
                        Console.WriteLine("Deseja inserir as opcionais (s/n)");
                        string sn = Console.ReadLine()?.ToUpper();
                        Console.Clear();

                        if (sn == "S")
                        {
                            Console.Write("Email: ");
                            Email = Console.ReadLine();
                            Console.WriteLine(regrasBasicas.Espacamento());
                            Console.Write("Carga Horaria Semanal: ");
                            CargaHorariaSemanal = int.Parse(Console.ReadLine());
                            Console.WriteLine(regrasBasicas.Espacamento());

                        }

                        ProfessorAdicionado = Professor.AdicionarProfessorCompleto(Nome, Diciplina, Idade, Salario, Email, CargaHorariaSemanal,listaProfessor);
                        if (ProfessorAdicionado)
                        {
                            Console.WriteLine("Professor adicionado com sucesso!");
                            Email = null;
                            CargaHorariaSemanal = 0;
                            Console.WriteLine();
                        }
                        else
                        {
                            Console.WriteLine("erro ao adicionar o professor, tente novalmente");
                            Console.WriteLine();
                        }
                        break;

                    case 2:
                        Console.Clear();
                        Console.WriteLine("Lista Professores: ");

                        if (listaProfessor.Count == 0)
                        {
                            Console.WriteLine("Não a professores cadastrados");
                            Console.WriteLine();
                        }
                        else
                        {

                            Professor.ListaProfessor(listaProfessor);
                            Console.WriteLine(); 
                        }
                    break;

                    case 3:
                        Console.Clear();
                        Console.WriteLine("Excluir Professor");
                        Professor.ListaProfessor(listaProfessor);
                        Console.WriteLine();

                        bool excluidoComSucesso = false;

                        do
                        {
                            Console.Write("Escolha o número que será excluído: ");
                            if (int.TryParse(Console.ReadLine(), out op))
                            {
                                excluidoComSucesso = Professor.ExcluirProfessor(listaProfessor, op);

                                if (excluidoComSucesso)
                                {
                                    Console.WriteLine("Professor excluído com sucesso!");
                                    Console.WriteLine();
                                    break; 
                                }

                                Console.WriteLine("Erro ao excluir. Número não encontrado.");
                            }
                            else
                            {
                                Console.WriteLine("Número inválido.");
                            }

                            Console.Write("Tente novamente (s/n): ");

                        } while (Console.ReadLine()?.ToUpper() == "S");

                    break;

                    case 4:
                        Console.Clear();
                        Console.WriteLine("Editar Professor");
                        Professor.ListaProfessor(listaProfessor);
                        Console.WriteLine();

                        bool EditadoComSucesso = false;

                        do
                        {
                            Console.Write("Escolha o Professor que sera editado: ");
                            if (int.TryParse(Console.ReadLine(), out op))
                            {
                                EditadoComSucesso = Professor.EditarProfessor(listaProfessor, op, RegistroProfessor = DateTime.Now);

                                if (EditadoComSucesso)
                                {
                                    Console.WriteLine("Professor editado com sucesso!");
                                    Console.WriteLine();
                                    break;
                                }

                                Console.WriteLine("Erro ao Editar. Número não encontrado.");
                            }

                            else
                            {
                                Console.WriteLine("Número inválido.");
                            }

                                Console.Write("Tente novamente (s/n): ");

                        } while (Console.ReadLine()?.ToUpper() == "S");
                    break;

                    case 5:
                        Console.Clear();
                        Console.WriteLine("Editar Professor");
                        Professor.ListaProfessor(listaProfessor);
                        Console.WriteLine();

                        EditadoComSucesso = false;

                        do
                        {
                            Console.Write("Escolha o Professor que sera editado: ");
                            if (int.TryParse(Console.ReadLine(), out op))
                            {
                                EditadoComSucesso = Professor.EditarProfessorCampo(listaProfessor, op, RegistroProfessor = DateTime.Now);

                                if (EditadoComSucesso)
                                {
                                    Console.WriteLine("Professor editado com sucesso!");
                                    Console.WriteLine();
                                    break;
                                }

                                Console.WriteLine("Erro ao Editar. Número não encontrado.");
                            }

                            else
                            {
                                Console.WriteLine("Número inválido.");
                            }

                            Console.Write("Tente novamente (s/n): ");

                        } while (Console.ReadLine()?.ToUpper() == "S");
                        break;

                        break;

                    case 6:
                        Console.WriteLine("Até logo");
                    break;
                }
            }
        }
    }
}

