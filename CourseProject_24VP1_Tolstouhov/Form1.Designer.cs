namespace CourseProject_24VP1_Tolstouhov
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            this.UnOrderlyRadioButton = new System.Windows.Forms.RadioButton();
            this.OrderlyRadioButton = new System.Windows.Forms.RadioButton();
            this.ReverseOrderedRadioButton = new System.Windows.Forms.RadioButton();
            this.PartiallyOrderedRadioButton = new System.Windows.Forms.RadioButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.ErrorFieldHeader = new System.Windows.Forms.GroupBox();
            this.ErrorField = new System.Windows.Forms.RichTextBox();
            this.ExitButton = new System.Windows.Forms.Button();
            this.SortButton = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.ProcentLabel = new System.Windows.Forms.Label();
            this.PercentOfSort = new System.Windows.Forms.NumericUpDown();
            this.TypeOfSortLabel = new System.Windows.Forms.Label();
            this.Size = new System.Windows.Forms.NumericUpDown();
            this.SizeLabel = new System.Windows.Forms.Label();
            this.ResultLabel = new System.Windows.Forms.Label();
            this.ResultHeader = new System.Windows.Forms.Panel();
            this.ParamsHeader = new System.Windows.Forms.Panel();
            this.ParamsLabel = new System.Windows.Forms.Label();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.axisBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1.SuspendLayout();
            this.ErrorFieldHeader.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PercentOfSort)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Size)).BeginInit();
            this.ResultHeader.SuspendLayout();
            this.ParamsHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.axisBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // UnOrderlyRadioButton
            // 
            this.UnOrderlyRadioButton.AutoSize = true;
            this.UnOrderlyRadioButton.Location = new System.Drawing.Point(6, 29);
            this.UnOrderlyRadioButton.Name = "UnOrderlyRadioButton";
            this.UnOrderlyRadioButton.Size = new System.Drawing.Size(150, 20);
            this.UnOrderlyRadioButton.TabIndex = 0;
            this.UnOrderlyRadioButton.TabStop = true;
            this.UnOrderlyRadioButton.Text = "Неупорядоченный";
            this.UnOrderlyRadioButton.UseVisualStyleBackColor = true;
            // 
            // OrderlyRadioButton
            // 
            this.OrderlyRadioButton.AutoSize = true;
            this.OrderlyRadioButton.Location = new System.Drawing.Point(6, 55);
            this.OrderlyRadioButton.Name = "OrderlyRadioButton";
            this.OrderlyRadioButton.Size = new System.Drawing.Size(133, 20);
            this.OrderlyRadioButton.TabIndex = 1;
            this.OrderlyRadioButton.TabStop = true;
            this.OrderlyRadioButton.Text = "Упорядоченный";
            this.OrderlyRadioButton.UseVisualStyleBackColor = true;
            // 
            // ReverseOrderedRadioButton
            // 
            this.ReverseOrderedRadioButton.AutoSize = true;
            this.ReverseOrderedRadioButton.Location = new System.Drawing.Point(6, 81);
            this.ReverseOrderedRadioButton.Name = "ReverseOrderedRadioButton";
            this.ReverseOrderedRadioButton.Size = new System.Drawing.Size(161, 20);
            this.ReverseOrderedRadioButton.TabIndex = 2;
            this.ReverseOrderedRadioButton.TabStop = true;
            this.ReverseOrderedRadioButton.Text = "В обратном порядке";
            this.ReverseOrderedRadioButton.UseVisualStyleBackColor = true;
            // 
            // PartiallyOrderedRadioButton
            // 
            this.PartiallyOrderedRadioButton.AutoSize = true;
            this.PartiallyOrderedRadioButton.Location = new System.Drawing.Point(6, 107);
            this.PartiallyOrderedRadioButton.Name = "PartiallyOrderedRadioButton";
            this.PartiallyOrderedRadioButton.Size = new System.Drawing.Size(198, 20);
            this.PartiallyOrderedRadioButton.TabIndex = 3;
            this.PartiallyOrderedRadioButton.TabStop = true;
            this.PartiallyOrderedRadioButton.Text = "Частично упорядоченный";
            this.PartiallyOrderedRadioButton.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.ErrorFieldHeader);
            this.panel1.Controls.Add(this.ExitButton);
            this.panel1.Controls.Add(this.SortButton);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.Size);
            this.panel1.Controls.Add(this.SizeLabel);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(210, 504);
            this.panel1.TabIndex = 4;
            // 
            // ErrorFieldHeader
            // 
            this.ErrorFieldHeader.Controls.Add(this.ErrorField);
            this.ErrorFieldHeader.Location = new System.Drawing.Point(3, 322);
            this.ErrorFieldHeader.Name = "ErrorFieldHeader";
            this.ErrorFieldHeader.Size = new System.Drawing.Size(200, 139);
            this.ErrorFieldHeader.TabIndex = 9;
            this.ErrorFieldHeader.TabStop = false;
            this.ErrorFieldHeader.Text = "Поле для ошибок";
            // 
            // ErrorField
            // 
            this.ErrorField.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ErrorField.Location = new System.Drawing.Point(9, 21);
            this.ErrorField.Name = "ErrorField";
            this.ErrorField.Size = new System.Drawing.Size(185, 112);
            this.ErrorField.TabIndex = 9;
            this.ErrorField.Text = "";
            // 
            // ExitButton
            // 
            this.ExitButton.Location = new System.Drawing.Point(119, 467);
            this.ExitButton.Name = "ExitButton";
            this.ExitButton.Size = new System.Drawing.Size(75, 23);
            this.ExitButton.TabIndex = 8;
            this.ExitButton.Text = "Выйти";
            this.ExitButton.UseVisualStyleBackColor = true;
            this.ExitButton.Click += new System.EventHandler(this.ExitButton_Click);
            // 
            // SortButton
            // 
            this.SortButton.Location = new System.Drawing.Point(3, 467);
            this.SortButton.Name = "SortButton";
            this.SortButton.Size = new System.Drawing.Size(109, 23);
            this.SortButton.TabIndex = 5;
            this.SortButton.Text = "Сортировать";
            this.SortButton.UseVisualStyleBackColor = true;
            this.SortButton.Click += new System.EventHandler(this.SortButton_Click);
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.ProcentLabel);
            this.panel2.Controls.Add(this.PercentOfSort);
            this.panel2.Controls.Add(this.TypeOfSortLabel);
            this.panel2.Controls.Add(this.PartiallyOrderedRadioButton);
            this.panel2.Controls.Add(this.UnOrderlyRadioButton);
            this.panel2.Controls.Add(this.ReverseOrderedRadioButton);
            this.panel2.Controls.Add(this.OrderlyRadioButton);
            this.panel2.Location = new System.Drawing.Point(-1, 87);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(210, 229);
            this.panel2.TabIndex = 5;
            // 
            // ProcentLabel
            // 
            this.ProcentLabel.AutoSize = true;
            this.ProcentLabel.Location = new System.Drawing.Point(3, 152);
            this.ProcentLabel.Name = "ProcentLabel";
            this.ProcentLabel.Size = new System.Drawing.Size(184, 16);
            this.ProcentLabel.TabIndex = 5;
            this.ProcentLabel.Text = "Процент упорядоченности";
            // 
            // PercentOfSort
            // 
            this.PercentOfSort.Location = new System.Drawing.Point(6, 181);
            this.PercentOfSort.Name = "PercentOfSort";
            this.PercentOfSort.Size = new System.Drawing.Size(120, 22);
            this.PercentOfSort.TabIndex = 5;
            // 
            // TypeOfSortLabel
            // 
            this.TypeOfSortLabel.AutoSize = true;
            this.TypeOfSortLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.TypeOfSortLabel.Location = new System.Drawing.Point(16, 10);
            this.TypeOfSortLabel.Name = "TypeOfSortLabel";
            this.TypeOfSortLabel.Size = new System.Drawing.Size(171, 16);
            this.TypeOfSortLabel.TabIndex = 5;
            this.TypeOfSortLabel.Text = "Тип упорядоченности";
            // 
            // Size
            // 
            this.Size.Location = new System.Drawing.Point(74, 50);
            this.Size.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.Size.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.Size.Name = "Size";
            this.Size.Size = new System.Drawing.Size(120, 22);
            this.Size.TabIndex = 5;
            this.Size.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            // 
            // SizeLabel
            // 
            this.SizeLabel.AutoSize = true;
            this.SizeLabel.Location = new System.Drawing.Point(3, 50);
            this.SizeLabel.Name = "SizeLabel";
            this.SizeLabel.Size = new System.Drawing.Size(60, 16);
            this.SizeLabel.TabIndex = 5;
            this.SizeLabel.Text = "Размер ";
            // 
            // ResultLabel
            // 
            this.ResultLabel.AutoSize = true;
            this.ResultLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ResultLabel.Location = new System.Drawing.Point(289, 8);
            this.ResultLabel.Name = "ResultLabel";
            this.ResultLabel.Size = new System.Drawing.Size(96, 16);
            this.ResultLabel.TabIndex = 5;
            this.ResultLabel.Text = "Результаты";
            // 
            // ResultHeader
            // 
            this.ResultHeader.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ResultHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ResultHeader.Controls.Add(this.ResultLabel);
            this.ResultHeader.Location = new System.Drawing.Point(210, 0);
            this.ResultHeader.Name = "ResultHeader";
            this.ResultHeader.Size = new System.Drawing.Size(719, 35);
            this.ResultHeader.TabIndex = 6;
            // 
            // ParamsHeader
            // 
            this.ParamsHeader.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ParamsHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ParamsHeader.Controls.Add(this.ParamsLabel);
            this.ParamsHeader.Location = new System.Drawing.Point(0, 0);
            this.ParamsHeader.Name = "ParamsHeader";
            this.ParamsHeader.Size = new System.Drawing.Size(210, 35);
            this.ParamsHeader.TabIndex = 7;
            // 
            // ParamsLabel
            // 
            this.ParamsLabel.AutoSize = true;
            this.ParamsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ParamsLabel.Location = new System.Drawing.Point(71, 8);
            this.ParamsLabel.Name = "ParamsLabel";
            this.ParamsLabel.Size = new System.Drawing.Size(91, 16);
            this.ParamsLabel.TabIndex = 8;
            this.ParamsLabel.Text = "Параметры";
            // 
            // chart1
            // 
            chartArea1.AxisX.Interval = 10D;
            chartArea1.AxisX.IntervalOffsetType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.Number;
            chartArea1.AxisX.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.Number;
            chartArea1.AxisX.LabelStyle.Format = "{0}%";
            chartArea1.AxisX.Maximum = 100D;
            chartArea1.AxisX.Minimum = 0D;
            chartArea1.AxisX.Title = "Процент упорядоченности";
            chartArea1.AxisY.Interval = 20D;
            chartArea1.AxisY.Minimum = 0D;
            chartArea1.AxisY.Title = "Время сортировки";
            chartArea1.Name = "ChartArea1";
            chartArea1.Position.Auto = false;
            chartArea1.Position.Height = 90F;
            chartArea1.Position.Width = 80F;
            chartArea1.Position.Y = 10F;
            this.chart1.ChartAreas.Add(chartArea1);
            legend1.MaximumAutoSize = 70F;
            legend1.Name = "Legend";
            legend1.Position.Auto = false;
            legend1.Position.Height = 21F;
            legend1.Position.Width = 20F;
            legend1.Position.X = 80F;
            legend1.TextWrapThreshold = 50;
            this.chart1.Legends.Add(legend1);
            this.chart1.Location = new System.Drawing.Point(210, 35);
            this.chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.Legend = "Legend";
            series1.LegendText = "Прямой выбор";
            series1.Name = "DirectActivation";
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series2.Color = System.Drawing.Color.Blue;
            series2.Legend = "Legend";
            series2.LegendText = "Прямое включение";
            series2.Name = "DirectSelection";
            series3.ChartArea = "ChartArea1";
            series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series3.Color = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            series3.Legend = "Legend";
            series3.LegendText = "Прямой обмен";
            series3.Name = "DirectExchange";
            this.chart1.Series.Add(series1);
            this.chart1.Series.Add(series2);
            this.chart1.Series.Add(series3);
            this.chart1.Size = new System.Drawing.Size(719, 282);
            this.chart1.TabIndex = 8;
            this.chart1.Text = "chart1";
            title1.Name = "Title";
            this.chart1.Titles.Add(title1);
            // 
            // axisBindingSource
            // 
            this.axisBindingSource.DataSource = typeof(System.Windows.Forms.DataVisualization.Charting.Axis);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5,
            this.Column6,
            this.Column7,
            this.Column8,
            this.Column9,
            this.Column10,
            this.Column11});
            this.dataGridView1.Location = new System.Drawing.Point(210, 315);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 50;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(676, 140);
            this.dataGridView1.TabIndex = 0;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Тип сортировки";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.Width = 125;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "10%";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.Width = 50;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "20%";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.Width = 50;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "30%";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            this.Column4.Width = 50;
            // 
            // Column5
            // 
            this.Column5.HeaderText = "40%";
            this.Column5.MinimumWidth = 6;
            this.Column5.Name = "Column5";
            this.Column5.Width = 50;
            // 
            // Column6
            // 
            this.Column6.HeaderText = "50%";
            this.Column6.MinimumWidth = 6;
            this.Column6.Name = "Column6";
            this.Column6.Width = 50;
            // 
            // Column7
            // 
            this.Column7.HeaderText = "60%";
            this.Column7.MinimumWidth = 6;
            this.Column7.Name = "Column7";
            this.Column7.Width = 50;
            // 
            // Column8
            // 
            this.Column8.HeaderText = "70%";
            this.Column8.MinimumWidth = 6;
            this.Column8.Name = "Column8";
            this.Column8.Width = 50;
            // 
            // Column9
            // 
            this.Column9.HeaderText = "80%";
            this.Column9.MinimumWidth = 6;
            this.Column9.Name = "Column9";
            this.Column9.Width = 50;
            // 
            // Column10
            // 
            this.Column10.HeaderText = "90%";
            this.Column10.MinimumWidth = 6;
            this.Column10.Name = "Column10";
            this.Column10.Width = 50;
            // 
            // Column11
            // 
            this.Column11.HeaderText = "100%";
            this.Column11.MinimumWidth = 6;
            this.Column11.Name = "Column11";
            this.Column11.Width = 50;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.HighlightText;
            this.ClientSize = new System.Drawing.Size(927, 503);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.ParamsHeader);
            this.Controls.Add(this.ResultHeader);
            this.Controls.Add(this.panel1);
            this.Name = "Form1";
            this.Text = "КР_24ВП1_Толстоухов";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ErrorFieldHeader.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PercentOfSort)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Size)).EndInit();
            this.ResultHeader.ResumeLayout(false);
            this.ResultHeader.PerformLayout();
            this.ParamsHeader.ResumeLayout(false);
            this.ParamsHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.axisBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.RadioButton UnOrderlyRadioButton;
        private System.Windows.Forms.RadioButton OrderlyRadioButton;
        private System.Windows.Forms.RadioButton ReverseOrderedRadioButton;
        private System.Windows.Forms.RadioButton PartiallyOrderedRadioButton;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.NumericUpDown Size;
        private System.Windows.Forms.Label SizeLabel;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label TypeOfSortLabel;
        private System.Windows.Forms.NumericUpDown PercentOfSort;
        private System.Windows.Forms.Label ProcentLabel;
        private System.Windows.Forms.Button SortButton;
        private System.Windows.Forms.Label ResultLabel;
        private System.Windows.Forms.Panel ResultHeader;
        private System.Windows.Forms.Panel ParamsHeader;
        private System.Windows.Forms.Label ParamsLabel;
        private System.Windows.Forms.Button ExitButton;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.BindingSource axisBindingSource;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column10;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column11;
        private System.Windows.Forms.GroupBox ErrorFieldHeader;
        private System.Windows.Forms.RichTextBox ErrorField;
    }
}

