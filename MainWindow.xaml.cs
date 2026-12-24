using Microsoft.Win32;

using System.IO;

using System.Text;

using System.Windows;
using System.Windows.Controls;




namespace WpfApp3
{
	public partial class MainWindow : Window
	{
		string Gamma = "";

		public MainWindow()
		{
			InitializeComponent();
		}
		
		private void btnChooseFile_Click(object sender, RoutedEventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";

			if (openFileDialog.ShowDialog() == true)
			{
				try
				{
					string selectedFilePath = openFileDialog.FileName;
					PT.Text = File.ReadAllText(selectedFilePath, Encoding.UTF8);
				}
				catch (Exception ex)
				{
					MessageBox.Show(
						"Error reading file: " + ex.Message,
						"Error",
						MessageBoxButton.OK,
						MessageBoxImage.Error);
				}
			}
		}
		
		private void btn_CreateEncryptClick(object sender, RoutedEventArgs e)
		{
			if (!int.TryParse(CountBoxEncrypt.Text, out int n) || n < 1) return;
			RowEncryptVector.Children.Clear();
			RowEncryptPoly.Children.Clear();
			for (int i = 0; i < n; i++)
				RowEncryptVector.Children.Add(MakeCell());
			for (int i = 0; i < n; i++)
				RowEncryptPoly.Children.Add(MakeCell());
		}
		private void btn_CreateDecryptClick(object sender, RoutedEventArgs e)
		{
			if (!int.TryParse(CountBoxDecrypt.Text, out int n) || n < 1) return;
			RowDecryptVector.Children.Clear();
			RowDecryptPoly.Children.Clear();
			for (int i = 0; i < n; i++)
				RowDecryptVector.Children.Add(MakeCell());
			for (int i = 0; i < n; i++)
				RowDecryptPoly.Children.Add(MakeCell());
		}

		private TextBox MakeCell()
		{
			var tb = new TextBox
			{
				MaxLength = 1,
				Width = 30,
				Height = 30,
				Margin = new Thickness(0),
				BorderThickness = new Thickness(1),
				HorizontalContentAlignment = HorizontalAlignment.Center,
				VerticalContentAlignment = VerticalAlignment.Center,
				FontSize = 16
			};
			tb.PreviewTextInput += (s, ev) =>
				ev.Handled = ev.Text != "0" && ev.Text != "1";
			return tb;
		}
		private void btn_GenerateStateEncrypt(object sender, RoutedEventArgs e)
		{
			TextBoxRegStateEncrypt.Text = "";
			string state = GetEncryptVectorValues();
			string plain_state = state;
			for(int i = 1;i < Math.Pow(2,int.Parse(CountBoxEncrypt.Text)) + 4; i++)
			{
				if (plain_state == state)
				{
					TextBoxRegStateEncrypt.Text += $"⚫{i}) {state}\n";
				}
				else
				{
					TextBoxRegStateEncrypt.Text += $"{i}) {state}\n";
				}

				state = ChangeStateEncrypt(state);
			}
			
		}
		private void btn_Encrypt(object sender, RoutedEventArgs e)
		{
			Gamma = GenerateGammaEncrypt(GetEncryptVectorValues());
			if (string.IsNullOrEmpty(Gamma)) return;

			var cipherBits = new StringBuilder();
			int pos = 0;

			for (int i = 0; i < PT.Text.Length; i++)
			{
				string binSymbol = CharToBinary(PT.Text[i]); 
				string encrypted = XorBinaryWithGamma(binSymbol, Gamma, pos); 
				cipherBits.Append(encrypted);
				pos += 8;
			}
			TextBoxEncrypted.Text = BitsToText(cipherBits.ToString());
		}


		private void btn_GenerateStateDecrypt(object sender, RoutedEventArgs e)
		{
			TextBoxRegStateDecrypt.Text = "";
			string state = GetDecryptVectorValues();
			string plain_state = state;
			for (int i = 1; i < Math.Pow(2, int.Parse(CountBoxDecrypt.Text)) + 4; i++)
			{
				if (plain_state == state)
				{
					TextBoxRegStateDecrypt.Text += $"⚫{i}) {state}\n";
				}
				else {
					TextBoxRegStateDecrypt.Text += $"{i}) {state}\n";
				}

				state = ChangeStateDecrypt(state);
			}
		}
		private void btn_Decrypt(object sender, RoutedEventArgs e)
		{
			Gamma = GenerateGammaDecrypt(GetDecryptVectorValues());
			if (string.IsNullOrEmpty(Gamma)) return;

			var decipherBits = new StringBuilder();
			int pos = 0;

			for (int i = 0; i < TextBoxEncrypted.Text.Length; i++)
			{
				string binSymbol = CharToBinary(TextBoxEncrypted.Text[i]);
				string encrypted = XorBinaryWithGamma(binSymbol, Gamma, pos);  
				decipherBits.Append(encrypted);
				pos += 8;
			}


			TextBoxDecrypted.Text = BitsToText(decipherBits.ToString());
		}



