namespace WinFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            btnAdd = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            dgvFilms = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtTitle = new TextBox();
            txtAuthor = new TextBox();
            txtYear = new TextBox();
            btnSearch = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvFilms).BeginInit();
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(30, 155);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(110, 40);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Добавить";
            btnAdd.Click += btnAdd_Click_1;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(290, 155);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 40);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Удалить";
            btnDelete.Click += btnDelete_Click_1;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(160, 155);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(110, 40);
            btnUpdate.TabIndex = 1;
            btnUpdate.Text = "Редактировать";
            btnUpdate.Click += btnUpdate_Click_1;
            // 
            // dgvFilms
            // 
            dgvFilms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFilms.Dock = DockStyle.Bottom;
            dgvFilms.Location = new Point(0, 240);
            dgvFilms.Name = "dgvFilms";
            dgvFilms.Size = new Size(804, 281);
            dgvFilms.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 55);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 5;
            label1.Text = "Название:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 85);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 6;
            label2.Text = "Автор:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 115);
            label3.Name = "label3";
            label3.Size = new Size(29, 15);
            label3.TabIndex = 7;
            label3.Text = "Год:";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(120, 52);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(420, 23);
            txtTitle.TabIndex = 8;
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(120, 82);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(420, 23);
            txtAuthor.TabIndex = 9;
            // 
            // txtYear
            // 
            txtYear.Location = new Point(120, 112);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(100, 23);
            txtYear.TabIndex = 10;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(571, 77);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 28);
            btnSearch.TabIndex = 12;
            btnSearch.Text = "Найти";
            btnSearch.Click += btnSearch_Click_1;
            // 
            // button1
            // 
            button1.Location = new Point(677, 78);
            button1.Name = "button1";
            button1.Size = new Size(100, 28);
            button1.TabIndex = 13;
            button1.Text = "Очистить";
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(804, 521);
            Controls.Add(button1);
            Controls.Add(btnSearch);
            Controls.Add(txtYear);
            Controls.Add(txtAuthor);
            Controls.Add(txtTitle);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvFilms);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            MinimumSize = new Size(820, 560);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Фильмы — База данных";
            ((System.ComponentModel.ISupportInitialize)dgvFilms).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.DataGridView dgvFilms;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.TextBox txtAuthor;
        private System.Windows.Forms.TextBox txtYear;
        private System.Windows.Forms.Button btnSearch;
        private Button button1;
    }
}