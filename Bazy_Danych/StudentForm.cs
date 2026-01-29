using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SQLite;
using System.Data;
using System.IO;

namespace Bazy_Danych
{
    public class StudentForm : Form
    {
        private const string ConnectionString = "Data Source=university.db;Version=3;";
        private int _studentId;
        private string _studentName;

        private DataGridView gridGrupy, gridZespoly, gridTematy, gridDokumenty;
        private ListBox listCzlonkowieZespolu;
        private TextBox txtStareHaslo, txtNoweHaslo;
        private Label lblImie, lblIndeks;

        private Label lblTwojZespolInfo, lblRolaInfo, lblZadaniaInfo, lblMojaGrupaInfo;
        private RichTextBox txtWymaganiaProjektu;

        private Button btnDolaczGrupa, btnDolaczZespol, btnUtworzZespol;
        private Button btnWybierzTemat, btnWlasnyTemat;
        private Button btnWyslijPlik, btnPobierzPlik;

        private int? _mojeGroupId = null;
        private int? _mojeTeamId = null;
        private string _mojeTeamName = "";
        private string _mojStatusZespolu = "";
        private bool _jestemLiderem = false;

        private System.Windows.Forms.Timer refreshTimer;

        public StudentForm(int id, string name)
        {
            _studentId = id;
            _studentName = name;
            this.Text = $"Panel Studenta: {_studentName} (Indeks: {_studentId})";
            this.Size = new Size(1100, 800);
            this.StartPosition = FormStartPosition.CenterScreen;

            refreshTimer = new System.Windows.Forms.Timer();
            refreshTimer.Interval = 5000;
            refreshTimer.Tick += (s, e) => LadowanieDanych();
            refreshTimer.Start();

            TabControl tabs = new TabControl { Dock = DockStyle.Fill };

            TabPage tabGrupy = new TabPage("Wybór Grupy");

            lblMojaGrupaInfo = new Label { Location = new Point(10, 10), AutoSize = true, Font = new Font(this.Font, FontStyle.Bold) };

            gridGrupy = UtworzGrid();
            gridGrupy.Location = new Point(10, 40);
            gridGrupy.Size = new Size(1050, 400);

            btnDolaczGrupa = new Button { Text = "DOŁĄCZ DO GRUPY", Location = new Point(850, 460), Size = new Size(200, 40), BackColor = Color.LightGreen };
            btnDolaczGrupa.Click += BtnDolaczGrupa_Click;

            tabGrupy.Controls.Add(lblMojaGrupaInfo);
            tabGrupy.Controls.Add(gridGrupy);
            tabGrupy.Controls.Add(btnDolaczGrupa);
            tabs.Controls.Add(tabGrupy);

            TabPage tabZespoly = new TabPage("Mój Zespół");

            gridZespoly = UtworzGrid();
            gridZespoly.Location = new Point(10, 40);
            gridZespoly.Size = new Size(600, 350);
            gridZespoly.SelectionChanged += GridZespoly_SelectionChanged;

            Label lblCzlonkowie = new Label { Text = "Członkowie zaznaczonego zespołu:", Location = new Point(630, 20), AutoSize = true };
            listCzlonkowieZespolu = new ListBox { Location = new Point(630, 40), Size = new Size(400, 350) };

            btnUtworzZespol = new Button { Text = "UTWÓRZ ZESPÓŁ", Location = new Point(10, 410), Size = new Size(150, 40) };
            btnUtworzZespol.Click += BtnUtworzZespol_Click;

            btnDolaczZespol = new Button { Text = "DOŁĄCZ DO ZESPOŁU", Location = new Point(170, 410), Size = new Size(180, 40), BackColor = Color.LightGreen };
            btnDolaczZespol.Click += BtnDolaczZespol_Click;

            lblTwojZespolInfo = new Label { Text = "Nie należysz do żadnego zespołu.", Location = new Point(10, 470), AutoSize = true, Font = new Font(this.Font, FontStyle.Bold) };
            lblRolaInfo = new Label { Text = "", Location = new Point(10, 500), AutoSize = true, ForeColor = Color.Blue };

            tabZespoly.Controls.AddRange(new Control[] {
                new Label { Text = "Zespoły w Twojej grupie:", Location = new Point(10, 10), AutoSize = true },
                gridZespoly, lblCzlonkowie, listCzlonkowieZespolu,
                btnUtworzZespol, btnDolaczZespol, lblTwojZespolInfo, lblRolaInfo
            });
            tabs.Controls.Add(tabZespoly);

            TabPage tabProjekt = new TabPage("Temat i Zadania");

            gridTematy = UtworzGrid();
            gridTematy.Location = new Point(10, 40);
            gridTematy.Size = new Size(1050, 250);

            btnWybierzTemat = new Button { Text = "WYBIERZ TEMAT (Tylko Lider)", Location = new Point(800, 300), Size = new Size(240, 40), BackColor = Color.LightSkyBlue };
            btnWybierzTemat.Click += BtnWybierzTemat_Click;

            btnWlasnyTemat = new Button { Text = "ZAPROPONUJ WŁASNY TEMAT", Location = new Point(10, 300), Size = new Size(240, 40), BackColor = Color.LightYellow };
            btnWlasnyTemat.Click += BtnWlasnyTemat_Click;

            lblZadaniaInfo = new Label { Text = "Zadania i Wymagania dla Twojego Projektu:", Location = new Point(10, 360), AutoSize = true, Font = new Font(this.Font, FontStyle.Bold) };
            txtWymaganiaProjektu = new RichTextBox { Location = new Point(10, 390), Size = new Size(1050, 150), ReadOnly = true, BackColor = Color.WhiteSmoke };

            tabProjekt.Controls.Add(new Label { Text = "Dostępne Tematy (Wolne):", Location = new Point(10, 10), AutoSize = true });
            tabProjekt.Controls.Add(gridTematy);
            tabProjekt.Controls.Add(btnWybierzTemat);
            tabProjekt.Controls.Add(btnWlasnyTemat);
            tabProjekt.Controls.Add(lblZadaniaInfo);
            tabProjekt.Controls.Add(txtWymaganiaProjektu);
            tabs.Controls.Add(tabProjekt);

            TabPage tabDokumenty = new TabPage("Dokumenty i Oceny");

            gridDokumenty = UtworzGrid();
            gridDokumenty.Location = new Point(10, 40);
            gridDokumenty.Size = new Size(1050, 400);

            btnWyslijPlik = new Button { Text = "WYŚLIJ PLIK / SPRAWOZDANIE", Location = new Point(800, 460), Size = new Size(240, 50), BackColor = Color.Gold };
            btnWyslijPlik.Click += BtnWyslijPlik_Click;

            btnPobierzPlik = new Button { Text = "Pobierz Wybrany", Location = new Point(10, 460), Size = new Size(150, 40) };
            btnPobierzPlik.Click += BtnPobierzPlik_Click;

            tabDokumenty.Controls.Add(new Label { Text = "Twoje wysłane pliki i oceny:", Location = new Point(10, 10), AutoSize = true });
            tabDokumenty.Controls.Add(gridDokumenty);
            tabDokumenty.Controls.Add(btnWyslijPlik);
            tabDokumenty.Controls.Add(btnPobierzPlik);
            tabs.Controls.Add(tabDokumenty);

            TabPage tabProfil = new TabPage("Mój Profil");

            GroupBox grpDane = new GroupBox { Text = "Twoje Dane", Location = new Point(50, 50), Size = new Size(400, 200) };
            lblImie = new Label { Text = _studentName, Location = new Point(30, 50), AutoSize = true, Font = new Font(this.Font.FontFamily, 12.0f, FontStyle.Bold) };
            lblIndeks = new Label { Text = "Indeks: " + _studentId, Location = new Point(30, 100), AutoSize = true };
            grpDane.Controls.Add(lblImie);
            grpDane.Controls.Add(lblIndeks);

            GroupBox grpHaslo = new GroupBox { Text = "Zmiana Hasła", Location = new Point(500, 50), Size = new Size(400, 250) };
            grpHaslo.Controls.Add(new Label { Text = "Stare hasło:", Location = new Point(30, 50) });
            txtStareHaslo = new TextBox { Location = new Point(30, 70), Size = new Size(300, 25), PasswordChar = '*' };
            grpHaslo.Controls.Add(txtStareHaslo);

            grpHaslo.Controls.Add(new Label { Text = "Nowe hasło:", Location = new Point(30, 120) });
            txtNoweHaslo = new TextBox { Location = new Point(30, 140), Size = new Size(300, 25), PasswordChar = '*' };
            grpHaslo.Controls.Add(txtNoweHaslo);

            Button btnZmienHaslo = new Button { Text = "Zmień Hasło", Location = new Point(30, 190), Size = new Size(300, 40), BackColor = Color.LightSalmon };
            btnZmienHaslo.Click += BtnZmienHaslo_Click;
            grpHaslo.Controls.Add(btnZmienHaslo);

            Button btnWyloguj = new Button { Text = "WYLOGUJ SIĘ", Location = new Point(50, 400), Size = new Size(150, 50), BackColor = Color.Gray, ForeColor = Color.White };
            btnWyloguj.Click += (s, e) => this.Close();

            tabProfil.Controls.Add(grpDane);
            tabProfil.Controls.Add(grpHaslo);
            tabProfil.Controls.Add(btnWyloguj);
            tabs.Controls.Add(tabProfil);

            this.Controls.Add(tabs);
            LadowanieDanych();
        }

