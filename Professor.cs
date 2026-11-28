using SistemaEscolar.SistemaEscolar;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace SistemaEscolar
{
     public class Professor
     {

        public string NomeProfessor { get; set; }
        public string Diciplina { get; set; }
        public int Idade { get; set; }
        public string Email { get; set; }
        public int CargaHorariaSemanal { get; set; }
        public double Salario { get; private set; }
        public DateTime RegistroProfessor { get; set; }

        public Professor(string nome, string diciplina, int idade, double salario, string email, int cargasemanal)
        {
            NomeProfessor = nome;
            Diciplina = diciplina;
            Idade = idade;
            Email = email;
            CargaHorariaSemanal = cargasemanal;
            Salario = salario;
            //RegistroProfessor = registroProfessor;
        }

        public Professor(string nome, string diciplina, int idade, double salario)
        {
            NomeProfessor = nome;
            Diciplina = diciplina;
            Idade = idade;
            Salario = salario;
            //RegistroProfessor = registroProfessor;
        }

        public static bool AdicionarProfessorCompleto(string nome, string diciplina, int idade, double salario, string email, int cargaHorariaSemanal, List<Professor> professor)
        {
            if (!string.IsNullOrWhiteSpace(nome) && salario > 0 && !string.IsNullOrWhiteSpace(diciplina) && idade > 0)
            {
                if (email != null && cargaHorariaSemanal > 0)
                {
                    RegrasBasicas regrasBasicas = new RegrasBasicas();
                    Professor novoProfessor = new Professor(nome, diciplina, idade, salario, email, cargaHorariaSemanal);
                    professor.Add(novoProfessor);
                    novoProfessor.RegistroProfessor = regrasBasicas.RegistroCadastro();
                    return true;
                }

                else
                {
                    Professor novoProfessor = new Professor(nome, diciplina, idade, salario);
                    professor.Add(novoProfessor);

                    return true;
                }
            }
            else
            {
                return false;
            }
        }

        public static bool ExcluirProfessor(List<Professor> professor, int op)
        {
            int opcao = op - 1;
            if (opcao >= 0 && opcao < professor.Count)
            { 
                professor.RemoveAt(opcao);
                return true;
            }
            return false;
        }

        public static bool EditarProfessor(List<Professor> professors, int op, DateTime edicaoprofessor)
        {
            int opcao = op - 1;
            if (opcao >= 0 && opcao < professors.Count)
            {
                Console.Clear();
                Console.WriteLine("Nome:" + professors[opcao].NomeProfessor);
                RegrasBasicas regrasBasicas = new RegrasBasicas();
                string Nome = Console.ReadLine();
                Console.WriteLine(regrasBasicas.Espacamento());
                Console.Write("Diciplina: ");
                string Diciplina = Console.ReadLine();
                Console.WriteLine(regrasBasicas.Espacamento());
                Console.Write("Idade: ");
                int Idade = int.Parse(Console.ReadLine());
                Console.WriteLine(regrasBasicas.Espacamento());
                Console.Write("Salario: ");
                double Salario = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                Console.WriteLine(regrasBasicas.Espacamento());
                Console.WriteLine("Você prencheu as informações obrigatorias");
                Console.WriteLine("Deseja inserir as opcionais (s/n)");
                string sn = Console.ReadLine()?.ToUpper();
                Console.Clear();

                if (sn == "S")
                {
                    Console.Write("Email: ");
                    string Email = Console.ReadLine();
                    Console.WriteLine(regrasBasicas.Espacamento());
                    Console.Write("Carga Horaria Semanal: ");
                    int CargaHorariaSemanal = int.Parse(Console.ReadLine());
                    Console.WriteLine(regrasBasicas.Espacamento());
                    Professor novoProfessor = new Professor(Nome, Diciplina, Idade, Salario, Email, CargaHorariaSemanal);

                    professors[opcao] = novoProfessor;

                    Console.WriteLine();
                }
                else
                {
                    Professor novoProfessor = new Professor(Nome, Diciplina, Idade, Salario);
                    professors[opcao] = novoProfessor;
                    Console.WriteLine();
                    Console.Clear();
                }

                return true;
            }

            return false;
        }

        public static bool EditarProfessorCampo(List<Professor> professors, int op, DateTime registroprofessor)
        {
            
            int opcao = op - 1;
            if (opcao >= 0 && opcao < professors.Count)
            {
                RegrasBasicas regrasBasicas = new RegrasBasicas();
                Console.Clear();
                Console.WriteLine(regrasBasicas.Espacamento());
                Console.WriteLine("Nome:" + professors[opcao].NomeProfessor);
                string Nome = Console.ReadLine();
                professors[opcao].NomeProfessor = Nome;
            }

            return true;
        }

        public static void ListaProfessor(List<Professor> professor)
        {
            RegrasBasicas regrasBasicas = new RegrasBasicas();

            regrasBasicas.ReiniciarContador();
            int quant = professor.Count;
            foreach (Professor prof in professor)
            {
                Console.WriteLine($"{regrasBasicas.ProximaPosicao()} - " +
                    $"{"Nome:" + prof.NomeProfessor} " +
                    $"{"Displina:" + prof.Diciplina}" +
                    $" {"Idade:" + prof.Idade}" +
                    $" {"Salario:" + prof.Salario.ToString("F2", CultureInfo.InvariantCulture)}" +
                    $" {"Carga-Hora:" + prof.CargaHorariaSemanal}" +
                    $" {"\n"}" +
                    $" {"Email:" + prof.Email}" +
                    $" {"Registro: " + prof.RegistroProfessor.ToLongDateString()}"
                    //$" {"Horario: " + prof.RegistroProfessor.ToLongTimeString()}"
                    );
            }
        }
    }
}   
