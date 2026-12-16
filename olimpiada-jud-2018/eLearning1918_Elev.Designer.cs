namespace olimpiada_jud_2018
{
    partial class eLearning1918_Elev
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
            this.tabElev = new System.Windows.Forms.TabControl();
            this.tabTeste = new System.Windows.Forms.TabPage();
            this.pnl4 = new System.Windows.Forms.Panel();
            this.grpVar4 = new System.Windows.Forms.GroupBox();
            this.rd6 = new System.Windows.Forms.RadioButton();
            this.rd5 = new System.Windows.Forms.RadioButton();
            this.pnl3 = new System.Windows.Forms.Panel();
            this.grpVar3 = new System.Windows.Forms.GroupBox();
            this.cb4 = new System.Windows.Forms.CheckBox();
            this.cb2 = new System.Windows.Forms.CheckBox();
            this.cb3 = new System.Windows.Forms.CheckBox();
            this.cb1 = new System.Windows.Forms.CheckBox();
            this.pnl1 = new System.Windows.Forms.Panel();
            this.lblRaspunde = new System.Windows.Forms.Label();
            this.txtRaspunde = new System.Windows.Forms.TextBox();
            this.pnl2 = new System.Windows.Forms.Panel();
            this.grpVar2 = new System.Windows.Forms.GroupBox();
            this.rd4 = new System.Windows.Forms.RadioButton();
            this.rd3 = new System.Windows.Forms.RadioButton();
            this.rd2 = new System.Windows.Forms.RadioButton();
            this.rd1 = new System.Windows.Forms.RadioButton();
            this.txtEnunt = new System.Windows.Forms.TextBox();
            this.btnUrmatorul = new System.Windows.Forms.Button();
            this.btnRaspuns = new System.Windows.Forms.Button();
            this.lblTipItem = new System.Windows.Forms.Label();
            this.lblPunctaj = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.tabCarnetNote = new System.Windows.Forms.TabPage();
            this.btnPrint = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lblNume = new System.Windows.Forms.Label();
            this.tabGrafic = new System.Windows.Forms.TabPage();
            this.tabElev.SuspendLayout();
            this.tabTeste.SuspendLayout();
            this.pnl4.SuspendLayout();
            this.grpVar4.SuspendLayout();
            this.pnl3.SuspendLayout();
            this.grpVar3.SuspendLayout();
            this.pnl1.SuspendLayout();
            this.pnl2.SuspendLayout();
            this.grpVar2.SuspendLayout();
            this.tabCarnetNote.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // tabElev
            // 
            this.tabElev.Controls.Add(this.tabTeste);
            this.tabElev.Controls.Add(this.tabCarnetNote);
            this.tabElev.Controls.Add(this.tabGrafic);
            this.tabElev.Location = new System.Drawing.Point(25, 57);
            this.tabElev.Name = "tabElev";
            this.tabElev.SelectedIndex = 0;
            this.tabElev.Size = new System.Drawing.Size(673, 457);
            this.tabElev.TabIndex = 1;
            // 
            // tabTeste
            // 
            this.tabTeste.Controls.Add(this.pnl3);
            this.tabTeste.Controls.Add(this.pnl4);
            this.tabTeste.Controls.Add(this.pnl1);
            this.tabTeste.Controls.Add(this.pnl2);
            this.tabTeste.Controls.Add(this.txtEnunt);
            this.tabTeste.Controls.Add(this.btnUrmatorul);
            this.tabTeste.Controls.Add(this.btnRaspuns);
            this.tabTeste.Controls.Add(this.lblTipItem);
            this.tabTeste.Controls.Add(this.lblPunctaj);
            this.tabTeste.Controls.Add(this.btnStart);
            this.tabTeste.Location = new System.Drawing.Point(4, 24);
            this.tabTeste.Name = "tabTeste";
            this.tabTeste.Padding = new System.Windows.Forms.Padding(3);
            this.tabTeste.Size = new System.Drawing.Size(665, 429);
            this.tabTeste.TabIndex = 0;
            this.tabTeste.Text = "Teste";
            this.tabTeste.UseVisualStyleBackColor = true;
            // 
            // pnl4
            // 
            this.pnl4.Controls.Add(this.grpVar4);
            this.pnl4.Location = new System.Drawing.Point(29, 169);
            this.pnl4.Name = "pnl4";
            this.pnl4.Size = new System.Drawing.Size(340, 163);
            this.pnl4.TabIndex = 14;
            this.pnl4.Visible = false;
            // 
            // grpVar4
            // 
            this.grpVar4.Controls.Add(this.rd6);
            this.grpVar4.Controls.Add(this.rd5);
            this.grpVar4.Location = new System.Drawing.Point(14, 19);
            this.grpVar4.Name = "grpVar4";
            this.grpVar4.Size = new System.Drawing.Size(192, 117);
            this.grpVar4.TabIndex = 2;
            this.grpVar4.TabStop = false;
            this.grpVar4.Text = "Variante";
            // 
            // rd6
            // 
            this.rd6.AutoSize = true;
            this.rd6.Location = new System.Drawing.Point(22, 72);
            this.rd6.Name = "rd6";
            this.rd6.Size = new System.Drawing.Size(48, 19);
            this.rd6.TabIndex = 1;
            this.rd6.TabStop = true;
            this.rd6.Text = "Fals";
            this.rd6.UseVisualStyleBackColor = true;
            this.rd6.CheckedChanged += new System.EventHandler(this.Varianta_CheckedChanged);
            // 
            // rd5
            // 
            this.rd5.AutoSize = true;
            this.rd5.Location = new System.Drawing.Point(22, 33);
            this.rd5.Name = "rd5";
            this.rd5.Size = new System.Drawing.Size(74, 19);
            this.rd5.TabIndex = 0;
            this.rd5.TabStop = true;
            this.rd5.Text = "Adevarat";
            this.rd5.UseVisualStyleBackColor = true;
            this.rd5.CheckedChanged += new System.EventHandler(this.Varianta_CheckedChanged);
            // 
            // pnl3
            // 
            this.pnl3.Controls.Add(this.grpVar3);
            this.pnl3.Location = new System.Drawing.Point(29, 169);
            this.pnl3.Name = "pnl3";
            this.pnl3.Size = new System.Drawing.Size(423, 234);
            this.pnl3.TabIndex = 13;
            this.pnl3.Visible = false;
            // 
            // grpVar3
            // 
            this.grpVar3.Controls.Add(this.cb4);
            this.grpVar3.Controls.Add(this.cb2);
            this.grpVar3.Controls.Add(this.cb3);
            this.grpVar3.Controls.Add(this.cb1);
            this.grpVar3.Location = new System.Drawing.Point(13, 22);
            this.grpVar3.Name = "grpVar3";
            this.grpVar3.Size = new System.Drawing.Size(375, 204);
            this.grpVar3.TabIndex = 4;
            this.grpVar3.TabStop = false;
            this.grpVar3.Text = "groupBox1";
            // 
            // cb4
            // 
            this.cb4.AutoSize = true;
            this.cb4.Location = new System.Drawing.Point(6, 150);
            this.cb4.Name = "cb4";
            this.cb4.Size = new System.Drawing.Size(84, 19);
            this.cb4.TabIndex = 3;
            this.cb4.Text = "checkBox4";
            this.cb4.UseVisualStyleBackColor = true;
            this.cb4.CheckedChanged += new System.EventHandler(this.Varianta_CheckedChanged);
            // 
            // cb2
            // 
            this.cb2.AutoSize = true;
            this.cb2.Location = new System.Drawing.Point(6, 66);
            this.cb2.Name = "cb2";
            this.cb2.Size = new System.Drawing.Size(84, 19);
            this.cb2.TabIndex = 2;
            this.cb2.Text = "checkBox3";
            this.cb2.UseVisualStyleBackColor = true;
            this.cb2.CheckedChanged += new System.EventHandler(this.Varianta_CheckedChanged);
            // 
            // cb3
            // 
            this.cb3.AutoSize = true;
            this.cb3.Location = new System.Drawing.Point(6, 107);
            this.cb3.Name = "cb3";
            this.cb3.Size = new System.Drawing.Size(84, 19);
            this.cb3.TabIndex = 1;
            this.cb3.Text = "checkBox2";
            this.cb3.UseVisualStyleBackColor = true;
            this.cb3.CheckedChanged += new System.EventHandler(this.Varianta_CheckedChanged);
            // 
            // cb1
            // 
            this.cb1.AutoSize = true;
            this.cb1.Location = new System.Drawing.Point(6, 25);
            this.cb1.Name = "cb1";
            this.cb1.Size = new System.Drawing.Size(84, 19);
            this.cb1.TabIndex = 0;
            this.cb1.Text = "checkBox1";
            this.cb1.UseVisualStyleBackColor = true;
            this.cb1.CheckedChanged += new System.EventHandler(this.Varianta_CheckedChanged);
            // 
            // pnl1
            // 
            this.pnl1.Controls.Add(this.lblRaspunde);
            this.pnl1.Controls.Add(this.txtRaspunde);
            this.pnl1.Location = new System.Drawing.Point(29, 170);
            this.pnl1.Name = "pnl1";
            this.pnl1.Size = new System.Drawing.Size(351, 186);
            this.pnl1.TabIndex = 12;
            this.pnl1.Visible = false;
            // 
            // lblRaspunde
            // 
            this.lblRaspunde.AutoSize = true;
            this.lblRaspunde.Location = new System.Drawing.Point(2, 41);
            this.lblRaspunde.Name = "lblRaspunde";
            this.lblRaspunde.Size = new System.Drawing.Size(54, 15);
            this.lblRaspunde.TabIndex = 11;
            this.lblRaspunde.Text = "Raspuns";
            // 
            // txtRaspunde
            // 
            this.txtRaspunde.Location = new System.Drawing.Point(76, 33);
            this.txtRaspunde.Name = "txtRaspunde";
            this.txtRaspunde.Size = new System.Drawing.Size(257, 23);
            this.txtRaspunde.TabIndex = 11;
            this.txtRaspunde.TextChanged += new System.EventHandler(this.Varianta_CheckedChanged);
            // 
            // pnl2
            // 
            this.pnl2.Controls.Add(this.grpVar2);
            this.pnl2.Location = new System.Drawing.Point(31, 169);
            this.pnl2.Name = "pnl2";
            this.pnl2.Size = new System.Drawing.Size(424, 190);
            this.pnl2.TabIndex = 11;
            this.pnl2.Visible = false;
            // 
            // grpVar2
            // 
            this.grpVar2.Controls.Add(this.rd4);
            this.grpVar2.Controls.Add(this.rd3);
            this.grpVar2.Controls.Add(this.rd2);
            this.grpVar2.Controls.Add(this.rd1);
            this.grpVar2.Enabled = false;
            this.grpVar2.Location = new System.Drawing.Point(3, 15);
            this.grpVar2.Name = "grpVar2";
            this.grpVar2.Size = new System.Drawing.Size(382, 140);
            this.grpVar2.TabIndex = 9;
            this.grpVar2.TabStop = false;
            this.grpVar2.Text = "Variante";
            // 
            // rd4
            // 
            this.rd4.AutoSize = true;
            this.rd4.Location = new System.Drawing.Point(216, 85);
            this.rd4.Name = "rd4";
            this.rd4.Size = new System.Drawing.Size(98, 19);
            this.rd4.TabIndex = 8;
            this.rd4.TabStop = true;
            this.rd4.Text = "radioButton4";
            this.rd4.UseVisualStyleBackColor = true;
            this.rd4.CheckedChanged += new System.EventHandler(this.Varianta_CheckedChanged);
            // 
            // rd3
            // 
            this.rd3.AutoSize = true;
            this.rd3.Location = new System.Drawing.Point(216, 34);
            this.rd3.Name = "rd3";
            this.rd3.Size = new System.Drawing.Size(98, 19);
            this.rd3.TabIndex = 7;
            this.rd3.TabStop = true;
            this.rd3.Text = "radioButton3";
            this.rd3.UseVisualStyleBackColor = true;
            this.rd3.CheckedChanged += new System.EventHandler(this.Varianta_CheckedChanged);
            // 
            // rd2
            // 
            this.rd2.AutoSize = true;
            this.rd2.Location = new System.Drawing.Point(21, 85);
            this.rd2.Name = "rd2";
            this.rd2.Size = new System.Drawing.Size(98, 19);
            this.rd2.TabIndex = 6;
            this.rd2.TabStop = true;
            this.rd2.Text = "radioButton2";
            this.rd2.UseVisualStyleBackColor = true;
            this.rd2.CheckedChanged += new System.EventHandler(this.Varianta_CheckedChanged);
            // 
            // rd1
            // 
            this.rd1.AutoSize = true;
            this.rd1.Location = new System.Drawing.Point(21, 34);
            this.rd1.Name = "rd1";
            this.rd1.Size = new System.Drawing.Size(98, 19);
            this.rd1.TabIndex = 5;
            this.rd1.TabStop = true;
            this.rd1.Text = "radioButton1";
            this.rd1.UseVisualStyleBackColor = true;
            this.rd1.CheckedChanged += new System.EventHandler(this.Varianta_CheckedChanged);
            // 
            // txtEnunt
            // 
            this.txtEnunt.BackColor = System.Drawing.Color.White;
            this.txtEnunt.Location = new System.Drawing.Point(121, 71);
            this.txtEnunt.Multiline = true;
            this.txtEnunt.Name = "txtEnunt";
            this.txtEnunt.ReadOnly = true;
            this.txtEnunt.Size = new System.Drawing.Size(510, 68);
            this.txtEnunt.TabIndex = 10;
            // 
            // btnUrmatorul
            // 
            this.btnUrmatorul.Enabled = false;
            this.btnUrmatorul.Location = new System.Drawing.Point(519, 289);
            this.btnUrmatorul.Name = "btnUrmatorul";
            this.btnUrmatorul.Size = new System.Drawing.Size(112, 34);
            this.btnUrmatorul.TabIndex = 4;
            this.btnUrmatorul.Text = "Urmatorul";
            this.btnUrmatorul.UseVisualStyleBackColor = true;
            this.btnUrmatorul.Click += new System.EventHandler(this.btnUrmatorul_Click);
            // 
            // btnRaspuns
            // 
            this.btnRaspuns.Enabled = false;
            this.btnRaspuns.Location = new System.Drawing.Point(519, 238);
            this.btnRaspuns.Name = "btnRaspuns";
            this.btnRaspuns.Size = new System.Drawing.Size(112, 34);
            this.btnRaspuns.TabIndex = 3;
            this.btnRaspuns.Text = "Raspunde";
            this.btnRaspuns.UseVisualStyleBackColor = true;
            this.btnRaspuns.Click += new System.EventHandler(this.btnRaspuns_Click);
            // 
            // lblTipItem
            // 
            this.lblTipItem.AutoSize = true;
            this.lblTipItem.Location = new System.Drawing.Point(28, 95);
            this.lblTipItem.Name = "lblTipItem";
            this.lblTipItem.Size = new System.Drawing.Size(70, 15);
            this.lblTipItem.TabIndex = 2;
            this.lblTipItem.Text = "Apasa start";
            // 
            // lblPunctaj
            // 
            this.lblPunctaj.AutoSize = true;
            this.lblPunctaj.Location = new System.Drawing.Point(36, 22);
            this.lblPunctaj.Name = "lblPunctaj";
            this.lblPunctaj.Size = new System.Drawing.Size(62, 15);
            this.lblPunctaj.TabIndex = 1;
            this.lblPunctaj.Text = "Punctaj: 1";
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(480, 19);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(112, 34);
            this.btnStart.TabIndex = 0;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // tabCarnetNote
            // 
            this.tabCarnetNote.Controls.Add(this.btnPrint);
            this.tabCarnetNote.Controls.Add(this.dataGridView1);
            this.tabCarnetNote.Controls.Add(this.lblNume);
            this.tabCarnetNote.Location = new System.Drawing.Point(4, 24);
            this.tabCarnetNote.Name = "tabCarnetNote";
            this.tabCarnetNote.Padding = new System.Windows.Forms.Padding(3);
            this.tabCarnetNote.Size = new System.Drawing.Size(665, 429);
            this.tabCarnetNote.TabIndex = 1;
            this.tabCarnetNote.Text = "Carnet de note";
            this.tabCarnetNote.UseVisualStyleBackColor = true;
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(48, 226);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(112, 34);
            this.btnPrint.TabIndex = 2;
            this.btnPrint.Text = "Print";
            this.btnPrint.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(38, 70);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(403, 138);
            this.dataGridView1.TabIndex = 1;
            // 
            // lblNume
            // 
            this.lblNume.AutoSize = true;
            this.lblNume.Location = new System.Drawing.Point(45, 24);
            this.lblNume.Name = "lblNume";
            this.lblNume.Size = new System.Drawing.Size(164, 15);
            this.lblNume.TabIndex = 0;
            this.lblNume.Text = "Carnetul de note al elevului: ";
            // 
            // tabGrafic
            // 
            this.tabGrafic.Location = new System.Drawing.Point(4, 24);
            this.tabGrafic.Name = "tabGrafic";
            this.tabGrafic.Padding = new System.Windows.Forms.Padding(3);
            this.tabGrafic.Size = new System.Drawing.Size(665, 429);
            this.tabGrafic.TabIndex = 2;
            this.tabGrafic.Text = "Grafic note";
            this.tabGrafic.UseVisualStyleBackColor = true;
            // 
            // eLearning1918_Elev
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PapayaWhip;
            this.ClientSize = new System.Drawing.Size(728, 541);
            this.Controls.Add(this.tabElev);
            this.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "eLearning1918_Elev";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "eLearning1918_Elev";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.eLearning1918_Elev_FormClosed);
            this.Load += new System.EventHandler(this.eLearning1918_Elev_Load);
            this.tabElev.ResumeLayout(false);
            this.tabTeste.ResumeLayout(false);
            this.tabTeste.PerformLayout();
            this.pnl4.ResumeLayout(false);
            this.grpVar4.ResumeLayout(false);
            this.grpVar4.PerformLayout();
            this.pnl3.ResumeLayout(false);
            this.grpVar3.ResumeLayout(false);
            this.grpVar3.PerformLayout();
            this.pnl1.ResumeLayout(false);
            this.pnl1.PerformLayout();
            this.pnl2.ResumeLayout(false);
            this.grpVar2.ResumeLayout(false);
            this.grpVar2.PerformLayout();
            this.tabCarnetNote.ResumeLayout(false);
            this.tabCarnetNote.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TabControl tabElev;
        private System.Windows.Forms.TabPage tabTeste;
        private System.Windows.Forms.TabPage tabCarnetNote;
        private System.Windows.Forms.TabPage tabGrafic;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnUrmatorul;
        private System.Windows.Forms.Button btnRaspuns;
        private System.Windows.Forms.Label lblTipItem;
        private System.Windows.Forms.Label lblPunctaj;
        private System.Windows.Forms.Label lblNume;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.RadioButton rd4;
        private System.Windows.Forms.RadioButton rd3;
        private System.Windows.Forms.RadioButton rd2;
        private System.Windows.Forms.RadioButton rd1;
        private System.Windows.Forms.GroupBox grpVar2;
        private System.Windows.Forms.TextBox txtEnunt;
        private System.Windows.Forms.Label lblRaspunde;
        private System.Windows.Forms.TextBox txtRaspunde;
        private System.Windows.Forms.Panel pnl2;
        private System.Windows.Forms.Panel pnl1;
        private System.Windows.Forms.Panel pnl3;
        private System.Windows.Forms.GroupBox grpVar3;
        private System.Windows.Forms.CheckBox cb4;
        private System.Windows.Forms.CheckBox cb2;
        private System.Windows.Forms.CheckBox cb3;
        private System.Windows.Forms.CheckBox cb1;
        private System.Windows.Forms.Panel pnl4;
        private System.Windows.Forms.GroupBox grpVar4;
        private System.Windows.Forms.RadioButton rd6;
        private System.Windows.Forms.RadioButton rd5;
    }
}