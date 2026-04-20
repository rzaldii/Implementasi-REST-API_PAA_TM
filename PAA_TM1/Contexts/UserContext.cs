using Npgsql;
using PAA_TM1.Helpers;
using PAA_TM1.Models;

namespace PAA_TM1.Contexts
{
    public class UserContext
    {
        private string __constr;
        private string __ErrorMsg;

        public UserContext(string constr)
        {
            __constr = constr;
        }

        public List<User> GetAllUsers()
        {
            List<User> list = new List<User>();

            string query = @"SELECT id, name, email, role, created_at, updated_at
                     FROM users
                     WHERE deleted_at IS NULL";

            SqlDBHelper db = new SqlDBHelper(this.__constr);

            try
            {
                NpgsqlCommand cmd = db.getNpgsqlCommand(query);
                NpgsqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new User()
                    {
                        id = int.Parse(reader["id"].ToString()),
                        name = reader["name"].ToString(),
                        email = reader["email"].ToString(),
                        role = reader["role"].ToString(),
                        created_at = DateTime.Parse(reader["created_at"].ToString()),
                        updated_at = DateTime.Parse(reader["updated_at"].ToString())
                    });
                }

                cmd.Dispose();
                db.closeConnection();
            }
            catch (Exception ex)
            {
                __ErrorMsg = ex.Message;
            }

            return list;
        }

        public void SoftDeleteUser(int id)
        {
            string query = @"UPDATE users 
                     SET deleted_at = CURRENT_TIMESTAMP 
                     WHERE id = @id";

            SqlDBHelper db = new SqlDBHelper(this.__constr);

            try
            {
                NpgsqlCommand cmd = db.getNpgsqlCommand(query);
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();

                cmd.Dispose();
                db.closeConnection();
            }
            catch (Exception ex)
            {
                __ErrorMsg = ex.Message;
            }
        }
    }
}
