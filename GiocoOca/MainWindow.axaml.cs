using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using Avalonia;
using Avalonia.Layout;
using Avalonia.Media;
namespace GiocoOca;

public partial class MainWindow : Window
{

    private CTabellone t = new CTabellone();
    private Border[] caselle = new Border[64];

    private TextBlock pedina1 = new TextBlock { Text = "1", Foreground = Brushes.Red, FontWeight = FontWeight.Bold, FontSize = 18, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Bottom };
    private TextBlock pedina2 = new TextBlock { Text = "2", Foreground = Brushes.Blue, FontWeight = FontWeight.Bold, FontSize = 18, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom };
    public MainWindow()
    {
        InitializeComponent();
        CreaTabellone();
        CreaPedine();
        AggiornaPedina();
        t.Messaggio += StampaMessaggio;
        t.Fine += FinePartita;
    }

    private void CreaPedine()
    {
        GrigliaTabellone.Children.Add(pedina1);
        GrigliaTabellone.Children.Add(pedina2);
    }
    private void CreaTabellone()
    {
        for (int i = 0; i <= 63; i++)
        {
            TextBlock txt = new TextBlock();
            txt.Text = i.ToString();
            txt.HorizontalAlignment = HorizontalAlignment.Center;
            txt.VerticalAlignment = VerticalAlignment.Center;
            txt.Foreground = Brushes.Black;
            Border b = new Border();
            b.Child = txt;
            b.BorderBrush = Brushes.Gray;
            b.BorderThickness = new Thickness(1);
            b.Background = Brushes.LightGray;

            int riga = i / 8;
            int colonna = i % 8;
            Grid.SetRow(b, riga);
            Grid.SetColumn(b, colonna);
            GrigliaTabellone.Children.Add(b);
            caselle[i] = b;
        }
    }
    private void OnLancia(object? sender, RoutedEventArgs e)
    {
        t.Lancio();
        if (t.turnog1 == true)
        {
            TxtTurno.Text = "Turno: giocatore 2";
        }
        else
        {
            TxtTurno.Text = "Turno: giocatore 1";
        }


        TxtDadi.Text = $"Dadi: {t.ultimoLancio}";
        AggiornaPedina();
    }

    private void StampaMessaggio(string testo)
    {
        TxtLog.Text += "\n" + testo + "\n";
    }

    private void FinePartita(object? sender, EventArgs e)
    {

        BtnLancia.IsEnabled = false;
    }
    private void AggiornaPedina()
    {
        Grid.SetRow(pedina1, t.cont1 / 8);
        Grid.SetColumn(pedina1, t.cont1 % 8);

        Grid.SetRow(pedina2, t.cont2 / 8);
        Grid.SetColumn(pedina2, t.cont2 % 8);
    }
}