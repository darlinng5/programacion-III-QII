namespace WinFormsApp1.Views
{
    partial class Customer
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
            Id = new Label();
            txt_id = new TextBox();
            label1 = new Label();
            txt_name = new TextBox();
            label2 = new Label();
            txt_lastName = new TextBox();
            btn_save = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // Id
            // 
            Id.AutoSize = true;
            Id.Location = new Point(208, 49);
            Id.Name = "Id";
            Id.Size = new Size(22, 20);
            Id.TabIndex = 0;
            Id.Text = "Id";
            Id.Click += label1_Click;
            // 
            // txt_id
            // 
            txt_id.Location = new Point(274, 46);
            txt_id.Name = "txt_id";
            txt_id.Size = new Size(125, 27);
            txt_id.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(180, 86);
            label1.Name = "label1";
            label1.Size = new Size(64, 20);
            label1.TabIndex = 2;
            label1.Text = "Nombre";
            // 
            // txt_name
            // 
            txt_name.Location = new Point(274, 83);
            txt_name.Name = "txt_name";
            txt_name.Size = new Size(125, 27);
            txt_name.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(191, 124);
            label2.Name = "label2";
            label2.Size = new Size(66, 20);
            label2.TabIndex = 4;
            label2.Text = "Apellido";
            // 
            // txt_lastName
            // 
            txt_lastName.Location = new Point(274, 117);
            txt_lastName.Name = "txt_lastName";
            txt_lastName.Size = new Size(125, 27);
            txt_lastName.TabIndex = 5;
            // 
            // btn_save
            // 
            btn_save.Location = new Point(249, 169);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(150, 29);
            btn_save.TabIndex = 6;
            btn_save.Text = "Guardar";
            btn_save.UseVisualStyleBackColor = true;
            btn_save.Click += btn_save_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(74, 233);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(736, 188);
            dataGridView1.TabIndex = 7;
            // 
            // Customer
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(937, 450);
            Controls.Add(dataGridView1);
            Controls.Add(btn_save);
            Controls.Add(txt_lastName);
            Controls.Add(label2);
            Controls.Add(txt_name);
            Controls.Add(label1);
            Controls.Add(txt_id);
            Controls.Add(Id);
            Name = "Customer";
            Text = "Customer";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Id;
        private TextBox txt_id;
        private Label label1;
        private TextBox txt_name;
        private Label label2;
        private TextBox txt_lastName;
        private Button btn_save;
        private DataGridView dataGridView1;
    }
}