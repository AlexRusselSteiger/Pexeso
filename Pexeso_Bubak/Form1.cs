using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Pexeso_Bubak
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            this.DoubleBuffered = true;
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
            labelyCisel = new Label[] { L1, L2, L3, L4, L5, L6, L7, L8, L9, L10, L11, L12, L13, L14, L15, L16, L17, L18 };
            NastavStav(STAV.START);
        }

        enum STAV
        {
            START, HRA, JEDNA, DVA, VYHRA
        }
        STAV stav;

        const int N = 6;
        int PocetViditelnychDvojic = (N*N)/2;
        Button prvniKarta;
        Button druhaKarta;
        int PocetTahu = 0;
        int nejlepsiSkore = 999; //verim vam, ze to zvladnete za mene :)
        Label[] labelyCisel;

        void SmazKarticky()
        {
            for (int i = this.Controls.Count - 1; i >= 0; i--)
            {
                Control c = this.Controls[i];
                if (c is Button && c.Tag != null)
                {
                    this.Controls.Remove(c);
                    c.Dispose();
                }
            }
        }
        void AktualizujSkore()
        {
            int CelkemDvojic = (N * N) / 2;
            int uhadnute = CelkemDvojic - PocetViditelnychDvojic;
            LPocet_Tahu.Text = "Počet tahů: " + PocetTahu.ToString();
            LPocet_uhadnutych.Text = uhadnute.ToString() + "/" + CelkemDvojic.ToString();
        }

        void RestartujSkore()
        {
            foreach (Label l in labelyCisel)
            {
                l.BackColor = SystemColors.ActiveBorder;
            }
            PocetTahu = 0;
            PocetViditelnychDvojic = (N * N) / 2;
            AktualizujSkore();
        }
        void VytvorKarticky()
        {
            SmazKarticky();
            RestartujSkore();

            int sx = 200;
            int sy = 150;

            int CelkovaSirkaMrizky = N * sx;
            int CelkovaVyskaMrizky = N * sy;

            int LevyOkraj = (ClientRectangle.Width - CelkovaSirkaMrizky) / 2;
            int HorniOkraj = (ClientRectangle.Height - CelkovaVyskaMrizky) / 2;

            List<int> balicek = new List<int>();
            for (int i = 1; i <= (N * N) / 2; i++)
            {
                balicek.Add(i);
                balicek.Add(i);
            }

            Random rnd = new Random();

            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    Button b = new Button();
                    b.Width = sx;
                    b.Height = sy;
                    b.Font = new Font("Comic Sans MS", 12, FontStyle.Bold);
                    b.Left = LevyOkraj + i * sx;
                    b.Top = HorniOkraj + j * sy;

                    b.Text = "THE BEST PEXESO";

                    int tagKarticky = rnd.Next(balicek.Count);
                    b.Tag = balicek[tagKarticky];
                    balicek.RemoveAt(tagKarticky);

                    b.Parent = this;
                    b.Click += KLYK;
                }
            }
        }

        private void KLYK(object sender, EventArgs e)
        {
            Button b = (Button)sender;

            if (b.Text != "THE BEST PEXESO" && stav != STAV.DVA)
            {
                return;
            }

            switch (stav)
            {
                case STAV.HRA:
                    b.Text = b.Tag.ToString();
                    prvniKarta = b;
                    b.BackColor = Color.LightSkyBlue;
                    NastavStav(STAV.JEDNA);
                    break;

                case STAV.JEDNA:
                    if (b == prvniKarta) return;
                    b.Text = b.Tag.ToString();
                    druhaKarta = b;
                    if (prvniKarta.Tag.ToString() == druhaKarta.Tag.ToString())
                    {
                        prvniKarta.BackColor = Color.Green;
                        druhaKarta.BackColor = Color.Green;
                    }
                    else
                    {
                        b.BackColor = Color.LightSkyBlue;
                    }
                    NastavStav(STAV.DVA);
                    break;

                case STAV.DVA:
                    if (prvniKarta.Tag.ToString() == druhaKarta.Tag.ToString())
                    {
                        int cislo = Convert.ToInt32(prvniKarta.Tag);
                        labelyCisel[cislo - 1].BackColor = Color.Green;
                        prvniKarta.Visible = false;
                        druhaKarta.Visible = false;
                        PocetViditelnychDvojic -= 1;
                        PocetTahu += 1;
                        AktualizujSkore();
                        if (PocetViditelnychDvojic == 0)
                        {
                            NastavStav(STAV.VYHRA);
                            return;
                        }
                    }
                    else
                    {
                        prvniKarta.BackColor = SystemColors.Control;
                        druhaKarta.BackColor = SystemColors.Control;
                        prvniKarta.Text = "THE BEST PEXESO";
                        druhaKarta.Text = "THE BEST PEXESO";
                        PocetTahu += 1;
                        AktualizujSkore();
                    }

                    NastavStav(STAV.HRA);

                    if (b.Visible == true && b.Text == "THE BEST PEXESO")
                    {
                        b.Text = b.Tag.ToString();
                        prvniKarta = b;
                        b.BackColor = Color.LightSkyBlue;
                        NastavStav(STAV.JEDNA);
                    }
                    break;
            }
        }

        void NastavStav(STAV novyStav)
        {
            switch (novyStav)
            {
                case STAV.START:
                    SmazKarticky();
                    PCisla.Visible = false;
                    LTheBest.Visible = true;
                    LDobraPrace.Visible = false;
                    LNejlepsi.Visible = true;
                    LPocet_Tahu.Visible = false;
                    LPocet_uhadnutych.Visible = false;
                    BNova_Hra.Visible = false;
                    BReset.Visible = false;
                    BStart.Visible = true;
                    break;

                case STAV.HRA:
                    if (stav == STAV.START || stav == STAV.VYHRA)
                    {
                        VytvorKarticky();
                    }
                    PCisla.Visible = true;
                    LTheBest.Visible = false;
                    LDobraPrace.Visible = false;
                    LNejlepsi.Visible = false;
                    LPocet_Tahu.Visible = true;
                    LPocet_uhadnutych.Visible = true;
                    BNova_Hra.Visible = false;
                    BReset.Visible = false;
                    BStart.Visible = false;
                    break;

                case STAV.JEDNA:
                    PCisla.Visible = true;
                    LTheBest.Visible = false;
                    LDobraPrace.Visible = false;
                    LNejlepsi.Visible = false;
                    LPocet_Tahu.Visible = true;
                    LPocet_uhadnutych.Visible = true;
                    BNova_Hra.Visible = false;
                    BReset.Visible = true;
                    BStart.Visible = false;
                    break;

                case STAV.DVA:
                    PCisla.Visible = true;
                    LTheBest.Visible = false;
                    LDobraPrace.Visible = false;
                    LNejlepsi.Visible = false;
                    LPocet_Tahu.Visible = true;
                    LPocet_uhadnutych.Visible = true;
                    BNova_Hra.Visible = false;
                    BReset.Visible = true;
                    BStart.Visible = false;
                    break;

                case STAV.VYHRA:
                    if (PocetTahu < nejlepsiSkore)
                    {
                        nejlepsiSkore = PocetTahu;
                        LNejlepsi.Text = "Nejlepší skóre: " + nejlepsiSkore.ToString();
                    }
                    PCisla.Visible = true;
                    LTheBest.Visible = false;
                    LDobraPrace.Visible = true;
                    LNejlepsi.Visible = true;
                    LPocet_Tahu.Visible = true;
                    LPocet_uhadnutych.Visible = true;
                    BNova_Hra.Visible = true;
                    BReset.Visible = false;
                    BStart.Visible = false;
                    break;
            }
            stav = novyStav;
        }

        private void BStart_Click(object sender, EventArgs e)
        {
            NastavStav(STAV.HRA);
        }

        private void BReset_Click(object sender, EventArgs e)
        {
            DialogResult odpoved = MessageBox.Show("Určitě chcete hru resetovat?", "Potvrzení resetu", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (odpoved == DialogResult.Yes)
            {
                NastavStav(STAV.START);
            }
        }

        private void BNova_Hra_Click(object sender, EventArgs e)
        {
            NastavStav(STAV.HRA);
        }

        private void L1_Click(object sender, EventArgs e)
        {

        }

        private void L2_Click(object sender, EventArgs e)
        {

        }

        private void L10_Click(object sender, EventArgs e)
        {

        }

        private void L4_Click(object sender, EventArgs e)
        {

        }

        private void Pcisla_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}