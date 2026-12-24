using Extensions;
using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Animation;

namespace lab4;

public partial class MainWindow : Window
{
	private int Restriction { get; set; } = 163;
	private int MinPrimalValue { get; set; } = 2;
	private int MaxPrimalValue { get; set; } = 1000;

	public MainWindow()
	{
		InitializeComponent();
	}

	

	private void GenerateTwoPrimals_Click(object sender, RoutedEventArgs e)
	{
		if (MinPrimalValue < 2 ||
			MaxPrimalValue < MinPrimalValue ||
			(long)MaxPrimalValue * MaxPrimalValue < Restriction)
		{
			MessageBox.Show("Impossible to generate primes with the current settings");
			return;
		}

		int p = 0, q = 0;

		while ((long)p * q < Restriction)
			(p, q) = PrimeGenerator.NextTwoNoRepeat(
				MinPrimalValue, MaxPrimalValue);

		int n = p * q;
		int ph = (p - 1) * (q - 1);

		genPTB.Text = p.ToString();
		genQTB.Text = q.ToString();
		genNTB.Text = n.ToString();
		genPhTB.Text = ph.ToString();
	}

	private void GenerateOpenKey_Click(object sender, RoutedEventArgs e)
	{
		if (!int.TryParse(genKcTB.Text, out int kc) ||
			!int.TryParse(genPhTB.Text, out int ph))
		{
			MessageBox.Show("Enter a valid secret key and generate P, Q first");
			return;
		}

		if (EMath.Gcd(kc, ph) != 1)
		{
			MessageBox.Show("Gcd(Kc, phi) must be equal to 1");
			return;
		}

		genKoTB.Text = EMath.ModInverse(kc, ph).ToString();
	}

	private void ApplySettings_Click(object sender, RoutedEventArgs e)
	{
		if (!int.TryParse(minNTB.Text, out int minN) ||
			!int.TryParse(minPrimalTB.Text, out int minPrime) ||
			!int.TryParse(maxPrimalTB.Text, out int maxPrime))
		{
			MessageBox.Show("All settings must be integers");
			return;
		}

		if (minN < 2 || minPrime < 2 || maxPrime < minPrime)
		{
			MessageBox.Show("Check the settings values");
			return;
		}

		if (minN < 161 &&
			MessageBox.Show(
				"Min. N is lower than 161. This may cause errors. Continue?",
				"Settings",
				MessageBoxButton.OKCancel,
				MessageBoxImage.Warning) == MessageBoxResult.Cancel)
		{
			return;
		}

		Restriction = minN;
		MinPrimalValue = minPrime;
		MaxPrimalValue = maxPrime;

		MessageBox.Show("Changes applied");
	}


	private void Encrypt_Click(object sender, RoutedEventArgs e)
	{
		if (string.IsNullOrEmpty(encPTTB.Text))
		{
			MessageBox.Show("Plain text is empty");
			return;
		}

		if (!int.TryParse(encKoTB.Text, out int ko) ||
			!int.TryParse(encNTB.Text, out int n) || n <= 0)
		{
			MessageBox.Show("Enter valid encryption parameters");
			return;
		}

		try
		{
			encCTTB.Text = string.Join(
				' ', Encryptor.Encrypt(encPTTB.Text, ko, n));
		}
		catch (Exception ex)
		{
			MessageBox.Show("Encryption error: " + ex.Message);
		}
	}


	private void Decrypt_Click(object sender, RoutedEventArgs e)
	{
		if (string.IsNullOrWhiteSpace(decCTTB.Text))
		{
			MessageBox.Show("Cipher text is empty");
			return;
		}

		if (!int.TryParse(decKcTB.Text, out int kc) ||
			!int.TryParse(decNTB.Text, out int n) || n <= 0)
		{
			MessageBox.Show("Enter valid decryption parameters");
			return;
		}

		string[] parts = decCTTB.Text.Split(
			' ', StringSplitOptions.RemoveEmptyEntries);

		if (parts.Any(part => !int.TryParse(part, out _)))
		{
			MessageBox.Show(
				"Cipher text must contain integers separated by spaces");
			return;
		}

		try
		{
			int[] values = parts.Select(int.Parse).ToArray();
			decPTTB.Text = Encryptor.Decrypt(values, kc, n);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Decryption error: " + ex.Message);
		}
	}


	private void File_Click(object sender, RoutedEventArgs e)
	{
		string data = ReadTextFile();

		if (data != null)
			encPTTB.Text = data;
	}
	private string ReadTextFile()
	{
		OpenFileDialog dialog = new OpenFileDialog
		{
			Filter = "Text (*.txt)|*.txt|All files (*.*)|*.*"
		};

		if (dialog.ShowDialog() != true)
			return null;

		try
		{
			return File.ReadAllText(dialog.FileName);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error reading file: " + ex.Message);
			return null;
		}
	}

	

	private async void CopyCipher_Click(object sender, RoutedEventArgs e)
	{
		await CopyTextAsync(encCTTB.Text);
	}

	private async void CopyPlain_Click(object sender, RoutedEventArgs e)
	{
		await CopyTextAsync(decPTTB.Text);
	}

	private async Task CopyTextAsync(string text)
	{
		try
		{
			Clipboard.SetText(text);
			statusText.Text = "Text copied to clipboard";
		}
		catch (Exception ex)
		{
			statusText.Text = "Could not copy text: " + ex.Message;
		}

		statusBox.Visibility = Visibility.Visible;
		statusBox.Opacity = 0;

		statusBox.BeginAnimation(
			UIElement.OpacityProperty,
			new DoubleAnimation(
				0, 1, TimeSpan.FromMilliseconds(200)));

		await Task.Delay(1800);

		var fadeOut = new DoubleAnimation(
			1, 0, TimeSpan.FromMilliseconds(200));

		fadeOut.Completed += (_, _) =>
		{
			statusBox.Visibility = Visibility.Collapsed;
		};

		statusBox.BeginAnimation(
			UIElement.OpacityProperty, fadeOut);
	}
	private void ClearEncryptor_Click(object sender, RoutedEventArgs e)
	{
		encPTTB.Text = "";
		encCTTB.Text = "";
		encKoTB.Text = "";
		encNTB.Text = "";
	}
	private void ClearDecryptor_Click(object sender, RoutedEventArgs e)
	{
		decPTTB.Text = "";
		decCTTB.Text = "";
		decKcTB.Text = "";
		decNTB.Text = "";
	}
	private void SendCipherText_Click(object sender, RoutedEventArgs e)
	{
		decCTTB.Text = encCTTB.Text;
	}
	private void FillKo_Click(object sender, RoutedEventArgs e)
	{
		encKoTB.Text = genKoTB.Text;
	}
	private void FillN_Click(object sender, RoutedEventArgs e)
	{
		encNTB.Text = genNTB.Text;
	}
}
