using System.Data;
using MySql.Data.MySqlClient;

namespace lab3_database_windowsform
{
    public partial class Form1 : Form
    {
        string connectionString = "Server=localhost;Port=3306;Database=firm_dobriva;Uid=bohinskyi;Pwd=160307;";

        string currentTable = "";

        public Form1()
        {
            InitializeComponent();
            LoadComboBoxes();
        }

        private void LoadTableData(string tableName)
        {
            currentTable = tableName;

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string sql = $"SELECT * FROM {tableName}";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dataGridView1.DataSource = table;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке данных: " + ex.Message);
                }
            }
        }

        private void добриваToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadTableData("dobriva");
            label1.Text = "Назва"; label2.Text = "Виробник"; label3.Text = "Норма на га"; label4.Text = "Вартість"; label5.Text = "Термін зберігання";

            txtVirobnik.Visible = true; txtNorma.Visible = true;
            cmbZamovnik.Visible = false; cmbPilga.Visible = false;
            btnCalculate.Visible = false; 
        }

        private void замовленняToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadTableData("zamovlenya");
            label1.Text = "Дата заповнення"; label2.Text = "Клієнт"; label3.Text = "Пільга"; label4.Text = "Площа обробки"; label5.Text = "Дата постачання";


            txtVirobnik.Visible = false; txtNorma.Visible = false;
            cmbZamovnik.Visible = true; cmbPilga.Visible = true;
            btnCalculate.Visible = true; 
        }

        private void господарстваToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadTableData("gospodarstva");
        }

        private void пільгиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadTableData("pilgi");
        }

        private void деталіЗамовленняToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadTableData("detali_zamovlenya");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string sql = "";
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.Connection = conn;

                    if (currentTable == "dobriva")
                    {
                        if (string.IsNullOrWhiteSpace(txtNazva.Text)) return; 

                        sql = "INSERT INTO dobriva (nazva_dobriva, virobnik, norma_vikoristanya_na_odin_gektar, vartist_odiei_toni, termin_sberiganya) " +
                              "VALUES (@p1, @p2, @p3, @p4, @p5)";
                    }
                    else if (currentTable == "zamovlenya")
                    {
                        if (string.IsNullOrWhiteSpace(txtNazva.Text)) return;

                        sql = "INSERT INTO zamovlenya (data_zapovnenya, kod_zamovnika, kod_pilgi, plosha_dlya_obrobki, data_postachanya) " +
                              "VALUES (@p1, @p2, @p3, @p4, @p5)";
                    }
                    else
                    {
                        MessageBox.Show("Додавання для цієї таблиці ще не налаштовано.");
                        return;
                    }

                    cmd.CommandText = sql;

                    cmd.Parameters.AddWithValue("@p1", txtNazva.Text);
                    cmd.Parameters.AddWithValue("@p2", currentTable == "zamovlenya" ? cmbZamovnik.SelectedValue : txtVirobnik.Text);
                    cmd.Parameters.AddWithValue("@p3", currentTable == "zamovlenya" ? cmbPilga.SelectedValue : txtNorma.Text);
                    cmd.Parameters.AddWithValue("@p4", txtVartist.Text);
                    cmd.Parameters.AddWithValue("@p5", txtTermin.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Запис успішно додано!");

                    txtNazva.Clear(); txtVirobnik.Clear(); txtNorma.Clear(); txtVartist.Clear(); txtTermin.Clear();

                    LoadTableData(currentTable); 
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка бази даних: " + ex.Message);
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                if (currentTable == "dobriva")
                {
                    txtNazva.Text = row.Cells["nazva_dobriva"].Value.ToString();
                    txtVirobnik.Text = row.Cells["virobnik"].Value.ToString();
                    txtNorma.Text = row.Cells["norma_vikoristanya_na_odin_gektar"].Value.ToString();
                    txtVartist.Text = row.Cells["vartist_odiei_toni"].Value.ToString();
                    txtTermin.Text = row.Cells["termin_sberiganya"].Value.ToString();
                }
                else if (currentTable == "zamovlenya")
                {
                    txtNazva.Text = Convert.ToDateTime(row.Cells["data_zapovnenya"].Value).ToString("yyyy-MM-dd");
                    cmbZamovnik.SelectedValue = row.Cells["kod_zamovnika"].Value;
                    cmbPilga.SelectedValue = row.Cells["kod_pilgi"].Value;
                    txtVartist.Text = row.Cells["plosha_dlya_obrobki"].Value.ToString();
                    txtTermin.Text = Convert.ToDateTime(row.Cells["data_postachanya"].Value).ToString("yyyy-MM-dd");
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Будь ласка, виділіть рядок у таблиці, щоб оновити його.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string sql = "";
                    string id = "";
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.Connection = conn;

                    if (currentTable == "dobriva")
                    {
                        id = dataGridView1.SelectedRows[0].Cells["kod_dobriva"].Value.ToString();
                        sql = "UPDATE dobriva SET nazva_dobriva=@p1, virobnik=@p2, " +
                              "norma_vikoristanya_na_odin_gektar=@p3, vartist_odiei_toni=@p4, " +
                              "termin_sberiganya=@p5 WHERE kod_dobriva=@id";
                    }
                    else if (currentTable == "zamovlenya")
                    {
                        id = dataGridView1.SelectedRows[0].Cells["kod_zamovlenya"].Value.ToString();
                        sql = "UPDATE zamovlenya SET data_zapovnenya=@p1, kod_zamovnika=@p2, " +
                              "kod_pilgi=@p3, plosha_dlya_obrobki=@p4, " +
                              "data_postachanya=@p5 WHERE kod_zamovlenya=@id";
                    }
                    else
                    {
                        MessageBox.Show("Оновлення для цієї таблиці ще не налаштовано.");
                        return;
                    }

                    cmd.CommandText = sql;

                    cmd.Parameters.AddWithValue("@p1", txtNazva.Text);
                    cmd.Parameters.AddWithValue("@p2", currentTable == "zamovlenya" ? cmbZamovnik.SelectedValue : txtVirobnik.Text);
                    cmd.Parameters.AddWithValue("@p3", currentTable == "zamovlenya" ? cmbPilga.SelectedValue : txtNorma.Text);
                    cmd.Parameters.AddWithValue("@p4", txtVartist.Text);
                    cmd.Parameters.AddWithValue("@p5", txtTermin.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Дані успішно оновлено!");

                    LoadTableData(currentTable); 
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка: " + ex.Message);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Спочатку виділіть рядок у таблиці для видалення!");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string sql = "";
                    string id = "";

                    if (currentTable == "dobriva")
                    {
                        id = Convert.ToString(dataGridView1.SelectedRows[0].Cells["kod_dobriva"].Value);
                        sql = "DELETE FROM dobriva WHERE kod_dobriva = @id";
                    }
                    else if (currentTable == "zamovlenya")
                    {
                        id = Convert.ToString(dataGridView1.SelectedRows[0].Cells["kod_zamovlenya"].Value);
                        sql = "DELETE FROM zamovlenya WHERE kod_zamovlenya = @id";
                    }
                    else
                    {
                        MessageBox.Show("Видалення для цієї таблиці ще не налаштовано.");
                        return;
                    }

                    DialogResult result = MessageBox.Show($"Ви точно хочете видалити запис з кодом {id}?", "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        MySqlCommand cmd = new MySqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Запис успішно видалено!");

                        LoadTableData(currentTable); 
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка бази даних: " + ex.Message);
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void LoadComboBoxes()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    MySqlDataAdapter daGosp = new MySqlDataAdapter("SELECT cod_zamovnika, nazva_zamovnika FROM gospodarstva", conn);
                    DataTable dtGosp = new DataTable();
                    daGosp.Fill(dtGosp);
                    cmbZamovnik.DataSource = dtGosp;
                    cmbZamovnik.DisplayMember = "nazva_zamovnika"; 
                    cmbZamovnik.ValueMember = "cod_zamovnika";    

                    MySqlDataAdapter daPilgi = new MySqlDataAdapter("SELECT kod_pilgi, nazva_pilgi FROM pilgi", conn);
                    DataTable dtPilgi = new DataTable();
                    daPilgi.Fill(dtPilgi);
                    cmbPilga.DataSource = dtPilgi;
                    cmbPilga.DisplayMember = "nazva_pilgi";
                    cmbPilga.ValueMember = "kod_pilgi";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка завантаження списків: " + ex.Message);
                }
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (currentTable != "zamovlenya" || dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Оберіть замовлення в таблиці, щоб розрахувати його вартість.");
                return;
            }

            string orderId = dataGridView1.SelectedRows[0].Cells["kod_zamovlenya"].Value.ToString();

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string sql = @"
                SELECT 
                    g.nazva_zamovnika, 
                    z.plosha_dlya_obrobki, 
                    p.vidsotok_znizhki,
                    SUM((d.norma_vikoristanya_na_odin_gektar * z.plosha_dlya_obrobki / 1000) * d.vartist_odiei_toni) AS base_total
                FROM zamovlenya z
                JOIN gospodarstva g ON z.kod_zamovnika = g.cod_zamovnika
                JOIN pilgi p ON z.kod_pilgi = p.kod_pilgi
                JOIN detali_zamovlenya dz ON z.kod_zamovlenya = dz.kod_zamovlenya
                JOIN dobriva d ON dz.kod_dobriva = d.kod_dobriva
                WHERE z.kod_zamovlenya = @id
                GROUP BY g.nazva_zamovnika, z.plosha_dlya_obrobki, p.vidsotok_znizhki";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", orderId);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string client = reader["nazva_zamovnika"].ToString();
                            double area = Convert.ToDouble(reader["plosha_dlya_obrobki"]);
                            double discount = Convert.ToDouble(reader["vidsotok_znizhki"]);

                            double baseTotal = reader["base_total"] != DBNull.Value ? Convert.ToDouble(reader["base_total"]) : 0;

                            double finalTotal = baseTotal * (1 - (discount / 100.0));

                            string receipt = $"=== ЧЕК ЗАМОВЛЕННЯ №{orderId} ===\n\n" +
                                             $"Клієнт: {client}\n" +
                                             $"Площа обробки: {area} га\n" +
                                             $"Ваша знижка: {discount}%\n" +
                                             $"---------------------------\n" +
                                             $"Сума (без знижки): {baseTotal:F2} грн\n" +
                                             $"ДО СПЛАТИ: {finalTotal:F2} грн";

                            MessageBox.Show(receipt, "Розрахунок вартості", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Не вдалося знайти добрива для цього замовлення. Спочатку додайте їх у таблиці 'Деталі замовлення'!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка розрахунку: " + ex.Message);
                }
            }
        }
    }
}