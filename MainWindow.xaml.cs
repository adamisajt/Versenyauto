using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Versenyauto
{
    public partial class MainWindow : Window
    {
        double min_beeres_mp = 3.0;
        double max_beeres_mp = 7.0;

        Random veletlen = new();
        double[] sebessegek = new double[4];
        bool[] befutott = new bool[4];
        double[] befutas_ido = new double[4];
        List<int> helyezesek = new();

        Stopwatch verseny_stopper = new();
        double utolso_beert_ido = 0.0;

        private const double auto4_lepes = 20;

        public MainWindow()
        {
            InitializeComponent();
            alaphelyzet_beallitasa();
        }

        private void indit_gomb_Click(object sender, RoutedEventArgs e)
        {
            alaphelyzet_beallitasa(reset_eredmeny: true);

            double cel_x = Canvas.GetLeft(celvonal);
            double[] start_x = new double[4]
            {
                Canvas.GetLeft(auto1_gomb),
                Canvas.GetLeft(auto2_gomb),
                Canvas.GetLeft(auto3_gomb),
                Canvas.GetLeft(auto4_gomb)
            };
            double auto_szelesseg = auto1_gomb.Width;

            for (int i = 0; i < 4; i++)
            {
                double tavolsag = (cel_x - auto_szelesseg) - start_x[i];
                double cel_mp = min_beeres_mp + veletlen.NextDouble() * (max_beeres_mp - min_beeres_mp);
                sebessegek[i] = tavolsag / cel_mp;
                befutott[i] = false;
                befutas_ido[i] = -1;
            }

            helyezesek.Clear();
            eredmeny_lista.Items.Clear();

            indit_gomb.IsEnabled = false;
            auto4_leptet_gomb.IsEnabled = true;

            verseny_stopper = Stopwatch.StartNew();
            utolso_beert_ido = 0.0;
            CompositionTarget.Rendering += versenyzes;
        }

        private void versenyzes(object? sender, EventArgs e)
        {
            double eltelt = verseny_stopper.Elapsed.TotalSeconds;
            double eltelt_ido = eltelt - utolso_beert_ido;
            utolso_beert_ido = eltelt;

            eltelt_szoveg.Text = $"{eltelt:F2} s";

            double cel_x = Canvas.GetLeft(celvonal);
            double auto_szelesseg = auto1_gomb.Width;

            Button[] autok = { auto1_gomb, auto2_gomb, auto3_gomb, auto4_gomb };

            for (int i = 0; i < 4; i++)
            {
                if (befutott[i])
                {
                    continue;
                }

                Button auto = autok[i];

                double bal = Canvas.GetLeft(auto);
                double uj_bal = bal + sebessegek[i] * eltelt_ido;

                if (uj_bal + auto_szelesseg >= cel_x)
                {
                    uj_bal = cel_x - auto_szelesseg;
                    befutott[i] = true;
                    befutas_ido[i] = eltelt;
                    helyezesek.Add(i);

                    int hely = helyezesek.Count;
                    eredmeny_lista.Items.Add($"{hely}. auto {i + 1} — {eltelt:F2} s");
                }

                Canvas.SetLeft(auto, uj_bal);
            }

            if (helyezesek.Count == 4)
            {
                CompositionTarget.Rendering -= versenyzes;
                verseny_stopper.Stop();
                indit_gomb.IsEnabled = true;
                auto4_leptet_gomb.IsEnabled = false;
            }
        }

        private void alaphelyzet_beallitasa(bool reset_eredmeny = false)
        {
            Canvas.SetLeft(auto1_gomb, 10);
            Canvas.SetLeft(auto2_gomb, 10);
            Canvas.SetLeft(auto3_gomb, 10);
            Canvas.SetLeft(auto4_gomb, 10);

            for (int i = 0; i < 4; i++)
            {
                sebessegek[i] = 0;
                befutott[i] = false;
                befutas_ido[i] = -1;
            }

            helyezesek.Clear();
            if (reset_eredmeny)
            {
                eredmeny_lista.Items.Clear();
            }

            verseny_stopper.Reset();
            utolso_beert_ido = 0.0;
            eltelt_szoveg.Text = "0,00 s";

            indit_gomb.IsEnabled = true;
            auto4_leptet_gomb.IsEnabled = true;
        }

        private void auto4_leptet_gomb_Click(object sender, RoutedEventArgs e)
        {
            double cel_x = Canvas.GetLeft(celvonal);
            double auto_szelesseg = auto1_gomb.Width;

            double bal = Canvas.GetLeft(auto4_gomb);
            double uj_bal = bal + auto4_lepes;

            if (uj_bal + auto_szelesseg >= cel_x)
            {
                uj_bal = cel_x - auto_szelesseg;
            }

            Canvas.SetLeft(auto4_gomb, uj_bal);
        }
    }
}
