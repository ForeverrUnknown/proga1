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
    public partial class Form2 : Form
    {
        // Строка подключения
        public static string connectionString = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=Даза банных11.mdb";
        private OleDbConnection dbConnection = new OleDbConnection(connectionString);
        public Form2()
        {
            InitializeComponent();

            // Открытие формы строго посередине экрана
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "даза_банныхDataSet.Медикаменты". При необходимости она может быть перемещена или удалена.
            this.медикаментыTableAdapter1.Fill(this.даза_банныхDataSet.Медикаменты);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "даза_банных11DataSet.Тип_препарата". При необходимости она может быть перемещена или удалена.
            this.тип_препаратаTableAdapter.Fill(this.даза_банных11DataSet.Тип_препарата);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "даза_банных11DataSet.Отпуск_лекарств". При необходимости она может быть перемещена или удалена.
            this.отпуск_лекарствTableAdapter.Fill(this.даза_банных11DataSet.Отпуск_лекарств);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "даза_банных11DataSet.Медикаменты". При необходимости она может быть перемещена или удалена.
            this.медикаментыTableAdapter.Fill(this.даза_банных11DataSet.Медикаменты);


            // Открытие соединения с базой данных
            dbConnection.Open();
            }
            private void button1_Click(object sender, EventArgs e)
            {
                // Обработчик ошибок если пользователь выберет больше одной строки
                if (dataGridView1.SelectedRows.Count != 1)
                {
                    MessageBox.Show("Выберите одну строку!");
                    return;
                }

                int index = dataGridView1.SelectedRows[0].Index;

                // Обработчик ошибок если пользователь не заполнит все ячейки
                for (int i = 0; i < 8; i++)
                {
                    if (string.IsNullOrWhiteSpace(dataGridView1.Rows[index].Cells[i].Value?.ToString()))
                    {
                        MessageBox.Show("Не все данные введены! Заполните каждую ячейку");
                        return;
                    }
                }
                // Переменные каждого столбца таблицы
            string id = dataGridView1.Rows[index].Cells[0].Value.ToString();
            string name = dataGridView1.Rows[index].Cells[1].Value.ToString();
            string doza = dataGridView1.Rows[index].Cells[2].Value.ToString();
            string otpusk = dataGridView1.Rows[index].Cells[3].Value.ToString();
            string kolvo = dataGridView1.Rows[index].Cells[4].Value.ToString();
            string srok = dataGridView1.Rows[index].Cells[5].Value.ToString();
            string cena = dataGridView1.Rows[index].Cells[6].Value.ToString();
            string primech = dataGridView1.Rows[index].Cells[7].Value.ToString();

            // Строка запроса
            string query = "INSERT INTO Медикаменты VALUES (" + id + ", '" + name + "', '" + doza + "', " + otpusk + ", " + kolvo + ", '" + srok + "', " + cena + ", '" + primech + "' )";

            // Выполнение запроса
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

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count != 1)
            {
                MessageBox.Show("Выберите одну строку!");
                return;
            }

            int index = dataGridView1.SelectedRows[0].Index;

            for (int i = 0; i < 8; i++)
            {
                if (string.IsNullOrWhiteSpace(dataGridView1.Rows[index].Cells[i].Value?.ToString()))
                {
                    MessageBox.Show("Не все данные введены! Заполните каждую ячейку");
                    return;
                }
            }

            string id = dataGridView1.Rows[index].Cells[0].Value.ToString();
            string name = dataGridView1.Rows[index].Cells[1].Value.ToString();
            string doza = dataGridView1.Rows[index].Cells[2].Value.ToString();
            string otpysk = dataGridView1.Rows[index].Cells[3].Value.ToString();
            string kolvo = dataGridView1.Rows[index].Cells[4].Value.ToString();
            string srok = dataGridView1.Rows[index].Cells[5].Value.ToString();
            string cena = dataGridView1.Rows[index].Cells[6].Value.ToString();
            string primech = dataGridView1.Rows[index].Cells[7].Value.ToString();

            string query = "UPDATE Медикаменты SET [Название препарата] = '" + name + "', Дозировка = '" + doza + "', Отпускается = " + otpysk +
                ", [Кол-во] = " + kolvo + ", [Срок годности] = '" + srok + "', Цена = " + cena + ", Примечания = '" + primech + "' WHERE ID = " + id;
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

        private void button3_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count != 1)
            {
                MessageBox.Show("Выберите одну строку!");
                return;
            }

            int index = dataGridView1.SelectedRows[0].Index;

            for (int i = 0; i < 8; i++)
            {
                if (string.IsNullOrWhiteSpace(dataGridView1.Rows[index].Cells[i].Value?.ToString()))
                {
                    MessageBox.Show("Не все данные введены! Заполните каждую ячейку");
                    return;
                }
            }

            string id = dataGridView1.Rows[index].Cells[0].Value.ToString();

            string query = "DELETE FROM Медикаменты WHERE ID = " + id;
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
        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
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

