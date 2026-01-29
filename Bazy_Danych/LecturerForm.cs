using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SQLite;
using System.Data;
using System.IO;

namespace Bazy_Danych
{
    public class LecturerForm : Form
    {
        private const string ConnectionString = "Data Source=university.db;Version=3;";
        private int _lecturerId;

        private DataGridView gridZespoly, gridCzlonkowie;
        private DataGridView gridGrupy;
        private NumericUpDown numMin, numMax;
        private DataGridView gridTematy;
        private TextBox txtTemat;
        private ComboBox cmbZespolyDoZadan;
        private RichTextBox txtNoweZadanie;
        private TextBox txtWymaganiaAktualne;
        private DataGridView gridDokumenty;
        private TextBox txtOcena;
        private RichTextBox txtKomentarz;
        private TextBox txtStareHaslo, txtNoweHaslo;
        private Label lblImie, lblLogin;

        private System.Windows.Forms.Timer refreshTimer;

        public LecturerForm(int lecturerId, string name)
        {
            _lecturerId = lecturerId;
            this.Text = $"Panel Prowadzącego - {name}";
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;

            refreshTimer = new System.Windows.Forms.Timer();
            refreshTimer.Interval = 3000;
            refreshTimer.Tick += (s, e) =>
            {
                if (this.ActiveControl is TextBox || this.ActiveControl is RichTextBox || this.ActiveControl is NumericUpDown || this.ActiveControl is ComboBox) return;
                OdswiezWszystko();
            };
            refreshTimer.Start();

            TabControl tabs = new TabControl { Dock = DockStyle.Fill };

            TabPage tabZespoly = new TabPage("Zespoły");

            gridZespoly = UtworzGrid();
            gridZespoly.Location = new Point(10, 40);
            gridZespoly.Size = new Size(500, 400);
            gridZespoly.SelectionChanged += GridZespoly_SelectionChanged;

            Button btnZatwierdz = new Button { Text = "ZATWIERDŹ", Location = new Point(10, 450), Size = new Size(150, 40), BackColor = Color.LightGreen };
            btnZatwierdz.Click += (s, e) => ZmienStatusZespolu("Zatwierdzony");

            Button btnOdrzucTemat = new Button { Text = "ODRZUĆ TEMAT", Location = new Point(170, 450), Size = new Size(150, 40), BackColor = Color.Orange };
            btnOdrzucTemat.Click += BtnOdrzucTemat_Click;

            Button btnOdrzuc = new Button { Text = "ODRZUĆ (USUŃ)", Location = new Point(330, 450), Size = new Size(150, 40), BackColor = Color.Salmon };
            btnOdrzuc.Click += (s, e) => ZmienStatusZespolu("Odrzucony");

            Label lblCzlonkowie = new Label
            {
                Text = "Skład wybranego zespołu:",
                Location = new Point(530, 10),
                AutoSize = true,
                Font = new Font(this.Font.FontFamily, this.Font.Size, FontStyle.Bold)
            };

            gridCzlonkowie = UtworzGrid();
            gridCzlonkowie.Location = new Point(530, 40);
            gridCzlonkowie.Size = new Size(630, 400);

            Button btnUsunStudenta = new Button { Text = "Usuń Studenta z Zespołu", Location = new Point(530, 450), Size = new Size(200, 40), BackColor = Color.IndianRed, ForeColor = Color.White };
            btnUsunStudenta.Click += BtnUsunStudenta_Click;

            Button btnMianujLiderem = new Button { Text = "Mianuj Liderem", Location = new Point(750, 450), Size = new Size(200, 40), BackColor = Color.LightBlue };
            btnMianujLiderem.Click += BtnMianujLiderem_Click;

            tabZespoly.Controls.AddRange(new Control[] {
                new Label { Text = "Lista Zespołów:", Location = new Point(10, 10), AutoSize = true },
                gridZespoly, btnZatwierdz, btnOdrzucTemat, btnOdrzuc,
                lblCzlonkowie, gridCzlonkowie, btnUsunStudenta, btnMianujLiderem
            });
            tabs.Controls.Add(tabZespoly);

            TabPage tabGrupy = new TabPage("Ustawienia Grup");
            gridGrupy = UtworzGrid();
            gridGrupy.Location = new Point(10, 40);
            gridGrupy.Size = new Size(600, 300);
            gridGrupy.SelectionChanged += GridGrupy_SelectionChanged;

            GroupBox grpLimity = new GroupBox { Text = "Edycja Limitów", Location = new Point(630, 40), Size = new Size(300, 200) };

            grpLimity.Controls.Add(new Label { Text = "Min osób:", Location = new Point(20, 30), AutoSize = true });
            numMin = new NumericUpDown { Location = new Point(120, 30), Size = new Size(60, 25), Minimum = 1, Maximum = 10 };
            grpLimity.Controls.Add(numMin);

            grpLimity.Controls.Add(new Label { Text = "Max osób:", Location = new Point(20, 70), AutoSize = true });
            numMax = new NumericUpDown { Location = new Point(120, 70), Size = new Size(60, 25), Minimum = 1, Maximum = 10 };
            grpLimity.Controls.Add(numMax);

            Button btnZapiszLimity = new Button { Text = "Zapisz Limity", Location = new Point(20, 120), Size = new Size(200, 40) };
            btnZapiszLimity.Click += BtnZapiszLimity_Click;
            grpLimity.Controls.Add(btnZapiszLimity);

            tabGrupy.Controls.AddRange(new Control[] {
                new Label { Text = "Moje Grupy Zajęciowe:", Location = new Point(10, 10), AutoSize = true },
                gridGrupy, grpLimity
            });
            tabs.Controls.Add(tabGrupy);

            TabPage tabTematy = new TabPage("Tematy");
            txtTemat = new TextBox { Location = new Point(10, 30), Size = new Size(400, 30) };
            Button btnDodajTemat = new Button { Text = "Dodaj Temat", Location = new Point(420, 28), Size = new Size(120, 26) };
            btnDodajTemat.Click += BtnDodajTemat_Click;
            Button btnUsunTemat = new Button { Text = "Usuń Zaznaczony", Location = new Point(550, 28), Size = new Size(120, 26), BackColor = Color.IndianRed, ForeColor = Color.White };
            btnUsunTemat.Click += BtnUsunTemat_Click;
            gridTematy = UtworzGrid();

            tabTematy.Controls.AddRange(new Control[] {
                new Label { Text = "Nowy temat:", Location = new Point(10, 10), AutoSize = true },
                txtTemat, btnDodajTemat, btnUsunTemat, gridTematy
            });
            tabs.Controls.Add(tabTematy);

            TabPage tabZadania = new TabPage("Zadania (Wymagania)");
            GroupBox grpZadania = new GroupBox { Text = "Dodaj Zadanie (Wymaganie) do Projektu", Location = new Point(10, 10), Size = new Size(800, 500) };

            grpZadania.Controls.Add(new Label { Text = "Wybierz Zespół (z Tematem):", Location = new Point(20, 30) });
            cmbZespolyDoZadan = new ComboBox { Location = new Point(20, 50), Size = new Size(300, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbZespolyDoZadan.SelectedIndexChanged += CmbZespolyDoZadan_SelectedIndexChanged;
            grpZadania.Controls.Add(cmbZespolyDoZadan);

            grpZadania.Controls.Add(new Label { Text = "Aktualne Zadania/Wymagania:", Location = new Point(20, 90) });
            txtWymaganiaAktualne = new TextBox { Location = new Point(20, 110), Size = new Size(750, 25), ReadOnly = true };
            grpZadania.Controls.Add(txtWymaganiaAktualne);

            grpZadania.Controls.Add(new Label { Text = "Treść nowego zadania:", Location = new Point(20, 150) });
            txtNoweZadanie = new RichTextBox { Location = new Point(20, 170), Size = new Size(750, 150) };
            grpZadania.Controls.Add(txtNoweZadanie);

            Button btnDodajZadanie = new Button { Text = "DODAJ ZADANIE", Location = new Point(20, 340), Size = new Size(200, 50), BackColor = Color.LightSkyBlue };
            btnDodajZadanie.Click += BtnDodajZadanie_Click;
            grpZadania.Controls.Add(btnDodajZadanie);

            tabZadania.Controls.Add(grpZadania);
            tabs.Controls.Add(tabZadania);

            TabPage tabDokumenty = new TabPage("Dokumenty i Oceny");
            gridDokumenty = UtworzGrid();
            gridDokumenty.Size = new Size(700, 500);
            gridDokumenty.SelectionChanged += GridDokumenty_SelectionChanged;

            GroupBox grpOcena = new GroupBox { Text = "Oceń wybrany dokument", Location = new Point(720, 70), Size = new Size(400, 400) };

            grpOcena.Controls.Add(new Label { Text = "Ocena (2.0 - 5.0):", Location = new Point(20, 40) });
            txtOcena = new TextBox { Location = new Point(20, 60), Size = new Size(100, 25) };
            grpOcena.Controls.Add(txtOcena);

            grpOcena.Controls.Add(new Label { Text = "Komentarz / Uwagi:", Location = new Point(20, 100) });
            txtKomentarz = new RichTextBox { Location = new Point(20, 120), Size = new Size(360, 200) };
            grpOcena.Controls.Add(txtKomentarz);

            Button btnZapiszOcene = new Button { Text = "ZAPISZ OCENĘ", Location = new Point(20, 340), Size = new Size(360, 40), BackColor = Color.Gold };
            btnZapiszOcene.Click += BtnZapiszOcene_Click;
            grpOcena.Controls.Add(btnZapiszOcene);

            Button btnPobierz = new Button { Text = "Pobierz Plik", Location = new Point(10, 580), Size = new Size(150, 40) };
            btnPobierz.Click += BtnPobierzPlik_Click;

            tabDokumenty.Controls.AddRange(new Control[] {
                new Label { Text = "Przesłane dokumenty:", Location = new Point(10, 10), AutoSize = true },
                gridDokumenty, grpOcena, btnPobierz
            });
            tabs.Controls.Add(tabDokumenty);

            TabPage tabProfil = new TabPage("Mój Profil");

            GroupBox grpDane = new GroupBox { Text = "Twoje Dane", Location = new Point(50, 50), Size = new Size(400, 200) };

            lblImie = new Label
            {
                Location = new Point(30, 50),
                AutoSize = true,
                Font = new Font(this.Font.FontFamily, 12.0f, FontStyle.Bold)
            };

            lblLogin = new Label { Location = new Point(30, 100), AutoSize = true };
            grpDane.Controls.Add(lblImie);
            grpDane.Controls.Add(lblLogin);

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
            OdswiezWszystko();
        }

        private DataGridView UtworzGrid()
        {
            return new DataGridView
            {
                Location = new Point(10, 70),
                Size = new Size(950, 380),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false
            };
        }

        private void OdswiezWszystko()
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();

                string currentTeamId = null;
                if (gridZespoly.SelectedRows.Count > 0 && gridZespoly.SelectedRows[0].Cells["Id"].Value != null)
                {
                    currentTeamId = gridZespoly.SelectedRows[0].Cells["Id"].Value.ToString();
                }

                gridZespoly.SelectionChanged -= GridZespoly_SelectionChanged;

                string sqlZespoly = @"
                    SELECT t.Id, t.TeamName AS 'Nazwa', t.Status, 
                           IFNULL(top.Title, 'BRAK TEMATU') AS 'Temat'
                    FROM Team t
                    LEFT JOIN Topic top ON top.TeamId = t.Id";
                ZaladujDane(conn, sqlZespoly, gridZespoly);

                gridZespoly.SelectionChanged += GridZespoly_SelectionChanged;

                if (currentTeamId != null)
                {
                    OdswiezCzlonkowZespolu(conn, currentTeamId);
                }

                string sqlGrupy = "SELECT Id, GroupCode AS 'Kod Grupy', MinSize, MaxSize FROM StudentGroup WHERE LecturerId=@lid";
                ZaladujDane(conn, sqlGrupy, gridGrupy, cmd => cmd.Parameters.AddWithValue("@lid", _lecturerId));

                string sqlTematy = "SELECT Id, Title AS 'Tytuł' FROM Topic WHERE LecturerId=@lid AND Status='Wolny'";
                ZaladujDane(conn, sqlTematy, gridTematy, cmd => cmd.Parameters.AddWithValue("@lid", _lecturerId));

                PobierzZespolyDoCombo(conn);

                string sqlDok = @"SELECT d.Id, d.FileName, d.UploadDate, d.Grade, d.Comment,
                                         s.IndexNumber || ' ' || s.LastName AS 'Student',
                                         g.GroupCode AS 'Grupa'
                                  FROM Documents d
                                  LEFT JOIN Student s ON d.OwnerId = s.Id
                                  LEFT JOIN StudentGroup g ON s.GroupId = g.Id
                                  WHERE d.TargetId=@lid OR d.OwnerId=@lid
                                  ORDER BY d.UploadDate DESC";
                ZaladujDane(conn, sqlDok, gridDokumenty, cmd => cmd.Parameters.AddWithValue("@lid", _lecturerId));

                PobierzDaneProfilu(conn);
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

            if (grid.Columns.Contains("Id")) grid.Columns["Id"].Visible = false;

            if (scrollIndex >= 0 && grid.RowCount > 0)
            {
                int maxIndex = grid.RowCount - 1;
                grid.FirstDisplayedScrollingRowIndex = (scrollIndex > maxIndex) ? maxIndex : scrollIndex;
            }

            grid.ClearSelection();
            if (selectedId != null && grid.RowCount > 0)
            {
                foreach (DataGridViewRow row in grid.Rows)
                {
                    if (row.Cells["Id"].Value != DBNull.Value && Convert.ToInt32(row.Cells["Id"].Value) == selectedId)
                    {
                        row.Selected = true;
                        if (grid.Columns.Count > 1) grid.CurrentCell = row.Cells[1];
                        break;
                    }
                }
            }
        }

        private void OdswiezCzlonkowZespolu(SQLiteConnection conn, string teamId)
        {
            string sql = @"
                    SELECT s.Id, s.FirstName, s.LastName, s.IndexNumber, 
                           CASE WHEN s.Id = t.LeaderId THEN 'LIDER' ELSE 'Członek' END as Rola
                    FROM Student s
                    JOIN Team t ON s.TeamId = t.Id
                    WHERE t.Id = @tid";
            ZaladujDane(conn, sql, gridCzlonkowie, cmd => cmd.Parameters.AddWithValue("@tid", teamId));
        }

        private void GridZespoly_SelectionChanged(object sender, EventArgs e)
        {
            if (gridZespoly.SelectedRows.Count == 0) return;
            string teamId = gridZespoly.SelectedRows[0].Cells["Id"].Value.ToString();
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                OdswiezCzlonkowZespolu(conn, teamId);
            }
        }

