    using System;
    using System.Data;
    using MySql.Data.MySqlClient;

    namespace Hardware_Store_Cashiering___Inventory_System
    {
        public class Database
        {
            private string connectionString =
                "server=localhost;database=hardwarestoredb;uid=root;pwd=;";

            private MySqlConnection conn;



            public Database()
            {
                conn = new MySqlConnection(connectionString);
            }

            // 🔥 OPEN CONNECTION SAFELY
            public void Open()
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();
            }

            // 🔥 CLOSE CONNECTION SAFELY
            public void Close()
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }

            // 🔥 GET DATA (SELECT)
            public DataTable GetData(string query)
            {
                DataTable dt = new DataTable();

                try
                {
                    using (MySqlDataAdapter da = new MySqlDataAdapter(query, conn))
                    {
                        da.Fill(dt);
                    }
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show("DB Error: " + ex.Message);
                }

                return dt;
            }

            // 🔥 EXECUTE (INSERT / UPDATE / DELETE)
            public void Execute(string query)
            {
                try
                {
                    Open();

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show("DB Error: " + ex.Message);
                }
                finally
                {
                    Close();
                }
            }



            // 🔥 PARAMETERIZED VERSION (SAFE INSERT/UPDATE)
            public void Execute(string query, MySqlParameter[] parameters)
            {
                try
                {
                    Open();

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddRange(parameters);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show("DB Error: " + ex.Message);
                }
                finally
                {
                    Close();
                }
            }
        }
    }