        private DataGridView UtworzGrid()
        {
            return new DataGridView
            {
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false
            };
        }

        private void LadowanieDanych()
        {
            _mojeGroupId = null;
            _mojeTeamId = null;
            _mojeTeamName = "";
            _mojStatusZespolu = "";
            _jestemLiderem = false;
            string mojKodGrupy = "";

            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();

                string sqlGrupy = @"
                    SELECT g.Id, g.GroupCode, g.Schedule, g.Room, 
                           l.FirstName || ' ' || l.LastName AS 'Prowadzący'
                    FROM StudentGroup g
                    LEFT JOIN Lecturer l ON g.LecturerId = l.Id";
                ZaladujDane(conn, sqlGrupy, gridGrupy);
                if (gridGrupy.Columns.Contains("Id")) gridGrupy.Columns["Id"].Visible = false;

                using (var cmd = new SQLiteCommand(@"
                    SELECT s.GroupId, s.TeamId, g.GroupCode, t.Status, t.LeaderId, t.TeamName 
                    FROM Student s 
                    LEFT JOIN StudentGroup g ON s.GroupId = g.Id
                    LEFT JOIN Team t ON s.TeamId = t.Id
                    WHERE s.Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", _studentId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            if (reader["GroupId"] != DBNull.Value)
                            {
                                _mojeGroupId = Convert.ToInt32(reader["GroupId"]);
                                mojKodGrupy = reader["GroupCode"].ToString();
                            }
                            if (reader["TeamId"] != DBNull.Value)
                            {
                                _mojeTeamId = Convert.ToInt32(reader["TeamId"]);
                                _mojeTeamName = reader["TeamName"].ToString();
                                _mojStatusZespolu = reader["Status"].ToString();

                                if (reader["LeaderId"] != DBNull.Value && Convert.ToInt32(reader["LeaderId"]) == _studentId)
                                {
                                    _jestemLiderem = true;
                                }
                            }
                        }
                    }
                }

