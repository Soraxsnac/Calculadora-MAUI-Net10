using System;
using Microsoft.Maui.Controls;

namespace Calculadora;

public partial class MainPage : ContentPage
{
    
    double primerNumero = 0;
    string operadorSeleccionado = string.Empty;
    bool esNuevoNumero = true;

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnButtonClicked(object sender, EventArgs e)
    {
        var boton = sender as Button;
        if (boton == null) return;

        string valor = boton.Text;

        
        if (double.TryParse(valor, out _) || valor == ".")
        {
            GestionarEntradaNumero(valor);
        }
        else
        {
            GestionarOperacion(valor);
        }
    }

    private void GestionarEntradaNumero(string valor)
    {
        
        if (esNuevoNumero)
        {
            if (valor == ".") lblPantalla.Text = "0.";
            else lblPantalla.Text = valor;
            esNuevoNumero = false;
        }
        else
        {
            
            if (valor == "." && lblPantalla.Text.Contains(".")) return;

           
            if (lblPantalla.Text == "0" && valor != ".") lblPantalla.Text = valor;
            else lblPantalla.Text += valor;
        }
    }

    private void GestionarOperacion(string valor)
    {
     
        if (valor == "DEL")
        {
            if (lblPantalla.Text.Length > 1)
            {
                lblPantalla.Text = lblPantalla.Text.Remove(lblPantalla.Text.Length - 1);
               
                if (lblPantalla.Text == "-") lblPantalla.Text = "0";
            }
            else
            {
                lblPantalla.Text = "0";
            }
            return;
        }

       
        if (!double.TryParse(lblPantalla.Text, out double numeroActual))
        {
            numeroActual = 0; 
        }

        switch (valor)
        {
            case "C":
            case "CE":
                ResetearCalculadora();
                break;

            case "+/-":
                lblPantalla.Text = (numeroActual * -1).ToString();
                break;

            case "x²":
                lblPantalla.Text = (numeroActual * numeroActual).ToString();
                esNuevoNumero = true;
                break;

            case "%":
                lblPantalla.Text = (numeroActual / 100).ToString();
                esNuevoNumero = true;
                break;

            case "√x":
              
                if (numeroActual >= 0)
                {
                    lblPantalla.Text = Math.Sqrt(numeroActual).ToString();
                }
                else
                {
                    lblPantalla.Text = "Error"; 
                }
                esNuevoNumero = true;
                break;

            case "=":
                EjecutarCalculo();
                operadorSeleccionado = string.Empty;
                esNuevoNumero = true;
                break;

            default: 
                primerNumero = numeroActual;
                operadorSeleccionado = valor;
                esNuevoNumero = true;
                break;
        }
    }

    private void EjecutarCalculo()
    {
        if (string.IsNullOrEmpty(operadorSeleccionado)) return;

        double segundoNumero = double.Parse(lblPantalla.Text);
        double resultado = 0;

        switch (operadorSeleccionado)
        {
            case "+": resultado = primerNumero + segundoNumero; break;
            case "-": resultado = primerNumero - segundoNumero; break;
            case "×": resultado = primerNumero * segundoNumero; break;
            case "÷":
                if (segundoNumero != 0) resultado = primerNumero / segundoNumero;
                else { lblPantalla.Text = "Error"; return; }
                break;
        }

        lblPantalla.Text = resultado.ToString();
    }

    private void ResetearCalculadora()
    {
        lblPantalla.Text = "0";
        primerNumero = 0;
        operadorSeleccionado = string.Empty;
        esNuevoNumero = true;
    }
}