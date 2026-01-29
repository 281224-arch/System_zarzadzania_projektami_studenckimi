using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SQLite;
using System.Data;
using System.IO;

namespace Bazy_Danych
{
    public class DeanForm : Form
    {
        private const string ConnectionString = "Data Source=university.db;Version=3;";

        private DataGridView gridStudenci, gridWykladowcy, gridGrupy;

        private TextBox txtImieS, txtNazwiskoS, txtIndeksS, txtHasloS;
        private Label lblTrybStudent;
        private int? _idEdytowanegoStudenta = null;

        private TextBox txtImieW, txtNazwiskoW, txtLoginW, txtHasloW;
        private Label lblTrybWykladowca;
        private int? _idEdytowanegoWykladowcy = null;

        private TextBox txtKodGrupy, txtSala, txtTermin;
        private ComboBox cmbWykladowcaGrupy;
        private Label lblTrybGrupa;
        private int? _idEdytowanejGrupy = null;

        private Label lblImieAdmin, lblLoginAdmin;
        private TextBox txtStareHaslo, txtNoweHaslo;

        private System.Windows.Forms.Timer refreshTimer;

        public DeanForm()
        {
            this.Text = "Panel Dziekanatu [ADMINISTRACJA]";
            this.Size = new Size(1000, 800);
            this.StartPosition = FormStartPosition.CenterScreen;

            refreshTimer = new System.Windows.Forms.Timer();
            refreshTimer.Interval = 5000;
            refreshTimer.Tick += (s, e) =>
            {
                // Blokada odświeżania, jeśli użytkownik coś wpisuje LUB jest w trybie edycji
                if (this.ActiveControl is TextBox || this.ActiveControl is ComboBox) return;
                if (!IsEditing()) OdswiezDane();
            };
            refreshTimer.Start();

            TabControl tabs = new TabControl { Dock = DockStyle.Fill };

            TabPage tabStudenci = new TabPage("Studenci");

            GroupBox grpS = new GroupBox { Text = "Dane Studenta", Location = new Point(10, 10), Size = new Size(950, 120) };

            grpS.Controls.Add(new Label { Text = "Imię:", Location = new Point(20, 30), AutoSize = true });
            txtImieS = new TextBox { Location = new Point(110, 27), Size = new Size(150, 25) };
            grpS.Controls.Add(txtImieS);

            grpS.Controls.Add(new Label { Text = "Nazwisko:", Location = new Point(280, 30), AutoSize = true });
            txtNazwiskoS = new TextBox { Location = new Point(350, 27), Size = new Size(150, 25) };
            grpS.Controls.Add(txtNazwiskoS);

            grpS.Controls.Add(new Label { Text = "Indeks:", Location = new Point(20, 70), AutoSize = true });
            txtIndeksS = new TextBox { Location = new Point(110, 67), Size = new Size(150, 25) };
            grpS.Controls.Add(txtIndeksS);

            grpS.Controls.Add(new Label { Text = "Hasło:", Location = new Point(280, 70), AutoSize = true });
            txtHasloS = new TextBox { Location = new Point(350, 67), Size = new Size(150, 25) };
            grpS.Controls.Add(txtHasloS);

            Button btnZapiszS = new Button { Text = "ZAPISZ (Dodaj/Aktualizuj)", Location = new Point(550, 25), Size = new Size(180, 40), BackColor = Color.LightGreen };
            btnZapiszS.Click += BtnZapiszStudenta_Click;
            grpS.Controls.Add(btnZapiszS);

            Button btnAnulujS = new Button { Text = "Anuluj / Wyczyść", Location = new Point(740, 25), Size = new Size(150, 40) };
            btnAnulujS.Click += (s, e) => WyczyscStudenta();
            grpS.Controls.Add(btnAnulujS);

            lblTrybStudent = new Label { Text = "EDYCJA", Location = new Point(550, 80), ForeColor = Color.Red, Font = new Font(this.Font, FontStyle.Bold), Visible = false };
            grpS.Controls.Add(lblTrybStudent);

            gridStudenci = UtworzGrid();
            gridStudenci.Location = new Point(10, 140);
            gridStudenci.Size = new Size(950, 400);

            Button btnEdytujS = new Button { Text = "EDYTUJ ZAZNACZONEGO", Location = new Point(10, 550), Size = new Size(200, 40), BackColor = Color.LightBlue };
            btnEdytujS.Click += BtnEdytujStudenta_Click;

            Button btnUsunS = new Button { Text = "USUŃ STUDENTA", Location = new Point(220, 550), Size = new Size(200, 40), BackColor = Color.Salmon };
            btnUsunS.Click += BtnUsunStudenta_Click;

            tabStudenci.Controls.AddRange(new Control[] { grpS, gridStudenci, btnEdytujS, btnUsunS });
            tabs.Controls.Add(tabStudenci);

            TabPage tabWykladowcy = new TabPage("Wykładowcy");

            GroupBox grpW = new GroupBox { Text = "Dane Wykładowcy", Location = new Point(10, 10), Size = new Size(950, 120) };

            grpW.Controls.Add(new Label { Text = "Imię:", Location = new Point(20, 30), AutoSize = true });
            txtImieW = new TextBox { Location = new Point(110, 27), Size = new Size(150, 25) };
            grpW.Controls.Add(txtImieW);

            grpW.Controls.Add(new Label { Text = "Nazwisko:", Location = new Point(280, 30), AutoSize = true });
            txtNazwiskoW = new TextBox { Location = new Point(350, 27), Size = new Size(150, 25) };
            grpW.Controls.Add(txtNazwiskoW);

            grpW.Controls.Add(new Label { Text = "Login:", Location = new Point(20, 70), AutoSize = true });
            txtLoginW = new TextBox { Location = new Point(110, 67), Size = new Size(150, 25) };
            grpW.Controls.Add(txtLoginW);

            grpW.Controls.Add(new Label { Text = "Hasło:", Location = new Point(280, 70), AutoSize = true });
            txtHasloW = new TextBox { Location = new Point(350, 67), Size = new Size(150, 25) };
            grpW.Controls.Add(txtHasloW);

            Button btnZapiszW = new Button { Text = "ZAPISZ (Dodaj/Aktualizuj)", Location = new Point(550, 25), Size = new Size(180, 40), BackColor = Color.LightGreen };
            btnZapiszW.Click += BtnZapiszWykladowce_Click;
            grpW.Controls.Add(btnZapiszW);

            Button btnAnulujW = new Button { Text = "Anuluj / Wyczyść", Location = new Point(740, 25), Size = new Size(150, 40) };
            btnAnulujW.Click += (s, e) => WyczyscWykladowce();
            grpW.Controls.Add(btnAnulujW);

            lblTrybWykladowca = new Label { Text = "EDYCJA", Location = new Point(550, 80), ForeColor = Color.Red, Font = new Font(this.Font, FontStyle.Bold), Visible = false };
            grpW.Controls.Add(lblTrybWykladowca);

            gridWykladowcy = UtworzGrid();
            gridWykladowcy.Location = new Point(10, 140);
            gridWykladowcy.Size = new Size(950, 400);

            Button btnEdytujW = new Button { Text = "EDYTUJ ZAZNACZONEGO", Location = new Point(10, 550), Size = new Size(200, 40), BackColor = Color.LightBlue };
            btnEdytujW.Click += BtnEdytujWykladowce_Click;

            Button btnUsunW = new Button { Text = "USUŃ WYKŁADOWCĘ", Location = new Point(220, 550), Size = new Size(200, 40), BackColor = Color.Salmon };
            btnUsunW.Click += BtnUsunWykladowce_Click;

            tabWykladowcy.Controls.AddRange(new Control[] { grpW, gridWykladowcy, btnEdytujW, btnUsunW });
            tabs.Controls.Add(tabWykladowcy);

            TabPage tabGrupy = new TabPage("Grupy Zajęciowe");

            GroupBox grpG = new GroupBox { Text = "Dane Grupy", Location = new Point(10, 10), Size = new Size(950, 120) };

            grpG.Controls.Add(new Label { Text = "Kod Grupy:", Location = new Point(20, 30), AutoSize = true });
            txtKodGrupy = new TextBox { Location = new Point(110, 27), Size = new Size(100, 25) };
            grpG.Controls.Add(txtKodGrupy);

            grpG.Controls.Add(new Label { Text = "Sala:", Location = new Point(230, 30), AutoSize = true });
            txtSala = new TextBox { Location = new Point(270, 27), Size = new Size(80, 25) };
            grpG.Controls.Add(txtSala);

            grpG.Controls.Add(new Label { Text = "Prowadzący:", Location = new Point(370, 30), AutoSize = true });
            cmbWykladowcaGrupy = new ComboBox { Location = new Point(470, 27), Size = new Size(180, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            grpG.Controls.Add(cmbWykladowcaGrupy);

            grpG.Controls.Add(new Label { Text = "Termin:", Location = new Point(20, 70), AutoSize = true });
            txtTermin = new TextBox { Location = new Point(110, 67), Size = new Size(240, 25) };
            grpG.Controls.Add(txtTermin);

            Button btnZapiszG = new Button { Text = "ZAPISZ (Dodaj/Aktualizuj)", Location = new Point(670, 25), Size = new Size(180, 40), BackColor = Color.LightGreen };
            btnZapiszG.Click += BtnZapiszGrupe_Click;
            grpG.Controls.Add(btnZapiszG);

            Button btnAnulujG = new Button { Text = "Anuluj / Wyczyść", Location = new Point(860, 25), Size = new Size(90, 40) };
            btnAnulujG.Click += (s, e) => WyczyscGrupe();
            grpG.Controls.Add(btnAnulujG);

            lblTrybGrupa = new Label { Text = "EDYCJA", Location = new Point(670, 80), ForeColor = Color.Red, Font = new Font(this.Font, FontStyle.Bold), Visible = false };
            grpG.Controls.Add(lblTrybGrupa);

            gridGrupy = UtworzGrid();
            gridGrupy.Location = new Point(10, 140);
            gridGrupy.Size = new Size(950, 400);

            Button btnEdytujG = new Button { Text = "EDYTUJ ZAZNACZONĄ", Location = new Point(10, 550), Size = new Size(200, 40), BackColor = Color.LightBlue };
            btnEdytujG.Click += BtnEdytujGrupe_Click;

            Button btnUsunG = new Button { Text = "USUŃ GRUPĘ", Location = new Point(220, 550), Size = new Size(200, 40), BackColor = Color.Salmon };
            btnUsunG.Click += BtnUsunGrupe_Click;

            tabGrupy.Controls.AddRange(new Control[] { grpG, gridGrupy, btnEdytujG, btnUsunG });
            tabs.Controls.Add(tabGrupy);

            TabPage tabAdmin = new TabPage("Raporty i Archiwum");

            Button btnEksport = new Button { Text = "GENERUJ ZESTAWIENIE OCEN (TXT)", Location = new Point(50, 50), Size = new Size(300, 60), BackColor = Color.Gold };
            btnEksport.Click += BtnEksportOcen_Click;

            Button btnArchiwizacja = new Button { Text = "ARCHIWIZACJA SEMESTRU", Location = new Point(50, 150), Size = new Size(300, 60), BackColor = Color.Gray, ForeColor = Color.White };
            btnArchiwizacja.Click += BtnArchiwizacja_Click;

            Label lblInfoArch = new Label { Text = "Uwaga: Archiwizacja usunie grupy i zespoły, przygotowując system na nowy semestr.", Location = new Point(50, 220), AutoSize = true, ForeColor = Color.Red };

            tabAdmin.Controls.Add(btnEksport);
            tabAdmin.Controls.Add(btnArchiwizacja);
            tabAdmin.Controls.Add(lblInfoArch);
            tabs.Controls.Add(tabAdmin);

            TabPage tabProfil = new TabPage("Mój Profil");

            GroupBox grpDane = new GroupBox { Text = "Twoje Dane (Administrator)", Location = new Point(50, 50), Size = new Size(400, 200) };

            lblImieAdmin = new Label { Location = new Point(30, 50), AutoSize = true, Font = new Font(this.Font.FontFamily, 12.0f, FontStyle.Bold) };
            lblLoginAdmin = new Label { Location = new Point(30, 100), AutoSize = true };
            grpDane.Controls.Add(lblImieAdmin);
            grpDane.Controls.Add(lblLoginAdmin);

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
            OdswiezDane();
        }

        private bool IsEditing()
        {
            return lblTrybStudent.Visible || lblTrybWykladowca.Visible || lblTrybGrupa.Visible;
        }

        private DataGridView UtworzGrid()
        {
            return new DataGridView
            {
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                ReadOnly = true
            };
        }

        private void OdswiezDane()
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();

                ZaladujDane(conn, "SELECT Id, FirstName, LastName, IndexNumber, Login, Password FROM Student", gridStudenci);

                ZaladujDane(conn, "SELECT Id, FirstName, LastName, Login, Password FROM Lecturer", gridWykladowcy);

                string sqlGrupy = @"SELECT g.Id, g.GroupCode, g.Schedule, g.Room, l.LastName AS 'Prowadzacy', g.LecturerId
                                    FROM StudentGroup g 
                                    LEFT JOIN Lecturer l ON g.LecturerId = l.Id";
                ZaladujDane(conn, sqlGrupy, gridGrupy);

                PobierzWykladowcowDoCombo(conn);
                PobierzDaneProfilu(conn);
            }
        }

