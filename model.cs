using MySqlConnector;
using System;

namespace MVCad
{
    internal class Model 
    {
       
        private string sqlconnection = "Server=localhost;Database=seu_banco;Uid=root;Pwd=sua_senha;";

        public void TestaConexao()
        {
            using (var conn = new MySqlConnection(sqlconnection))
            {
                try
                {
                    conn.Open();
                    Console.WriteLine("A conexão foi aberta com sucesso!");
                }
                
                catch (Exception ex)
                {
                    Console.WriteLine("A conexão falhou!");
                    Console.WriteLine($"Erro: {ex.Message}");
                }
            } 
        }
    }
}