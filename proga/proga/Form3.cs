using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace proga
{
    public partial class Form3 : Form
    {
        public static string connectionString = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=Даза банных11.mdb";
        private OleDbConnection dbConnection = new OleDbConnection(connectionString);

        public Form3()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "даза_банных11DataSet.Поставщики". При необходимости она может быть перемещена или удалена.
            this.поставщикиTableAdapter.Fill(this.даза_банных11DataSet.Поставщики);

            // Открытие соединения с базой данных
            dbConnection.Open();

        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count != 1)
            {
                MessageBox.Show("Выберите одну строку!");
                return;
            }

            int index = dataGridView1.SelectedRows[0].Index;

            for (int i = 0; i < 7; i++)
            {
                if (string.IsNullOrWhiteSpace(dataGridView1.Rows[index].Cells[i].Value?.ToString()))
                {
                    MessageBox.Show("Не все данные введены! Заполните каждую ячейку");
                    return;
                }
            }

            string id = dataGridView1.Rows[index].Cells[0].Value.ToString();
            string name = dataGridView1.Rows[index].Cells[1].Value.ToString();
            string cont = dataGridView1.Rows[index].Cells[2].Value.ToString();
            string num = dataGridView1.Rows[index].Cells[3].Value.ToString();
            string email = dataGridView1.Rows[index].Cells[4].Value.ToString();
            string adres = dataGridView1.Rows[index].Cells[5].Value.ToString();
            string prim = dataGridView1.Rows[index].Cells[6 ].Value.ToString();

            string query = "INSERT INTO Поставщики VALUES (" + id + ", '" + name + "', '" + cont + "', " + num + ", '" + email + "', '" + adres + "', '" + prim + "')";
            OleDbCommand dbCommand = new OleDbCommand(query, dbConnection);

            if (dbCommand.ExecuteNonQuery() != 1)
            {
                MessageBox.Show("Ошибка выполнения запроса!");
            }
            else
            {
                MessageBox.Show("Данные добавлены!");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count != 1)
            {
                MessageBox.Show("Выберите одну строку!");
                return;
            }

            int index = dataGridView1.SelectedRows[0].Index;

            for (int i = 0; i < 7; i++)
            {
                if (string.IsNullOrWhiteSpace(dataGridView1.Rows[index].Cells[i].Value?.ToString()))
                {
                    MessageBox.Show("Не все данные введены! Заполните каждую ячейку");
                    return;
                }
            }

            string id = dataGridView1.Rows[index].Cells[0].Value.ToString();
            string name = dataGridView1.Rows[index].Cells[1].Value.ToString();
            string cont = dataGridView1.Rows[index].Cells[2].Value.ToString();
            string num = dataGridView1.Rows[index].Cells[3].Value.ToString();
            string email = dataGridView1.Rows[index].Cells[4].Value.ToString();
            string adres = dataGridView1.Rows[index].Cells[5].Value.ToString();
            string prim = dataGridView1.Rows[index].Cells[6].Value.ToString();

            string query = "UPDATE Поставщики SET [Название компании] = '" + name + "', [Контактное лицо] = '" + cont + "', Телефон = " + num + ", Email = '" + email + "', Адрес = '" + adres + "', Примечания = '" + prim + "' WHERE ID = " + id;
            OleDbCommand dbCommand = new OleDbCommand(query, dbConnection);

            if (dbCommand.ExecuteNonQuery() != 1)
            {
                MessageBox.Show("Ошибка выполнения запроса!");
            }
            else
            {
                MessageBox.Show("Данные изменены!");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count != 1)
            {
                MessageBox.Show("Выберите одну строку!");
                return;
            }


            int index = dataGridView1.SelectedRows[0].Index;

            for (int i = 0; i < 7; i++)
            {
                if (string.IsNullOrWhiteSpace(dataGridView1.Rows[index].Cells[i].Value?.ToString()))
                {
                    MessageBox.Show("Не все данные введены! Заполните каждую ячейку");
                    return;
                }
            }

            string id = dataGridView1.Rows[index].Cells[0].Value.ToString();

            string query = "DELETE FROM Поставщики WHERE ID = " + id;
            OleDbCommand dbCommand = new OleDbCommand(query, dbConnection);

            if (dbCommand.ExecuteNonQuery() != 1)
            {
                MessageBox.Show("Ошибка выполнения запроса!");
            }
            else
            {
                MessageBox.Show("Данные удалены!");

                dataGridView1.Rows.RemoveAt(index);
            }
        }

        private void Form3_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Запрашиваем у пользователя подтверждение закрытия формы
            var result = MessageBox.Show("Пожалуйста, убедитесь, что вы сохранили все данные перед закрытием формы.", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            // Если пользователь выбрал "Нет", отменяем закрытие формы
            if (result == DialogResult.No)
            {
                e.Cancel = true;
                return; // Выходим из метода, чтобы не выполнять дальнейшие действия
            }

            // Закрываем соединение с базой данных, если форма закрывается
            dbConnection.Close();

            // Показываем первую форму
            Form1 f1 = new Form1();
            f1.Show();
        }
    }
}