        // Nowa metoda zapobiegająca skakaniu listy (Strategia 1)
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
            // Opcjonalnie ukrywamy LecturerId w gridzie grup
            if (grid.Columns.Contains("LecturerId")) grid.Columns["LecturerId"].Visible = false;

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
                        // Jeśli grid ma więcej niż 1 kolumnę, ustaw aktywną komórkę, żeby wiersz się nie "zgubił"
                        if (grid.Columns.Count > 1) grid.CurrentCell = row.Cells[1];
                        break;
                    }
                }
            }
        }

        private void PobierzWykladowcowDoCombo(SQLiteConnection conn)
        {
            // Zapamiętaj wybór
            string selectedVal = null;
            if (cmbWykladowcaGrupy.SelectedItem != null)
            {
                // Zakładamy, że klasa ComboBoxItem ma pole Value
                try { selectedVal = ((ComboBoxItem)cmbWykladowcaGrupy.SelectedItem).Value; } catch { }
            }

            cmbWykladowcaGrupy.Items.Clear();
            using (var cmd = new SQLiteCommand("SELECT Id, LastName FROM Lecturer", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    try
                    {
                        var item = new ComboBoxItem(reader["LastName"].ToString(), reader["Id"].ToString());
                        cmbWykladowcaGrupy.Items.Add(item);

                        // Przywróć wybór
                        if (selectedVal != null && item.Value == selectedVal)
                        {
                            cmbWykladowcaGrupy.SelectedItem = item;
                        }
                    }
                    catch { }
                }
            }
        }

        private void BtnEdytujStudenta_Click(object sender, EventArgs e)
        {
            if (lblTrybStudent.Visible) { WyczyscStudenta(); return; }
            if (gridStudenci.SelectedRows.Count == 0) return;
            var row = gridStudenci.SelectedRows[0];
            _idEdytowanegoStudenta = Convert.ToInt32(row.Cells["Id"].Value);

            txtImieS.Text = row.Cells["FirstName"].Value.ToString();
            txtNazwiskoS.Text = row.Cells["LastName"].Value.ToString();
            txtIndeksS.Text = row.Cells["IndexNumber"].Value.ToString();
            txtHasloS.Text = row.Cells["Password"].Value.ToString();
            lblTrybStudent.Visible = true;
        }

        private void BtnZapiszStudenta_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtImieS.Text) || string.IsNullOrWhiteSpace(txtIndeksS.Text)) return;
            string login = "u" + txtIndeksS.Text;

            if (_idEdytowanegoStudenta == null)
            {
                WykonajSQL("INSERT INTO Student (FirstName, LastName, IndexNumber, Login, Password, Semester) VALUES (@f, @l, @idx, @log, @pass, 1)", cmd => {
                    cmd.Parameters.AddWithValue("@f", txtImieS.Text);
                    cmd.Parameters.AddWithValue("@l", txtNazwiskoS.Text);
                    cmd.Parameters.AddWithValue("@idx", txtIndeksS.Text);
                    cmd.Parameters.AddWithValue("@log", login);
                    cmd.Parameters.AddWithValue("@pass", string.IsNullOrEmpty(txtHasloS.Text) ? "123" : txtHasloS.Text);
                });
                MessageBox.Show("Dodano studenta.");
            }
            else
            {
                WykonajSQL("UPDATE Student SET FirstName=@f, LastName=@l, IndexNumber=@idx, Login=@log, Password=@pass WHERE Id=@id", cmd => {
                    cmd.Parameters.AddWithValue("@f", txtImieS.Text);
                    cmd.Parameters.AddWithValue("@l", txtNazwiskoS.Text);
                    cmd.Parameters.AddWithValue("@idx", txtIndeksS.Text);
                    cmd.Parameters.AddWithValue("@log", login);
                    cmd.Parameters.AddWithValue("@pass", txtHasloS.Text);
                    cmd.Parameters.AddWithValue("@id", _idEdytowanegoStudenta);
                });
                MessageBox.Show("Zaktualizowano dane studenta.");
            }
            WyczyscStudenta();
            OdswiezDane();
        }

        private void WyczyscStudenta()
        {
            txtImieS.Clear(); txtNazwiskoS.Clear(); txtIndeksS.Clear(); txtHasloS.Clear();
            _idEdytowanegoStudenta = null;
            lblTrybStudent.Visible = false;
        }

        private void BtnUsunStudenta_Click(object sender, EventArgs e)
        {
            if (gridStudenci.SelectedRows.Count == 0) return;
            string id = gridStudenci.SelectedRows[0].Cells["Id"].Value.ToString();
            if (MessageBox.Show("Usunąć studenta?", "Potwierdź", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                WykonajSQL("DELETE FROM Student WHERE Id=@id", cmd => cmd.Parameters.AddWithValue("@id", id));
                OdswiezDane();
            }
        }

        private void BtnEdytujWykladowce_Click(object sender, EventArgs e)
        {
            if (lblTrybWykladowca.Visible) { WyczyscWykladowce(); return; }
            if (gridWykladowcy.SelectedRows.Count == 0) return;
            var row = gridWykladowcy.SelectedRows[0];
            _idEdytowanegoWykladowcy = Convert.ToInt32(row.Cells["Id"].Value);

            txtImieW.Text = row.Cells["FirstName"].Value.ToString();
            txtNazwiskoW.Text = row.Cells["LastName"].Value.ToString();
            txtLoginW.Text = row.Cells["Login"].Value.ToString();
            txtHasloW.Text = row.Cells["Password"].Value.ToString();
            lblTrybWykladowca.Visible = true;
        }

        private void BtnZapiszWykladowce_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtImieW.Text) || string.IsNullOrWhiteSpace(txtLoginW.Text)) return;

            if (_idEdytowanegoWykladowcy == null)
            {
                WykonajSQL("INSERT INTO Lecturer (FirstName, LastName, Login, Password) VALUES (@f, @l, @log, @pass)", cmd => {
                    cmd.Parameters.AddWithValue("@f", txtImieW.Text);
                    cmd.Parameters.AddWithValue("@l", txtNazwiskoW.Text);
                    cmd.Parameters.AddWithValue("@log", txtLoginW.Text);
                    cmd.Parameters.AddWithValue("@pass", string.IsNullOrEmpty(txtHasloW.Text) ? "123" : txtHasloW.Text);
                });
                MessageBox.Show("Dodano wykładowcę.");
            }
            else
            {
                WykonajSQL("UPDATE Lecturer SET FirstName=@f, LastName=@l, Login=@log, Password=@pass WHERE Id=@id", cmd => {
                    cmd.Parameters.AddWithValue("@f", txtImieW.Text);
                    cmd.Parameters.AddWithValue("@l", txtNazwiskoW.Text);
                    cmd.Parameters.AddWithValue("@log", txtLoginW.Text);
                    cmd.Parameters.AddWithValue("@pass", txtHasloW.Text);
                    cmd.Parameters.AddWithValue("@id", _idEdytowanegoWykladowcy);
                });
                MessageBox.Show("Zaktualizowano dane wykładowcy.");
            }
            WyczyscWykladowce();
            OdswiezDane();
        }

        private void WyczyscWykladowce()
        {
            txtImieW.Clear(); txtNazwiskoW.Clear(); txtLoginW.Clear(); txtHasloW.Clear();
            _idEdytowanegoWykladowcy = null;
            lblTrybWykladowca.Visible = false;
        }

        private void BtnUsunWykladowce_Click(object sender, EventArgs e)
        {
            if (gridWykladowcy.SelectedRows.Count == 0) return;
            string id = gridWykladowcy.SelectedRows[0].Cells["Id"].Value.ToString();
            if (MessageBox.Show("Usunąć wykładowcę?", "Potwierdź", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                WykonajSQL("UPDATE StudentGroup SET LecturerId=NULL WHERE LecturerId=@id", cmd => cmd.Parameters.AddWithValue("@id", id));
                WykonajSQL("DELETE FROM Lecturer WHERE Id=@id", cmd => cmd.Parameters.AddWithValue("@id", id));
                OdswiezDane();
            }
        }

        private void BtnEdytujGrupe_Click(object sender, EventArgs e)
        {
            if (lblTrybGrupa.Visible) { WyczyscGrupe(); return; }
            if (gridGrupy.SelectedRows.Count == 0) return;
            var row = gridGrupy.SelectedRows[0];
            _idEdytowanejGrupy = Convert.ToInt32(row.Cells["Id"].Value);

            txtKodGrupy.Text = row.Cells["GroupCode"].Value.ToString();
            txtSala.Text = row.Cells["Room"].Value.ToString();
            txtTermin.Text = row.Cells["Schedule"].Value.ToString();

            // Ustawienie comboboxa
            string lecturerId = row.Cells["LecturerId"].Value.ToString();
            foreach (ComboBoxItem item in cmbWykladowcaGrupy.Items)
            {
                if (item.Value == lecturerId)
                {
                    cmbWykladowcaGrupy.SelectedItem = item;
                    break;
                }
            }

            lblTrybGrupa.Visible = true;
        }

        private void BtnZapiszGrupe_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKodGrupy.Text)) return;

            string lecturerId = null;
            if (cmbWykladowcaGrupy.SelectedItem != null)
                lecturerId = ((ComboBoxItem)cmbWykladowcaGrupy.SelectedItem).Value;

            if (_idEdytowanejGrupy == null)
            {
                WykonajSQL("INSERT INTO StudentGroup (GroupCode, Schedule, Room, LecturerId, MinSize, MaxSize) VALUES (@c, @s, @r, @l, 2, 4)", cmd => {
                    cmd.Parameters.AddWithValue("@c", txtKodGrupy.Text);
                    cmd.Parameters.AddWithValue("@s", txtTermin.Text);
                    cmd.Parameters.AddWithValue("@r", txtSala.Text);
                    cmd.Parameters.AddWithValue("@l", lecturerId != null ? (object)lecturerId : DBNull.Value);
                });
                MessageBox.Show("Dodano grupę.");
            }
            else
            {
                WykonajSQL("UPDATE StudentGroup SET GroupCode=@c, Schedule=@s, Room=@r, LecturerId=@l WHERE Id=@id", cmd => {
                    cmd.Parameters.AddWithValue("@c", txtKodGrupy.Text);
                    cmd.Parameters.AddWithValue("@s", txtTermin.Text);
                    cmd.Parameters.AddWithValue("@r", txtSala.Text);
                    cmd.Parameters.AddWithValue("@l", lecturerId != null ? (object)lecturerId : DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", _idEdytowanejGrupy);
                });
                MessageBox.Show("Zaktualizowano grupę.");
            }
            WyczyscGrupe();
            OdswiezDane();
        }

        private void WyczyscGrupe()
        {
            txtKodGrupy.Clear(); txtSala.Clear(); txtTermin.Clear(); cmbWykladowcaGrupy.SelectedIndex = -1;
            _idEdytowanejGrupy = null;
            lblTrybGrupa.Visible = false;
        }

        private void BtnUsunGrupe_Click(object sender, EventArgs e)
        {
            if (gridGrupy.SelectedRows.Count == 0) return;
            string id = gridGrupy.SelectedRows[0].Cells["Id"].Value.ToString();
            if (MessageBox.Show("Usunąć grupę?", "Potwierdź", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                WykonajSQL("UPDATE Student SET GroupId=NULL WHERE GroupId=@id", cmd => cmd.Parameters.AddWithValue("@id", id));
                WykonajSQL("DELETE FROM StudentGroup WHERE Id=@id", cmd => cmd.Parameters.AddWithValue("@id", id));
                OdswiezDane();
            }
        }

        private void BtnEksportOcen_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog { Filter = "Plik tekstowy|*.txt", FileName = "Zestawienie_Ocen.txt" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (var conn = new SQLiteConnection(ConnectionString))
                {
                    conn.Open();
                    string sql = @"SELECT s.IndexNumber, s.LastName, d.FileName, d.Grade 
                                   FROM Documents d 
                                   JOIN Student s ON d.OwnerId = s.Id 
                                   WHERE d.Grade IS NOT NULL";
                    using (var cmd = new SQLiteCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    using (var writer = new StreamWriter(sfd.FileName))
                    {
                        writer.WriteLine("ZESTAWIENIE OCEN");
                        while (reader.Read())
                        {
                            writer.WriteLine($"{reader["IndexNumber"]} | {reader["LastName"]} | {reader["FileName"]} | Ocena: {reader["Grade"]}");
                        }
                    }
                }
                MessageBox.Show("Eksport zakończony.");
            }
        }

        private void BtnArchiwizacja_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Wyczyścić semestr?", "Archiwizacja", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                WykonajSQL("UPDATE Student SET TeamId = NULL");
                WykonajSQL("DELETE FROM Team");
                WykonajSQL("UPDATE Topic SET TeamId = NULL, Status = 'Wolny'");
                WykonajSQL("DELETE FROM Documents");
                MessageBox.Show("Semestr wyczyszczony.");
                OdswiezDane();
            }
        }

        private void PobierzDaneProfilu(SQLiteConnection conn)
        {
            using (var cmd = new SQLiteCommand("SELECT FirstName, LastName, Login FROM DeanOffice LIMIT 1", conn))
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    lblImieAdmin.Text = $"{reader["FirstName"]} {reader["LastName"]}";
                    lblLoginAdmin.Text = $"Login: {reader["Login"]}";
                }
            }
        }

        private void BtnZmienHaslo_Click(object sender, EventArgs e)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("SELECT Password FROM DeanOffice LIMIT 1", conn))
                {
                    string oldPass = cmd.ExecuteScalar()?.ToString();
                    if (oldPass != txtStareHaslo.Text)
                    {
                        MessageBox.Show("Złe stare hasło."); return;
                    }
                }
            }
            WykonajSQL("UPDATE DeanOffice SET Password=@p WHERE Id=1", cmd => cmd.Parameters.AddWithValue("@p", txtNoweHaslo.Text));
            MessageBox.Show("Hasło zmienione.");
            txtStareHaslo.Clear(); txtNoweHaslo.Clear();
        }

        private void WykonajSQL(string sql, Action<SQLiteCommand> paramMapper = null)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    paramMapper?.Invoke(cmd);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}