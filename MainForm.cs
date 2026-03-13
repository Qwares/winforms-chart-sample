using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace ChartSample
{
    public class MainForm : Form
    {
        private Chart chart;
        private Button btnAddData;
        private Button btnLineChart;
        private Button btnBarChart;

        private readonly List<Reveneu> _reveneuList = new List<Reveneu>();
        private SeriesChartType _currentChartType = SeriesChartType.Line;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Reveneu Chart Örneği";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(900, 600);

            chart = new Chart
            {
                Name = "chart",
                Dock = DockStyle.Top,
                Height = 450
            };

            var chartArea = new ChartArea("Default");
            chart.ChartAreas.Add(chartArea);

            chart.Legends.Add(new Legend("Legend"));

            chart.ChartAreas["Default"].AxisX.Interval = 1;
            chart.ChartAreas["Default"].AxisX.Title = "Değerler";
            chart.ChartAreas["Default"].AxisY.Title = "Sayı";

            Controls.Add(chart);

            btnAddData = new Button
            {
                Name = "btnAddData",
                Text = "Veri Ekle",
                Width = 120,
                Height = 40,
                Top = chart.Bottom + 10,
                Left = 20
            };
            btnAddData.Click += BtnAddData_Click;

            btnLineChart = new Button
            {
                Name = "btnLineChart",
                Text = "Line Chart",
                Width = 120,
                Height = 40,
                Top = chart.Bottom + 10,
                Left = 160
            };
            btnLineChart.Click += BtnLineChart_Click;

            btnBarChart = new Button
            {
                Name = "btnBarChart",
                Text = "Bar Chart",
                Width = 120,
                Height = 40,
                Top = chart.Bottom + 10,
                Left = 300
            };
            btnBarChart.Click += BtnBarChart_Click;

            Controls.Add(btnAddData);
            Controls.Add(btnLineChart);
            Controls.Add(btnBarChart);
            Resize += MainForm_Resize;
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            btnAddData.Top = chart.Bottom + 10;
            btnLineChart.Top = chart.Bottom + 10;
            btnBarChart.Top = chart.Bottom + 10;
        }

        private void BtnAddData_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddRevenueForm())
            {
                var result = addForm.ShowDialog(this);

                if (result == DialogResult.OK && addForm.ReveneuData != null)
                {
                    _reveneuList.Add(addForm.ReveneuData);
                    RenderChart();
                }
            }
        }

        private void BtnLineChart_Click(object sender, EventArgs e)
        {
            _currentChartType = SeriesChartType.Line;
            RenderChart();
        }

        private void BtnBarChart_Click(object sender, EventArgs e)
        {
            _currentChartType = SeriesChartType.Column;
            RenderChart();
        }

        private void RenderChart()
        {
            chart.Series.Clear();

            foreach (var reveneu in _reveneuList)
            {
                string seriesName = reveneu.Location;

                var series = new Series(seriesName)
                {
                    ChartType = _currentChartType,
                    BorderWidth = 3,
                    MarkerStyle = MarkerStyle.Circle,
                    MarkerSize = 7,
                    ToolTip = "Konum: #SERIESNAME\nNokta: #VALX\nDeğer: #VALY"
                };

                series.Points.AddXY("V1", reveneu.V1);
                series.Points.AddXY("V2", reveneu.V2);
                series.Points.AddXY("V3", reveneu.V3);

                chart.Series.Add(series);
            }
        }
    }
}

