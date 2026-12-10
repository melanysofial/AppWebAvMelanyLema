using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using WebApiPoliMusicRestXMLV4.Models;

namespace WebApiPoliMusicRestXMLV4.Repositories
{
    public class SongRepository
    {
        private readonly string connectionString;

        public SongRepository()
        {
            connectionString = ConfigurationManager
                .ConnectionStrings["BDD_PoliMusicConnectionString"]
                .ConnectionString;
        }

        public IEnumerable<Song> GetAll()
        {
            const string sql = @"
                SELECT ID_SONG, SONG_NAME, SONG_PATH, PLAYS
                FROM TBL_SONG
                ORDER BY ID_SONG";

            var songs = new List<Song>();
            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        songs.Add(MapSong(reader));
                    }
                }
            }

            return songs;
        }

        public Song GetById(int id)
        {
            const string sql = @"
                SELECT ID_SONG, SONG_NAME, SONG_PATH, PLAYS
                FROM TBL_SONG
                WHERE ID_SONG = @IdSong";

            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@IdSong", SqlDbType.Int).Value = id;
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    return reader.Read() ? MapSong(reader) : null;
                }
            }
        }

        public int Create(Song song)
        {
            const string sql = @"
                INSERT INTO TBL_SONG (SONG_NAME, SONG_PATH, PLAYS)
                OUTPUT INSERTED.ID_SONG
                VALUES (@SongName, @SongPath, @Plays)";

            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                AddSongParameters(command, song);
                connection.Open();
                return (int)command.ExecuteScalar();
            }
        }

        public bool Update(int id, Song song)
        {
            const string sql = @"
                UPDATE TBL_SONG
                SET SONG_NAME = @SongName,
                    SONG_PATH = @SongPath,
                    PLAYS = @Plays
                WHERE ID_SONG = @IdSong";

            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@IdSong", SqlDbType.Int).Value = id;
                AddSongParameters(command, song);
                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            const string sql = "DELETE FROM TBL_SONG WHERE ID_SONG = @IdSong";

            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@IdSong", SqlDbType.Int).Value = id;
                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        private SqlConnection CreateConnection()
        {
            return new SqlConnection(connectionString);
        }

        private static Song MapSong(IDataRecord record)
        {
            return new Song
            {
                IdSong = (int)record["ID_SONG"],
                SongName = (string)record["SONG_NAME"],
                SongPath = (string)record["SONG_PATH"],
                Plays = record["PLAYS"] == DBNull.Value ? (int?)null : (int)record["PLAYS"]
            };
        }

        private static void AddSongParameters(SqlCommand command, Song song)
        {
            command.Parameters.Add("@SongName", SqlDbType.VarChar, 50).Value = song.SongName;
            command.Parameters.Add("@SongPath", SqlDbType.VarChar, 255).Value = song.SongPath;
            command.Parameters.Add("@Plays", SqlDbType.Int).Value = (object)song.Plays ?? DBNull.Value;
        }
    }
}