        private void BtnOdrzucTemat_Click(object sender, EventArgs e)
        {
            if (gridZespoly.SelectedRows.Count == 0) return;

            string status = gridZespoly.SelectedRows[0].Cells["Status"].Value.ToString();
            if (status != "Oczekujący")
            {
                MessageBox.Show("Można odrzucić temat tylko dla zespołów o statusie 'Oczekujący'.");
                return;
            }

            string teamId = gridZespoly.SelectedRows[0].Cells["Id"].Value.ToString();

            WykonajSQL("UPDATE Topic SET TeamId=NULL, Status='Wolny' WHERE TeamId=@tid", cmd => {
                cmd.Parameters.AddWithValue("@tid", teamId);
            });

            MessageBox.Show("Temat został odrzucony (zwolniony). Zespół pozostał bez tematu.");
            OdswiezWszystko();
        }

        private void ZmienStatusZespolu(string status)
        {
            if (gridZespoly.SelectedRows.Count == 0) return;
            string teamId = gridZespoly.SelectedRows[0].Cells["Id"].Value.ToString();

            if (status == "Zatwierdzony")
            {
                using (var conn = new SQLiteConnection(ConnectionString))
                {
                    conn.Open();
                    var cmd = new SQLiteCommand("SELECT COUNT(*) FROM Topic WHERE TeamId=@tid", conn);
                    cmd.Parameters.AddWithValue("@tid", teamId);
                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    if (count == 0)
                    {
                        MessageBox.Show("NIE MOŻNA ZATWIERDZIĆ!\nTen zespół nie ma jeszcze przypisanego ani wybranego tematu.", "Błąd Walidacji", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                WykonajSQL("UPDATE Team SET Status=@s WHERE Id=@id", cmd => {
                    cmd.Parameters.AddWithValue("@s", status);
                    cmd.Parameters.AddWithValue("@id", teamId);
                });
                MessageBox.Show($"Zespół został zatwierdzony.");
            }
            else if (status == "Odrzucony")
            {
                var result = MessageBox.Show("Czy na pewno chcesz ODRZUCIĆ i USUNĄĆ ten zespół?\nStudenci zostaną zwolnieni, a temat wróci do puli wolnych.", "Potwierdzenie", MessageBoxButtons.YesNo);
                if (result == DialogResult.No) return;

                using (var conn = new SQLiteConnection(ConnectionString))
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            var cmd1 = new SQLiteCommand("UPDATE Student SET TeamId = NULL WHERE TeamId = @tid", conn);
                            cmd1.Parameters.AddWithValue("@tid", teamId);
                            cmd1.ExecuteNonQuery();

                            var cmd2 = new SQLiteCommand("UPDATE Topic SET TeamId = NULL, Status = 'Wolny' WHERE TeamId = @tid", conn);
                            cmd2.Parameters.AddWithValue("@tid", teamId);
                            cmd2.ExecuteNonQuery();

                            var cmd3 = new SQLiteCommand("DELETE FROM Team WHERE Id = @tid", conn);
                            cmd3.Parameters.AddWithValue("@tid", teamId);
                            cmd3.ExecuteNonQuery();

                            transaction.Commit();
                            MessageBox.Show("Zespół został usunięty, studenci zwolnieni.");
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            MessageBox.Show("Błąd: " + ex.Message);
                        }
                    }
                }
            }
            OdswiezWszystko();
            gridCzlonkowie.DataSource = null;
        }

