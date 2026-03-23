using GestionaleQuadriTest.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Reflection;
using System.Xml.Serialization;

namespace GestionaleQuadriTest.Controllers
{
    public class DatabaseController : Controller
    {
        private static string connectionString = string.Empty;
        private static Database data = null;

        //private static string connectionString = @"Data Source=localhost;Initial Catalog=gestionale_quadri;Integrated Security=True;TrustServerCertificate=true; Connect Timeout=30;Encrypt=False;";

        private static SqlConnection sdwDBConnection = null;
        public DatabaseController()
        {
           
        }

        private static void connectDb()
        {
            //Database data = new Database();
            data = new Database();
            XmlSerializer xmlsd = new XmlSerializer(typeof(Database));
            using (TextReader tr = new StreamReader(@"./wwwroot/connection.xml"))
            {
                data = (Database)xmlsd.Deserialize(tr);
            }

            connectionString = $"Data Source={data.Server}; Initial Catalog={data.Db}; Password={data.Password}; TrustServerCertificate=true; User ID={data.Username}";
            //connectionString = $"Data Source=localhost; Initial Catalog={data.Db}; TrustServerCertificate=true; Integrated Security=True";

            sdwDBConnection = new SqlConnection(connectionString.ToString());

            sdwDBConnection.Open();

        }

        public static void fetchDB() //test
        {
            string sql = "SELECT * FROM [gestionale_quadri].[commesse]";

            connectDb();

            SqlCommand cmd = new SqlCommand(sql, sdwDBConnection);

            cmd.CommandTimeout = 3600;

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Console.WriteLine(reader["nome_commessa"].ToString());
            }

            sdwDBConnection.Close();

        }


        public static string GenericQuery(string sql)
        {
            connectDb();

            string result = string.Empty;
            SqlCommand cmd = new SqlCommand($"use {data.Db}; {sql}", sdwDBConnection);
            cmd.CommandTimeout = 3600;
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result = reader[0].ToString();
                Console.WriteLine(result);
            }
            sdwDBConnection.Close();

            return result;
        }


        // SELECT -------------------------------------------------------------
        public static List<T> SELECT_GET_LIST<T>(string sql)
        {
            List<T> list = new List<T>();

            connectDb();

            SqlCommand cmd = new SqlCommand($"use {data.Db}; {sql}", sdwDBConnection);

            cmd.CommandTimeout = 3600;

            SqlDataReader reader = cmd.ExecuteReader();

            list = GetList<T>((IDataReader)reader);

            sdwDBConnection.Close();

            return list;
        }

        public static List<T> GetList<T>(IDataReader reader)
        {
            List<T> list = new List<T>();

            while (reader.Read())
            {
                var type = typeof(T);
                T obj = (T)Activator.CreateInstance(type);
                foreach (var prop in type.GetProperties())
                {
                    var protoType = prop.PropertyType;
                    prop.SetValue(obj, Convert.ChangeType(reader[prop.Name].ToString().Trim(), protoType));
                }
                list.Add(obj);
            }

            return list;
        }

        // --------------------------------------------------------------------

        public void test()
        {

            Quadro q = new Quadro() { commessa = 2, data_ciclo_lavoro = "2024-06-01", nome_quadro = "quadro test" };


           // INSERT_GET_LIST<Quadro>("table",q);

        }
        public void testEdit()
        {

            Quadro q = new Quadro() { commessa = 2, data_ciclo_lavoro = "2024-06-01", nome_quadro = "quadro test" };


            EDIT("table",q,"T=5");

        }


        public void testInsert()
        {
            object_quadro q = new object_quadro();
            q.commessa = 2;
            q.nome_quadro = "quadro test";
            INSERT("table", q, "quadro");
        }

        public static string INSERT(string table, Object obj,string returnValue)
        {
            string result = string.Empty;
            List<string> columns = new List<string>();
            List<string> values = new List<string>();

            Type t = obj.GetType();
            Console.WriteLine("Type is: {0}", t.Name);
            PropertyInfo[] props = t.GetProperties();
            Console.WriteLine("Properties (N = {0}):",props.Length);
            foreach (var prop in props)
            {
                if (prop.GetIndexParameters().Length == 0) 
                {
                    Console.WriteLine("   {0} ({1}): {2}", prop.Name, prop.PropertyType.Name, prop.GetValue(obj));
                    columns.Add(prop.Name);
                    values.Add($"'{prop.GetValue(obj).ToString().Replace("'","''")}'");
                }
                else
                {
                    Console.WriteLine("   {0} ({1}): <Indexed>", prop.Name,  prop.PropertyType.Name);
                }
                   

            }


            //connectDb();

            //string sql = string.Empty;

            //SqlCommand cmd = new SqlCommand($"use {data.Db}; {sql}", sdwDBConnection);

            //cmd.CommandTimeout = 3600;

            //SqlDataReader reader = cmd.ExecuteReader();

            //list = GetList<T>((IDataReader)reader);

            //sdwDBConnection.Close();

            return result;
        }

        public static async Task EDIT(string table, Object obj, string filter)
        {
            Type t = obj.GetType();
           
            PropertyInfo[] props = t.GetProperties();

            //Console.WriteLine("Type is: {0}", t.Name);
            //Console.WriteLine("Properties (N = {0}):", props.Length);

            List<string> setClauses = new List<string>();

            string clauses = string.Empty;

            string query = string.Empty;

            string readText = System.IO.File.ReadAllText("wwwroot/assets/files/query_edit.sql");

            foreach (var prop in props)
            {
                if (prop.GetIndexParameters().Length == 0)
                {
                    //Console.WriteLine("   {0} ({1}): {2}", prop.Name, prop.PropertyType.Name,  prop.GetValue(obj));
                    setClauses.Add($"{prop.Name} = '{prop.GetValue(obj).ToString().Replace("'","''")}'");
                }
                else
                {
                    //Console.WriteLine("   {0} ({1}): <Indexed>", prop.Name,   prop.PropertyType.Name);
                }
               
            }

            clauses = string.Join(", ", setClauses);

            query = readText.Replace("@table@", table)
                            .Replace("@clauses@",clauses)
                            .Replace("@filter@", filter);





            try
            {
          

                await sdwDBConnection.OpenAsync();

                //var sql = "SELECT name, collation_name FROM sys.databases";
                await using var command = new SqlCommand($"use {data.Db}; {query}", sdwDBConnection);
                await using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    Console.WriteLine("{0} {1}", reader.GetString(0), reader.GetString(1));
                    reader.Close();
                }
            }
          
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }






            //connectDb();

            ////string sql = string.Empty;

            //SqlCommand cmd = new SqlCommand($"use {data.Db}; {query}", sdwDBConnection);

            //cmd.CommandTimeout = 3600;
            
            //SqlDataReader reader = cmd.ExecuteReader();

            ////list = GetList<T>((IDataReader)reader);

            //reader.Close();

            //sdwDBConnection.Close();




        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
