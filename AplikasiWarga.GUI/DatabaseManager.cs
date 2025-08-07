using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Collections.Generic;

namespace AplikasiWarga.GUI
{
    public class DatabaseManager
    {
        private string dbPath = "warga.db";

        public DatabaseManager()
        {
            InitializeDatabase();
        }

        private SQLiteConnection GetConnection()
        {
            return new SQLiteConnection($"Data Source={dbPath};Version=3;");
        }

        private void InitializeDatabase()
        {
            if (!File.Exists(dbPath))
            {
                SQLiteConnection.CreateFile(dbPath);
            }

            using (var conn = GetConnection())
            {
                conn.Open();

                string createWarga = @"CREATE TABLE IF NOT EXISTS Warga (
                    NIK TEXT PRIMARY KEY,
                    NamaLengkap TEXT,
                    TanggalLahir TEXT,
                    JenisKelamin TEXT,
                    Alamat TEXT,
                    Pekerjaan TEXT,
                    StatusPerkawinan TEXT
                );";
                using (var cmd = new SQLiteCommand(createWarga, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                string createKegiatan = @"CREATE TABLE IF NOT EXISTS KegiatanRutin (
                    IdKegiatan INTEGER PRIMARY KEY AUTOINCREMENT,
                    NIK_Warga TEXT NOT NULL,
                    NamaKegiatan TEXT,
                    TanggalKegiatan TEXT,
                    Keterangan TEXT,
                    FOREIGN KEY(NIK_Warga) REFERENCES Warga(NIK) ON DELETE CASCADE
                );";
                using (var cmd = new SQLiteCommand(createKegiatan, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                string createIuran = @"CREATE TABLE IF NOT EXISTS IuranRutin (
                    IdIuran INTEGER PRIMARY KEY AUTOINCREMENT,
                    NIK_Warga TEXT NOT NULL,
                    TanggalIuran TEXT NOT NULL,
                    Jumlah INTEGER NOT NULL,
                    Keterangan TEXT,
                    FOREIGN KEY(NIK_Warga) REFERENCES Warga(NIK) ON DELETE CASCADE
                );";
                using (var cmd = new SQLiteCommand(createIuran, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ---------- METODE WARGA ----------
        public bool SaveWarga(string nik, string nama, DateTime tglLahir, string jk, string alamat, string pekerjaan, string status)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string query = @"INSERT OR REPLACE INTO Warga 
                    (NIK, NamaLengkap, TanggalLahir, JenisKelamin, Alamat, Pekerjaan, StatusPerkawinan) 
                    VALUES (@nik, @nama, @tgl, @jk, @alamat, @pekerjaan, @status);";

                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nik", nik);
                    cmd.Parameters.AddWithValue("@nama", nama);
                    cmd.Parameters.AddWithValue("@tgl", tglLahir.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@jk", jk);
                    cmd.Parameters.AddWithValue("@alamat", alamat);
                    cmd.Parameters.AddWithValue("@pekerjaan", pekerjaan);
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
        }

        public DataTable GetAllWarga()
        {
            DataTable dt = new DataTable();
            using (var conn = GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Warga ORDER BY NamaLengkap;";
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    using (var adapter = new SQLiteDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public bool DeleteWarga(string nik)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM Warga WHERE NIK = @nik;";
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nik", nik);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public List<Tuple<string, string>> GetWargaForComboBox()
        {
            var list = new List<Tuple<string, string>>();
            using (var conn = GetConnection())
            {
                conn.Open();
                string query = "SELECT NIK, NamaLengkap FROM Warga ORDER BY NamaLengkap;";
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(Tuple.Create(reader.GetString(0), reader.GetString(1)));
                        }
                    }
                }
            }
            return list;
        }

        // ---------- METODE CRUD UNTUK KEGIATAN DAN IURAN akan saya lanjutkan setelah ini ----------
        // ---------- METODE CRUD KEGIATAN ----------
public bool SaveKegiatan(int idKegiatan, string nikWarga, string namaKegiatan, DateTime tanggal, string keterangan)
{
    using (var conn = GetConnection())
    {
        conn.Open();
        string query = idKegiatan == 0
            ? @"INSERT INTO KegiatanRutin (NIK_Warga, NamaKegiatan, TanggalKegiatan, Keterangan) 
               VALUES (@nik, @nama, @tgl, @ket);"
            : @"UPDATE KegiatanRutin SET NIK_Warga=@nik, NamaKegiatan=@nama, TanggalKegiatan=@tgl, 
               Keterangan=@ket WHERE IdKegiatan=@id;";

        using (var cmd = new SQLiteCommand(query, conn))
        {
            if (idKegiatan != 0) cmd.Parameters.AddWithValue("@id", idKegiatan);
            cmd.Parameters.AddWithValue("@nik", nikWarga);
            cmd.Parameters.AddWithValue("@nama", namaKegiatan);
            cmd.Parameters.AddWithValue("@tgl", tanggal.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@ket", keterangan);
            cmd.ExecuteNonQuery();
            return true;
        }
    }
}

public DataTable GetAllKegiatan()
{
    var dt = new DataTable();
    using (var conn = GetConnection())
    {
        conn.Open();
        string query = @"SELECT k.IdKegiatan, k.NIK_Warga, w.NamaLengkap, k.NamaKegiatan, 
                         k.TanggalKegiatan, k.Keterangan
                         FROM KegiatanRutin k
                         JOIN Warga w ON k.NIK_Warga = w.NIK
                         ORDER BY k.TanggalKegiatan DESC;";
        using (var cmd = new SQLiteCommand(query, conn))
        {
            using (var adapter = new SQLiteDataAdapter(cmd))
            {
                adapter.Fill(dt);
            }
        }
    }
    return dt;
}

public bool DeleteKegiatan(int idKegiatan)
{
    using (var conn = GetConnection())
    {
        conn.Open();
        string query = "DELETE FROM KegiatanRutin WHERE IdKegiatan = @id;";
        using (var cmd = new SQLiteCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@id", idKegiatan);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}

// ---------- METODE CRUD IURAN ----------
public bool SaveIuran(int idIuran, string nikWarga, DateTime tanggalIuran, int jumlah, string keterangan)
{
    using (var conn = GetConnection())
    {
        conn.Open();
        string query = idIuran == 0
            ? @"INSERT INTO IuranRutin (NIK_Warga, TanggalIuran, Jumlah, Keterangan) 
               VALUES (@nik, @tgl, @jumlah, @ket);"
            : @"UPDATE IuranRutin SET NIK_Warga=@nik, TanggalIuran=@tgl, Jumlah=@jumlah, 
               Keterangan=@ket WHERE IdIuran=@id;";

        using (var cmd = new SQLiteCommand(query, conn))
        {
            if (idIuran != 0) cmd.Parameters.AddWithValue("@id", idIuran);
            cmd.Parameters.AddWithValue("@nik", nikWarga);
            cmd.Parameters.AddWithValue("@tgl", tanggalIuran.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@jumlah", jumlah);
            cmd.Parameters.AddWithValue("@ket", keterangan);
            cmd.ExecuteNonQuery();
            return true;
        }
    }
}

public DataTable GetAllIuran()
{
    var dt = new DataTable();
    using (var conn = GetConnection())
    {
        conn.Open();
        string query = @"SELECT i.IdIuran, i.NIK_Warga, w.NamaLengkap, i.TanggalIuran, i.Jumlah, i.Keterangan
                         FROM IuranRutin i
                         JOIN Warga w ON i.NIK_Warga = w.NIK
                         ORDER BY i.TanggalIuran DESC;";
        using (var cmd = new SQLiteCommand(query, conn))
        {
            using (var adapter = new SQLiteDataAdapter(cmd))
            {
                adapter.Fill(dt);
            }
        }
    }
    return dt;
}

public bool DeleteIuran(int idIuran)
{
    using (var conn = GetConnection())
    {
        conn.Open();
        string query = "DELETE FROM IuranRutin WHERE IdIuran = @id;";
        using (var cmd = new SQLiteCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@id", idIuran);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}

    }
}