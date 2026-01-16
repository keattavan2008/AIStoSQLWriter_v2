namespace AIStoSQLWriter_v2
{
    partial class MainForm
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
            btnSetToken = new Button();
            txtDatasource = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtContext = new TextBox();
            label3 = new Label();
            txtSQLServer = new TextBox();
            label4 = new Label();
            txtDataAPIUrl = new TextBox();
            btnExtract = new Button();
            labelDataAPIStatus = new Label();
            loggerListBox = new ListBox();
            chkSubscribe = new CheckBox();
            btnExtractAll = new Button();
            label5 = new Label();
            txtDatabase = new TextBox();
            btnClear = new Button();
            btnNtlmAuth = new Button();
            SuspendLayout();
            // 
            // btnSetToken
            // 
            btnSetToken.Location = new Point(417, 8);
            btnSetToken.Name = "btnSetToken";
            btnSetToken.Size = new Size(136, 28);
            btnSetToken.TabIndex = 0;
            btnSetToken.Text = "Connect access token";
            btnSetToken.UseVisualStyleBackColor = true;
            btnSetToken.Click += btnSetToken_Click;
            // 
            // txtDatasource
            // 
            txtDatasource.Location = new Point(103, 119);
            txtDatasource.Name = "txtDatasource";
            txtDatasource.Size = new Size(266, 23);
            txtDatasource.TabIndex = 1;
            txtDatasource.Text = "APS42";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 122);
            label1.Name = "label1";
            label1.Size = new Size(66, 15);
            label1.TabIndex = 2;
            label1.Text = "Datasource";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 151);
            label2.Name = "label2";
            label2.Size = new Size(34, 15);
            label2.TabIndex = 4;
            label2.Text = "Table";
            // 
            // txtContext
            // 
            txtContext.Location = new Point(103, 148);
            txtContext.Name = "txtContext";
            txtContext.Size = new Size(266, 23);
            txtContext.TabIndex = 3;
            txtContext.Text = "A150";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 53);
            label3.Name = "label3";
            label3.Size = new Size(63, 15);
            label3.TabIndex = 8;
            label3.Text = "SQL Server";
            // 
            // txtSQLServer
            // 
            txtSQLServer.Location = new Point(103, 50);
            txtSQLServer.Name = "txtSQLServer";
            txtSQLServer.Size = new Size(166, 23);
            txtSQLServer.TabIndex = 7;
            txtSQLServer.Text = "SEMALL11699\\SQLEXPRESS";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(17, 15);
            label4.Name = "label4";
            label4.Size = new Size(59, 15);
            label4.TabIndex = 6;
            label4.Text = "AIS Server";
            // 
            // txtDataAPIUrl
            // 
            txtDataAPIUrl.Location = new Point(103, 12);
            txtDataAPIUrl.Name = "txtDataAPIUrl";
            txtDataAPIUrl.Size = new Size(255, 23);
            txtDataAPIUrl.TabIndex = 5;
            txtDataAPIUrl.Text = "https://eu.ais.connect.aveva.com/data";
            // 
            // btnExtract
            // 
            btnExtract.Location = new Point(375, 148);
            btnExtract.Name = "btnExtract";
            btnExtract.Size = new Size(178, 23);
            btnExtract.TabIndex = 9;
            btnExtract.Text = "Extract latest data for table";
            btnExtract.UseVisualStyleBackColor = true;
            btnExtract.Click += btnExtract_Click;
            // 
            // labelDataAPIStatus
            // 
            labelDataAPIStatus.AutoSize = true;
            labelDataAPIStatus.Location = new Point(364, 15);
            labelDataAPIStatus.Name = "labelDataAPIStatus";
            labelDataAPIStatus.Size = new Size(39, 15);
            labelDataAPIStatus.TabIndex = 10;
            labelDataAPIStatus.Text = "Status";
            // 
            // loggerListBox
            // 
            loggerListBox.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            loggerListBox.FormattingEnabled = true;
            loggerListBox.HorizontalScrollbar = true;
            loggerListBox.ItemHeight = 15;
            loggerListBox.Location = new Point(17, 203);
            loggerListBox.Name = "loggerListBox";
            loggerListBox.Size = new Size(536, 139);
            loggerListBox.TabIndex = 12;
            // 
            // chkSubscribe
            // 
            chkSubscribe.AutoSize = true;
            chkSubscribe.Location = new Point(378, 123);
            chkSubscribe.Name = "chkSubscribe";
            chkSubscribe.Size = new Size(77, 19);
            chkSubscribe.TabIndex = 13;
            chkSubscribe.Text = "Subscribe";
            chkSubscribe.UseVisualStyleBackColor = true;
            chkSubscribe.CheckedChanged += chkSubscribe_CheckedChanged;
            // 
            // btnExtractAll
            // 
            btnExtractAll.Location = new Point(375, 174);
            btnExtractAll.Name = "btnExtractAll";
            btnExtractAll.Size = new Size(178, 23);
            btnExtractAll.TabIndex = 14;
            btnExtractAll.Text = "Extract all tables to SQL";
            btnExtractAll.UseVisualStyleBackColor = true;
            btnExtractAll.Visible = false;
            btnExtractAll.Click += btnExtractAll_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(17, 82);
            label5.Name = "label5";
            label5.Size = new Size(79, 15);
            label5.TabIndex = 16;
            label5.Text = "SQL Database";
            // 
            // txtDatabase
            // 
            txtDatabase.Location = new Point(103, 79);
            txtDatabase.Name = "txtDatabase";
            txtDatabase.Size = new Size(166, 23);
            txtDatabase.TabIndex = 15;
            txtDatabase.Text = "jnydb";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(17, 179);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(73, 21);
            btnClear.TabIndex = 17;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnNtlmAuth
            // 
            btnNtlmAuth.Location = new Point(417, 40);
            btnNtlmAuth.Name = "btnNtlmAuth";
            btnNtlmAuth.Size = new Size(136, 28);
            btnNtlmAuth.TabIndex = 18;
            btnNtlmAuth.Text = "NTLM auth";
            btnNtlmAuth.UseVisualStyleBackColor = true;
            btnNtlmAuth.Click += btnNtlmAuth_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(570, 370);
            Controls.Add(btnNtlmAuth);
            Controls.Add(btnClear);
            Controls.Add(label5);
            Controls.Add(txtDatabase);
            Controls.Add(btnExtractAll);
            Controls.Add(chkSubscribe);
            Controls.Add(loggerListBox);
            Controls.Add(labelDataAPIStatus);
            Controls.Add(btnExtract);
            Controls.Add(label3);
            Controls.Add(txtSQLServer);
            Controls.Add(label4);
            Controls.Add(txtDataAPIUrl);
            Controls.Add(label2);
            Controls.Add(txtContext);
            Controls.Add(label1);
            Controls.Add(txtDatasource);
            Controls.Add(btnSetToken);
            Name = "MainForm";
            Text = "AIS to SQL extractor";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSetToken;
        private TextBox txtDatasource;
        private Label label1;
        private Label label2;
        private TextBox txtContext;
        private Label label3;
        private TextBox txtSQLServer;
        private Label label4;
        private TextBox txtDataAPIUrl;
        private Button btnExtract;
        private Label labelDataAPIStatus;
        private ListBox loggerListBox;
        private CheckBox chkSubscribe;
        private Button btnExtractAll;
        private Label label5;
        private TextBox txtDatabase;
        private Button btnClear;
        private Button btnNtlmAuth;
    }
}
