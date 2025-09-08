
namespace proga
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.iDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.названиеПрепаратаDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.дозировкаDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.отпускЛекарствBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.даза_банных11DataSet = new proga.Даза_банных11DataSet();
            this.колвоDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.срокГодностиDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ценаDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.типПрепаратаBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.медикаментыBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.медикаментыTableAdapter = new proga.Даза_банных11DataSetTableAdapters.МедикаментыTableAdapter();
            this.отпуск_лекарствTableAdapter = new proga.Даза_банных11DataSetTableAdapters.Отпуск_лекарствTableAdapter();
            this.тип_препаратаTableAdapter = new proga.Даза_банных11DataSetTableAdapters.Тип_препаратаTableAdapter();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.даза_банныхDataSet = new proga.Даза_банных11DataSet();
            this.медикаментыBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.медикаментыTableAdapter1 = new proga.Даза_банных11DataSetTableAdapters.МедикаментыTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.отпускЛекарствBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.даза_банных11DataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.типПрепаратаBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.медикаментыBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.даза_банныхDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.медикаментыBindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.iDDataGridViewTextBoxColumn,
            this.названиеПрепаратаDataGridViewTextBoxColumn,
            this.дозировкаDataGridViewTextBoxColumn,
            this.Column1,
            this.колвоDataGridViewTextBoxColumn,
            this.срокГодностиDataGridViewTextBoxColumn,
            this.ценаDataGridViewTextBoxColumn,
            this.Column2});
            this.dataGridView1.DataSource = this.медикаментыBindingSource1;
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1333, 415);
            this.dataGridView1.TabIndex = 0;
            // 
            // iDDataGridViewTextBoxColumn
            // 
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            // 
            // названиеПрепаратаDataGridViewTextBoxColumn
            // 
            this.названиеПрепаратаDataGridViewTextBoxColumn.DataPropertyName = "Название препарата";
            this.названиеПрепаратаDataGridViewTextBoxColumn.HeaderText = "Название препарата";
            this.названиеПрепаратаDataGridViewTextBoxColumn.Name = "названиеПрепаратаDataGridViewTextBoxColumn";
            this.названиеПрепаратаDataGridViewTextBoxColumn.Width = 150;
            // 
            // дозировкаDataGridViewTextBoxColumn
            // 
            this.дозировкаDataGridViewTextBoxColumn.DataPropertyName = "Дозировка";
            this.дозировкаDataGridViewTextBoxColumn.HeaderText = "Дозировка";
            this.дозировкаDataGridViewTextBoxColumn.Name = "дозировкаDataGridViewTextBoxColumn";
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "Отпускается";
            this.Column1.DataSource = this.отпускЛекарствBindingSource;
            this.Column1.DisplayMember = "Отпускается";
            this.Column1.HeaderText = "Отпускается";
            this.Column1.Name = "Column1";
            this.Column1.ValueMember = "Код";
            this.Column1.Width = 200;
            // 
            // отпускЛекарствBindingSource
            // 
            this.отпускЛекарствBindingSource.DataMember = "Отпуск лекарств";
            this.отпускЛекарствBindingSource.DataSource = this.даза_банных11DataSet;
            // 
            // даза_банных11DataSet
            // 
            this.даза_банных11DataSet.DataSetName = "Даза_банных11DataSet";
            this.даза_банных11DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // колвоDataGridViewTextBoxColumn
            // 
            this.колвоDataGridViewTextBoxColumn.DataPropertyName = "Кол-во";
            this.колвоDataGridViewTextBoxColumn.HeaderText = "Кол-во";
            this.колвоDataGridViewTextBoxColumn.Name = "колвоDataGridViewTextBoxColumn";
            // 
            // срокГодностиDataGridViewTextBoxColumn
            // 
            this.срокГодностиDataGridViewTextBoxColumn.DataPropertyName = "Срок годности";
            this.срокГодностиDataGridViewTextBoxColumn.HeaderText = "Срок годности";
            this.срокГодностиDataGridViewTextBoxColumn.Name = "срокГодностиDataGridViewTextBoxColumn";
            // 
            // ценаDataGridViewTextBoxColumn
            // 
            this.ценаDataGridViewTextBoxColumn.DataPropertyName = "Цена";
            this.ценаDataGridViewTextBoxColumn.HeaderText = "Цена";
            this.ценаDataGridViewTextBoxColumn.Name = "ценаDataGridViewTextBoxColumn";
            // 
            // Column2
            // 
            this.Column2.DataPropertyName = "Примечания";
            this.Column2.DataSource = this.типПрепаратаBindingSource;
            this.Column2.DisplayMember = "тип";
            this.Column2.HeaderText = "Примечания";
            this.Column2.Name = "Column2";
            this.Column2.ValueMember = "Код";
            this.Column2.Width = 440;
            // 
            // типПрепаратаBindingSource
            // 
            this.типПрепаратаBindingSource.DataMember = "Тип препарата";
            this.типПрепаратаBindingSource.DataSource = this.даза_банных11DataSet;
            // 
            // медикаментыBindingSource
            // 
            this.медикаментыBindingSource.DataMember = "Медикаменты";
            this.медикаментыBindingSource.DataSource = this.даза_банных11DataSet;
            // 
            // медикаментыTableAdapter
            // 
            this.медикаментыTableAdapter.ClearBeforeFill = true;
            // 
            // отпуск_лекарствTableAdapter
            // 
            this.отпуск_лекарствTableAdapter.ClearBeforeFill = true;
            // 
            // тип_препаратаTableAdapter
            // 
            this.тип_препаратаTableAdapter.ClearBeforeFill = true;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button1.Location = new System.Drawing.Point(467, 433);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(102, 56);
            this.button1.TabIndex = 1;
            this.button1.Text = "Добавить";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button2.Location = new System.Drawing.Point(576, 433);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(102, 56);
            this.button2.TabIndex = 2;
            this.button2.Text = "Обновить";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button3.Location = new System.Drawing.Point(685, 433);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(102, 56);
            this.button3.TabIndex = 3;
            this.button3.Text = "Удалить";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click_1);
            // 
            // даза_банныхDataSet
            // 
            this.даза_банныхDataSet.DataSetName = "Даза_банныхDataSet";
            this.даза_банныхDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // медикаментыBindingSource1
            // 
            this.медикаментыBindingSource1.DataMember = "Медикаменты";
            this.медикаментыBindingSource1.DataSource = this.даза_банныхDataSet;
            // 
            // медикаментыTableAdapter1
            // 
            this.медикаментыTableAdapter1.ClearBeforeFill = true;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1350, 501);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form2";
            this.Text = "Медикаменты";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form2_FormClosing);
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.отпускЛекарствBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.даза_банных11DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.типПрепаратаBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.медикаментыBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.даза_банныхDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.медикаментыBindingSource1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private Даза_банных11DataSet даза_банных11DataSet;
        private System.Windows.Forms.BindingSource медикаментыBindingSource;
        private Даза_банных11DataSetTableAdapters.МедикаментыTableAdapter медикаментыTableAdapter;
        private System.Windows.Forms.BindingSource отпускЛекарствBindingSource;
        private Даза_банных11DataSetTableAdapters.Отпуск_лекарствTableAdapter отпуск_лекарствTableAdapter;
        private System.Windows.Forms.BindingSource типПрепаратаBindingSource;
        private Даза_банных11DataSetTableAdapters.Тип_препаратаTableAdapter тип_препаратаTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn названиеПрепаратаDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn дозировкаDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewComboBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn колвоDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn срокГодностиDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ценаDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewComboBoxColumn Column2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private Даза_банных11DataSet даза_банныхDataSet;
        private System.Windows.Forms.BindingSource медикаментыBindingSource1;
        private Даза_банных11DataSetTableAdapters.МедикаментыTableAdapter медикаментыTableAdapter1;
    }
}