        private void BtnUsunStudenta_Click(object sender, EventArgs e)
        {
            if (gridCzlonkowie.SelectedRows.Count == 0 || gridZespoly.SelectedRows.Count == 0) return;
            string studentId = gridCzlonkowie.SelectedRows[0].Cells["Id"].Value.ToString();
            string teamId = gridZespoly.SelectedRows[0].Cells["Id"].Value.ToString();

            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                string checkLeaderSql = "SELECT LeaderId FROM Team WHERE Id = @tid";
                int currentLeaderId = -1;
                using (var cmd = new SQLiteCommand(checkLeaderSql, conn))
                {
                    cmd.Parameters.AddWithValue("@tid", teamId);
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value) currentLeaderId = Convert.ToInt32(result);
                }

                if (currentLeaderId.ToString() == studentId)
                {
                    string findNextSql = "SELECT Id FROM Student WHERE TeamId = @tid AND Id != @sid LIMIT 1";
                    int nextLeaderId = -1;
                    using (var cmd = new SQLiteCommand(findNextSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@tid", teamId);
                        cmd.Parameters.AddWithValue("@sid", studentId);
                        object res = cmd.ExecuteScalar();
                        if (res != null) nextLeaderId = Convert.ToInt32(res);
                    }

                    if (nextLeaderId != -1)
                    {
                        var updateCmd = new SQLiteCommand("UPDATE Team SET LeaderId = @lid WHERE Id = @tid", conn);
                        updateCmd.Parameters.AddWithValue("@lid", nextLeaderId);
                        updateCmd.Parameters.AddWithValue("@tid", teamId);
                        updateCmd.ExecuteNonQuery();
                        MessageBox.Show("Usuwany student był liderem. Automatycznie mianowano nowego lidera.");
                    }
                    else
                    {
                        var updateCmd = new SQLiteCommand("UPDATE Team SET LeaderId = NULL WHERE Id = @tid", conn);
                        updateCmd.Parameters.AddWithValue("@tid", teamId);
                        updateCmd.ExecuteNonQuery();
                        MessageBox.Show("Usuwany student był liderem. Zespół został pusty.");
                    }
                }

                var removeCmd = new SQLiteCommand("UPDATE Student SET TeamId=NULL WHERE Id=@sid", conn);
                removeCmd.Parameters.AddWithValue("@sid", studentId);
                removeCmd.ExecuteNonQuery();
            }