		private string GetEncryptVectorValues()
		{
			var sb = new StringBuilder();
			foreach (var child in RowEncryptVector.Children)
				if (child is TextBox tb)
					sb.Append(string.IsNullOrEmpty(tb.Text) ? "0" : tb.Text);
			return sb.ToString();
		}
		private string GetDecryptVectorValues()
		{
			var sb = new StringBuilder();
			foreach (var child in RowDecryptVector.Children)
				if (child is TextBox tb)
					sb.Append(string.IsNullOrEmpty(tb.Text) ? "0" : tb.Text);
			return sb.ToString();
		}
		private string GetEncryptPolyValues()
		{
			var sb = new StringBuilder();
			foreach (var child in RowEncryptPoly.Children)
				if (child is TextBox tb)
					sb.Append(string.IsNullOrEmpty(tb.Text) ? "0" : tb.Text);
			return sb.ToString();
		}
		private string GetDecryptPolyValues()
		{
			var sb = new StringBuilder();
			foreach (var child in RowDecryptPoly.Children)
				if (child is TextBox tb)
					sb.Append(string.IsNullOrEmpty(tb.Text) ? "0" : tb.Text);
			return sb.ToString();
		}
		private string ChangeStateEncrypt(string state)
		{
			string poly = GetEncryptPolyValues();
			int feedback = 0;
			for (int i = 0; i < poly.Length && i < state.Length; i++)
			{
				if (poly[i] == '1')
					feedback ^= state[i] - '0';
			}
			string shifted = state.Substring(1) + feedback;
			return shifted;
		}
		private string ChangeStateDecrypt(string state)
		{
			string poly = GetDecryptPolyValues();
			int feedback = 0;
			for (int i = 0; i < poly.Length && i < state.Length; i++)
			{
				if (poly[i] == '1')
					feedback ^= state[i] - '0';
			}
			string shifted = state.Substring(1) + feedback;
			return shifted;
		}
		private string GenerateGammaEncrypt(string initialState)
		{
			string state = initialState;
			int length = (int)Math.Pow(2, int.Parse(CountBoxEncrypt.Text)) - 1;
			var gamma = new System.Text.StringBuilder(length);

			for (int step = 0; step < length; step++)
			{
				gamma.Append(state[0]);
				state = ChangeStateEncrypt(state); 
			}
			return gamma.ToString();
		}
		private string GenerateGammaDecrypt(string initialState)
		{
			string state = initialState;
			int length = (int)Math.Pow(2, int.Parse(CountBoxDecrypt.Text)) - 1;
			var gamma = new System.Text.StringBuilder(length);

			for (int step = 0; step < length; step++)
			{
				gamma.Append(state[0]);
				state = ChangeStateDecrypt(state);
			}
			return gamma.ToString();
		}

		private byte CharToByte(char c)
		{
			return (byte)c;
		}

		private string CharToBinary(char c)
		{
			byte b = CharToByte(c);
			return Convert.ToString(b, 2).PadLeft(8, '0');
		}

		private string XorBinaryWithGamma(string binSymbol, string gamma, int startPos)
		{
			char[] result = new char[binSymbol.Length];
			for (int i = 0; i < binSymbol.Length; i++)
			{
				char g = gamma[(startPos + i) % gamma.Length];
				result[i] = binSymbol[i] == g ? '0' : '1';
			}
			return new string(result);
		}

		private string BitsToText(string bits)
		{
			if (bits.Length % 8 != 0)
				throw new ArgumentException("Must be devided by 8");

			var sb = new StringBuilder(bits.Length / 8);
			for (int i = 0; i < bits.Length; i += 8)
			{
				byte b = Convert.ToByte(bits.Substring(i, 8), 2);
				sb.Append((char)b);
			}
			return sb.ToString();
		}
		private void btn_ClearClick(object sender, RoutedEventArgs e)
		{
			PT.Text = null;
		}
		private void btn_ClickGenerateFirstClear(object sender, RoutedEventArgs e)
		{
			TextBoxRegStateEncrypt.Text = "";
		}
		private void btn_ClickGenerateSecondClear(object sender, RoutedEventArgs e)
		{
			TextBoxRegStateDecrypt.Text = "";
		}
		private void btn_ClickEncryptClear(object sender, RoutedEventArgs e)
		{
			TextBoxEncrypted.Text = "";
		}
		private void btn_ClickDecryptClear(object sender, RoutedEventArgs e)
		{
			TextBoxDecrypted.Text = "";
		}
	}

}