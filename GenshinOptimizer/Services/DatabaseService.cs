using MySql.Data.MySqlClient;
using GenshinOptimizer.Models;

namespace GenshinOptimizer.Services
{
    /// <summary>
    /// Veškerá komunikace s MySQL databází (XAMPP / MariaDB).
    /// Uprav ConnectionString níže dle svého XAMPP nastavení.
    /// </summary>
    public class DatabaseService
    {
        // ── Uprav zde: host, port, databáze, uživatel, heslo ────────
        private const string ConnectionString =
            "Server=localhost;Port=3306;Database=genshin;Uid=root;Pwd=;CharSet=utf8mb4;";

        private MySqlConnection GetConnection()
        {
            var conn = new MySqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        // ════════════════════════════════════════════════════════════
        // POSTAVY
        // ════════════════════════════════════════════════════════════
        public List<Postava> GetPostavy(string? filterElement = null,
                                        string? filterRole    = null,
                                        string? searchJmeno   = null)
        {
            var list = new List<Postava>();
            using var conn = GetConnection();

            // MySQL uses ? for params, LIKE with CONCAT
            var sql = @"
                SELECT p.id, p.jmeno, e.nazev AS element, p.role,
                       tz.nazev AS zbran_typ, r.nazev AS region, r.archon
                FROM   Postava p
                JOIN   Element    e  ON e.id  = p.element_id
                JOIN   Typ_Zbrane tz ON tz.id = p.zbran_typ_id
                JOIN   Region     r  ON r.id  = p.region_id
                WHERE  1=1";

            if (!string.IsNullOrWhiteSpace(filterElement)) sql += " AND e.nazev = @element";
            if (!string.IsNullOrWhiteSpace(filterRole))    sql += " AND UPPER(p.role) LIKE UPPER(CONCAT('%', @role, '%'))";
            if (!string.IsNullOrWhiteSpace(searchJmeno))   sql += " AND UPPER(p.jmeno) LIKE UPPER(CONCAT('%', @jmeno, '%'))";
            sql += " ORDER BY p.jmeno";

            using var cmd = new MySqlCommand(sql, conn);
            if (!string.IsNullOrWhiteSpace(filterElement)) cmd.Parameters.AddWithValue("@element", filterElement);
            if (!string.IsNullOrWhiteSpace(filterRole))    cmd.Parameters.AddWithValue("@role",    filterRole);
            if (!string.IsNullOrWhiteSpace(searchJmeno))   cmd.Parameters.AddWithValue("@jmeno",   searchJmeno);

            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
                list.Add(new Postava
                {
                    Id       = rdr.GetInt32(0),
                    Jmeno    = rdr.GetString(1),
                    Element  = rdr.GetString(2),
                    Role     = rdr.IsDBNull(3) ? "" : rdr.GetString(3),
                    ZbranTyp = rdr.GetString(4),
                    Region   = rdr.GetString(5),
                    Archon   = rdr.IsDBNull(6) ? null : rdr.GetString(6)
                });
            return list;
        }

        public Postava? GetPostavaDetail(int postavaId)
        {
            using var conn = GetConnection();
            const string sql = @"
                SELECT p.id, p.jmeno, e.nazev, p.role, tz.nazev, r.nazev, r.archon
                FROM   Postava p
                JOIN   Element    e  ON e.id  = p.element_id
                JOIN   Typ_Zbrane tz ON tz.id = p.zbran_typ_id
                JOIN   Region     r  ON r.id  = p.region_id
                WHERE  p.id = @id";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", postavaId);
            using var rdr = cmd.ExecuteReader();
            if (!rdr.Read()) return null;

            var postava = new Postava
            {
                Id       = rdr.GetInt32(0),
                Jmeno    = rdr.GetString(1),
                Element  = rdr.GetString(2),
                Role     = rdr.IsDBNull(3) ? "" : rdr.GetString(3),
                ZbranTyp = rdr.GetString(4),
                Region   = rdr.GetString(5),
                Archon   = rdr.IsDBNull(6) ? null : rdr.GetString(6)
            };
            rdr.Close();

            postava.Schopnosti = GetSchopnosti(postavaId, conn);
            postava.Vybaveni   = GetVybaveni(postavaId, conn);

            if (postava.Vybaveni?.ZbranId != null)
                postava.Zbran = GetZbranById(postava.Vybaveni.ZbranId.Value, conn);

            return postava;
        }

