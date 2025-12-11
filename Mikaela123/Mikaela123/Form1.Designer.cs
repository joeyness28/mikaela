namespace Mikaela123
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridOrders = new DataGridView();
            panel1 = new Panel();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnAdd = new Button();
            panel2 = new Panel();
            cmbFood = new ComboBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtPrice = new TextBox();
            txtQuantity = new TextBox();
            txtName = new TextBox();
            panel3 = new Panel();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridOrders).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridOrders
            // 
            dataGridOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridOrders.Location = new Point(250, 136);
            dataGridOrders.Name = "dataGridOrders";
            dataGridOrders.Size = new Size(495, 274);
            dataGridOrders.TabIndex = 0;
            dataGridOrders.CellContentClick += dataGridOrders_CellContentClick;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightPink;
            panel1.Controls.Add(btnUpdate);
            panel1.Controls.Add(btnDelete);
            panel1.Controls.Add(btnAdd);
            panel1.Location = new Point(44, 305);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 105);
            panel1.TabIndex = 1;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(102, 59);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 0;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(21, 59);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 0;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(65, 30);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.MistyRose;
            panel2.Controls.Add(cmbFood);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(txtPrice);
            panel2.Controls.Add(txtQuantity);
            panel2.Controls.Add(txtName);
            panel2.Location = new Point(44, 135);
            panel2.Name = "panel2";
            panel2.Size = new Size(200, 164);
            panel2.TabIndex = 2;
            // 
            // cmbFood
            // 
            cmbFood.FormattingEnabled = true;
            cmbFood.Items.AddRange(new object[] { "Burger", "Pizza", "Lemon Juice", "Chicken Wings", "French Fries", "Sundae", "Spaghetti" });
            cmbFood.Location = new Point(111, 51);
            cmbFood.Name = "cmbFood";
            cmbFood.Size = new Size(75, 23);
            cmbFood.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(66, 117);
            label4.Name = "label4";
            label4.Size = new Size(33, 15);
            label4.TabIndex = 1;
            label4.Text = "Price";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(52, 88);
            label3.Name = "label3";
            label3.Size = new Size(53, 15);
            label3.TabIndex = 1;
            label3.Text = "Quantity";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(66, 59);
            label2.Name = "label2";
            label2.Size = new Size(34, 15);
            label2.TabIndex = 1;
            label2.Text = "Food";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 25);
            label1.Name = "label1";
            label1.Size = new Size(102, 15);
            label1.TabIndex = 1;
            label1.Text = "Customer's Name";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(111, 109);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(77, 23);
            txtPrice.TabIndex = 0;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(111, 80);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(77, 23);
            txtQuantity.TabIndex = 0;
            // 
            // txtName
            // 
            txtName.Location = new Point(111, 22);
            txtName.Name = "txtName";
            txtName.Size = new Size(77, 23);
            txtName.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Aquamarine;
            panel3.Controls.Add(label5);
            panel3.Location = new Point(44, 12);
            panel3.Name = "panel3";
            panel3.Size = new Size(701, 117);
            panel3.TabIndex = 2;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(3, 12);
            label5.Name = "label5";
            label5.Size = new Size(302, 32);
            label5.TabIndex = 1;
            label5.Text = "MIKAELA'S RESTAURANT";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(dataGridOrders);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridOrders).EndInit();
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridOrders;
        private Panel panel1;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnAdd;
        private Panel panel2;
        private Panel panel3;
        private Label label2;
        private Label label1;
        private TextBox txtPrice;
        private TextBox txtQuantity;
        private TextBox txtName;
        private ComboBox cmbFood;
        private Label label4;
        private Label label3;
        private Label label5;
    }
}
