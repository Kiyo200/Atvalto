using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace CurrencyConverter
{
	public partial class MainWindow : Window
	{
		private Dictionary<string, double> exchangeRates = new Dictionary<string, double>
		{
			{ "EUR", 400 },
			{ "USD", 350 },
			{ "GBP", 450 }
		};

		public MainWindow()
		{
			InitializeComponent();
		}

		private void btnConvert_Click(object sender, RoutedEventArgs e)
		{
			if (double.TryParse(txtAmount.Text, out double amount))
			{
				string selectedCurrency = (cmbCurrency.SelectedItem as ComboBoxItem).Content.ToString();
				bool isReverse = chkReverse.IsChecked.GetValueOrDefault();
				bool applyFee = chkFee.IsChecked.GetValueOrDefault();

				string resultCurrency = "";

				if (isReverse) 
				{
					amount = amount * exchangeRates[selectedCurrency];
					resultCurrency = "Ft"; 
				}
				else 
				{
					amount = amount / exchangeRates[selectedCurrency];
					resultCurrency = selectedCurrency; 
				}

				if (applyFee)
				{
					amount *= 0.95; 
				}

				txtResult.Text = $"{amount:0.00} {resultCurrency}"; 

				lstHistory.Items.Add($"{txtAmount.Text} Ft → {amount:0.00} {resultCurrency}");

				txtAmount.Clear();
			}
			else
			{
				MessageBox.Show("Adj meg számot!");
			}
		}

		private void btnClear_Click(object sender, RoutedEventArgs e)
		{
			txtAmount.Clear();
			txtResult.Text = string.Empty;
			lstHistory.Items.Clear();
		}

		private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
		{
			if (e.Key == System.Windows.Input.Key.Enter)
			{
				btnConvert_Click(sender, e);
			}
			else if (e.Key == System.Windows.Input.Key.Escape)
			{
				btnClear_Click(sender, e);
			}
		}

		private void Window_Loaded(object sender, RoutedEventArgs e)
		{
			this.KeyDown += Window_KeyDown;
		}
	}
}
