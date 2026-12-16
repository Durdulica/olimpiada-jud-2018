using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace olimpiada_jud_2018
{
    public partial class eLearning1918_Elev : Form
    {
        private readonly Random rnd = new Random();
        List<Item> itemi;
        List<Item> ramase = new List<Item>();
        Utilizator utilizator;
        Item curent;

        int scor, intrebariPuse;
        bool rundaPornita = false;

        public eLearning1918_Elev(Utilizator utilizator, List<Item> itemi)
        {
            InitializeComponent();
            this.utilizator = utilizator;
            this.itemi = itemi;
        }

        private void eLearning1918_Elev_Load(object sender, EventArgs e)
        {
            lblNume.Text += utilizator.NumePrenumeUtilizator;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                Close();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void iesireToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void carnetDeNoteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tabElev.SelectedTab = tabCarnetNote;
        }

        private void graficNoteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tabElev.SelectedTab = tabGrafic;
        }

        private void testeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tabElev.SelectedTab = tabTeste;
        }

        private void eLearning1918_Elev_FormClosed(object sender, FormClosedEventArgs e)
        {
            if(e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if(itemi.Count < 4)
            {
                MessageBox.Show("Sunt necesare cel putin 4 intrebari.", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            scor = 1;
            intrebariPuse = 0;
            ramase = new List<Item>(itemi);
            rundaPornita = true;
            btnStart.Enabled = false;
            ActualizeazaStare();
            IntrebareNoua();
        }

        private void ActualizeazaStare()
        {
            lblPunctaj.Text = "Punctaj: " + scor;
        }

        private void IntrebareNoua()
        {
            pnl4.Visible = false;
            pnl3.Visible = false;
            pnl2.Visible = false;
            pnl1.Visible = false;

            int i = rnd.Next(0, ramase.Count);
            curent = ramase[i];
            ramase.RemoveAt(i);
            intrebariPuse++;

            lblTipItem.Text = "Item nr. " + curent.TipItem.ToString();
            txtEnunt.Text = curent.EnuntItem;
            if(curent.TipItem == 1)
            {
                pnl1.Visible = true;
            }

            if(curent.TipItem == 2)
            {
                pnl2.Visible = true;
                rd1.Text = curent.RaspunsItem;
                rd2.Text = curent.Raspuns2Item;
                rd3.Text = curent.Raspuns3Item;
                rd4.Text = curent.Raspuns4Item;
                rd1.Checked = false;
                rd2.Checked = false;
                rd3.Checked = false;
                rd4.Checked = false;
                grpVar2.Enabled = true;
            }

            if(curent.TipItem == 3)
            {
                pnl3.Visible = true;
                cb1.Text = curent.RaspunsItem;
                cb2.Text = curent.Raspuns2Item;
                cb3.Text = curent.Raspuns3Item;
                cb4.Text = curent.Raspuns4Item;
                cb1.Checked = false;
                cb2.Checked = false;
                cb3.Checked = false;
                cb4.Checked = false;
                grpVar3.Enabled = true;
            }

            if(curent.TipItem == 4)
            {
                pnl4.Visible = true;
                pnl4.Show();
                pnl4.BringToFront();
                rd5.Checked = false;
                rd6.Checked = false;
                grpVar4.Enabled = true;
            }

            btnRaspuns.Enabled = false;
            btnUrmatorul.Enabled = false;
        }

        private void btnRaspuns_Click(object sender, EventArgs e)
        {
            if (curent.TipItem == 1)
            {
                if(txtRaspunde.Text == curent.RaspunsCorectItem)
                {
                    scor++;
                    MessageBox.Show("Corect!", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Gresit! Raspunsul este " + curent.RaspunsCorectItem + ".", "Quiz",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                txtRaspunde.Text = "";
            }

            if (curent.TipItem == 2)
            {
                RadioButton ales = rd1.Checked ? rd1 : rd2.Checked ? rd2 : rd3.Checked ? rd3 : rd4;
                if (ales.Name[ales.Name.Length - 1].ToString() == curent.RaspunsCorectItem)
                {
                    scor++;
                    MessageBox.Show("Corect!", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Gresit! Raspunsul este " + curent.RaspunsCorectItem + ".", "Quiz",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            if (curent.TipItem == 3) 
            {
                int rasp = Int32.Parse(curent.RaspunsCorectItem);
                
                while(rasp > 0)
                {
                    if(rasp % 10 == 1 && cb1.Checked == false)
                    {
                        MessageBox.Show("Gresit! Raspunsul este " + curent.RaspunsCorectItem + ".", "Quiz",
                           MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    }
                    if(rasp % 10 == 2  && cb2.Checked == false)
                    {
                        MessageBox.Show("Gresit! Raspunsul este " + curent.RaspunsCorectItem + ".", "Quiz",
                           MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    }
                    if(rasp % 10 == 3 && cb3.Checked == false)
                    {
                        MessageBox.Show("Gresit! Raspunsul este " + curent.RaspunsCorectItem + ".", "Quiz",
                           MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    }
                    if(rasp % 10 == 4 && cb4.Checked == false)
                    {
                        MessageBox.Show("Gresit! Raspunsul este " + curent.RaspunsCorectItem + ".", "Quiz",
                           MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    }

                    rasp /= 10;
                }

                if (rasp == 0)
                {
                    scor++;
                    MessageBox.Show("Corect!", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            if(curent.TipItem == 4)
            {
                RadioButton ales = rd5.Checked ? rd5 : rd6;
                if (rd5.Checked == true) 
                {
                    if (curent.RaspunsCorectItem == "1")
                    {
                        scor++;
                        MessageBox.Show("Corect!", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Gresit! Raspunsul este " + curent.RaspunsCorectItem + ".", "Quiz",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                
                if (rd6.Checked == true)
                {
                    if (curent.RaspunsCorectItem == "0")
                    {
                        scor++;
                        MessageBox.Show("Corect!", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Gresit! Raspunsul este " + curent.RaspunsCorectItem + ".", "Quiz",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                
            }

            btnRaspuns.Enabled = false;

            if(intrebariPuse == 9)
            {
                MessageBox.Show("Joc terminat. Nota: " + scor + ".", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnStart.Enabled = true;
                return;
            }
            btnUrmatorul.Enabled = true;
        }

        private void btnUrmatorul_Click(object sender, EventArgs e)
        {
            IntrebareNoua();
        }

        private void Varianta_CheckedChanged(object sender, EventArgs e)
        {
            btnRaspuns.Visible = true;
            btnRaspuns.Enabled = rd1.Checked || rd2.Checked || rd3.Checked || rd4.Checked || txtRaspunde.Text != null 
                || rd5.Checked || rd6.Checked || cb1.Checked || cb2.Checked || cb3.Checked || cb4.Checked;
        }
    }
}