            MessageBox.Show("Student usunięty z zespołu.");
            GridZespoly_SelectionChanged(null, null);
        }

        private void BtnMianujLiderem_Click(object sender, EventArgs e)
        {
            if (gridCzlonkowie.SelectedRows.Count == 0 || gridZespoly.SelectedRows.Count == 0) return;
            string studentId = gridCzlonkowie.SelectedRows[0].Cells["Id"].Value.ToString();
            string teamId = gridZespoly.SelectedRows[0].Cells["Id"].Value.ToString();
            WykonajSQL("UPDATE Team SET LeaderId=@lid WHERE Id=@tid", cmd => {
                cmd.Parameters.AddWithValue("@lid", studentId);
                cmd.Parameters.AddWithValue("@tid", teamId);
            });
            MessageBox.Show("Nowy lider mianowany.");
            GridZespoly_SelectionChanged(null, null);
        }

        private void GridGrupy_SelectionChanged(object sender, EventArgs e)
        {
            if (gridGrupy.SelectedRows.Count == 0) return;
            numMin.Value = Convert.ToDecimal(gridGrupy.SelectedRows[0].Cells["MinSize"].Value);
            numMax.Value = Convert.ToDecimal(gridGrupy.SelectedRows[0].Cells["MaxSize"].Value);
        }

