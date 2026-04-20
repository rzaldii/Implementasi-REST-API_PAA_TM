using Npgsql;
using PAA_TM1.Helpers;
using PAA_TM1.Models;

namespace PAA_TM1.Contexts
{
    public class EventContext
    {
        private string __constr;
        private string __ErrorMsg;

        public EventContext(string pConstr)
        {
            __constr = pConstr;
        }

        public List<Event> GetAllEvents()
        {
            List<Event> list = new List<Event>();
            string query = @"SELECT id, title, description, date FROM events";

            SqlDBHelper db = new SqlDBHelper(this.__constr);

            try
            {
                NpgsqlCommand cmd = db.getNpgsqlCommand(query);
                NpgsqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new Event()
                    {
                        id = int.Parse(reader["id"].ToString()),
                        title = reader["title"].ToString(),
                        description = reader["description"].ToString(),
                        date = DateTime.Parse(reader["date"].ToString())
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

        public Event GetEventById(int id)
        {
            Event ev = null;

            string query = @"SELECT id, title, description, date, location, created_by, created_at, updated_at 
                             FROM events WHERE id=@id";

            SqlDBHelper db = new SqlDBHelper(this.__constr);

            try
            {
                NpgsqlCommand cmd = db.getNpgsqlCommand(query);
                cmd.Parameters.AddWithValue("@id", id);

                NpgsqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    ev = new Event()
                    {
                        id = int.Parse(reader["id"].ToString()),
                        title = reader["title"].ToString(),
                        description = reader["description"].ToString(),
                        date = DateTime.Parse(reader["date"].ToString()),
                        location = reader["location"].ToString(),
                        created_by = int.Parse(reader["created_by"].ToString()),
                        created_at = DateTime.Parse(reader["created_at"].ToString()),
                        updated_at = DateTime.Parse(reader["updated_at"].ToString())
                    };
                }

                cmd.Dispose();
                db.closeConnection();
            }
            catch (Exception ex)
            {
                __ErrorMsg = ex.Message;
            }

            return ev;
        }

        public void CreateEvent(Event ev)
        {
            string query = @"INSERT INTO events (title, description, date, location, created_by) 
                             VALUES (@title, @description, @date, @location, @created_by)";

            SqlDBHelper db = new SqlDBHelper(this.__constr);

            try
            {
                NpgsqlCommand cmd = db.getNpgsqlCommand(query);

                cmd.Parameters.AddWithValue("@title", ev.title);
                cmd.Parameters.AddWithValue("@description", (object?)ev.description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@date", ev.date);
                cmd.Parameters.AddWithValue("@location", (object?)ev.location ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@created_by", ev.created_by);

                cmd.ExecuteNonQuery();

                cmd.Dispose();
                db.closeConnection();
            }
            catch (Exception ex)
            {
                __ErrorMsg = ex.Message;
            }
        }

        public void UpdateEvent(int id, Event ev)
        {
            string query = @"UPDATE events 
                             SET title=@title, 
                                 description=@description, 
                                 date=@date, 
                                 location=@location, 
                                 created_by=@created_by
                             WHERE id=@id";

            SqlDBHelper db = new SqlDBHelper(this.__constr);

            try
            {
                NpgsqlCommand cmd = db.getNpgsqlCommand(query);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@title", ev.title);
                cmd.Parameters.AddWithValue("@description", (object?)ev.description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@date", ev.date);
                cmd.Parameters.AddWithValue("@location", (object?)ev.location ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@created_by", ev.created_by);

                cmd.ExecuteNonQuery();

                cmd.Dispose();
                db.closeConnection();
            }
            catch (Exception ex)
            {
                __ErrorMsg = ex.Message;
            }
        }

        public void DeleteEvent(int id)
        {
            string query = @"DELETE FROM events WHERE id=@id";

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

        public List<Event> SearchEvents(string keyword)
        {
            List<Event> list = new List<Event>();

            string query = @"SELECT id, title, description, date, location, created_by, created_at, updated_at
                     FROM events
                     WHERE title ILIKE '%' || @keyword || '%'
                        OR description ILIKE '%' || @keyword || '%'";

            SqlDBHelper db = new SqlDBHelper(this.__constr);

            try
            {
                NpgsqlCommand cmd = db.getNpgsqlCommand(query);
                cmd.Parameters.AddWithValue("@keyword", keyword);

                NpgsqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new Event()
                    {
                        id = int.Parse(reader["id"].ToString()),
                        title = reader["title"].ToString(),
                        description = reader["description"].ToString(),
                        date = DateTime.Parse(reader["date"].ToString()),
                        location = reader["location"].ToString(),
                        created_by = int.Parse(reader["created_by"].ToString()),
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
    }
}