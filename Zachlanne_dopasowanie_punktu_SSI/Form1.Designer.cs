namespace Zachlanne_dopasowanie_punktu_SSI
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
            RTB1 = new RichTextBox();
            cbMapaTestowa = new ComboBox();
            label1 = new Label();
            pbMapaTestowa = new PictureBox();
            pbMapaWzorcowa = new PictureBox();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)pbMapaTestowa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbMapaWzorcowa).BeginInit();
            SuspendLayout();
            // 
            // RTB1
            // 
            RTB1.Location = new Point(36, 341);
            RTB1.Name = "RTB1";
            RTB1.Size = new Size(566, 57);
            RTB1.TabIndex = 0;
            RTB1.Text = "";
            // 
            // cbMapaTestowa
            // 
            cbMapaTestowa.FormattingEnabled = true;
            cbMapaTestowa.Location = new Point(181, 22);
            cbMapaTestowa.Name = "cbMapaTestowa";
            cbMapaTestowa.Size = new Size(114, 23);
            cbMapaTestowa.TabIndex = 1;
            cbMapaTestowa.SelectedIndexChanged += cbMapaTestowa_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 25);
            label1.Name = "label1";
            label1.Size = new Size(154, 15);
            label1.TabIndex = 2;
            label1.Text = "Wybierz bitmapę (testową) :";
            // 
            // pbMapaTestowa
            // 
            pbMapaTestowa.BackColor = SystemColors.ControlLightLight;
            pbMapaTestowa.BorderStyle = BorderStyle.FixedSingle;
            pbMapaTestowa.Location = new Point(42, 79);
            pbMapaTestowa.Name = "pbMapaTestowa";
            pbMapaTestowa.Size = new Size(253, 236);
            pbMapaTestowa.SizeMode = PictureBoxSizeMode.Zoom;
            pbMapaTestowa.TabIndex = 3;
            pbMapaTestowa.TabStop = false;
            // 
            // pbMapaWzorcowa
            // 
            pbMapaWzorcowa.BackColor = SystemColors.ControlLightLight;
            pbMapaWzorcowa.BorderStyle = BorderStyle.FixedSingle;
            pbMapaWzorcowa.Location = new Point(350, 79);
            pbMapaWzorcowa.Name = "pbMapaWzorcowa";
            pbMapaWzorcowa.Size = new Size(252, 236);
            pbMapaWzorcowa.SizeMode = PictureBoxSizeMode.Zoom;
            pbMapaWzorcowa.TabIndex = 4;
            pbMapaWzorcowa.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(117, 61);
            label2.Name = "label2";
            label2.Size = new Size(84, 15);
            label2.TabIndex = 5;
            label2.Text = "Mapa testowa:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(425, 61);
            label3.Name = "label3";
            label3.Size = new Size(96, 15);
            label3.TabIndex = 6;
            label3.Text = "Mapa wzorcowa:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(656, 410);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(pbMapaWzorcowa);
            Controls.Add(pbMapaTestowa);
            Controls.Add(label1);
            Controls.Add(cbMapaTestowa);
            Controls.Add(RTB1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pbMapaTestowa).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbMapaWzorcowa).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox RTB1;
        private ComboBox cbMapaTestowa;
        private Label label1;
        private PictureBox pbMapaTestowa;
        private PictureBox pbMapaWzorcowa;
        private Label label2;
        private Label label3;
    }
}
