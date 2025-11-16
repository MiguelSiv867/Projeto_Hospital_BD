using MySql.Data.MySqlClient;
using System;

namespace BD_hospital
{
    internal class Program
    {
        static void Main(string[] args)
        {
            database bd = new database();
            string resposta;

            try
            {
                using (MySqlConnection conecta = new MySqlConnection(bd.conect))
                {

                    conecta.Open();
                    Console.WriteLine("=Conectado ao Sistema=");
                }

            }

            catch (MySqlException ex)
            {
                Console.WriteLine($"Erro ao conectar: {ex.Message}");

            }







            do
            {
                Console.WriteLine
                 ("\n1.Cadastrar pacientes\n" +
                    "2.Listar pacientes\n" +
                    "3.Atender\n" +
                    "4.Editar informações\n" +
                    "Q.Sair\n\n" +
                    "Escolha uma das opções:");


                string re = Console.ReadLine();
                resposta = re.ToUpper();


                switch (resposta)
                {

                    case "1":
                        try
                        {
                            using (MySqlConnection conecta = new MySqlConnection(bd.conect))
                            {
                                conecta.Open();
                                Console.WriteLine("=Cadastrar paciente=\n");

                                string sqlInsert = "INSERT INTO fila (Nome, Idade, prioridade) VALUES (@nome, @idade, @prioridade)";
                                using (MySqlCommand cmd = new MySqlCommand(sqlInsert, conecta))
                                {

                                    Console.WriteLine("Digite o nome");
                                    string nomeDigitado = Console.ReadLine();
                                    cmd.Parameters.AddWithValue("@nome", nomeDigitado);



                                    Console.WriteLine("Digite a idade");
                                    int idadeDigitada = int.Parse(Console.ReadLine());
                                    cmd.Parameters.AddWithValue("@idade", idadeDigitada);

                                    Console.Write("Qual a prioridade do paciente da fila 1 ou 2: ");
                                    int prioridade = int.Parse(Console.ReadLine());
                                    cmd.Parameters.AddWithValue("@prioridade", prioridade);


                                    int linhas = cmd.ExecuteNonQuery();
                                    Console.WriteLine($"{linhas} registro(s) inserido(s).");
                                }
                            }
                        }
                        catch (MySqlException ex)
                        {
                            Console.WriteLine($"Erro ao conectar: {ex.Message}");
                        }
                        break;







                    case "2":

                        //listar da fila preferenciais
                        try
                        {
                            using (MySqlConnection conecta = new MySqlConnection(bd.conect))
                            {
                                conecta.Open();
                                Console.WriteLine("=Lista de pacientes=");

                                string sqlSelect = "SELECT * FROM fila where prioridade = 1";

                                using (MySqlCommand cmd = new MySqlCommand(sqlSelect, conecta))
                                {
                                    using (MySqlDataReader reader = cmd.ExecuteReader())
                                    {
                                        while (reader.Read())
                                        {
                                            int id = Convert.ToInt32(reader["id"]);
                                            string nome = reader.GetString("nome");
                                            int idade = Convert.ToInt32(reader["idade"]);
                                            int prioridade = Convert.ToInt32(reader["prioridade"]);

                                            Console.WriteLine($"ID: {id} Nome: {nome} Idade: {idade} prioridade: {prioridade}");
                                        }
                                    }
                                }

                            }
                        }
                        catch (MySqlException )
                        {
                           
                        }

                        //listar da fila 
                        try
                        {
                            using (MySqlConnection conecta = new MySqlConnection(bd.conect))
                            {
                                conecta.Open();
                               
                                string sqlSelect = "SELECT * FROM fila where prioridade = 2";

                                using (MySqlCommand cmd = new MySqlCommand(sqlSelect, conecta))
                                {
                                    using (MySqlDataReader reader = cmd.ExecuteReader())
                                    {
                                        while (reader.Read())
                                        {
                                            int id = Convert.ToInt32(reader["id"]);
                                            string nome = reader.GetString("nome");
                                            int idade = Convert.ToInt32(reader["idade"]);
                                            int prioridade = Convert.ToInt32(reader["prioridade"]);


                                            Console.WriteLine($"ID: {id} Nome: {nome} Idade: {idade} prioridade: {prioridade}");
                                        }
                                    }
                                }

                            }
                        }
                        catch (MySqlException ex)
                        {
                            Console.WriteLine($"Erro ao conectar: {ex.Message}");
                        }




                        break;

                    case "3":

                        try
                        {
                            using (MySqlConnection conecta = new MySqlConnection(bd.conect))
                            {
                                conecta.Open();
                                Console.WriteLine("=Atendimento concluído=");

                                
                                string sqlDelete = @"
                DELETE FROM fila
                WHERE id = (
                    SELECT id
                    FROM fila
                    WHERE prioridade IN (1, 2)
                    ORDER BY 
                        CASE 
                            WHEN prioridade = 1 THEN 0
                            ELSE 1
                        END,
                        id ASC
                    LIMIT 1
                );
            ";

                                using (MySqlCommand cmd = new MySqlCommand(sqlDelete, conecta))
                                {
                                    int deletados = cmd.ExecuteNonQuery();

                                    if (deletados > 0)
                                        Console.WriteLine("Atendimento realizado. Registro removido da fila.");
                                    else
                                        Console.WriteLine("Não há pacientes com prioridade 1 ou 2 para atender.");
                                }
                            }
                        }
                        catch (MySqlException ex)
                        {
                            Console.WriteLine($"Erro ao conectar: {ex.Message}");
                        }
                        break;

                    case "4":


                        //listar da fila preferenciais
                        try
                        {
                            using (MySqlConnection conecta = new MySqlConnection(bd.conect))
                            {
                                conecta.Open();
                                Console.WriteLine("=Lista de pacientes=");

                                string sqlSelect = "SELECT * FROM fila where prioridade = 1";

                                using (MySqlCommand cmd = new MySqlCommand(sqlSelect, conecta))
                                {
                                    using (MySqlDataReader reader = cmd.ExecuteReader())
                                    {
                                        while (reader.Read())
                                        {
                                            int id = Convert.ToInt32(reader["id"]);
                                            string nome = reader.GetString("nome");
                                            int idade = Convert.ToInt32(reader["idade"]);
                                            int prioridade = Convert.ToInt32(reader["prioridade"]);

                                            Console.WriteLine($"ID: {id} Nome: {nome} Idade: {idade} prioridade: {prioridade}");
                                        }
                                    }
                                }

                            }
                        }
                        catch (MySqlException)
                        {

                        }

                        //listar da fila 
                        try
                        {
                            using (MySqlConnection conecta = new MySqlConnection(bd.conect))
                            {
                                conecta.Open();

                                string sqlSelect = "SELECT * FROM fila where prioridade = 2";

                                using (MySqlCommand cmd = new MySqlCommand(sqlSelect, conecta))
                                {
                                    using (MySqlDataReader reader = cmd.ExecuteReader())
                                    {
                                        while (reader.Read())
                                        {
                                            int id = Convert.ToInt32(reader["id"]);
                                            string nome = reader.GetString("nome");
                                            int idade = Convert.ToInt32(reader["idade"]);
                                            int prioridade = Convert.ToInt32(reader["prioridade"]);


                                            Console.WriteLine($"ID: {id} Nome: {nome} Idade: {idade} prioridade: {prioridade}");
                                        }
                                    }
                                }

                            }



                            try
                            {


                                using (MySqlConnection conecta = new MySqlConnection(bd.conect))
                                {
                                    conecta.Open();


                                    string sqlUpdate = "UPDATE fila SET Nome=@nome, Idade=@idade, prioridade=@prioridade WHERE id = @id";
                                    using (MySqlCommand cm = new MySqlCommand(sqlUpdate, conecta))
                                    {

                                        Console.WriteLine("digite o id da pessoa da fila que deseja alterar");
                                        int idParaAtualizar = int.Parse(Console.ReadLine());
                                        cm.Parameters.AddWithValue("@id", idParaAtualizar);

                                        Console.WriteLine("novo nome da pessoa");
                                        string novoNome = Console.ReadLine();
                                        cm.Parameters.AddWithValue("@nome", novoNome);



                                        Console.WriteLine("nova idade");
                                        int novaIdade = int.Parse(Console.ReadLine());
                                        cm.Parameters.AddWithValue("@idade", novaIdade);

                                        Console.WriteLine("nova prioridade");
                                        int novaPrioridade =int.Parse( Console.ReadLine());
                                        cm.Parameters.AddWithValue("@prioridade", novaPrioridade);


                                        int alterados = cm.ExecuteNonQuery();
                                        Console.WriteLine($"{alterados} registro(s) atualizado(s).");
                                    }
                                }
                            }
                            catch (MySqlException ex)
                            {
                                Console.WriteLine($"Erro ao conectar: {ex.Message}");
                            }


                        }
                        catch (MySqlException ex)
                        {
                            Console.WriteLine($"Erro ao conectar: {ex.Message}");
                        }



                        break;


                    case "Q":

                        break;

                    default:
                        Console.WriteLine("Opção inválida!\n\n");
                        break;


                }
            } while (resposta != "Q");






        }
    }
}
