namespace Assignment1Digital_Library
{
    partial class DigitalLibraryForm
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
            dataGridViewParent = new DataGridView();
            dataGridViewChild = new DataGridView();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            txtBookID = new TextBox();
            txtUserID = new TextBox();
            dtpBorrowDate = new DateTimePicker();
            dtpReturnDate = new DateTimePicker();
            lblBorrowDate = new Label();
            lblReturnDate = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewParent).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewChild).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewParent
            // 
            dataGridViewParent.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewParent.Location = new Point(45, 39);
            dataGridViewParent.Name = "dataGridViewParent";
            dataGridViewParent.RowHeadersWidth = 51;
            dataGridViewParent.Size = new Size(643, 224);
            dataGridViewParent.TabIndex = 0;
            // 
            // dataGridViewChild
            // 
            dataGridViewChild.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewChild.Location = new Point(45, 317);
            dataGridViewChild.Name = "dataGridViewChild";
            dataGridViewChild.RowHeadersWidth = 51;
            dataGridViewChild.Size = new Size(643, 244);
            dataGridViewChild.TabIndex = 1;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(1063, 93);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(326, 79);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Click to ADD a New Borrowing Record";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(1063, 221);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(326, 87);
            btnUpdate.TabIndex = 3;
            btnUpdate.Text = "Click to UPDATE an Existing Borrowing Record ";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(1063, 374);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(326, 86);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Click to DELETE a Borrowing Record";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // txtBookID
            // 
            txtBookID.Location = new Point(805, 166);
            txtBookID.Name = "txtBookID";
            txtBookID.Size = new Size(147, 27);
            txtBookID.TabIndex = 5;
            txtBookID.Text = "Introduce Book ID";
            // 
            // txtUserID
            // 
            txtUserID.Location = new Point(805, 93);
            txtUserID.Name = "txtUserID";
            txtUserID.Size = new Size(147, 27);
            txtUserID.TabIndex = 6;
            txtUserID.Text = "Introduce User ID";
            // 
            // dtpBorrowDate
            // 
            dtpBorrowDate.Location = new Point(795, 356);
            dtpBorrowDate.Name = "dtpBorrowDate";
            dtpBorrowDate.Size = new Size(250, 27);
            dtpBorrowDate.TabIndex = 7;
            // 
            // dtpReturnDate
            // 
            dtpReturnDate.Location = new Point(795, 491);
            dtpReturnDate.Name = "dtpReturnDate";
            dtpReturnDate.Size = new Size(250, 27);
            dtpReturnDate.TabIndex = 8;
            // 
            // lblBorrowDate
            // 
            lblBorrowDate.AutoSize = true;
            lblBorrowDate.Location = new Point(795, 288);
            lblBorrowDate.Name = "lblBorrowDate";
            lblBorrowDate.Size = new Size(117, 20);
            lblBorrowDate.TabIndex = 9;
            lblBorrowDate.Text = "Borrowing Date:";
            // 
            // lblReturnDate
            // 
            lblReturnDate.AutoSize = true;
            lblReturnDate.Location = new Point(795, 450);
            lblReturnDate.Name = "lblReturnDate";
            lblReturnDate.Size = new Size(91, 20);
            lblReturnDate.TabIndex = 10;
            lblReturnDate.Text = "Return Date:";
            // 
            // DigitalLibraryForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.LibraryImage;
            ClientSize = new Size(1495, 519);
            Controls.Add(lblReturnDate);
            Controls.Add(lblBorrowDate);
            Controls.Add(dtpReturnDate);
            Controls.Add(dtpBorrowDate);
            Controls.Add(txtUserID);
            Controls.Add(txtBookID);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(dataGridViewChild);
            Controls.Add(dataGridViewParent);
            Name = "DigitalLibraryForm";
            Text = "DigitalLibraryForm";
            Load += DigitalLibraryForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewParent).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewChild).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewParent;
        private DataGridView dataGridViewChild;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private TextBox txtBookID;
        private TextBox txtUserID;
        private DateTimePicker dtpBorrowDate;
        private DateTimePicker dtpReturnDate;
        private Label lblBorrowDate;
        private Label lblReturnDate;
    }
}
