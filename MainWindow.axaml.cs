using System;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace calk;

public partial class MainWindow : Window
{
    private double _pervoe4slo = 0;
    private double _vtoroe4slo = 0;
    private string _operator = "";
    private bool _o4istka = false;
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Vvod_4sla(object? sender, RoutedEventArgs e)
    {
        Button? button = sender as Button;

        if (button == null)
        {
            return;
        }

        string c4clo = button.Content?.ToString() ??"";

        if (Display.Text =="0" || _o4istka)
        {
            
            Display.Text = c4clo;
            _o4istka =false;
            
        }
        else
        {
            Display.Text+=c4clo;
        }
    }


    private void Prinat_(object? sender, RoutedEventArgs e)
    {
        Button? button = sender as Button;

        if (button == null)
        {
            return;
        }

        _pervoe4slo = Convert.ToDouble(Display.Text);
        _operator = button.Content?.ToString() ??"";
        _o4istka = true;

    }

    private void Matematica(object? sender, RoutedEventArgs e)
    {
        
        double _vtoroe4slo = Convert.ToDouble(Display.Text);

        double itogo = 0;


        if (_operator == "+")
        {
            itogo= _pervoe4slo + _vtoroe4slo;
        }
        else if (_operator == "-")
        {
            itogo= _pervoe4slo - _vtoroe4slo;
        }
        else if (_operator == "*")
        {
            itogo= _pervoe4slo * _vtoroe4slo;
        }
        else if (_operator == "/")
        {
            if (_vtoroe4slo == 0)
            {
                Display.Text = "Ты дурак";
                _o4istka =true;
                return;
            }
            else
            {
                itogo= _pervoe4slo / _vtoroe4slo;
            }
        }

        Display.Text = itogo.ToString();
        _o4istka = true;
    }

    private void C4cto(object? sender, RoutedEventArgs e)
    {
        _pervoe4slo = 0;
        _vtoroe4slo = 0;
        _operator ="";
        _o4istka = false;
        Display.Text = "0";
    }
}