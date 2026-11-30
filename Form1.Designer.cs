namespace BankAccountsApp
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
            OwnerLabel = new Label();
            AmountLabel = new Label();
            OwnerTxt = new TextBox();
            AmountNum = new NumericUpDown();
            BankAccountsGrid = new DataGridView();
            DepositBtn = new Button();
            WithdrawBtn = new Button();
            CreateAccountBtn = new Button();
            InterestRateLabel = new Label();
            InterestRateNum = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)AmountNum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)BankAccountsGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)InterestRateNum).BeginInit();
            SuspendLayout();
            // 
            // OwnerLabel
            // 
            OwnerLabel.AutoSize = true;
            OwnerLabel.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            OwnerLabel.Location = new Point(24, 45);
            OwnerLabel.Name = "OwnerLabel";
            OwnerLabel.Size = new Size(120, 45);
            OwnerLabel.TabIndex = 0;
            OwnerLabel.Text = "Owner:";
            // 
            // AmountLabel
            // 
            AmountLabel.AutoSize = true;
            AmountLabel.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AmountLabel.Location = new Point(24, 305);
            AmountLabel.Name = "AmountLabel";
            AmountLabel.Size = new Size(142, 45);
            AmountLabel.TabIndex = 1;
            AmountLabel.Text = "Amount:";
            // 
            // OwnerTxt
            // 
            OwnerTxt.Location = new Point(236, 58);
            OwnerTxt.Name = "OwnerTxt";
            OwnerTxt.Size = new Size(190, 31);
            OwnerTxt.TabIndex = 2;
            // 
            // AmountNum
            // 
            AmountNum.Location = new Point(246, 319);
            AmountNum.Maximum = new decimal(new int[] { 1410065407, 2, 0, 0 });
            AmountNum.Minimum = new decimal(new int[] { 1410065407, 2, 0, int.MinValue });
            AmountNum.Name = "AmountNum";
            AmountNum.Size = new Size(180, 31);
            AmountNum.TabIndex = 3;
            // 
            // BankAccountsGrid
            // 
            BankAccountsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            BankAccountsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            BankAccountsGrid.Location = new Point(468, 54);
            BankAccountsGrid.Name = "BankAccountsGrid";
            BankAccountsGrid.RowHeadersWidth = 62;
            BankAccountsGrid.Size = new Size(585, 267);
            BankAccountsGrid.TabIndex = 4;
            // 
            // DepositBtn
            // 
            DepositBtn.Location = new Point(559, 355);
            DepositBtn.Name = "DepositBtn";
            DepositBtn.Size = new Size(189, 53);
            DepositBtn.TabIndex = 5;
            DepositBtn.Text = "Deposit";
            DepositBtn.UseVisualStyleBackColor = true;
            DepositBtn.Click += DepositBtn_Click;
            // 
            // WithdrawBtn
            // 
            WithdrawBtn.Location = new Point(790, 355);
            WithdrawBtn.Name = "WithdrawBtn";
            WithdrawBtn.Size = new Size(189, 53);
            WithdrawBtn.TabIndex = 6;
            WithdrawBtn.Text = "Withdraw";
            WithdrawBtn.UseVisualStyleBackColor = true;
            WithdrawBtn.Click += WithdrawBtn_Click;
            // 
            // CreateAccountBtn
            // 
            CreateAccountBtn.Location = new Point(236, 201);
            CreateAccountBtn.Name = "CreateAccountBtn";
            CreateAccountBtn.Size = new Size(189, 53);
            CreateAccountBtn.TabIndex = 7;
            CreateAccountBtn.Text = "Create Account";
            CreateAccountBtn.UseVisualStyleBackColor = true;
            CreateAccountBtn.Click += CreateAccountBtn_Click;
            // 
            // InterestRateLabel
            // 
            InterestRateLabel.AutoSize = true;
            InterestRateLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            InterestRateLabel.Location = new Point(24, 135);
            InterestRateLabel.Name = "InterestRateLabel";
            InterestRateLabel.Size = new Size(189, 32);
            InterestRateLabel.TabIndex = 8;
            InterestRateLabel.Text = "Interest Rate (%)";
            InterestRateLabel.Click += label1_Click;
            // 
            // InterestRateNum
            // 
            InterestRateNum.Location = new Point(236, 139);
            InterestRateNum.Name = "InterestRateNum";
            InterestRateNum.Size = new Size(180, 31);
            InterestRateNum.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1080, 463);
            Controls.Add(InterestRateNum);
            Controls.Add(InterestRateLabel);
            Controls.Add(CreateAccountBtn);
            Controls.Add(WithdrawBtn);
            Controls.Add(DepositBtn);
            Controls.Add(BankAccountsGrid);
            Controls.Add(AmountNum);
            Controls.Add(OwnerTxt);
            Controls.Add(AmountLabel);
            Controls.Add(OwnerLabel);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)AmountNum).EndInit();
            ((System.ComponentModel.ISupportInitialize)BankAccountsGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)InterestRateNum).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label OwnerLabel;
        private Label AmountLabel;
        private TextBox OwnerTxt;
        private NumericUpDown AmountNum;
        private DataGridView BankAccountsGrid;
        //private Button button1;
        private Button WithdrawBtn;
        private Button DepositBtn;
        private Button CreateAccountBtn;
        private Label InterestRateLabel;
        private NumericUpDown InterestRateNum;
    }
}
