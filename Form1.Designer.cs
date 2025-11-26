namespace TCP_Server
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
            label1 = new Label();
            txtIP = new TextBox();
            label2 = new Label();
            txtPort = new TextBox();
            btnConnect = new Button();
            richTextBox1 = new RichTextBox();
            listBox1 = new ListBox();
            txtMessage = new TextBox();
            btnSendMessage = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(17, 15);
            label1.TabIndex = 0;
            label1.Text = "IP";
            // 
            // txtIP
            // 
            txtIP.Location = new Point(12, 27);
            txtIP.Name = "txtIP";
            txtIP.Size = new Size(227, 23);
            txtIP.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(245, 9);
            label2.Name = "label2";
            label2.Size = new Size(29, 15);
            label2.TabIndex = 2;
            label2.Text = "Port";
            // 
            // txtPort
            // 
            txtPort.Location = new Point(245, 27);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(120, 23);
            txtPort.TabIndex = 3;
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(371, 12);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(144, 37);
            btnConnect.TabIndex = 4;
            btnConnect.Text = "Server connect";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(12, 56);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(559, 349);
            richTextBox1.TabIndex = 5;
            richTextBox1.Text = "";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(577, 56);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(211, 349);
            listBox1.TabIndex = 6;
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(12, 411);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(678, 23);
            txtMessage.TabIndex = 7;
            // 
            // btnSendMessage
            // 
            btnSendMessage.Location = new Point(696, 410);
            btnSendMessage.Name = "btnSendMessage";
            btnSendMessage.Size = new Size(92, 23);
            btnSendMessage.TabIndex = 8;
            btnSendMessage.Text = "Send";
            btnSendMessage.UseVisualStyleBackColor = true;
            btnSendMessage.Click += btnSendMessage_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 443);
            Controls.Add(btnSendMessage);
            Controls.Add(txtMessage);
            Controls.Add(listBox1);
            Controls.Add(richTextBox1);
            Controls.Add(btnConnect);
            Controls.Add(txtPort);
            Controls.Add(label2);
            Controls.Add(txtIP);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtIP;
        private Label label2;
        private TextBox txtPort;
        private Button btnConnect;
        private RichTextBox richTextBox1;
        private ListBox listBox1;
        private TextBox txtMessage;
        private Button btnSendMessage;
    }
}