                if (_mojeGroupId != null)
                {
                    lblMojaGrupaInfo.Text = $"TWOJA GRUPA: {mojKodGrupy}";
                    lblMojaGrupaInfo.ForeColor = Color.Green;
                    btnDolaczGrupa.Enabled = false;
                    btnDolaczGrupa.Text = "JESTEŚ W GRUPIE";
                    btnDolaczGrupa.BackColor = Color.Gray;
                }
                else
                {
                    lblMojaGrupaInfo.Text = "Nie należysz do żadnej grupy.";
                    lblMojaGrupaInfo.ForeColor = Color.Red;
                    btnDolaczGrupa.Enabled = true;
                    btnDolaczGrupa.Text = "DOŁĄCZ DO GRUPY";
                    btnDolaczGrupa.BackColor = Color.LightGreen;
                }

                if (_mojeGroupId != null)
                {
                    string sqlZespoly = "SELECT Id, TeamName, Status FROM Team WHERE GroupId=" + _mojeGroupId;
                    ZaladujDane(conn, sqlZespoly, gridZespoly);
                    if (gridZespoly.Columns.Contains("Id")) gridZespoly.Columns["Id"].Visible = false;
                }
                else
                {
                    gridZespoly.DataSource = null;
                }

                if (_mojeTeamId != null)
                {
                    lblTwojZespolInfo.Text = $"Twój zespół: {_mojeTeamName} | Status: {_mojStatusZespolu}";
                    lblTwojZespolInfo.ForeColor = (_mojStatusZespolu == "Zatwierdzony") ? Color.Green : Color.Orange;

                    lblRolaInfo.Text = _jestemLiderem ? "TWOJA ROLA: 👑 LIDER" : "TWOJA ROLA: 👤 CZŁONEK";

                    btnDolaczZespol.Enabled = false;
                    btnDolaczZespol.BackColor = Color.Gray;
                    btnUtworzZespol.Enabled = false;

                    bool canChooseTopic = _jestemLiderem && (_mojStatusZespolu != "Zatwierdzony");
                    btnWybierzTemat.Enabled = canChooseTopic;
                    btnWlasnyTemat.Enabled = canChooseTopic;

                    if (!canChooseTopic)
                    {
                        btnWybierzTemat.BackColor = Color.LightGray;
                        btnWlasnyTemat.BackColor = Color.LightGray;
                    }
                    else
                    {
                        btnWybierzTemat.BackColor = Color.LightSkyBlue;
                        btnWlasnyTemat.BackColor = Color.LightYellow;
                    }

                    string sqlProjekt = "SELECT Title, Requirements FROM Topic WHERE TeamId=@tid";
                    using (var cmd = new SQLiteCommand(sqlProjekt, conn))
                    {
                        cmd.Parameters.AddWithValue("@tid", _mojeTeamId);
                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                string tytul = r["Title"].ToString();
                                string wymagania = r["Requirements"].ToString();
                                txtWymaganiaProjektu.Text = $"TEMAT: {tytul}\n\nWYMAGANIA / ZADANIA:\n{wymagania}";
                            }
                            else
                            {
                                txtWymaganiaProjektu.Text = "Twój zespół nie ma jeszcze wybranego tematu.";
                            }
                        }
                    }
                }
                else
                {
                    lblTwojZespolInfo.Text = "Nie należysz do żadnego zespołu.";
                    lblTwojZespolInfo.ForeColor = Color.Red;
                    lblRolaInfo.Text = "";
                    txtWymaganiaProjektu.Text = "Brak projektu.";

                    btnDolaczZespol.Enabled = true;
                    btnDolaczZespol.BackColor = Color.LightGreen;
                    btnUtworzZespol.Enabled = true;

                    btnWybierzTemat.Enabled = false;
                    btnWlasnyTemat.Enabled = false;
                    btnWybierzTemat.BackColor = Color.LightGray;
                    btnWlasnyTemat.BackColor = Color.LightGray;
                }

                if (_mojeGroupId != null)
                {
                    string sqlTematy = @"
                        SELECT t.Id, t.Title, t.Description 
                        FROM Topic t 
                        JOIN StudentGroup g ON t.LecturerId = g.LecturerId 
                        WHERE g.Id = @gid AND t.Status = 'Wolny'";
                    ZaladujDane(conn, sqlTematy, gridTematy, cmd => cmd.Parameters.AddWithValue("@gid", _mojeGroupId));
                    if (gridTematy.Columns.Contains("Id")) gridTematy.Columns["Id"].Visible = false;
                }

                string sqlDok = "SELECT Id, FileName, UploadDate, Grade, Comment FROM Documents WHERE OwnerId=@oid ORDER BY UploadDate DESC";
                ZaladujDane(conn, sqlDok, gridDokumenty, cmd => cmd.Parameters.AddWithValue("@oid", _studentId));
                if (gridDokumenty.Columns.Contains("Id")) gridDokumenty.Columns["Id"].Visible = false;
            }
        }

        private void ZaladujDane(SQLiteConnection conn, string sql, DataGridView grid, Action<SQLiteCommand> paramAction = null)
        {
            int? selectedId = null;
            if (grid.SelectedRows.Count > 0 && grid.Columns.Contains("Id"))
            {
                var val = grid.SelectedRows[0].Cells["Id"].Value;
                if (val != null && val != DBNull.Value) selectedId = Convert.ToInt32(val);
            }
            int scrollIndex = grid.FirstDisplayedScrollingRowIndex;

            using (var cmd = new SQLiteCommand(sql, conn))
            {
                paramAction?.Invoke(cmd);
                using (var da = new SQLiteDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    grid.DataSource = dt;
                }
            }

            if (scrollIndex >= 0 && scrollIndex < grid.RowCount)
                grid.FirstDisplayedScrollingRowIndex = scrollIndex;

            if (selectedId != null)
            {
                grid.ClearSelection();
                foreach (DataGridViewRow row in grid.Rows)
                {
                    if (row.Cells["Id"].Value != DBNull.Value && Convert.ToInt32(row.Cells["Id"].Value) == selectedId)
                    {
                        row.Selected = true;
                        break;
                    }
                }
            }
            else
            {
                grid.ClearSelection();
            }
        }

        private void WykonajSQL(string sql, Action<SQLiteCommand> paramMapper)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    paramMapper(cmd);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void BtnDolaczGrupa_Click(object sender, EventArgs e)
        {
            if (_mojeGroupId != null) { MessageBox.Show("Już masz grupę."); return; }
            if (gridGrupy.SelectedRows.Count == 0) return;
            string gid = gridGrupy.SelectedRows[0].Cells["Id"].Value.ToString();

            WykonajSQL("UPDATE Student SET GroupId=@gid WHERE Id=@sid", cmd => {
                cmd.Parameters.AddWithValue("@gid", gid);
                cmd.Parameters.AddWithValue("@sid", _studentId);
            });
            MessageBox.Show("Zapisano do grupy!");
            LadowanieDanych();
        }

        private void GridZespoly_SelectionChanged(object sender, EventArgs e)
        {
            listCzlonkowieZespolu.Items.Clear();
            if (gridZespoly.SelectedRows.Count == 0) return;

            string teamId = gridZespoly.SelectedRows[0].Cells["Id"].Value.ToString();

            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                string sql = "SELECT FirstName, LastName FROM Student WHERE TeamId = @tid";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@tid", teamId);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            listCzlonkowieZespolu.Items.Add($"{r["FirstName"]} {r["LastName"]}");
                        }
                    }
                }
            }
        }

        private void BtnUtworzZespol_Click(object sender, EventArgs e)
        {
            if (_mojeTeamId != null) return;

            Form input = new Form { Width = 300, Height = 150, Text = "Nazwa Zespołu", StartPosition = FormStartPosition.CenterParent };
            TextBox tb = new TextBox { Left = 10, Top = 10, Width = 260 };
            Button b = new Button { Text = "OK", Left = 100, Top = 50, DialogResult = DialogResult.OK };
            input.Controls.Add(tb); input.Controls.Add(b);

            if (input.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(tb.Text))
            {
                if (_mojeGroupId == null) { MessageBox.Show("Najpierw dołącz do grupy!"); return; }

                using (var conn = new SQLiteConnection(ConnectionString))
                {
                    conn.Open();

                    string sql = "INSERT INTO Team (TeamName, CreationDate, Status, GroupId, LeaderId) VALUES (@n, @d, 'Oczekujący', @g, @l)";
                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@n", tb.Text);
                        cmd.Parameters.AddWithValue("@d", DateTime.Now);
                        cmd.Parameters.AddWithValue("@g", _mojeGroupId);
                        cmd.Parameters.AddWithValue("@l", _studentId);
                        cmd.ExecuteNonQuery();
                    }
                    long lastId = conn.LastInsertRowId;
                    new SQLiteCommand($"UPDATE Student SET TeamId={lastId} WHERE Id={_studentId}", conn).ExecuteNonQuery();
                }
                MessageBox.Show("Utworzono zespół! Jesteś Liderem.");
                LadowanieDanych();
            }
        }

        private void BtnDolaczZespol_Click(object sender, EventArgs e)
        {
            if (_mojeTeamId != null) return;
            if (gridZespoly.SelectedRows.Count == 0) return;

            string statusZespolu = gridZespoly.SelectedRows[0].Cells["Status"].Value.ToString();
            if (statusZespolu == "Zatwierdzony")
            {
                MessageBox.Show("Ten zespół został już zatwierdzony. Nie można dołączyć.");
                return;
            }

            string tid = gridZespoly.SelectedRows[0].Cells["Id"].Value.ToString();

            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();

                int maxSize = 0;
                int minSize = 0;
                using (var cmd = new SQLiteCommand("SELECT MaxSize, MinSize FROM StudentGroup WHERE Id=@gid", conn))
                {
                    cmd.Parameters.AddWithValue("@gid", _mojeGroupId);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            maxSize = Convert.ToInt32(r["MaxSize"]);
                            minSize = Convert.ToInt32(r["MinSize"]);
                        }
                    }
                }

                int currentMembers = 0;
                using (var cmd = new SQLiteCommand("SELECT COUNT(*) FROM Student WHERE TeamId=@tid", conn))
                {
                    cmd.Parameters.AddWithValue("@tid", tid);
                    currentMembers = Convert.ToInt32(cmd.ExecuteScalar());
                }

                if (currentMembers >= maxSize)
                {
                    MessageBox.Show($"Nie możesz dołączyć. Zespół jest pełny (Max: {maxSize} osób).");
                    return;
                }

                if ((currentMembers + 1) < minSize)
                {
                    MessageBox.Show($"Dołączasz do zespołu. Pamiętaj, że minimalna liczba osób w zespole to {minSize}.");
                }

                var updateCmd = new SQLiteCommand($"UPDATE Student SET TeamId={tid} WHERE Id={_studentId}", conn);
                updateCmd.ExecuteNonQuery();
            }

            MessageBox.Show("Dołączono do zespołu!");
            LadowanieDanych();
        }

        private void BtnWybierzTemat_Click(object sender, EventArgs e)
        {
            if (gridTematy.SelectedRows.Count == 0) return;
            string topicId = gridTematy.SelectedRows[0].Cells["Id"].Value.ToString();

            WykonajSQL("UPDATE Topic SET TeamId=NULL, Status='Wolny' WHERE TeamId=@tid", cmd => cmd.Parameters.AddWithValue("@tid", _mojeTeamId));

            WykonajSQL("UPDATE Topic SET TeamId=@tid, Status='Zajęty' WHERE Id=@topId", cmd => {
                cmd.Parameters.AddWithValue("@tid", _mojeTeamId);
                cmd.Parameters.AddWithValue("@topId", topicId);
            });

            MessageBox.Show("Temat wybrany i zarezerwowany.");
            LadowanieDanych();
        }

        private void BtnWlasnyTemat_Click(object sender, EventArgs e)
        {
            Form input = new Form { Width = 400, Height = 200, Text = "Zaproponuj Temat", StartPosition = FormStartPosition.CenterParent };
            Label l1 = new Label { Text = "Tytuł:", Left = 10, Top = 10 };
            TextBox tbTytul = new TextBox { Left = 10, Top = 30, Width = 360 };
            Label l2 = new Label { Text = "Opis:", Left = 10, Top = 60 };
            TextBox tbOpis = new TextBox { Left = 10, Top = 80, Width = 360 };
            Button b = new Button { Text = "ZAPROPONUJ", Left = 130, Top = 120, DialogResult = DialogResult.OK, Width = 120 };
            input.Controls.AddRange(new Control[] { l1, tbTytul, l2, tbOpis, b });

            if (input.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(tbTytul.Text))
            {
                int lecturerId = 0;
                using (var conn = new SQLiteConnection(ConnectionString))
                {
                    conn.Open();
                    lecturerId = Convert.ToInt32(new SQLiteCommand($"SELECT LecturerId FROM StudentGroup WHERE Id={_mojeGroupId}", conn).ExecuteScalar());
                }

                WykonajSQL("UPDATE Topic SET TeamId=NULL, Status='Wolny' WHERE TeamId=@tid", cmd => cmd.Parameters.AddWithValue("@tid", _mojeTeamId));

                WykonajSQL("INSERT INTO Topic (Title, Description, Status, TeamId, LecturerId) VALUES (@t, @d, 'Oczekujący', @tid, @lid)", cmd => {
                    cmd.Parameters.AddWithValue("@t", "[WŁASNY] " + tbTytul.Text);
                    cmd.Parameters.AddWithValue("@d", tbOpis.Text);
                    cmd.Parameters.AddWithValue("@tid", _mojeTeamId);
                    cmd.Parameters.AddWithValue("@lid", lecturerId);
                });

                MessageBox.Show("Własny temat zaproponowany i przypisany do zespołu.");
                LadowanieDanych();
            }
        }

        private void BtnWyslijPlik_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    if (MessageBox.Show($"Wysłać plik: {Path.GetFileName(ofd.FileName)}?", "Potwierdź", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        byte[] fileBytes = File.ReadAllBytes(ofd.FileName);

                        int targetLecturerId = 0;
                        using (var conn = new SQLiteConnection(ConnectionString))
                        {
                            conn.Open();
                            var res = new SQLiteCommand($"SELECT LecturerId FROM StudentGroup WHERE Id={_mojeGroupId}", conn).ExecuteScalar();
                            if (res != DBNull.Value) targetLecturerId = Convert.ToInt32(res);
                        }

                        WykonajSQL("INSERT INTO Documents (FileName, FileContent, UploadDate, OwnerId, TargetId) VALUES (@fn, @fc, @date, @oid, @tid)", cmd => {
                            cmd.Parameters.AddWithValue("@fn", Path.GetFileName(ofd.FileName));
                            cmd.Parameters.AddWithValue("@fc", fileBytes);
                            cmd.Parameters.AddWithValue("@date", DateTime.Now);
                            cmd.Parameters.AddWithValue("@oid", _studentId);
                            cmd.Parameters.AddWithValue("@tid", targetLecturerId);
                        });
                        MessageBox.Show("Wysłano!");
                        LadowanieDanych();
                    }
                }
            }
        }

        private void BtnPobierzPlik_Click(object sender, EventArgs e)
        {
            if (gridDokumenty.SelectedRows.Count == 0) return;
            string id = gridDokumenty.SelectedRows[0].Cells["Id"].Value.ToString();
            string fileName = gridDokumenty.SelectedRows[0].Cells["FileName"].Value.ToString();

            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("SELECT FileContent FROM Documents WHERE Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    byte[] bytes = (byte[])cmd.ExecuteScalar();
                    if (bytes != null)
                    {
                        SaveFileDialog sfd = new SaveFileDialog { FileName = fileName };
                        if (sfd.ShowDialog() == DialogResult.OK)
                            File.WriteAllBytes(sfd.FileName, bytes);
                    }
                }
            }
        }

        private void BtnZmienHaslo_Click(object sender, EventArgs e)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("SELECT Password FROM Student WHERE Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", _studentId);
                    if (cmd.ExecuteScalar()?.ToString() != txtStareHaslo.Text)
                    {
                        MessageBox.Show("Złe stare hasło."); return;
                    }
                }
            }
            WykonajSQL("UPDATE Student SET Password=@pass WHERE Id=@id", cmd => {
                cmd.Parameters.AddWithValue("@pass", txtNoweHaslo.Text);
                cmd.Parameters.AddWithValue("@id", _studentId);
            });
            MessageBox.Show("Hasło zmienione.");
            txtStareHaslo.Clear(); txtNoweHaslo.Clear();
        }
    }
}