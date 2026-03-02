namespace SshBackupApp
{
    partial class MainForm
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

        private void InitializeComponent()
        {
            serverAddressTextBox = new TextBox();
            usernameTextBox = new TextBox();
            passwordTextBox = new TextBox();
            destinationTextBox = new TextBox();
            backupButton = new Button();
            diskComboBox = new ComboBox();
            refreshDisksButton = new Button();
            progressLabel = new Label();
            selectSavePathButton = new Button();
            label1 = new Label();
            linkLabel1 = new LinkLabel();
            label2 = new Label();
            SuspendLayout();
            // 
            // serverAddressTextBox
            // 
            serverAddressTextBox.Location = new Point(14, 14);
            serverAddressTextBox.Margin = new Padding(4, 3, 4, 3);
            serverAddressTextBox.Name = "serverAddressTextBox";
            serverAddressTextBox.PlaceholderText = "Adresa serveru";
            serverAddressTextBox.Size = new Size(303, 23);
            serverAddressTextBox.TabIndex = 0;
            // 
            // usernameTextBox
            // 
            usernameTextBox.Location = new Point(14, 44);
            usernameTextBox.Margin = new Padding(4, 3, 4, 3);
            usernameTextBox.Name = "usernameTextBox";
            usernameTextBox.PlaceholderText = "Uživatelské jméno";
            usernameTextBox.Size = new Size(303, 23);
            usernameTextBox.TabIndex = 1;
            // 
            // passwordTextBox
            // 
            passwordTextBox.Location = new Point(14, 74);
            passwordTextBox.Margin = new Padding(4, 3, 4, 3);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.PlaceholderText = "Heslo";
            passwordTextBox.Size = new Size(303, 23);
            passwordTextBox.TabIndex = 2;
            passwordTextBox.UseSystemPasswordChar = true;
            // 
            // destinationTextBox
            // 
            destinationTextBox.Location = new Point(14, 132);
            destinationTextBox.Margin = new Padding(4, 3, 4, 3);
            destinationTextBox.Name = "destinationTextBox";
            destinationTextBox.PlaceholderText = "Cesta pro uložení zálohy";
            destinationTextBox.Size = new Size(209, 23);
            destinationTextBox.TabIndex = 3;
            // 
            // backupButton
            // 
            backupButton.Location = new Point(14, 161);
            backupButton.Margin = new Padding(4, 3, 4, 3);
            backupButton.Name = "backupButton";
            backupButton.Size = new Size(303, 27);
            backupButton.TabIndex = 8;
            backupButton.Text = "Zahájit zálohování";
            backupButton.UseVisualStyleBackColor = true;
            backupButton.Click += backupButton_Click;
            // 
            // diskComboBox
            // 
            diskComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            diskComboBox.FormattingEnabled = true;
            diskComboBox.Location = new Point(14, 103);
            diskComboBox.Margin = new Padding(4, 3, 4, 3);
            diskComboBox.Name = "diskComboBox";
            diskComboBox.Size = new Size(209, 23);
            diskComboBox.TabIndex = 4;
            // 
            // refreshDisksButton
            // 
            refreshDisksButton.Location = new Point(231, 103);
            refreshDisksButton.Margin = new Padding(4, 3, 4, 3);
            refreshDisksButton.Name = "refreshDisksButton";
            refreshDisksButton.Size = new Size(88, 23);
            refreshDisksButton.TabIndex = 5;
            refreshDisksButton.Text = "Načíst disky";
            refreshDisksButton.UseVisualStyleBackColor = true;
            refreshDisksButton.Click += refreshDisksButton_Click;
            // 
            // progressLabel
            // 
            progressLabel.AutoSize = true;
            progressLabel.Location = new Point(13, 204);
            progressLabel.Margin = new Padding(4, 0, 4, 0);
            progressLabel.Name = "progressLabel";
            progressLabel.Size = new Size(10, 15);
            progressLabel.TabIndex = 7;
            progressLabel.Text = " ";
            // 
            // selectSavePathButton
            // 
            selectSavePathButton.Location = new Point(231, 132);
            selectSavePathButton.Margin = new Padding(4, 3, 4, 3);
            selectSavePathButton.Name = "selectSavePathButton";
            selectSavePathButton.Size = new Size(88, 23);
            selectSavePathButton.TabIndex = 6;
            selectSavePathButton.Text = "Vybrat cestu";
            selectSavePathButton.UseVisualStyleBackColor = true;
            selectSavePathButton.Click += selectSavePathButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 226);
            label1.Name = "label1";
            label1.Size = new Size(64, 15);
            label1.TabIndex = 9;
            label1.Text = "Created by";
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Location = new Point(72, 226);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(68, 15);
            linkLabel1.TabIndex = 10;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "oris-core.cz";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(260, 226);
            label2.Name = "label2";
            label2.Size = new Size(61, 15);
            label2.TabIndex = 11;
            label2.Text = "verze 1.0.0";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(333, 250);
            Controls.Add(label2);
            Controls.Add(linkLabel1);
            Controls.Add(label1);
            Controls.Add(selectSavePathButton);
            Controls.Add(backupButton);
            Controls.Add(progressLabel);
            Controls.Add(refreshDisksButton);
            Controls.Add(diskComboBox);
            Controls.Add(destinationTextBox);
            Controls.Add(passwordTextBox);
            Controls.Add(usernameTextBox);
            Controls.Add(serverAddressTextBox);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "MainForm";
            Text = "SSH Záloha disků";
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.TextBox serverAddressTextBox;
        private System.Windows.Forms.TextBox usernameTextBox;
        private System.Windows.Forms.TextBox passwordTextBox;
        private System.Windows.Forms.TextBox destinationTextBox;
        private System.Windows.Forms.ComboBox diskComboBox;
        private System.Windows.Forms.Button refreshDisksButton;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label progressLabel;
        private System.Windows.Forms.Button backupButton;
        private System.Windows.Forms.Button selectSavePathButton;
        private Label label1;
        private LinkLabel linkLabel1;
        private Label label2;
    }
}
