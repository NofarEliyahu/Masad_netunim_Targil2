namespace Targil_8_2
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
            dataGridView1 = new DataGridView();
            txtFilterPrice = new TextBox();
            btnFilter = new Button();
            btnCancelFilter = new Button();
            btnUpdateDB = new Button();
            grpDeleteItem = new GroupBox();
            btnDelete = new Button();
            txtDeleteCode = new TextBox();
            grpInsertItem = new GroupBox();
            txtPrice = new TextBox();
            txtDescription = new TextBox();
            btnInsert = new Button();
            txtName = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            grpDeleteItem.SuspendLayout();
            grpInsertItem.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(27, 29);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 49;
            dataGridView1.Size = new Size(558, 213);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // txtFilterPrice
            // 
            txtFilterPrice.Location = new Point(618, 38);
            txtFilterPrice.Name = "txtFilterPrice";
            txtFilterPrice.Size = new Size(155, 33);
            txtFilterPrice.TabIndex = 1;
            txtFilterPrice.Text = "Above the pricing";
            txtFilterPrice.TextChanged += txtFilterPrice_TextChanged;
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(698, 77);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(90, 70);
            btnFilter.TabIndex = 2;
            btnFilter.Text = "filter";
            btnFilter.UseVisualStyleBackColor = true;
            btnFilter.Click += btnFilter_Click;
            // 
            // btnCancelFilter
            // 
            btnCancelFilter.Location = new Point(602, 77);
            btnCancelFilter.Name = "btnCancelFilter";
            btnCancelFilter.Size = new Size(90, 70);
            btnCancelFilter.TabIndex = 3;
            btnCancelFilter.Text = "Cancel Filter";
            btnCancelFilter.UseVisualStyleBackColor = true;
            btnCancelFilter.Click += btnCancelFilter_Click;
            // 
            // btnUpdateDB
            // 
            btnUpdateDB.Location = new Point(591, 172);
            btnUpdateDB.Name = "btnUpdateDB";
            btnUpdateDB.Size = new Size(206, 70);
            btnUpdateDB.TabIndex = 6;
            btnUpdateDB.Text = "Update Data Base";
            btnUpdateDB.UseVisualStyleBackColor = true;
            btnUpdateDB.Click += btnUpdateDB_Click;
            // 
            // grpDeleteItem
            // 
            grpDeleteItem.Controls.Add(btnDelete);
            grpDeleteItem.Controls.Add(txtDeleteCode);
            grpDeleteItem.Location = new Point(27, 283);
            grpDeleteItem.Name = "grpDeleteItem";
            grpDeleteItem.Size = new Size(240, 120);
            grpDeleteItem.TabIndex = 7;
            grpDeleteItem.TabStop = false;
            grpDeleteItem.Text = " Delete Item";
            grpDeleteItem.Enter += groupBox1_Enter;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(77, 71);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(90, 28);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // txtDeleteCode
            // 
            txtDeleteCode.Location = new Point(77, 32);
            txtDeleteCode.Name = "txtDeleteCode";
            txtDeleteCode.Size = new Size(120, 33);
            txtDeleteCode.TabIndex = 0;
            txtDeleteCode.Text = "code";
            // 
            // grpInsertItem
            // 
            grpInsertItem.Controls.Add(txtPrice);
            grpInsertItem.Controls.Add(txtDescription);
            grpInsertItem.Controls.Add(btnInsert);
            grpInsertItem.Controls.Add(txtName);
            grpInsertItem.Location = new Point(273, 283);
            grpInsertItem.Name = "grpInsertItem";
            grpInsertItem.Size = new Size(469, 120);
            grpInsertItem.TabIndex = 8;
            grpInsertItem.TabStop = false;
            grpInsertItem.Text = " Insert Item";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(329, 32);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(120, 33);
            txtPrice.TabIndex = 3;
            txtPrice.Text = "price";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(203, 32);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(120, 33);
            txtDescription.TabIndex = 2;
            txtDescription.Text = "Description";
            txtDescription.TextChanged += textBox1_TextChanged;
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(165, 71);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(90, 28);
            btnInsert.TabIndex = 1;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // txtName
            // 
            txtName.Location = new Point(77, 32);
            txtName.Name = "txtName";
            txtName.Size = new Size(120, 33);
            txtName.TabIndex = 0;
            txtName.Text = "Name";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(grpInsertItem);
            Controls.Add(grpDeleteItem);
            Controls.Add(btnUpdateDB);
            Controls.Add(btnCancelFilter);
            Controls.Add(btnFilter);
            Controls.Add(txtFilterPrice);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            grpDeleteItem.ResumeLayout(false);
            grpDeleteItem.PerformLayout();
            grpInsertItem.ResumeLayout(false);
            grpInsertItem.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private TextBox txtFilterPrice;
        private Button btnFilter;
        private Button btnCancelFilter;
        private Button btnUpdateDB;
        private GroupBox grpDeleteItem;
        private TextBox txtDeleteCode;
        private Button btnDelete;
        private GroupBox grpInsertItem;
        private TextBox txtPrice;
        private TextBox txtDescription;
        private Button btnInsert;
        private TextBox txtName;
    }
}