        public void UpsertPostava(Postava p)
        {
            using var conn = GetConnection();

            bool exists = p.Id > 0 && Convert.ToInt32(
                new MySqlCommand($"SELECT COUNT(*) FROM Postava WHERE id={p.Id}", conn)
                .ExecuteScalar()) > 0;

            if (exists)
            {
                const string sql = @"
                    UPDATE Postava SET
                        jmeno        = @jmeno,
                        element_id   = (SELECT id FROM Element    WHERE nazev = @element),
                        role         = @role,
                        zbran_typ_id = (SELECT id FROM Typ_Zbrane WHERE nazev = @zbranTyp),
                        region_id    = (SELECT id FROM Region     WHERE nazev = @region)
                    WHERE id = @id";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@jmeno",    p.Jmeno);
                cmd.Parameters.AddWithValue("@element",  p.Element);
                cmd.Parameters.AddWithValue("@role",     p.Role);
                cmd.Parameters.AddWithValue("@zbranTyp", p.ZbranTyp);
                cmd.Parameters.AddWithValue("@region",   p.Region);
                cmd.Parameters.AddWithValue("@id",       p.Id);
                cmd.ExecuteNonQuery();
            }
            else
            {
                const string sql = @"
                    INSERT INTO Postava (jmeno, element_id, role, zbran_typ_id, region_id)
                    VALUES (@jmeno,
                            (SELECT id FROM Element    WHERE nazev = @element),
                            @role,
                            (SELECT id FROM Typ_Zbrane WHERE nazev = @zbranTyp),
                            (SELECT id FROM Region     WHERE nazev = @region))";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@jmeno",    p.Jmeno);
                cmd.Parameters.AddWithValue("@element",  p.Element);
                cmd.Parameters.AddWithValue("@role",     p.Role);
                cmd.Parameters.AddWithValue("@zbranTyp", p.ZbranTyp);
                cmd.Parameters.AddWithValue("@region",   p.Region);
                cmd.ExecuteNonQuery();
            }
        }

        public void DeletePostava(int id)
        {
            using var conn = GetConnection();
            using var cmd  = new MySqlCommand("DELETE FROM Postava WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // ════════════════════════════════════════════════════════════
        // ZBRANĚ
        // ════════════════════════════════════════════════════════════
        public List<Zbran> GetZbrane(string? filterTyp = null,
                                     int?    filterVzacnost = null,
                                     string? search = null)
        {
            var list = new List<Zbran>();
            using var conn = GetConnection();

            var sql = @"
                SELECT z.id, z.nazev, tz.nazev AS typ, z.vzacnost, z.lvl_zbrane
                FROM   Zbran z JOIN Typ_Zbrane tz ON tz.id = z.typ_id
                WHERE  1=1";

            if (!string.IsNullOrWhiteSpace(filterTyp))  sql += " AND tz.nazev = @typ";
            if (filterVzacnost.HasValue)                 sql += " AND z.vzacnost = @vzacnost";
            if (!string.IsNullOrWhiteSpace(search))      sql += " AND UPPER(z.nazev) LIKE UPPER(CONCAT('%',@search,'%'))";
            sql += " ORDER BY z.vzacnost DESC, z.nazev";

            using var cmd = new MySqlCommand(sql, conn);
            if (!string.IsNullOrWhiteSpace(filterTyp)) cmd.Parameters.AddWithValue("@typ",      filterTyp);
            if (filterVzacnost.HasValue)                cmd.Parameters.AddWithValue("@vzacnost", filterVzacnost.Value);
            if (!string.IsNullOrWhiteSpace(search))     cmd.Parameters.AddWithValue("@search",   search);

            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
                list.Add(new Zbran
                {
                    Id        = rdr.GetInt32(0),
                    Nazev     = rdr.GetString(1),
                    Typ       = rdr.GetString(2),
                    Vzacnost  = rdr.IsDBNull(3) ? 3 : rdr.GetInt32(3),
                    LvlZbrane = rdr.IsDBNull(4) ? 1 : rdr.GetInt32(4)
                });
            return list;
        }

        public Zbran? GetZbranById(int id, MySqlConnection? conn = null)
        {
            bool ownConn = conn == null;
            conn ??= GetConnection();
            try
            {
                const string sql = @"
                    SELECT z.id, z.nazev, tz.nazev, z.vzacnost, z.lvl_zbrane
                    FROM Zbran z JOIN Typ_Zbrane tz ON tz.id = z.typ_id
                    WHERE z.id = @id";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                using var rdr = cmd.ExecuteReader();
                if (!rdr.Read()) return null;
                return new Zbran
                {
                    Id        = rdr.GetInt32(0),
                    Nazev     = rdr.GetString(1),
                    Typ       = rdr.GetString(2),
                    Vzacnost  = rdr.IsDBNull(3) ? 3 : rdr.GetInt32(3),
                    LvlZbrane = rdr.IsDBNull(4) ? 1 : rdr.GetInt32(4)
                };
            }
            finally { if (ownConn) conn.Dispose(); }
        }

        public void UpsertZbran(Zbran z)
        {
            using var conn = GetConnection();
            bool exists = z.Id > 0 && Convert.ToInt32(
                new MySqlCommand($"SELECT COUNT(*) FROM Zbran WHERE id={z.Id}", conn)
                .ExecuteScalar()) > 0;

            if (exists)
            {
                const string sql = @"
                    UPDATE Zbran SET
                        nazev      = @nazev,
                        typ_id     = (SELECT id FROM Typ_Zbrane WHERE nazev = @typ),
                        vzacnost   = @vzacnost,
                        lvl_zbrane = @lvl
                    WHERE id = @id";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nazev",    z.Nazev);
                cmd.Parameters.AddWithValue("@typ",      z.Typ);
                cmd.Parameters.AddWithValue("@vzacnost", z.Vzacnost);
                cmd.Parameters.AddWithValue("@lvl",      z.LvlZbrane);
                cmd.Parameters.AddWithValue("@id",       z.Id);
                cmd.ExecuteNonQuery();
            }
            else
            {
                const string sql = @"
                    INSERT INTO Zbran (nazev, typ_id, vzacnost, lvl_zbrane)
                    VALUES (@nazev,
                            (SELECT id FROM Typ_Zbrane WHERE nazev = @typ),
                            @vzacnost, @lvl)";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nazev",    z.Nazev);
                cmd.Parameters.AddWithValue("@typ",      z.Typ);
                cmd.Parameters.AddWithValue("@vzacnost", z.Vzacnost);
                cmd.Parameters.AddWithValue("@lvl",      z.LvlZbrane);
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteZbran(int id)
        {
            using var conn = GetConnection();
            // Unlink from equipment first to avoid FK violation
            using var unlinkCmd = new MySqlCommand(
                "UPDATE Vybaveni_Postavy SET zbran_id = NULL WHERE zbran_id = @id", conn);
            unlinkCmd.Parameters.AddWithValue("@id", id);
            unlinkCmd.ExecuteNonQuery();

            using var cmd = new MySqlCommand("DELETE FROM Zbran WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // ════════════════════════════════════════════════════════════
        // ARTEFAKTOVÉ SETY
        // ════════════════════════════════════════════════════════════
        public List<ArtefaktovySet> GetArtefaktoveSety()
        {
            var list = new List<ArtefaktovySet>();
            using var conn = GetConnection();
            using var cmd  = new MySqlCommand(
                "SELECT id, nazev, bonus_2ks, bonus_4ks FROM Artefaktovy_Set ORDER BY nazev", conn);
            using var rdr  = cmd.ExecuteReader();
            while (rdr.Read())
                list.Add(new ArtefaktovySet
                {
                    Id       = rdr.GetInt32(0),
                    Nazev    = rdr.GetString(1),
                    Bonus2ks = rdr.IsDBNull(2) ? null : rdr.GetString(2),
                    Bonus4ks = rdr.IsDBNull(3) ? null : rdr.GetString(3)
                });
            return list;
        }

        // ════════════════════════════════════════════════════════════
        // ARTEFAKTY
        // ════════════════════════════════════════════════════════════
        public List<Artefakt> GetArtefakty(int? setId = null)
        {
            var list = new List<Artefakt>();
            using var conn = GetConnection();
            var sql = @"
                SELECT a.id, a.nazev, ts.nazev AS slot, a.lvl_artefaktu,
                       a.set_id, s.nazev AS set_nazev
                FROM   Artefakt a
                JOIN   Typ_Slotu ts ON ts.id = a.typ_slotu_id
                LEFT JOIN Artefaktovy_Set s ON s.id = a.set_id
                WHERE 1=1";
            if (setId.HasValue) sql += " AND a.set_id = @setId";
            sql += " ORDER BY s.nazev, ts.nazev";

            using var cmd = new MySqlCommand(sql, conn);
            if (setId.HasValue) cmd.Parameters.AddWithValue("@setId", setId.Value);
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
                list.Add(new Artefakt
                {
                    Id           = rdr.GetInt32(0),
                    Nazev        = rdr.GetString(1),
                    TypSlotu     = rdr.GetString(2),
                    LvlArtefaktu = rdr.IsDBNull(3) ? 0 : rdr.GetInt32(3),
                    SetId        = rdr.IsDBNull(4) ? null : rdr.GetInt32(4),
                    SetNazev     = rdr.IsDBNull(5) ? null : rdr.GetString(5)
                });
            return list;
        }

        // ════════════════════════════════════════════════════════════
        // SCHOPNOSTI (private helper)
        // ════════════════════════════════════════════════════════════
        private List<Schopnost> GetSchopnosti(int postavaId, MySqlConnection conn)
        {
            var list = new List<Schopnost>();
            const string sql = @"
                SELECT s.id, s.postava_id, s.nazev, ts.nazev AS typ, s.popis
                FROM   Schopnost s
                JOIN   Typ_Schopnosti ts ON ts.id = s.typ_schopnosti_id
                WHERE  s.postava_id = @id
                ORDER  BY ts.id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", postavaId);
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
                list.Add(new Schopnost
                {
                    Id        = rdr.GetInt32(0),
                    PostavaId = rdr.GetInt32(1),
                    Nazev     = rdr.GetString(2),
                    Typ       = rdr.GetString(3),
                    Popis     = rdr.IsDBNull(4) ? null : rdr.GetString(4)
                });
            return list;
        }

        // ════════════════════════════════════════════════════════════
        // VYBAVENÍ (private helper)
        // ════════════════════════════════════════════════════════════
        private VybaveniPostavy? GetVybaveni(int postavaId, MySqlConnection conn)
        {
            const string sql = @"
                SELECT postava_id, zbran_id, artefakt_1_id, artefakt_2_id,
                       artefakt_3_id, artefakt_4_id, artefakt_5_id
                FROM   Vybaveni_Postavy
                WHERE  postava_id = @id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", postavaId);
            using var rdr = cmd.ExecuteReader();
            if (!rdr.Read()) return null;
            return new VybaveniPostavy
            {
                PostavaId   = rdr.GetInt32(0),
                ZbranId     = rdr.IsDBNull(1) ? null : rdr.GetInt32(1),
                Artefakt1Id = rdr.IsDBNull(2) ? null : rdr.GetInt32(2),
                Artefakt2Id = rdr.IsDBNull(3) ? null : rdr.GetInt32(3),
                Artefakt3Id = rdr.IsDBNull(4) ? null : rdr.GetInt32(4),
                Artefakt4Id = rdr.IsDBNull(5) ? null : rdr.GetInt32(5),
                Artefakt5Id = rdr.IsDBNull(6) ? null : rdr.GetInt32(6),
            };
        }

        public void SaveVybaveni(VybaveniPostavy v)
        {
            using var conn = GetConnection();
            bool exists = Convert.ToInt32(
                new MySqlCommand(
                    $"SELECT COUNT(*) FROM Vybaveni_Postavy WHERE postava_id={v.PostavaId}",
                    conn).ExecuteScalar()) > 0;

            // MySQL uses INSERT ... ON DUPLICATE KEY UPDATE pattern,
            // but explicit check is clearer for students:
            string sql = exists
                ? @"UPDATE Vybaveni_Postavy SET
                        zbran_id      = @zbran,
                        artefakt_1_id = @a1,
                        artefakt_2_id = @a2,
                        artefakt_3_id = @a3,
                        artefakt_4_id = @a4,
                        artefakt_5_id = @a5
                    WHERE postava_id = @pid"
                : @"INSERT INTO Vybaveni_Postavy
                        (postava_id, zbran_id, artefakt_1_id, artefakt_2_id,
                         artefakt_3_id, artefakt_4_id, artefakt_5_id)
                    VALUES (@pid, @zbran, @a1, @a2, @a3, @a4, @a5)";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@pid",   v.PostavaId);
            cmd.Parameters.AddWithValue("@zbran", (object?)v.ZbranId     ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@a1",    (object?)v.Artefakt1Id ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@a2",    (object?)v.Artefakt2Id ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@a3",    (object?)v.Artefakt3Id ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@a4",    (object?)v.Artefakt4Id ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@a5",    (object?)v.Artefakt5Id ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        // ════════════════════════════════════════════════════════════
        // LOOKUP DATA
        // ════════════════════════════════════════════════════════════
        public List<string> GetElementy()
        {
            var list = new List<string>();
            using var conn = GetConnection();
            using var cmd  = new MySqlCommand("SELECT nazev FROM Element ORDER BY nazev", conn);
            using var rdr  = cmd.ExecuteReader();
            while (rdr.Read()) list.Add(rdr.GetString(0));
            return list;
        }

        public List<string> GetTypyZbrani()
        {
            var list = new List<string>();
            using var conn = GetConnection();
            using var cmd  = new MySqlCommand("SELECT nazev FROM Typ_Zbrane ORDER BY nazev", conn);
            using var rdr  = cmd.ExecuteReader();
            while (rdr.Read()) list.Add(rdr.GetString(0));
            return list;
        }

        public List<string> GetRegiony()
        {
            var list = new List<string>();
            using var conn = GetConnection();
            using var cmd  = new MySqlCommand("SELECT nazev FROM Region ORDER BY nazev", conn);
            using var rdr  = cmd.ExecuteReader();
            while (rdr.Read()) list.Add(rdr.GetString(0));
            return list;
        }

        public bool TestConnection()
        {
            try { using var conn = GetConnection(); return true; }
            catch { return false; }
        }
    }
}