        private void BtnZapiszLimity_Click(object sender, EventArgs e)
        {
            if (gridGrupy.SelectedRows.Count == 0) return;
            string groupId = gridGrupy.SelectedRows[0].Cells["Id"].Value.ToString();
            WykonajSQL("UPDATE StudentGroup SET MinSize=@min, MaxSize=@max WHERE Id=@gid", cmd => {
                cmd.Parameters.AddWithValue("@min", numMin.Value);
                cmd.Parameters.AddWithValue("@max", numMax.Value);
                cmd.Parameters.AddWithValue("@gid", groupId);
            });
            MessageBox.Show("Limity zapisane.");
            OdswiezWszystko();
        }

        private void PobierzZespolyDoCombo(SQLiteConnection conn)
        {
            string selectedVal = null;
            if (cmbZespolyDoZadan.SelectedItem != null)
            {
                selectedVal = ((ComboBoxItem)cmbZespolyDoZadan.SelectedItem).Value;
            }

            cmbZespolyDoZadan.Items.Clear();
            string sql = "SELECT t.Id, tm.TeamName FROM Topic t JOIN Team tm ON t.TeamId = tm.Id WHERE t.LecturerId=@lid";
            using (var cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@lid", _lecturerId);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var item = new ComboBoxItem(reader["TeamName"].ToString(), reader["Id"].ToString());
                        cmbZespolyDoZadan.Items.Add(item);

                        if (selectedVal != null && item.Value == selectedVal)
                        {
                            cmbZespolyDoZadan.SelectedItem = item;
                        }
                    }
                }
            }
        }

        private void CmbZespolyDoZadan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbZespolyDoZadan.SelectedItem == null) return;
            var item = (ComboBoxItem)cmbZespolyDoZadan.SelectedItem;
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("SELECT Requirements FROM Topic WHERE Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", item.Value);
                    txtWymaganiaAktualne.Text = cmd.ExecuteScalar()?.ToString();
                }
            }
        }

        private void BtnDodajZadanie_Click(object sender, EventArgs e)
        {
            if (cmbZespolyDoZadan.SelectedItem == null || string.IsNullOrWhiteSpace(txtNoweZadanie.Text)) return;
            var item = (ComboBoxItem)cmbZespolyDoZadan.SelectedItem;
            string stare = txtWymaganiaAktualne.Text;
            string nowe = string.IsNullOrEmpty(stare) ? txtNoweZadanie.Text : stare + " | " + txtNoweZadanie.Text;

            WykonajSQL("UPDATE Topic SET Requirements=@req WHERE Id=@id", cmd => {
                cmd.Parameters.AddWithValue("@req", nowe);
                cmd.Parameters.AddWithValue("@id", item.Value);
            });

            MessageBox.Show("Zadanie dopisane do wymagań tematu.");
            txtWymaganiaAktualne.Text = nowe;
            txtNoweZadanie.Clear();
        }

        private void GridDokumenty_SelectionChanged(object sender, EventArgs e)
        {
            if (gridDokumenty.SelectedRows.Count == 0) { txtOcena.Text = ""; txtKomentarz.Text = ""; return; }
            txtOcena.Text = gridDokumenty.SelectedRows[0].Cells["Grade"].Value.ToString();
            txtKomentarz.Text = gridDokumenty.SelectedRows[0].Cells["Comment"].Value.ToString();
        }

        private void BtnZapiszOcene_Click(object sender, EventArgs e)
        {
            if (gridDokumenty.SelectedRows.Count == 0) return;
            string docId = gridDokumenty.SelectedRows[0].Cells["Id"].Value.ToString();
            WykonajSQL("UPDATE Documents SET Grade=@g, Comment=@c WHERE Id=@id", cmd => {
                cmd.Parameters.AddWithValue("@g", txtOcena.Text);
                cmd.Parameters.AddWithValue("@c", txtKomentarz.Text);
                cmd.Parameters.AddWithValue("@id", docId);
            });
            MessageBox.Show("Ocena zapisana.");
            OdswiezWszystko();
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

        private void PobierzDaneProfilu(SQLiteConnection conn)
        {
            using (var cmd = new SQLiteCommand("SELECT FirstName, LastName, Login FROM Lecturer WHERE Id=@id", conn))
            {
                cmd.Parameters.AddWithValue("@id", _lecturerId);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        lblImie.Text = $"{reader["FirstName"]} {reader["LastName"]}";
                        lblLogin.Text = $"Login: {reader["Login"]}";
                    }
                }
            }
        }

        private void BtnZmienHaslo_Click(object sender, EventArgs e)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("SELECT Password FROM Lecturer WHERE Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", _lecturerId);
                    if (cmd.ExecuteScalar()?.ToString() != txtStareHaslo.Text)
                    {
                        MessageBox.Show("Złe stare hasło."); return;
                    }
                }
            }
            WykonajSQL("UPDATE Lecturer SET Password=@pass WHERE Id=@id", cmd => {
                cmd.Parameters.AddWithValue("@pass", txtNoweHaslo.Text);
                cmd.Parameters.AddWithValue("@id", _lecturerId);
            });
            MessageBox.Show("Hasło zmienione.");
        }

        private void BtnDodajTemat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTemat.Text)) return;
            WykonajSQL("INSERT INTO Topic (Title, Status, LecturerId) VALUES (@t, 'Wolny', @lid)", cmd => {
                cmd.Parameters.AddWithValue("@t", txtTemat.Text);
                cmd.Parameters.AddWithValue("@lid", _lecturerId);
            });
            OdswiezWszystko();
        }

        private void BtnUsunTemat_Click(object sender, EventArgs e)
        {
            if (gridTematy.SelectedRows.Count == 0) return;
            string id = gridTematy.SelectedRows[0].Cells["Id"].Value.ToString();
            WykonajSQL("DELETE FROM Topic WHERE Id=@id", cmd => cmd.Parameters.AddWithValue("@id", id));
            OdswiezWszystko();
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
    }

    public class ComboBoxItem
    {
        public string Text { get; set; }
        public string Value { get; set; }
        public ComboBoxItem(string text, string value) { Text = text; Value = value; }
        public override string ToString() { return Text; }
    }
}