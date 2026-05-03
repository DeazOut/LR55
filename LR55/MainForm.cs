using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace LR5
{
    public class MainForm : Form
    {
        private Label labelPlaces;
        private Label labelRoads;
        private TextBox textBoxPlaces;
        private TextBox textBoxRoads;
        private Button buttonCreate;
        private Button buttonBuild;
        private DataGridView dataGridView;
        private ListBox listBoxResult;

        public MainForm()
        {
            InitializeInterface();
        }

        private void InitializeInterface()
        {
            Text = "ЛР5 - Пункты и дороги";
            Size = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;

            labelPlaces = new Label();
            labelPlaces.Text = "Количество пунктов:";
            labelPlaces.Location = new Point(20, 20);
            labelPlaces.AutoSize = true;

            textBoxPlaces = new TextBox();
            textBoxPlaces.Location = new Point(180, 18);
            textBoxPlaces.Size = new Size(80, 25);

            labelRoads = new Label();
            labelRoads.Text = "Количество дорог:";
            labelRoads.Location = new Point(300, 20);
            labelRoads.AutoSize = true;

            textBoxRoads = new TextBox();
            textBoxRoads.Location = new Point(450, 18);
            textBoxRoads.Size = new Size(80, 25);

            buttonCreate = new Button();
            buttonCreate.Text = "Создать таблицу";
            buttonCreate.Location = new Point(560, 15);
            buttonCreate.Size = new Size(140, 30);
            buttonCreate.Click += ButtonCreate_Click;

            buttonBuild = new Button();
            buttonBuild.Text = "Показать связи";
            buttonBuild.Location = new Point(720, 15);
            buttonBuild.Size = new Size(140, 30);
            buttonBuild.Click += ButtonBuild_Click;

            dataGridView = new DataGridView();
            dataGridView.Location = new Point(20, 70);
            dataGridView.Size = new Size(500, 450);
            dataGridView.AllowUserToAddRows = false;
            dataGridView.RowHeadersWidth = 80;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            listBoxResult = new ListBox();
            listBoxResult.Location = new Point(550, 70);
            listBoxResult.Size = new Size(310, 450);
            listBoxResult.Font = new Font("Consolas", 11);

            Controls.Add(labelPlaces);
            Controls.Add(textBoxPlaces);
            Controls.Add(labelRoads);
            Controls.Add(textBoxRoads);
            Controls.Add(buttonCreate);
            Controls.Add(buttonBuild);
            Controls.Add(dataGridView);
            Controls.Add(listBoxResult);
        }

        private void ButtonCreate_Click(object sender, EventArgs e)
        {
            int places, roads;

            if (!int.TryParse(textBoxPlaces.Text, out places) || places < 2)
            {
                MessageBox.Show("Введите корректное количество пунктов (не меньше 2).");
                return;
            }

            if (!int.TryParse(textBoxRoads.Text, out roads) || roads < 1)
            {
                MessageBox.Show("Введите корректное количество дорог (не меньше 1).");
                return;
            }

            dataGridView.Columns.Clear();
            dataGridView.Rows.Clear();
            listBoxResult.Items.Clear();

            for (int j = 0; j < roads; j++)
            {
                dataGridView.Columns.Add($"Road{j}", $"Д{j + 1}");
            }

            dataGridView.Rows.Add(places);

            for (int i = 0; i < places; i++)
            {
                dataGridView.Rows[i].HeaderCell.Value = $"П{i + 1}";
            }
        }

        private void ButtonBuild_Click(object sender, EventArgs e)
        {
            if (dataGridView.RowCount == 0 || dataGridView.ColumnCount == 0)
            {
                MessageBox.Show("Сначала создайте таблицу.");
                return;
            }

            int places = dataGridView.RowCount;
            int roads = dataGridView.ColumnCount;
            int[,] data = new int[places, roads];

            for (int i = 0; i < places; i++)
            {
                for (int j = 0; j < roads; j++)
                {
                    object value = dataGridView.Rows[i].Cells[j].Value;

                    if (value == null || !int.TryParse(value.ToString(), out data[i, j]) ||
                        (data[i, j] != 0 && data[i, j] != 1))
                    {
                        MessageBox.Show($"Ошибка в ячейке П{i + 1}, Д{j + 1}. Введите только 0 или 1.");
                        return;
                    }
                }
            }

            List<List<int>> connections = new List<List<int>>();

            for (int i = 0; i < places; i++)
            {
                List<int> neighbors = new List<int>();

                for (int j = 0; j < roads; j++)
                {
                    if (data[i, j] == 1)
                    {
                        for (int k = 0; k < places; k++)
                        {
                            if (k != i && data[k, j] == 1 && !neighbors.Contains(k + 1))
                            {
                                neighbors.Add(k + 1);
                            }
                        }
                    }
                }

                neighbors.Sort();
                connections.Add(neighbors);
            }

            listBoxResult.Items.Clear();

            for (int i = 0; i < connections.Count; i++)
            {
                string line;

                if (connections[i].Count == 0)
                    line = $"Пункт {i + 1}: (нет)";
                else
                    line = $"Пункт {i + 1}: {string.Join(" ", connections[i])}";

                listBoxResult.Items.Add(line);
            }
        }
    }
}