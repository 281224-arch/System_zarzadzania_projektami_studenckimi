using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Data.SQLite;

namespace Bazy_Danych
{
    public partial class Form1 : Form
    {
        private const string DbFileName = "university.db";
        private const string ConnectionString = "Data Source=" + DbFileName + ";Version=3;";

        private TextBox txtLogin;
        private TextBox txtHaslo;
        private Button btnZaloguj;

        public Form1()
        {
            KonfigurujGUI();
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (!File.Exists(DbFileName))
            {
                MessageBox.Show("BŁĄD KRYTYCZNY: Nie znaleziono pliku 'university.db'!\n\n" +
                                "1. Uruchom program GeneratorBazy.\n" +
                                "2. Wygeneruj bazę.\n" +
                                "3. Skopiuj plik 'university.db' do folderu tego programu:\n" +
                                AppDomain.CurrentDomain.BaseDirectory,
                                "Brak Bazy Danych", MessageBoxButtons.OK, MessageBoxIcon.Error);

                Application.Exit();
            }
        }

        private void KonfigurujGUI()
        {
            this.Text = "System Zarządzania Projektami";
            this.Size = new Size(400, 350);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label() { Text = "Logowanie", Font = new Font("Arial", 14, FontStyle.Bold), Location = new Point(140, 30), AutoSize = true };
            this.Controls.Add(lblTitle);

            Label lblLogin = new Label() { Text = "Login:", Location = new Point(50, 80) };
            this.Controls.Add(lblLogin);

            txtLogin = new TextBox() { Location = new Point(150, 77), Width = 150 };
            this.Controls.Add(txtLogin);

            Label lblHaslo = new Label() { Text = "Hasło:", Location = new Point(50, 120) };
            this.Controls.Add(lblHaslo);

            txtHaslo = new TextBox() { Location = new Point(150, 117), Width = 150, PasswordChar = '*' };
            this.Controls.Add(txtHaslo);

            btnZaloguj = new Button() { Text = "Otwórz Panel", Location = new Point(150, 160), Width = 120, BackColor = Color.LightGreen };
            btnZaloguj.Click += BtnZaloguj_Click;
            this.Controls.Add(btnZaloguj);

        }

        public struct UserInfo
        {
            public int Id;
            public string Name;
            public string RoleTable;
        }

        private void BtnZaloguj_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string haslo = txtHaslo.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(haslo)) return;

            UserInfo? loggedUser = null;

            try
            {
                using (var conn = new SQLiteConnection(ConnectionString))
                {
                    conn.Open();

                    loggedUser = PobierzDaneUzytkownika(conn, "Student", login, haslo);
                    if (loggedUser == null)
                        loggedUser = PobierzDaneUzytkownika(conn, "Lecturer", login, haslo);
                    if (loggedUser == null)
                        loggedUser = PobierzDaneUzytkownika(conn, "DeanOffice", login, haslo);
                }

                if (loggedUser.HasValue)
                {
                    var user = loggedUser.Value;


                    if (user.RoleTable == "DeanOffice")
                    {
                        var form = new DeanForm();
                        form.Show();
                    }
                    else if (user.RoleTable == "Lecturer")
                    {
                        var form = new LecturerForm(user.Id, user.Name);
                        form.Show();
                    }
                    else
                    {
                        var form = new StudentForm(user.Id, user.Name);
                        form.Show();
                    }

                    txtLogin.Clear();
                    txtHaslo.Clear();
                    txtLogin.Focus();
                }
                else
                {
                    MessageBox.Show("Nieprawidłowy login lub hasło.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Błąd: " + ex.Message);
            }
        }

        private UserInfo? PobierzDaneUzytkownika(SQLiteConnection conn, string tabela, string login, string haslo)
        {
            string sql = $"SELECT Id, FirstName, LastName FROM {tabela} WHERE Login=@log AND Password=@pass";
            using (var cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@log", login);
                cmd.Parameters.AddWithValue("@pass", haslo);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new UserInfo
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["FirstName"] + " " + reader["LastName"],
                            RoleTable = tabela
                        };
                    }
                }
            }
            return null;
        }
    }
}