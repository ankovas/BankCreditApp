
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankCreditApp
{
    public partial class Form1 : Form
    {
        // Объект для работы с файлом кредитов
        private CreditStorage storage = new CreditStorage();

        public Form1()
        {
            InitializeComponent();

            // Задаём правильный порядок вариантов добавления
            cmbPosition.Items.Clear();
            cmbPosition.Items.Add("В конец");
            cmbPosition.Items.Add("В начало");
            cmbPosition.Items.Add("В выбранную позицию");

            cmbPosition.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPosition.SelectedIndex = 0;

            // Настраиваем поле номера позиции
            numPosition.Minimum = 1;
            numPosition.Maximum = 10000;
            numPosition.Value = 1;
            numPosition.Enabled = false;
        }

        // Вывод всех активных записей в таблицу
        private void RefreshGrid()
        {
            dataGridView1.Rows.Clear();

            foreach (Credit credit in storage.GetActive())
            {
                dataGridView1.Rows.Add(
                    credit.Id,
                    credit.Fio,
                    credit.Sum,
                    credit.Type,
                    credit.Months
                );
            }
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Проверяем, что нажата строка с записью
            if (e.RowIndex < 0)
                return;

            // Получаем выбранную строку
            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            // Заполняем поля данными из таблицы
            txtFio.Text = Convert.ToString(row.Cells[1].Value);
            txtSum.Text = Convert.ToString(row.Cells[2].Value);
            cmbType.Text = Convert.ToString(row.Cells[3].Value);
            txtMonths.Text = Convert.ToString(row.Cells[4].Value);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
        }

        // Создание нового файла
        private void createFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Файлы банковских кредитов (*.dat)|*.dat";
                dialog.Title = "Создание нового файла";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        storage.Create(dialog.FileName);
                        RefreshGrid();
                        MessageBox.Show("Новый файл успешно создан!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка: " + ex.Message);
                    }
                }
            }
        }

        // Открытие существующего файла
        private void openFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Файлы банковских кредитов (*.dat)|*.dat";
                dialog.Title = "Открытие файла";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        storage.Open(dialog.FileName);
                        RefreshGrid();
                        MessageBox.Show("Файл успешно открыт!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при открытии файла: " + ex.Message);
                    }
                }
            }
        }

        // Сохранение файла
        private void saveFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                storage.Save();
                MessageBox.Show("Изменения успешно сохранены!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении файла: " + ex.Message);
            }
        }


        // Добавление нового кредита
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(storage.FileName))
            {
                MessageBox.Show("Сначала создайте или откройте файл!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFio.Text))
            {
                MessageBox.Show("Введите ФИО клиента!");
                return;
            }

            if (!decimal.TryParse(txtSum.Text, out decimal sum) || sum <= 0)
            {
                MessageBox.Show("Введите корректную сумму кредита!");
                return;
            }

            if (cmbType.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите вид кредита!");
                return;
            }

            if (!int.TryParse(txtMonths.Text, out int months) || months <= 0)
            {
                MessageBox.Show("Введите корректный срок кредита!");
                return;
            }

            if (cmbPosition.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите место добавления записи!");
                return;
            }

            try
            {
                // Определяем номер новой записи
                int newId = storage.Records.Count == 0
                    ? 1
                    : storage.Records.Max(x => x.Id) + 1;

                // Создаём новый кредит
                Credit newCredit = new Credit
                {
                    Id = newId,
                    Fio = txtFio.Text.Trim(),
                    Sum = sum,
                    Type = cmbType.Text,
                    Months = months,
                    IsDeleted = false
                };

                // Определяем позицию добавления
                int position = -1;

                string selectedOption = cmbPosition.SelectedItem.ToString();

                if (selectedOption == "В конец")
                {
                    position = -1;
                }
                else if (selectedOption == "В начало")
                {
                    position = 0;
                }
                else if (selectedOption == "В выбранную позицию")
                {
                    int selectedPosition = (int)numPosition.Value;

                    if (selectedPosition < 1 ||
                        selectedPosition > storage.GetActive().Count + 1)
                    {
                        MessageBox.Show(
                            "Введите позицию от 1 до " +
                            (storage.GetActive().Count + 1) + "!"
                        );
                        return;
                    }

                    position = selectedPosition - 1;
                }

                // Добавляем кредит в выбранную позицию
                storage.Add(newCredit, position);

                // Обновляем таблицу
                RefreshGrid();

                // Очищаем поля ввода
                txtFio.Clear();
                txtSum.Clear();
                cmbType.SelectedIndex = -1;
                txtMonths.Clear();

                MessageBox.Show("Кредит успешно добавлен!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении: " + ex.Message);
            }
        }


        // Изменение существующего кредита
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(storage.FileName))
            {
                MessageBox.Show("Сначала создайте или откройте файл!");
                return;
            }

            if (dataGridView1.CurrentRow == null ||
                dataGridView1.CurrentRow.Cells[0].Value == null)
            {
                MessageBox.Show("Сначала выберите запись в таблице!");
                return;
            }

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

            if (string.IsNullOrWhiteSpace(txtFio.Text))
            {
                MessageBox.Show("Введите ФИО клиента!");
                return;
            }

            if (!decimal.TryParse(txtSum.Text, out decimal sum) || sum <= 0)
            {
                MessageBox.Show("Введите корректную сумму кредита!");
                return;
            }

            if (cmbType.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите вид кредита!");
                return;
            }

            if (!int.TryParse(txtMonths.Text, out int months) || months <= 0)
            {
                MessageBox.Show("Введите корректный срок кредита!");
                return;
            }

            try
            {
                Credit updatedCredit = new Credit
                {
                    Id = id,
                    Fio = txtFio.Text.Trim(),
                    Sum = sum,
                    Type = cmbType.Text,
                    Months = months,
                    IsDeleted = false
                };

                bool result = storage.Edit(id, updatedCredit);

                if (result)
                {
                    RefreshGrid();
                    MessageBox.Show("Запись успешно изменена!");
                }
                else
                {
                    MessageBox.Show("Не удалось найти выбранную запись!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при изменении: " + ex.Message);
            }
        }

        // Удаление кредита
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(storage.FileName))
            {
                MessageBox.Show("Сначала создайте или откройте файл!");
                return;
            }

            if (dataGridView1.CurrentRow == null ||
                dataGridView1.CurrentRow.Cells[0].Value == null)
            {
                MessageBox.Show("Сначала выберите запись в таблице!");
                return;
            }

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

            DialogResult answer = MessageBox.Show(
                "Вы действительно хотите удалить выбранную запись?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (answer == DialogResult.Yes)
            {
                try
                {
                    bool result = storage.DeleteById(id);

                    if (result)
                    {
                        RefreshGrid();

                        txtFio.Clear();
                        txtSum.Clear();
                        cmbType.SelectedIndex = -1;
                        txtMonths.Clear();

                        MessageBox.Show("Запись успешно удалена!");
                    }
                    else
                    {
                        MessageBox.Show("Не удалось найти запись!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении: " + ex.Message);
                }
            }
        }

        // Поиск клиентов по виду кредита
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(storage.FileName))
            {
                MessageBox.Show("Сначала создайте или откройте файл!");
                return;
            }

            if (cmbType.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите вид кредита для поиска!");
                return;
            }

            try
            {
                string selectedType = cmbType.Text;
                List<Credit> results = storage.FindByType(selectedType);

                dataGridView1.Rows.Clear();

                foreach (Credit credit in results)
                {
                    dataGridView1.Rows.Add(
                        credit.Id,
                        credit.Fio,
                        credit.Sum,
                        credit.Type,
                        credit.Months
                    );
                }

                if (results.Count > 0)
                {
                    MessageBox.Show("Найдено записей: " + results.Count);
                }
                else
                {
                    MessageBox.Show("Клиенты с таким видом кредита не найдены!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при поиске: " + ex.Message);
            }
        }

        // Показать все записи
        private void btnShowAll_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(storage.FileName))
            {
                MessageBox.Show("Сначала создайте или откройте файл!");
                return;
            }

            RefreshGrid();
            MessageBox.Show("Все записи успешно отображены!");
        }

        // Поиск клиента с наибольшей общей суммой кредитов
        private void btnMax_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(storage.FileName))
            {
                MessageBox.Show("Сначала создайте или откройте файл!");
                return;
            }

            try
            {
                List<Credit> activeCredits = storage.GetActive();

                if (activeCredits.Count == 0)
                {
                    MessageBox.Show("В файле пока нет записей!");
                    return;
                }

                var groups = activeCredits.GroupBy(x => x.Fio);
                decimal maxTotal = groups.Max(g => g.Sum(x => x.Sum));

                List<string> maxClients = storage.GetMaxClients();

                string result =
                    "Клиент(ы) с наибольшей общей суммой кредитов:\n\n";

                foreach (string fio in maxClients)
                {
                    result += fio + "\n";
                    result += "Общая сумма: " +
                        maxTotal.ToString("N2") + " руб.\n\n";
                }

                MessageBox.Show(
                    result,
                    "Результат поиска",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        // Обработчик изменения выбранного места добавления

        private void cmbPosition_SelectedIndexChanged(object sender, EventArgs e)
        {
            numPosition.Enabled =
                cmbPosition.SelectedItem != null &&
                cmbPosition.SelectedItem.ToString() == "В выбранную позицию";
        }


        private void numPosition_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFio.Clear();
            txtSum.Clear();
            cmbType.SelectedIndex = -1;
            txtMonths.Clear();

            numPosition.Value = 1;
            cmbPosition.SelectedIndex = 0;

            dataGridView1.ClearSelection();

            MessageBox.Show("Поля ввода очищены!");
        }

    }
}

