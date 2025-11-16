using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using MongooseLogger;
using RegistryTools;
using SAE.J2534;

namespace OpenMooseLogger;

public class Form1 : Form
{
	public struct VehicleData
	{
		public string ModelYear;

		public string Model;

		public string Trim;

		public string Trans;

		public string Drive;

		public string LRHD;

		public string VIN;

		public string ecmnum;

		public string cemnum;

		public string uemnum;

		public string dimnum;

		public byte[] Config;
	}

	private Connection connection = new Connection();

	private string string_0;

	private DateTime dateTime_0;

	private bool bool_0;

	private bool bool_1;

	private string string_1;

	private string string_2;

	private string string_3;

	private string string_4;

	private string string_5;

	private string string_6;

	private string string_7;

	private string string_8;

	private string kAhFttDneF;

	private string string_9;

	private string string_10;

	private string string_11;

	private string string_12;

	private bool bool_2 = true;

	private byte[] byte_0;

	private byte[] byte_1;

	private byte[] byte_2;

	private bool bool_3;

	private PrivateFontCollection privateFontCollection_0 = new PrivateFontCollection();

	private Font font_0;

	private VehicleData vehicleData;

	private IContainer icontainer_0;

	private Button btnConnect250;

	private ToolTip toolTip_0;

	private CheckBox checkBox_0;

	private Button button_1;

	private Button button_2;

	private Button button_3;

	private Label label_0;

	private CheckBox checkBox_1;

	private CheckBox checkBox_2;

	private Label indStatus;

	private CheckBox checkBox_3;

	private TextBox txtXML;

	private Button button_4;

	private Button button_5;

	private TextBox textBox_1;

	private System.Windows.Forms.Timer timer_0;

	private CheckBox checkBox_4;

	private CheckBox checkBox_5;

	private Button button_6;

	private Button button_7;

	private GroupBox FlashingBox;

	private Button obcmrqOjQA;

	private Button btnReadECU;

	private Button btnFlashECU;

	private Button btnReadECUEEP;

	private Button btnFlashECUEEP;

	private ProgressBar progressBar_0;

	private Button button_12;

	private Button nEimnBjcBi;

	private Button button_13;

	private Button button_14;

	private Button button_15;

	private Button button_16;

	private Button button_17;

	private Button button_18;

	private Button button_19;

	private Button tcrmNvbycO;

	private Button button_20;

	private Button button_21;

	private Button button_22;

	private Button button_23;

	private Button button_24;

	private System.Windows.Forms.Timer timer_1;

	private CheckBox checkBox_6;

	private Button button_25;

	private GroupBox groupBox_1;

	private Button button_26;

	private Button button_27;

	private Label label_2;

	private Label label_3;

	private Button button_28;

	private Label label_4;

	private Label label_5;

	private Label QyAmGqlood;

	private Label label_6;

	private System.Windows.Forms.Timer timer_2;

	private Button btnRecoveryLoad;

	private Label label_7;

	private Label label21;

	private Label label22;

	private Label label_10;

	private Button btnCEMConfig;

	private Button button_31;

	private Button button_32;

	private Label label_11;

	private Button button_33;

	private TabControl IormisifXG;

	private TabPage quxmzjhEib;

	private TabPage tabPage_0;

	private TabPage tabPage_1;

	private TabPage tabPage_2;

	private TabPage tabPage_3;

	private TabPage tabPage_4;

	private CheckBox checkBox_7;

	private CheckBox checkBox_8;

	private CheckBox checkBox_9;

	private Button button_34;

	private Button button_35;

	private Button button_36;

	private Button button_37;

	private Button button_38;

	private Button button_39;

	private ComboBox comboBox_0;

	private TabPage tabPage_5;

	private RadioButton radioButton_0;

	private RadioButton chkDICE;

	private GroupBox groupBox_2;

	private GroupBox groupBox_3;

	private GroupBox groupBox_4;

	private RadioButton chk250;

	private RadioButton chk500;

	private GroupBox groupBox_5;

	private Label label_12;

	private Label label_13;

	private Label label_14;

	private Label label_15;

	private Label label_16;

	private Label label_17;

	private Label label_18;

	private ComboBox comboBox_1;

	private ComboBox comboBox_2;

	private ComboBox comboBox_3;

	private Label label_19;

	private Label label_20;

	private Label label_21;

	private Label label_22;

	private Label label_23;

	private Label label_24;

	private ProgressBar progressBar_1;

	private Label label_25;

	private Label label_26;

	private ProgressBar progressBar_2;

	private Label label_27;

	private Label label_28;

	private Label label_29;

	private Label label_30;

	private Label label_31;

	private Label label_32;

	private Label label_33;

	private Label label_34;

	private Button btnAbout;

	private Label label_35;

	private Label label_36;

	private TextBox textBox_2;

	private Button button3;

	private Button btnUDSCrack;

	private CheckBox chkLogRaw;

	private Button button4;

	private CheckBox chkDebug;

	private CheckBox chkDontReadCar;

	private Label label_37;

	private Button btnCheckPIN;

	private CheckBox chkSkipAutoTime;

	private CheckBox chkDIMshow;

	private CheckBox chkNoCompat;

	private Button btnFeedback;

	private Label lblECMNum;

	private Label lblCEMNum;

	private Label lblUEMNum;

	private Label lblDIMNum;

	private Button button_46;

	private Label label_42;

	private PictureBox pictureBox_0;

	[DllImport("gdi32.dll")]
	private static extern nint AddFontMemResourceEx(nint intptr_0, uint uint_0, nint intptr_1, [In] ref uint uint_1);

	public Form1()
	{
		method_28();
	}

	private VehicleData method_0(byte[] byte_3, byte[] byte_4)
	{
		if (byte_3.Length >= 48 && byte_4.Length >= 48)
		{
			VehicleData result = default(VehicleData);
			byte[] array = new byte[17];
			Array.Copy(byte_3, 14, array, 0, 17);
			result.VIN = Encoding.ASCII.GetString(array);
			string text = result.VIN.Substring(9, 1);
			result.ModelYear = "200" + text;
			byte b = byte_4[13];
			if (b == 1 || b == 2)
			{
				result.Model = "S80";
			}
			if (b == 3)
			{
				result.Model = "XC70";
			}
			if (b == 5)
			{
				result.Model = "S60";
			}
			if (b == 4)
			{
				result.Model = "V70";
			}
			if (b == 6)
			{
				result.Model = "XC90";
			}
			string text2 = result.VIN.Substring(3, 4);
			if (text2 == "RH52")
			{
				result.Trim = "R";
			}
			if (text2 == "SJ52")
			{
				result.Trim = "R";
			}
			if (text2 == "RS54")
			{
				result.Trim = " T5";
			}
			byte b2 = byte_4[11];
			if (b2 == 1)
			{
				result.Trans = "Automatic";
			}
			if (b2 == 2)
			{
				result.Trans = "Manual";
			}
			byte[] array2 = new byte[512];
			Array.Copy(byte_4, 3, array2, 256, byte_4.Length - 3);
			Array.Copy(byte_3, 3, array2, 0, byte_3.Length - 3);
			result.Config = array2;
			return result;
		}
		return default(VehicleData);
	}

	public void LoadSettings()
	{
		ModifyRegistry modifyRegistry = new ModifyRegistry();
		string_1 = modifyRegistry.Read("custom1");
		string_2 = modifyRegistry.Read("custom2");
		string_3 = modifyRegistry.Read("custom3");
		string_4 = modifyRegistry.Read("units");
		string_5 = modifyRegistry.Read("csvpath");
		string_6 = modifyRegistry.Read("lastxmlfile");
		string_7 = modifyRegistry.Read("device");
		string_8 = modifyRegistry.Read("quickstart");
		kAhFttDneF = modifyRegistry.Read("vitals");
		string_9 = modifyRegistry.Read("trigger");
		string_10 = modifyRegistry.Read("warnings");
		string_11 = modifyRegistry.Read("baud");
		string_12 = modifyRegistry.Read("lastpin");
		string text = modifyRegistry.Read("provider");
		if ((string_4 == null) | (string_4 == ""))
		{
			string_4 = "metric";
		}
		if ((string_7 == null) | (string_7 == ""))
		{
			string_7 = "dice";
		}
		if ((kAhFttDneF == null) | (kAhFttDneF == ""))
		{
			kAhFttDneF = "yes";
		}
		if ((string_10 == null) | (string_10 == ""))
		{
			string_10 = "yes";
		}
		if ((string_8 == null) | (string_8 == ""))
		{
			string_8 = "no";
		}
		if ((string_11 == null) | (string_11 == ""))
		{
			string_11 = "250";
		}
		if ((string_12 == null) | (string_12 == ""))
		{
			string_12 = "000000000000";
		}
		if ((text == null) | (text == ""))
		{
			text = "";
		}
		if (string_5 != null)
		{
			textBox_1.Text = string_5 + "\\" + DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss") + ".csv";
		}
		txtXML.Text = string_6;
		if (string_7 == "dice")
		{
			chkDICE.Checked = true;
		}
		if (string_7 == "mongoose")
		{
			radioButton_0.Checked = true;
		}
		if (kAhFttDneF == "no")
		{
			checkBox_1.Checked = false;
		}
		if (kAhFttDneF == "yes")
		{
			checkBox_1.Checked = true;
		}
		if (string_9 == "no")
		{
			checkBox_2.Checked = false;
		}
		if (string_9 == "yes")
		{
			checkBox_2.Checked = true;
		}
		if (string_10 == "no")
		{
			checkBox_3.Checked = false;
		}
		if (string_10 == "yes")
		{
			checkBox_3.Checked = true;
		}
		if (string_4 == "imperial")
		{
			checkBox_5.Checked = false;
		}
		if (string_4 == "metric")
		{
			checkBox_5.Checked = true;
		}
		if (string_8 == "no")
		{
			checkBox_0.Checked = false;
		}
		if (string_8 == "yes")
		{
			checkBox_0.Checked = true;
		}
		if (string_11 == "500")
		{
			chk500.Checked = true;
		}
		textBox_2.Text = string_12;
		if (text != "")
		{
			Text = Text + " provided by " + text;
		}
	}

	public void SaveSettings()
	{
		ModifyRegistry modifyRegistry = new ModifyRegistry();
		modifyRegistry.Write("baud", string_11);
		modifyRegistry.Write("custom1", string_1);
		modifyRegistry.Write("custom2", string_2);
		modifyRegistry.Write("custom3", string_3);
		modifyRegistry.Write("units", string_4);
		modifyRegistry.Write("csvpath", string_5);
		modifyRegistry.Write("lastxmlfile", string_6);
		modifyRegistry.Write("device", string_7);
		modifyRegistry.Write("quickstart", string_8);
		modifyRegistry.Write("vitals", kAhFttDneF);
		modifyRegistry.Write("trigger", string_9);
		modifyRegistry.Write("warnings", string_10);
		modifyRegistry.Write("lastpin", textBox_2.Text.Replace(" ", ""));
	}

	private void Form1_Load(object sender, EventArgs e)
	{
		byte[] array = (byte[])Resources.ResourceManager.GetObject("Handel");
		nint num = Marshal.AllocCoTaskMem(array.Length);
		Marshal.Copy(array, 0, num, array.Length);
		uint uint_ = 0u;
		privateFontCollection_0.AddMemoryFont(num, array.Length);
		AddFontMemResourceEx(num, (uint)array.Length, IntPtr.Zero, ref uint_);
		Marshal.FreeCoTaskMem(num);
		font_0 = new Font(privateFontCollection_0.Families[0], 12f);
		Font font = new Font(privateFontCollection_0.Families[0], 16f);
		IormisifXG.Font = font_0;
		indStatus.Font = font;
		CultureInfo.DefaultThreadCurrentUICulture = (CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-US", useUserOverride: false));
		LoadSettings();
		base.Size = new Size(1279, 540);
		groupBox_1.Left = 0;
		groupBox_1.Parent = this;
		comboBox_0.SelectedIndex = 0;
		label_24.Text = "";
		label_23.Text = "";
		progressBar_1.Value = 0;
		progressBar_2.Value = 0;
		label_18.Text = "0 km/h";
		if (string_4 == "imperial")
		{
			label_18.Text = "0 mph";
		}
		label_14.Text = "Max: 0 km/h";
		if (string_4 == "imperial")
		{
			label_14.Text = "Max: 0 mph";
		}
		label_33.Text = "0 hPa";
		label_32.Text = "0 psi";
		label_31.Text = "0 bar";
		label_15.Text = "Max: 0 / 0 / 0";
		label_22.Text = "";
		label_29.Text = "0.00 λ";
		label_27.Text = "0.0°";
		label_16.Text = "0°C";
		if (string_4 == "imperial")
		{
			label_16.Text = "0°F";
		}
		if (string_6 != null && string_6.Length > 8)
		{
			method_11(string_6);
		}
	}

	private void method_1(Color color_0, Color color_1, Color color_2, Color color_3)
	{
		btnConnect250.BackColor = color_2;
		btnConnect250.ForeColor = color_3;
		button_3.BackColor = color_2;
		button_3.ForeColor = color_3;
		button_32.BackColor = color_2;
		button_32.ForeColor = color_3;
		button_31.BackColor = color_2;
		button_31.ForeColor = color_3;
	}

	private void method_2(Color color_0, Color color_1, Color color_2, Color color_3)
	{
		label_0.ForeColor = color_1;
		label_0.BackColor = color_0;
		label_34.ForeColor = color_1;
		label_34.BackColor = color_0;
		label_30.ForeColor = color_1;
		label_30.BackColor = color_0;
		label_28.ForeColor = color_1;
		label_28.BackColor = color_0;
		label_17.ForeColor = color_1;
		label_17.BackColor = color_0;
		label_13.ForeColor = color_1;
		label_13.BackColor = color_0;
		label_26.ForeColor = color_1;
		label_26.BackColor = color_0;
		label_25.ForeColor = color_1;
		label_25.BackColor = color_0;
		checkBox_0.ForeColor = color_3;
		checkBox_0.BackColor = color_2;
		checkBox_1.ForeColor = color_3;
		checkBox_1.BackColor = color_2;
		checkBox_2.ForeColor = color_3;
		checkBox_2.BackColor = color_2;
		checkBox_3.ForeColor = color_3;
		checkBox_3.BackColor = color_2;
		checkBox_5.ForeColor = color_3;
		checkBox_5.BackColor = color_2;
		checkBox_4.ForeColor = color_3;
		checkBox_4.BackColor = color_2;
		button_1.ForeColor = color_3;
		button_1.BackColor = color_2;
		button_2.ForeColor = color_3;
		button_2.BackColor = color_2;
		button_5.ForeColor = color_3;
		button_5.BackColor = color_2;
		button_4.ForeColor = color_3;
		button_4.BackColor = color_2;
		comboBox_3.ForeColor = color_3;
		comboBox_3.BackColor = color_2;
		comboBox_2.ForeColor = color_3;
		comboBox_2.BackColor = color_2;
		comboBox_1.ForeColor = color_3;
		comboBox_1.BackColor = color_2;
	}

	private void method_3(Color color_0, Color color_1)
	{
		label_33.ForeColor = color_1;
		label_33.BackColor = color_0;
		label_32.ForeColor = color_1;
		label_32.BackColor = color_0;
		label_31.ForeColor = color_1;
		label_31.BackColor = color_0;
		label_29.ForeColor = color_1;
		label_29.BackColor = color_0;
		label_27.ForeColor = color_1;
		label_27.BackColor = color_0;
		label_21.ForeColor = color_1;
		label_21.BackColor = color_0;
		label_20.ForeColor = color_1;
		label_20.BackColor = color_0;
		label_19.ForeColor = color_1;
		label_19.BackColor = color_0;
		label_16.ForeColor = color_1;
		label_16.BackColor = color_0;
		label_12.ForeColor = color_1;
		label_12.BackColor = color_0;
		label_18.ForeColor = color_1;
		label_18.BackColor = color_0;
	}

	private void method_4(Color color_0, Color color_1, Color color_2, Color color_3)
	{
		foreach (Control control in quxmzjhEib.Controls)
		{
			if (control is Button)
			{
				control.ForeColor = color_3;
				control.BackColor = color_2;
			}
			if (control is Label)
			{
				control.ForeColor = color_1;
				control.BackColor = color_0;
			}
		}
	}

	private void Form1_FormClosing(object sender, FormClosingEventArgs e)
	{
		SaveSettings();
	}

	private void btnAbout_Click(object sender, EventArgs e)
	{
		new frmAbout().Show();
	}

	private void method_5(Connection.Class12 class12_0)
	{
		if (class12_0.jDcp0UVQ5l == "wped_w")
		{
			progressBar_2.Value = (int)Math.Round(class12_0.value, 0);
		}
		if (class12_0.jDcp0UVQ5l == "nmot_w")
		{
			progressBar_1.Value = (int)Math.Round(class12_0.value, 0);
		}
		if (class12_0.jDcp0UVQ5l == "vfzg_w")
		{
			if (string_4 == "imperial")
			{
				label_18.Text = Math.Round(class12_0.value, 0) + "mph";
			}
			if (string_4 == "metric")
			{
				label_18.Text = Math.Round(class12_0.value * 1.6, 0) + "km/h";
			}
		}
		if (class12_0.jDcp0UVQ5l == "pvdkds_w")
		{
			label_33.Text = Math.Round(class12_0.value, 0) + " hPa";
			label_31.Text = Math.Round(class12_0.value / 1000.0 - 1.0, 2) + " bar";
			label_32.Text = Math.Round((class12_0.value - 1000.0) / 68.9475729, 1) + " psi";
		}
		if (class12_0.jDcp0UVQ5l == "lamsoni_w")
		{
			label_29.Text = Math.Round(class12_0.value, 2) + " λ";
		}
		if (class12_0.jDcp0UVQ5l == "zwist")
		{
			label_27.Text = Math.Round(class12_0.value, 1) + "°";
		}
		if (class12_0.jDcp0UVQ5l == "tmotlin")
		{
			if (string_4 == "imperial")
			{
				label_16.Text = Math.Round(class12_0.value * 1.8 + 32.0, 1) + "°F";
			}
			if (string_4 == "metric")
			{
				label_16.Text = Math.Round(class12_0.value, 1) + "°C";
			}
		}
		if (class12_0.jDcp0UVQ5l == "gangi")
		{
			if (class12_0.IggdSawnDi == 0.0)
			{
				label_22.Text = "P/N";
			}
			if (class12_0.IggdSawnDi > 0.0 && class12_0.IggdSawnDi < 7.0)
			{
				label_22.Text = class12_0.IggdSawnDi.ToString();
			}
			if (class12_0.IggdSawnDi == 7.0)
			{
				label_22.Text = "R";
			}
		}
		if (class12_0.jDcp0UVQ5l == string_1)
		{
			label_21.Text = class12_0.value.ToString();
		}
		if (class12_0.jDcp0UVQ5l == string_2)
		{
			label_20.Text = class12_0.value.ToString();
		}
		if (class12_0.jDcp0UVQ5l == string_3)
		{
			label_19.Text = class12_0.value.ToString();
		}
		if (class12_0.jDcp0UVQ5l == "wkrm")
		{
			label_12.Text = class12_0.value + "°";
		}
	}

	private void timer_0_Tick(object sender, EventArgs e)
	{
		if (connection.bool_0)
		{
			return;
		}
		connection.method_4();
		StreamWriter streamWriter = File.AppendText(string_0);
		TimeSpan timeSpan = DateTime.Now - dateTime_0;
		string text = Math.Round(timeSpan.TotalSeconds, 3).ToString();
		string text2 = Convert.ToUInt16(timeSpan.TotalSeconds).ToString();
		showMessage("Logging " + text2 + "s");
		if (bool_2)
		{
			streamWriter.Close();
			bool_2 = false;
			return;
		}
		streamWriter.Write(text + ",");
		string text3 = "";
		foreach (Connection.Class12 item in connection.list_0)
		{
			if (!chkLogRaw.Checked)
			{
				text3 += Math.Round(item.value, item.Mkud2s4Wfn);
			}
			if (chkLogRaw.Checked)
			{
				text3 += item.IggdSawnDi;
			}
			text3 += ",";
			method_5(item);
		}
		streamWriter.Write(text3);
		streamWriter.Write(Environment.NewLine);
		streamWriter.Close();
	}

	private void showMessage(string message)
	{
		indStatus.Text = message;
		for (int i = 0; i < 15; i++)
		{
			Application.DoEvents();
		}
	}

	private static string smethod_0(string string_13)
	{
		string text = "";
		for (int i = 0; i < string_13.Length / 2; i++)
		{
			int utf = Convert.ToInt32(string_13.Substring(i * 2, 2), 16);
			text += char.ConvertFromUtf32(utf);
		}
		return text;
	}

	internal string method_7(byte[] byte_3)
	{
		string text = "";
		for (int i = 0; i < byte_3.Length; i++)
		{
			text += byte_3[i].ToString("X2");
		}
		return text;
	}

	private void connect250()
	{
		if (connection.disconnected())
		{
			return;
		}
		if (radioButton_0.Checked)
		{
			if (connection.Connect(Baud.CAN_250000, useKLINE: true))
			{
				showMessage("Mongoose Connected");
				connection.startFilters();
			}
			else
			{
				showMessage("Unable to Connect");
			}
		}
		if (chkDICE.Checked)
		{
			if (connection.connect(Baud.CAN_250000, bool_3: true))
			{
				showMessage("DiCE/Generic Device Connected");
			}
			else
			{
				showMessage("Unable to Connect");
			}
		}
		if (connection.disconnected() && !chkDontReadCar.Checked && !groupBox_1.Visible)
		{
			method_10();
			if (!chkSkipAutoTime.Checked)
			{
				method_26();
			}
		}
	}

	private void connect500()
	{
		if (connection.disconnected())
		{
			return;
		}
		if (radioButton_0.Checked)
		{
			if (!connection.Connect(Baud.CAN, useKLINE: false))
			{
				showMessage("Unable to Connect");
				return;
			}
			showMessage("Mongoose Connected");
			connection.startFilters();
		}
		if (chkDICE.Checked)
		{
			if (!connection.connect(Baud.CAN, bool_3: false))
			{
				showMessage("Unable to Connect");
				return;
			}
			showMessage("DiCE/Generic Device Connected");
		}
		if (connection.disconnected() && !chkDontReadCar.Checked)
		{
			if (!groupBox_1.Visible)
			{
				method_10();
			}
			if (!chkSkipAutoTime.Checked)
			{
				method_26();
			}
		}
	}

	private void method_10()
	{
		if (connection.disconnected())
		{
			bool_3 = false;
			showMessage("Reading Vehicle Info...");
			lblECMNum.Text = connection.getECUInfo(connection.hsChannelId, 122);
			lblCEMNum.Text = connection.getECUInfo(connection.hsChannelId, 80);
			lblDIMNum.Text = connection.getECUInfo(connection.lsChannelId, 81);
			lblUEMNum.Text = connection.getECUInfo(connection.lsChannelId, 71);
			connection.cleanRxBufer();
			Thread.Sleep(500);
			byte_1 = connection.method_26(connection.hsChannelId, 80, 251);
			Thread.Sleep(500);
			byte_2 = connection.method_26(connection.hsChannelId, 80, 252);
			vehicleData = method_0(byte_1, byte_2);
			vehicleData.ecmnum = lblECMNum.Text;
			vehicleData.cemnum = lblCEMNum.Text;
			vehicleData.uemnum = lblUEMNum.Text;
			vehicleData.dimnum = lblDIMNum.Text;
			showMessage("Connected to " + vehicleData.ModelYear + " " + vehicleData.Model + vehicleData.Trim);
		}
	}

	private void button_3_Click(object sender, EventArgs e)
	{
		if (connection.disconnected())
		{
			connection.Disconnect();
			showMessage("Disconnected");
		}
	}

	private void button_1_Click(object sender, EventArgs e)
	{
		if (!connection.disconnected())
		{
			return;
		}
		bool_2 = true;
		if (File.Exists(textBox_1.Text))
		{
			textBox_1.Text = textBox_1.Text.Replace(".csv", "_1.csv");
		}
		bool_0 = true;
		if (checkBox_2.Checked)
		{
			bool_0 = false;
		}
		if (txtXML.Text.Length == 0)
		{
			MessageBox.Show("No XML Loaded");
			return;
		}
		string_0 = textBox_1.Text;
		bool_1 = false;
		if (string_0.Contains("_raw."))
		{
			bool_1 = true;
		}
		string text = "Time (sec),";
		foreach (Connection.Class12 item in connection.list_0)
		{
			text = text + item.PSmp4DskEN + "(" + item.units + ") " + item.jDcp0UVQ5l + ",";
		}
		text = text.Substring(0, text.Length - 1);
		text += Environment.NewLine;
		StreamWriter streamWriter = File.AppendText(string_0);
		streamWriter.Write(text);
		streamWriter.Close();
		showMessage("Starting Logger...");
		connection.method_3();
		timer_0.Start();
		showMessage("Logging...");
		dateTime_0 = DateTime.Now;
	}

	private void button_4_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "Logging Parameters (*.xml)|*.xml";
		openFileDialog.Title = "Load Parameters";
		openFileDialog.InitialDirectory = Path.GetDirectoryName(string_6);
		openFileDialog.RestoreDirectory = true;
		openFileDialog.ShowDialog();
		if (!(openFileDialog.FileName == ""))
		{
			method_11(openFileDialog.FileName);
			txtXML.Text = openFileDialog.FileName;
			string_6 = openFileDialog.FileName;
		}
	}

	private void method_11(string string_13)
	{
		connection.method_2(string_13);
		comboBox_3.Items.Clear();
		comboBox_2.Items.Clear();
		comboBox_1.Items.Clear();
		foreach (Connection.Class12 item in connection.list_0)
		{
			comboBox_3.Items.Add(item.jDcp0UVQ5l);
			comboBox_2.Items.Add(item.jDcp0UVQ5l);
			comboBox_1.Items.Add(item.jDcp0UVQ5l);
		}
		if (string_1 != null && comboBox_3.Items.Contains(string_1))
		{
			comboBox_3.Text = string_1;
		}
		if (string_2 != null && comboBox_2.Items.Contains(string_2))
		{
			comboBox_2.Text = string_2;
		}
		if (string_3 != null && comboBox_1.Items.Contains(string_3))
		{
			comboBox_1.Text = string_3;
		}
	}

	private void button_5_Click(object sender, EventArgs e)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.InitialDirectory = string_5;
		saveFileDialog.RestoreDirectory = true;
		saveFileDialog.Filter = "Logging Output (*.csv)|*.csv";
		saveFileDialog.Title = "Save Log";
		saveFileDialog.ShowDialog();
		if (saveFileDialog.FileName != "")
		{
			string_0 = saveFileDialog.FileName;
			textBox_1.Text = saveFileDialog.FileName;
		}
		string_5 = Path.GetDirectoryName(saveFileDialog.FileName);
	}

	private void chkDICE_CheckedChanged(object sender, EventArgs e)
	{
		if (chkDICE.Checked)
		{
			string_7 = "dice";
		}
		if (!chkDICE.Checked)
		{
			string_7 = "mongoose";
		}
	}

	private void radioButton_0_CheckedChanged(object sender, EventArgs e)
	{
		if (radioButton_0.Checked)
		{
			string_7 = "mongoose";
		}
		if (!radioButton_0.Checked)
		{
			string_7 = "dice";
		}
	}

	private void checkBox_5_CheckedChanged(object sender, EventArgs e)
	{
		if (checkBox_5.Checked)
		{
			string_4 = "metric";
		}
		if (!checkBox_5.Checked)
		{
			string_4 = "imperial";
		}
	}

	private void checkBox_0_CheckedChanged(object sender, EventArgs e)
	{
		if (checkBox_0.Checked)
		{
			string_8 = "yes";
		}
		if (!checkBox_0.Checked)
		{
			string_8 = "no";
		}
	}

	private void checkBox_1_CheckedChanged(object sender, EventArgs e)
	{
		if (checkBox_1.Checked)
		{
			kAhFttDneF = "yes";
		}
		if (!checkBox_1.Checked)
		{
			kAhFttDneF = "no";
		}
	}

	private void checkBox_2_CheckedChanged(object sender, EventArgs e)
	{
		if (checkBox_2.Checked)
		{
			string_9 = "yes";
		}
		if (!checkBox_2.Checked)
		{
			string_9 = "no";
		}
	}

	private void checkBox_3_CheckedChanged(object sender, EventArgs e)
	{
		if (checkBox_3.Checked)
		{
			string_10 = "yes";
		}
		if (!checkBox_3.Checked)
		{
			string_10 = "no";
		}
	}

	private void checkBox_4_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void method_12(object sender, EventArgs e)
	{
		string_1 = comboBox_3.Text;
	}

	private void method_13(object sender, EventArgs e)
	{
		string_2 = comboBox_2.Text;
	}

	private void method_14(object sender, EventArgs e)
	{
		string_3 = comboBox_1.Text;
	}

	private void button_2_Click(object sender, EventArgs e)
	{
		if (connection.disconnected())
		{
			bool_2 = true;
			connection.method_11();
			timer_0.Enabled = false;
			showMessage("Stopped Logging");
		}
	}

	private void button_31_Click(object sender, EventArgs e)
	{
		FlashingBox.Visible = false;
		IormisifXG.Visible = false;
	}

	private void button_32_Click(object sender, EventArgs e)
	{
		FlashingBox.Visible = true;
		IormisifXG.Visible = true;
	}

	private void method_15()
	{
		showMessage("Starting...");
		connect("HS");
		connection.startFilters();
		Thread.Sleep(100);
		byte[] ecmsbl = Resources.ecmsbl;
		List<SAE.J2534.Message> list = connection.method_28(ecmsbl);
		showMessage("Connecting to ECM...");
		connection.GrwByraesO(connection.hsChannelId, 122, 49, 192, 0);
		Thread.Sleep(500);
		showMessage("Uploading SBL...");
		foreach (SAE.J2534.Message item in list)
		{
			connection.sendMessage(connection.hsChannelId, connection.testerCANID, connection.method_30(122, item.Data));
		}
		showMessage("Executing SBL...");
		connection.GrwByraesO(connection.hsChannelId, 122, 49, 192, 0);
		Thread.Sleep(100);
		connection.method_29(connection.hsChannelId, 122);
		Thread.Sleep(1000);
		connection.cleanRxBufer();
		showMessage("Reading ECM...");
		Thread.Sleep(100);
		byte[] array = new byte[1048576];
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < 1048575; i += 6)
		{
			byte b = (byte)((i & 0xFF0000) >> 16);
			byte b2 = (byte)((i & 0xFF00) >> 8);
			byte b3 = (byte)(i & 0xFF);
			connection.sendMessage(connection.hsChannelId, new byte[4] { 0, 15, 255, 254 }, new byte[8] { 122, 188, 0, b, b2, b3, 0, 0 });
			GetMessageResults getMessageResults = connection.readMessages(connection.hsChannelId, 1, 1000);
			num2 = (int)Math.Round((double)i / 1048575.0 * 100.0, 0);
			progressBar_0.Value = num2;
			showMessage("Reading " + num2 + "%");
			SAE.J2534.Message[] messages = getMessageResults.Messages;
			SAE.J2534.Message[] array2 = messages;
			foreach (SAE.J2534.Message message in array2)
			{
				array[num * 6] = message.Data[6];
				array[num * 6 + 1] = message.Data[7];
				array[num * 6 + 2] = message.Data[8];
				array[num * 6 + 3] = message.Data[9];
				if (num < 174762)
				{
					array[num * 6 + 4] = message.Data[10];
				}
				if (num < 174762)
				{
					array[num * 6 + 5] = message.Data[11];
				}
				num++;
			}
		}
		method_24("HS");
		progressBar_0.Value = 0;
		showMessage("Done.");
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.Filter = "Binary (*.bin)|*.bin";
		saveFileDialog.Title = "Save Binary";
		saveFileDialog.ShowDialog();
		if (saveFileDialog.FileName != "")
		{
			File.WriteAllBytes(saveFileDialog.FileName, array);
		}
	}

	private void btnReadECU_Click(object sender, EventArgs e)
	{
		if (!connection.disconnected())
		{
			return;
		}
		if (!chkNoCompat.Checked && !isCommandSupported(vehicleData.ecmnum, "readflash"))
		{
			MessageBox.Show("Operation aborted: This module (" + vehicleData.ecmnum + ") is not on the list of supported modules for this operation. If you are a tester, you can (at your own risk) override this check and report your findings to the OpenMoose team. ");
		}
		else if (Convert.ToUInt16(vehicleData.ModelYear) <= 2007 && !checkBox_8.Checked)
		{
			if (Convert.ToUInt16(vehicleData.ModelYear) > 2004 && !checkBox_8.Checked)
			{
				showMessage("Starting...");
				connect("HS");
				connection.startFilters();
				Thread.Sleep(100);
				byte[] ecmsbl = Resources.ecmsbl2;
				List<SAE.J2534.Message> list = connection.method_28(ecmsbl);
				showMessage("Connecting to ECM...");
				connection.GrwByraesO(connection.hsChannelId, 122, 48, 0, 0);
				Thread.Sleep(500);
				showMessage("Uploading SBL...");
				foreach (SAE.J2534.Message item in list)
				{
					connection.sendMessage(connection.hsChannelId, connection.testerCANID, connection.method_30(122, item.Data));
				}
				showMessage("Executing SBL...");
				connection.GrwByraesO(connection.hsChannelId, 122, 48, 0, 0);
				Thread.Sleep(100);
				connection.method_29(connection.hsChannelId, 122);
				Thread.Sleep(1000);
				connection.cleanRxBufer();
				showMessage("Reading ECM...");
				Thread.Sleep(100);
				byte[] array = new byte[1048576];
				int num = 0;
				int num2 = 0;
				for (int i = 1048576; i < 2095105; i += 2048)
				{
					byte b = (byte)((i & 0xFF0000) >> 16);
					byte b2 = (byte)((i & 0xFF00) >> 8);
					byte b3 = (byte)(i & 0xFF);
					connection.sendMessage(connection.hsChannelId, new byte[4], new byte[8] { 82, 0, b, b2, b3, 8, 0, 0 });
					GetMessageResults getMessageResults = connection.readMessages(connection.hsChannelId, 256, 1000);
					num2 = (int)Math.Round((double)(i - 1048576) / 1048575.0 * 100.0, 0);
					progressBar_0.Value = num2;
					showMessage("Reading " + num2 + "%");
					SAE.J2534.Message[] messages = getMessageResults.Messages;
					SAE.J2534.Message[] array2 = messages;
					foreach (SAE.J2534.Message message in array2)
					{
						array[num * 8] = message.Data[4];
						array[num * 8 + 1] = message.Data[5];
						array[num * 8 + 2] = message.Data[6];
						array[num * 8 + 3] = message.Data[7];
						array[num * 8 + 4] = message.Data[8];
						array[num * 8 + 5] = message.Data[9];
						array[num * 8 + 6] = message.Data[10];
						array[num * 8 + 7] = message.Data[11];
						num++;
					}
				}
				connection.sendMessage(connection.hsChannelId, new byte[4], new byte[8] { 1, 0, 0, 2, 1, 0, 0, 0 });
				method_24("HS");
				progressBar_0.Value = 0;
				showMessage("Done.");
				SaveFileDialog saveFileDialog = new SaveFileDialog();
				saveFileDialog.Filter = "Binary (*.bin)|*.bin";
				saveFileDialog.Title = "Save Binary";
				saveFileDialog.ShowDialog();
				if (saveFileDialog.FileName != "")
				{
					File.WriteAllBytes(saveFileDialog.FileName, array);
				}
			}
			else
			{
				method_15();
			}
		}
		else
		{
			method_15();
		}
	}

	private int method_16(byte[] byte_3)
	{
		int num = 0;
		int num2 = 129028;
		while (byte_3[num2] == byte.MaxValue || byte_3[num2] == 103)
		{
			num2 += 16;
			num++;
			if (num2 >= 130047)
			{
				break;
			}
		}
		return num;
	}

	private List<long> method_17(byte[] byte_3, byte[] byte_4)
	{
		if (byte_3 == null)
		{
			throw new ArgumentNullException("value");
		}
		if (byte_4 == null)
		{
			throw new ArgumentNullException("pattern");
		}
		long num = byte_3.Length;
		long num2 = byte_4.Length;
		if (num != 0L && num2 != 0L && num2 <= num)
		{
			long[] array = new long[256];
			for (long num3 = 0L; num3 < 256; num3++)
			{
				array[num3] = num2;
			}
			long num4 = num2 - 1;
			for (long num5 = 0L; num5 < num4; num5++)
			{
				array[byte_4[num5]] = num4 - num5;
			}
			long num6 = 0L;
			List<long> list = new List<long>();
			for (; num6 <= num - num2; num6 += array[byte_3[num6 + num4]])
			{
				long num7 = num4;
				while (byte_3[num6 + num7] == byte_4[num7])
				{
					if (num7 != 0)
					{
						num7--;
						continue;
					}
					list.Add(num6);
					break;
				}
			}
			return list;
		}
		return new List<long>();
	}

	private bool method_18(byte[] byte_3)
	{
		foreach (long item in method_17(byte_3, new byte[7] { 77, 69, 55, 95, 53, 48, 48 }))
		{
			if (item > 98304 && item < 101376)
			{
				return true;
			}
		}
		foreach (long item2 in method_17(byte_3, new byte[7] { 66, 53, 50, 53, 52, 82, 84 }))
		{
			if (item2 > 98304 && item2 < 101376)
			{
				return true;
			}
		}
		return false;
	}

	private byte[] method_19(byte[] byte_3)
	{
		uint num = 49152u;
		uint num2 = 57344u;
		uint num3 = 68352u;
		uint num4 = 129024u;
		uint num5 = 130048u;
		uint num6 = 1048560u;
		uint num7 = 0u;
		uint num8 = 0u;
		uint num9 = 0u;
		uint num10 = 0u;
		byte b = 0;
		byte b2 = 0;
		byte b3 = 0;
		byte b4 = 0;
		int num11 = 0;
		num11 = method_16(byte_3);
		if (method_18(byte_3))
		{
			for (uint num12 = num; num12 < num2; num12 += 2)
			{
				num7 += byte_3[num12];
				num8 += byte_3[num12 + 1];
			}
			for (uint num13 = num3; num13 < num4; num13 += 2)
			{
				num7 += byte_3[num13];
				num8 += byte_3[num13 + 1];
			}
			for (uint num14 = num5; num14 < num6; num14 += 2)
			{
				num7 += byte_3[num14];
				num8 += byte_3[num14 + 1];
			}
			num9 = (num7 >> 8) + num8;
			uint num15 = num9 >> 8;
			num10 = num15 >> 8;
			b = (byte)num7;
			b2 = (byte)num9;
			b3 = (byte)num15;
			b4 = (byte)num10;
			byte_3[1048560] = b;
			byte_3[1048561] = b2;
			byte_3[1048562] = b3;
			byte_3[1048563] = b4;
			byte_3[1048560] = b;
			byte_3[1048561] = b2;
			byte_3[1048562] = b3;
			byte_3[1048563] = b4;
		}
		uint num16 = 129024u;
		for (uint num17 = 0u; num17 < num11; num17++)
		{
			byte[] array = new byte[16];
			Array.Copy(byte_3, num16 + num17 * 16, array, 0L, 16L);
			int num18 = (array[3] << 24) | (array[2] << 16) | (array[1] << 8) | array[0];
			uint num19 = (uint)((array[7] << 24) | (array[6] << 16) | (array[5] << 8) | array[4]);
			uint num20 = (uint)((array[11] << 24) | (array[10] << 16) | (array[9] << 8) | array[8]);
			uint num21 = 0u;
			for (uint num22 = (uint)num18; num22 < num19; num22 += 2)
			{
				num21 += (uint)((byte_3[num22 + 1] << 8) + byte_3[num22]);
			}
			if (num21 != num20)
			{
				byte b5 = (byte)(num20 & 0xFF);
				byte b6 = (byte)((num20 & 0xFF00) >> 8);
				byte b7 = (byte)((num20 & 0xFF0000) >> 16);
				byte b8 = (byte)((num20 & 0xFF000000u) >> 24);
				byte b9 = (byte)(~num20 & 0xFF);
				byte b10 = (byte)((~num20 & 0xFF00) >> 8);
				byte b11 = (byte)((~num20 & 0xFF0000) >> 16);
				byte b12 = (byte)((~num20 & 0xFF000000u) >> 24);
				byte_3[num16 + num17 * 16 + 8] = b5;
				byte_3[num16 + num17 * 16 + 9] = b6;
				byte_3[num16 + num17 * 16 + 10] = b7;
				byte_3[num16 + num17 * 16 + 11] = b8;
				byte_3[num16 + num17 * 16 + 12] = b9;
				byte_3[num16 + num17 * 16 + 13] = b10;
				byte_3[num16 + num17 * 16 + 14] = b11;
				byte_3[num16 + num17 * 16 + 15] = b12;
			}
		}
		return byte_3;
	}

	private bool method_20(byte[] byte_3)
	{
		bool result = true;
		uint num = 49152u;
		uint num2 = 57344u;
		uint num3 = 68352u;
		uint num4 = 129024u;
		uint num5 = 130048u;
		uint num6 = 1048560u;
		uint num7 = 0u;
		uint num8 = 0u;
		uint num9 = 0u;
		uint num10 = 0u;
		byte b = 0;
		byte b2 = 0;
		byte b3 = 0;
		byte b4 = 0;
		int num11 = 0;
		num11 = method_16(byte_3);
		if (method_18(byte_3))
		{
			for (uint num12 = num; num12 < num2; num12 += 2)
			{
				num7 += byte_3[num12];
				num8 += byte_3[num12 + 1];
			}
			for (uint num13 = num3; num13 < num4; num13 += 2)
			{
				num7 += byte_3[num13];
				num8 += byte_3[num13 + 1];
			}
			for (uint num14 = num5; num14 < num6; num14 += 2)
			{
				num7 += byte_3[num14];
				num8 += byte_3[num14 + 1];
			}
			num9 = (num7 >> 8) + num8;
			uint num15 = num9 >> 8;
			num10 = num15 >> 8;
			b = (byte)num7;
			b2 = (byte)num9;
			b3 = (byte)num15;
			b4 = (byte)num10;
			if (byte_3[1048560] != b)
			{
				result = false;
			}
			if (byte_3[1048561] != b2)
			{
				result = false;
			}
			if (byte_3[1048562] != b3)
			{
				result = false;
			}
			if (byte_3[1048563] != b4)
			{
				result = false;
			}
		}
		uint num16 = 129024u;
		for (uint num17 = 0u; num17 < num11; num17++)
		{
			byte[] array = new byte[16];
			Array.Copy(byte_3, num16 + num17 * 16, array, 0L, 16L);
			int num18 = (array[3] << 24) | (array[2] << 16) | (array[1] << 8) | array[0];
			uint num19 = (uint)((array[7] << 24) | (array[6] << 16) | (array[5] << 8) | array[4]);
			uint num20 = (uint)((array[11] << 24) | (array[10] << 16) | (array[9] << 8) | array[8]);
			uint num21 = 0u;
			for (uint num22 = (uint)num18; num22 < num19; num22 += 2)
			{
				num21 += (uint)((byte_3[num22 + 1] << 8) + byte_3[num22]);
			}
			if (num21 != num20)
			{
				result = false;
			}
		}
		return result;
	}

	private byte method_21(byte[] byte_3)
	{
		return byte.MaxValue;
	}

	private void btnFlashECU_Click(object sender, EventArgs e)
	{
		if (!connection.disconnected())
		{
			return;
		}
		if (!chkNoCompat.Checked)
		{
			if ((vehicleData.ecmnum == "Not Present") | (vehicleData.ecmnum == null))
			{
				MessageBox.Show("Operation aborted: ECU Not Present or vehicle has not been identified");
				return;
			}
			if (!isCommandSupported(vehicleData.ecmnum, "writeflash"))
			{
				MessageBox.Show("Operation aborted: This module (" + vehicleData.ecmnum + ") is not on the list of supported modules for this operation. If you are a tester, you can (at your own risk) override this check and report your findings to the OpenMoose team. ");
				return;
			}
		}
		showMessage("Starting...");
		bool flag = false;
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "Binary (*.bin)|*.bin";
		openFileDialog.Title = "Load ECM bin";
		openFileDialog.ShowDialog();
		byte[] array = new byte[1048576];
		if (openFileDialog.FileName == "")
		{
			return;
		}
		array = File.ReadAllBytes(openFileDialog.FileName);
		if (array.Length != 1048576)
		{
			array = Enumerable.Repeat((byte)0, 1048576).ToArray();
		}
		if (array[0] != 234)
		{
			flag = true;
		}
		if (array[1048574] != 131)
		{
			flag = true;
		}
		if (array[1048575] != 131)
		{
			flag = true;
		}
		if (flag)
		{
			MessageBox.Show("This is not a valid ECM bin, flash routine aborted.");
			return;
		}
		if (!checkBox_9.Checked)
		{
			VolvoChecksumUpdater volvoChecksumUpdater = new VolvoChecksumUpdater(openFileDialog.FileName);
			if (!volvoChecksumUpdater.updateChecksums(checkOnly: true))
			{
				volvoChecksumUpdater.updateChecksums(checkOnly: false);
				MessageBox.Show("Checksum has been corrected");
				array = File.ReadAllBytes(openFileDialog.FileName);
			}
		}
		if (MessageBox.Show("Make sure the engine is not running, and the key is in Pos-II (IGN ON)", "Ready?", MessageBoxButtons.YesNo) != DialogResult.Yes)
		{
			return;
		}
		showMessage("Enter Programming Mode...");
		connect("HS");
		connection.startFilters();
		Thread.Sleep(100);
		byte[] ecmsbl = Resources.ecmsbl;
		List<SAE.J2534.Message> list = connection.method_28(ecmsbl);
		showMessage("Connecting to ECM...");
		connection.GrwByraesO(connection.hsChannelId, 122, 49, 192, 0);
		Thread.Sleep(500);
		showMessage("Uploading SBL...");
		foreach (SAE.J2534.Message item in list)
		{
			connection.sendMessage(connection.hsChannelId, connection.testerCANID, connection.method_30(122, item.Data));
		}
		showMessage("Executing SBL...");
		connection.GrwByraesO(connection.hsChannelId, 122, 49, 192, 0);
		Thread.Sleep(100);
		connection.cleanRxBufer();
		connection.method_29(connection.hsChannelId, 122);
		if (connection.readMessages(connection.hsChannelId, 1, 500).Messages.Count() == 0)
		{
			MessageBox.Show("SBL Failed to start!");
			return;
		}
		Thread.Sleep(1000);
		connection.cleanRxBufer();
		showMessage("Writing ECM...");
		Thread.Sleep(300);
		byte[] array2 = new byte[24576];
		byte[] array3 = new byte[983040];
		Array.Copy(array, 32768, array2, 0, 24576);
		Array.Copy(array, 65536, array3, 0, 983040);
		List<SAE.J2534.Message> list2 = connection.method_28(array2);
		List<SAE.J2534.Message> list3 = connection.method_28(array3);
		showMessage("Erasing Flash...");
		connection.GrwByraesO(connection.hsChannelId, 122, 0, 128, 0);
		Thread.Sleep(300);
		connection.method_31(connection.hsChannelId, 122);
		Thread.Sleep(4000);
		connection.GrwByraesO(connection.hsChannelId, 122, 1, 0, 0);
		Thread.Sleep(300);
		connection.method_31(connection.hsChannelId, 122);
		Thread.Sleep(1000);
		double num = 32768.0;
		int num2 = 0;
		showMessage("Writing ECU 0%");
		connection.GrwByraesO(connection.hsChannelId, 122, 0, 128, 0);
		foreach (SAE.J2534.Message item2 in list2)
		{
			num += 6.0;
			num2 = (int)Math.Round(num / 1048576.0 * 100.0, 0);
			if (num % 1000.0 == 0.0)
			{
				progressBar_0.Value = num2;
				showMessage("Writing ECU " + num2 + "%");
			}
			connection.sendMessage(connection.hsChannelId, connection.testerCANID, new byte[8]
			{
				122,
				174,
				item2.Data[0],
				item2.Data[1],
				item2.Data[2],
				item2.Data[3],
				item2.Data[4],
				item2.Data[5]
			});
		}
		Thread.Sleep(500);
		connection.GrwByraesO(connection.hsChannelId, 122, 0, 128, 0);
		connection.method_32(connection.hsChannelId, 122, 0, 224, 0);
		num = 65536.0;
		connection.GrwByraesO(connection.hsChannelId, 122, 1, 0, 0);
		foreach (SAE.J2534.Message item3 in list3)
		{
			num += 6.0;
			if (num % 1000.0 == 0.0)
			{
				num2 = (int)Math.Round(num / 1048576.0 * 100.0, 0);
				progressBar_0.Value = num2;
				showMessage("Writing ECU " + num2 + "%");
			}
			connection.sendMessage(connection.hsChannelId, connection.testerCANID, new byte[8]
			{
				122,
				174,
				item3.Data[0],
				item3.Data[1],
				item3.Data[2],
				item3.Data[3],
				item3.Data[4],
				item3.Data[5]
			});
		}
		connection.GrwByraesO(connection.hsChannelId, 122, 1, 0, 0);
		connection.method_32(connection.hsChannelId, 122, 16, 0, 0);
		progressBar_0.Value = 0;
		method_24("HS");
		showMessage("Done Flashing ECU");
	}

	private void button_39_Click(object sender, EventArgs e)
	{
		if (connection.disconnected())
		{
			connect("");
		}
	}

	private void button_38_Click(object sender, EventArgs e)
	{
		if (connection.disconnected())
		{
			method_24("");
		}
	}

	private void button_23_Click(object sender, EventArgs e)
	{
		if (!connection.disconnected())
		{
			return;
		}
		if (!(textBox_2.Text == "000000000000") && !(textBox_2.Text == "") && (textBox_2.Text.Length == 12 || textBox_2.Text.Length == 17 || textBox_2.Text.Replace(" ", "").Length == 12))
		{
			if (vehicleData.ModelYear == null)
			{
				MessageBox.Show("Operation not supported: Vehicle has not been read");
				return;
			}
			if (Convert.ToInt16(vehicleData.ModelYear) <= 2004)
			{
				MessageBox.Show("This operation isn't supported on 2004 and earlier vehicles");
				return;
			}
			if (!bool_3)
			{
				MessageBox.Show("Your CEM could not be identified or is not on the list of compatible modules");
				return;
			}
			showMessage("Starting...");
			showMessage("Enter Programming Mode...");
			connect("HS");
			connection.cleanRxBufer();
			connection.startFilters();
			Thread.Sleep(100);
			textBox_2.Text = textBox_2.Text.Replace(" ", "");
			string s = textBox_2.Text.Substring(0, 2);
			uint num = method_22(uint.Parse(s));
			s = textBox_2.Text.Substring(2, 2);
			uint num2 = method_22(uint.Parse(s));
			s = textBox_2.Text.Substring(4, 2);
			uint num3 = method_22(uint.Parse(s));
			s = textBox_2.Text.Substring(6, 2);
			uint num4 = method_22(uint.Parse(s));
			s = textBox_2.Text.Substring(8, 2);
			uint num5 = method_22(uint.Parse(s));
			s = textBox_2.Text.Substring(10, 2);
			uint num6 = method_22(uint.Parse(s));
			int num7 = 1;
			connection.cleanRxBufer();
			GetMessageResults getMessageResults;
			do
			{
				connection.sendMessage(connection.hsChannelId, connection.testerCANID, new byte[8]
				{
					80,
					190,
					(byte)num,
					(byte)num2,
					(byte)num3,
					(byte)num4,
					(byte)num5,
					(byte)num6
				});
				num7++;
				Application.DoEvents();
				getMessageResults = connection.readMessages(connection.hsChannelId, 1, 100);
				if (num7 == 5)
				{
					throw new Exception("NO RESPONSE");
				}
			}
			while (getMessageResults == null);
			SAE.J2534.Message[] messages = getMessageResults.Messages;
			int num8 = 0;
			while (true)
			{
				if (num8 < messages.Length)
				{
					SAE.J2534.Message message = messages[num8];
					if (message.Data[5] != 185 || message.Data[6] != 0)
					{
						break;
					}
					showMessage("PIN Accepted");
					num8++;
					continue;
				}
				byte[] byte_ = (byte[])Resources.ResourceManager.GetObject("flashdumpsbl");
				List<SAE.J2534.Message> list = connection.method_28(byte_);
				showMessage("Connecting to CEM...");
				connection.GrwByraesO(connection.hsChannelId, 80, 0, 12, 0);
				Thread.Sleep(500);
				showMessage("Uploading SBL...");
				foreach (SAE.J2534.Message item in list)
				{
					connection.sendMessage(connection.hsChannelId, connection.testerCANID, connection.method_30(80, item.Data));
				}
				showMessage("Executing SBL...");
				connection.GrwByraesO(connection.hsChannelId, 80, 0, 12, 0);
				Thread.Sleep(100);
				connection.method_29(connection.hsChannelId, 80);
				getMessageResults = connection.readMessages(connection.hsChannelId, 1, 250);
				messages = getMessageResults.Messages;
				num8 = 0;
				while (true)
				{
					if (num8 < messages.Length)
					{
						SAE.J2534.Message message2 = messages[num8];
						if (message2.Data[4] != 80 || message2.Data[5] != 160)
						{
							break;
						}
						showMessage("SBL Running");
						num8++;
						continue;
					}
					showMessage("Reading CEM...");
					Thread.Sleep(100);
					byte[] array = new byte[327696];
					int num9 = 0;
					int num10 = 0;
					int num11 = 0;
					showMessage("Reading CEM Flash...");
					while (num10 < 327680)
					{
						GetMessageResults getMessageResults2 = connection.readMessages(connection.hsChannelId, 100, 2500);
						while (getMessageResults2.Messages.Count() == 0)
						{
						}
						messages = getMessageResults2.Messages;
						SAE.J2534.Message[] array2 = messages;
						foreach (SAE.J2534.Message message3 in array2)
						{
							array[num11] = message3.Data[6];
							array[num11 + 1] = message3.Data[7];
							array[num11 + 2] = message3.Data[8];
							array[num11 + 3] = message3.Data[9];
							array[num11 + 4] = message3.Data[10];
							array[num11 + 5] = message3.Data[11];
							num11 += 6;
							num10 += 6;
							if (num11 % 128 == 0)
							{
								showMessage("Reading Flash 0x" + num10.ToString("X6"));
								num9 = (int)Math.Round((double)num10 / 327680.0 * 100.0, 0);
								progressBar_0.Value = num9;
							}
						}
					}
					method_24("HS");
					progressBar_0.Value = 0;
					showMessage("Done.");
					SaveFileDialog saveFileDialog = new SaveFileDialog();
					saveFileDialog.Filter = "Binary (*.bin)|*.bin";
					saveFileDialog.Title = "Save Binary";
					saveFileDialog.ShowDialog();
					if (saveFileDialog.FileName != "")
					{
						byte[] array3 = new byte[327680];
						Array.Copy(array, array3, array3.Length);
						File.WriteAllBytes(saveFileDialog.FileName, array3);
					}
					return;
				}
				showMessage("SBL Failed");
				method_24("HS");
				return;
			}
			showMessage("PIN REJECTED");
			method_24("HS");
		}
		else
		{
			MessageBox.Show("CEM Pin is required for this operation");
		}
	}

	private uint method_22(uint uint_0)
	{
		return (uint_0 / 10 << 4) | (uint_0 % 10);
	}

	private void connect(string busType)
	{
		if (checkBox_6.Checked)
		{
			if (busType == "HS")
			{
				connection.sleepHS();
			}
			if (busType == "MS")
			{
				connection.sleepMS();
			}
		}
		else
		{
			connection.Sleep();
		}
	}

	private void method_24(string string_13)
	{
		if (checkBox_6.Checked)
		{
			if (string_13 == "HS")
			{
				connection.method_22();
			}
			if (string_13 == "MS")
			{
				connection.method_23();
			}
		}
		else
		{
			connection.Wake();
		}
	}

	private void checkBox_6_CheckedChanged(object sender, EventArgs e)
	{
		if (checkBox_6.Checked)
		{
			button_36.Visible = true;
			button_37.Visible = true;
			button_34.Visible = true;
			button_35.Visible = true;
		}
		else
		{
			button_36.Visible = false;
			button_37.Visible = false;
			button_34.Visible = false;
			button_35.Visible = false;
		}
	}

	private void button_21_Click(object sender, EventArgs e)
	{
		if (!connection.disconnected())
		{
			return;
		}
		if (!(textBox_2.Text == "000000000000") && !(textBox_2.Text == "") && (textBox_2.Text.Length == 12 || textBox_2.Text.Length == 17 || textBox_2.Text.Replace(" ", "").Length == 12))
		{
			if (vehicleData.ModelYear == null)
			{
				MessageBox.Show("Operation not supported: Vehicle has not been read");
				return;
			}
			if (Convert.ToInt16(vehicleData.ModelYear) <= 2004)
			{
				MessageBox.Show("This operation isn't supported on 2004 and earlier vehicles");
				return;
			}
			if (!bool_3)
			{
				MessageBox.Show("Your CEM could not be identified or is not on the list of compatible modules");
				return;
			}
			showMessage("Starting...");
			showMessage("Enter Programming Mode...");
			connect("HS");
			connection.cleanRxBufer();
			connection.startFilters();
			Thread.Sleep(100);
			textBox_2.Text = textBox_2.Text.Replace(" ", "");
			string s = textBox_2.Text.Substring(0, 2);
			uint num = method_22(uint.Parse(s));
			s = textBox_2.Text.Substring(2, 2);
			uint num2 = method_22(uint.Parse(s));
			s = textBox_2.Text.Substring(4, 2);
			uint num3 = method_22(uint.Parse(s));
			s = textBox_2.Text.Substring(6, 2);
			uint num4 = method_22(uint.Parse(s));
			s = textBox_2.Text.Substring(8, 2);
			uint num5 = method_22(uint.Parse(s));
			s = textBox_2.Text.Substring(10, 2);
			uint num6 = method_22(uint.Parse(s));
			int num7 = 1;
			connection.cleanRxBufer();
			GetMessageResults getMessageResults;
			do
			{
				connection.sendMessage(connection.hsChannelId, connection.testerCANID, new byte[8]
				{
					80,
					190,
					(byte)num,
					(byte)num2,
					(byte)num3,
					(byte)num4,
					(byte)num5,
					(byte)num6
				});
				num7++;
				Application.DoEvents();
				getMessageResults = connection.readMessages(connection.hsChannelId, 1, 100);
				if (num7 == 5)
				{
					throw new Exception("NO RESPONSE");
				}
			}
			while (getMessageResults == null);
			SAE.J2534.Message[] messages = getMessageResults.Messages;
			int num8 = 0;
			while (true)
			{
				if (num8 < messages.Length)
				{
					SAE.J2534.Message message = messages[num8];
					if (message.Data[5] != 185 || message.Data[6] != 0)
					{
						break;
					}
					showMessage("PIN Accepted");
					num8++;
					continue;
				}
				byte[] byte_ = (byte[])Resources.ResourceManager.GetObject("cem-eep-sbl");
				List<SAE.J2534.Message> list = connection.method_28(byte_);
				showMessage("Connecting to CEM...");
				connection.GrwByraesO(connection.hsChannelId, 80, 0, 12, 0);
				Thread.Sleep(500);
				showMessage("Uploading SBL...");
				foreach (SAE.J2534.Message item in list)
				{
					connection.sendMessage(connection.hsChannelId, connection.testerCANID, connection.method_30(80, item.Data));
				}
				showMessage("Executing SBL...");
				connection.GrwByraesO(connection.hsChannelId, 80, 0, 12, 0);
				Thread.Sleep(100);
				connection.method_29(connection.hsChannelId, 80);
				getMessageResults = connection.readMessages(connection.hsChannelId, 1, 250);
				messages = getMessageResults.Messages;
				num8 = 0;
				while (true)
				{
					if (num8 < messages.Length)
					{
						SAE.J2534.Message message2 = messages[num8];
						if (message2.Data[4] != 80 || message2.Data[5] != 160)
						{
							break;
						}
						showMessage("SBL Running");
						num8++;
						continue;
					}
					showMessage("Reading CEM...");
					Thread.Sleep(100);
					byte[] array = new byte[2128];
					int num9 = 0;
					int num10 = 0;
					showMessage("Reading CEM EEPROM...");
					while (num9 < 2048)
					{
						GetMessageResults getMessageResults2 = connection.readMessages(connection.hsChannelId, 100, 1000);
						while (getMessageResults2.Messages.Count() == 0)
						{
						}
						messages = getMessageResults2.Messages;
						SAE.J2534.Message[] array2 = messages;
						foreach (SAE.J2534.Message message3 in array2)
						{
							array[num10] = message3.Data[6];
							array[num10 + 1] = message3.Data[7];
							array[num10 + 2] = message3.Data[8];
							array[num10 + 3] = message3.Data[9];
							array[num10 + 4] = message3.Data[10];
							array[num10 + 5] = message3.Data[11];
							num10 += 6;
							num9 += 6;
							if (num10 % 128 == 0)
							{
								showMessage("Reading EEPROM 0x" + num9.ToString("X6"));
							}
						}
					}
					method_24("HS");
					progressBar_0.Value = 0;
					showMessage("Done.");
					SaveFileDialog saveFileDialog = new SaveFileDialog();
					saveFileDialog.Filter = "Binary (*.bin)|*.bin";
					saveFileDialog.Title = "Save Binary";
					saveFileDialog.ShowDialog();
					if (saveFileDialog.FileName != "")
					{
						byte[] array3 = new byte[2048];
						Array.Copy(array, array3, array3.Length);
						File.WriteAllBytes(saveFileDialog.FileName, array3);
					}
					return;
				}
				showMessage("SBL Failed");
				method_24("HS");
				return;
			}
			showMessage("PIN REJECTED");
			method_24("HS");
		}
		else
		{
			MessageBox.Show("CEM Pin is required for this operation");
		}
	}

	private void nEimnBjcBi_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("Read TCM", "This will take a long time. Are you sure?", MessageBoxButtons.YesNo) != DialogResult.Yes)
		{
			return;
		}
		showMessage("Entering Programming Mode...");
		connect("HS");
		Thread.Sleep(1000);
		this.connection.startFilters();
		Thread.Sleep(100);
		showMessage("Reading TCM...");
		Thread.Sleep(500);
		this.connection.cleanRxBufer();
		for (int i = 0; i < 524288; i++)
		{
			byte b = (byte)((i & 0xFF0000) >> 16);
			byte b2 = (byte)((i & 0xFF00) >> 8);
			byte b3 = (byte)(i & 0xFF);
			Connection connection = this.connection;
			int int_ = this.connection.hsChannelId;
			byte[] byte_ = this.connection.testerCANID;
			byte[] array = new byte[8] { 206, 110, 180, 0, 0, 0, 1, 0 };
			array[3] = b;
			array[4] = b2;
			array[5] = b3;
			connection.sendMessage(int_, byte_, array);
			if (i % 128 == 0)
			{
				showMessage("Reading " + i.ToString("X6"));
			}
			SAE.J2534.Message[] messages = this.connection.readMessages(this.connection.hsChannelId, 1, 100).Messages;
			for (int j = 0; j < messages.Length; j++)
			{
			}
		}
		method_24("HS");
	}

	private void button_12_Click(object sender, EventArgs e)
	{
		MessageBox.Show("Not yet implemented");
	}

	private void obcmrqOjQA_Click(object sender, EventArgs e)
	{
		int int_ = this.connection.hsChannelId;
		byte b = 71;
		if (!chkNoCompat.Checked)
		{
			this.connection.cleanRxBufer();
			Connection connection = this.connection;
			byte[] byte_ = this.connection.testerCANID;
			byte[] array = new byte[8] { 203, 0, 185, 240, 0, 0, 0, 0 };
			array[1] = b;
			connection.sendMessage(int_, byte_, array);
			GetMessageResults getMessageResults = this.connection.readMessages(int_, 2, 1000);
			if (getMessageResults.Messages.Count() == 0)
			{
				MessageBox.Show("Unable to identify target module");
				return;
			}
			byte[] array2 = new byte[0];
			int num = 0;
			SAE.J2534.Message[] messages = getMessageResults.Messages;
			SAE.J2534.Message[] array3 = messages;
			foreach (SAE.J2534.Message message in array3)
			{
				if ((message.Data[3] & 1) == 1)
				{
					Array.Resize(ref array2, array2.Length + 7);
					array2[num] = message.Data[5];
					array2[num + 1] = message.Data[6];
					array2[num + 2] = message.Data[7];
					array2[num + 3] = message.Data[8];
					array2[num + 4] = message.Data[9];
					array2[num + 5] = message.Data[10];
					array2[num + 6] = message.Data[11];
					num += 7;
				}
			}
			string text = method_7(array2);
			if (text.Length == 0)
			{
				MessageBox.Show("Unable to identify target module");
				return;
			}
			string text2 = text.Substring(text.IndexOf("000") + 3, text.IndexOf("20") - text.IndexOf("000") - 3);
			if (text2.Length > 10)
			{
				MessageBox.Show("Unable to identify target module");
				return;
			}
			if (!isCommandSupported(text2, "writeflash"))
			{
				MessageBox.Show("Operation aborted: This module (" + text2 + ") is not on the list of supported modules for this operation. If you are a tester, you can (at your own risk) override this check and report your findings to the OpenMoose team. ");
				return;
			}
		}
		IormisifXG.Visible = false;
		groupBox_1.Visible = true;
		FlashingBox.Visible = false;
	}

	private void button_16_Click(object sender, EventArgs e)
	{
		MessageBox.Show("Not yet implemented");
	}

	private void button_14_Click(object sender, EventArgs e)
	{
		if (!this.connection.disconnected())
		{
			return;
		}
		byte b = 71;
		int int_ = this.connection.lsChannelId;
		if (!chkNoCompat.Checked)
		{
			this.connection.cleanRxBufer();
			Connection connection = this.connection;
			byte[] byte_ = this.connection.testerCANID;
			byte[] array = new byte[8] { 203, 0, 185, 240, 0, 0, 0, 0 };
			array[1] = b;
			connection.sendMessage(int_, byte_, array);
			GetMessageResults getMessageResults = this.connection.readMessages(int_, 2, 1000);
			if (getMessageResults.Messages.Count() == 0)
			{
				MessageBox.Show("Unable to identify target module");
				return;
			}
			byte[] array2 = new byte[0];
			int num = 0;
			SAE.J2534.Message[] messages = getMessageResults.Messages;
			SAE.J2534.Message[] array3 = messages;
			foreach (SAE.J2534.Message message in array3)
			{
				if ((message.Data[3] & 1) == 1)
				{
					Array.Resize(ref array2, array2.Length + 7);
					array2[num] = message.Data[5];
					array2[num + 1] = message.Data[6];
					array2[num + 2] = message.Data[7];
					array2[num + 3] = message.Data[8];
					array2[num + 4] = message.Data[9];
					array2[num + 5] = message.Data[10];
					array2[num + 6] = message.Data[11];
					num += 7;
				}
			}
			string text = method_7(array2);
			if (text.Length == 0)
			{
				MessageBox.Show("Unable to identify target module");
				return;
			}
			string text2 = text.Substring(text.IndexOf("000") + 3, text.IndexOf("20") - text.IndexOf("000") - 3);
			if (text2.Length > 10)
			{
				MessageBox.Show("Unable to identify target module");
				return;
			}
			if (!isCommandSupported(text2, "readeep"))
			{
				MessageBox.Show("Operation aborted: This module (" + text2 + ") is not on the list of supported modules for this operation. If you are a tester, you can (at your own risk) override this check and report your findings to the OpenMoose team. ");
				return;
			}
		}
		showMessage("Entering Programming Mode...");
		connect("MS");
		Thread.Sleep(1000);
		this.connection.startFilters();
		Thread.Sleep(100);
		byte[] byte_2 = (byte[])Resources.ResourceManager.GetObject("uemsbl");
		List<SAE.J2534.Message> list = this.connection.method_28(byte_2);
		showMessage("Connecting to UEM...");
		this.connection.GrwByraesO(this.connection.lsChannelId, 71, 0, 32, 0);
		Thread.Sleep(500);
		showMessage("Uploading SBL...");
		foreach (SAE.J2534.Message item in list)
		{
			this.connection.sendMessage(this.connection.lsChannelId, this.connection.testerCANID, this.connection.method_30(71, item.Data));
		}
		showMessage("Executing SBL...");
		this.connection.GrwByraesO(this.connection.lsChannelId, 71, 0, 32, 0);
		Thread.Sleep(100);
		this.connection.method_29(this.connection.lsChannelId, 71);
		Thread.Sleep(1000);
		this.connection.cleanRxBufer();
		showMessage("Reading EEPROM...");
		Thread.Sleep(100);
		byte[] array4 = new byte[2048];
		int num2 = 0;
		for (int j = 8; j < 16; j++)
		{
			Connection connection2 = this.connection;
			int int_2 = this.connection.lsChannelId;
			byte[] byte_3 = new byte[4];
			byte[] array5 = new byte[8] { 82, 255, 0, 0, 0, 1, 0, 0 };
			array5[3] = (byte)j;
			connection2.sendMessage(int_2, byte_3, array5);
			SAE.J2534.Message[] messages2 = this.connection.readMessages(this.connection.lsChannelId, 32, 500).Messages;
			SAE.J2534.Message[] array6 = messages2;
			foreach (SAE.J2534.Message message2 in array6)
			{
				array4[num2 * 8] = message2.Data[4];
				array4[num2 * 8 + 1] = message2.Data[5];
				array4[num2 * 8 + 2] = message2.Data[6];
				array4[num2 * 8 + 3] = message2.Data[7];
				array4[num2 * 8 + 4] = message2.Data[8];
				array4[num2 * 8 + 5] = message2.Data[9];
				array4[num2 * 8 + 6] = message2.Data[10];
				array4[num2 * 8 + 7] = message2.Data[11];
				num2++;
			}
		}
		this.connection.sendMessage(this.connection.lsChannelId, new byte[4], new byte[8] { 1, 0, 0, 2, 1, 0, 0, 0 });
		method_24("MS");
		showMessage("Done.");
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.Filter = "Binary (*.bin)|*.bin";
		saveFileDialog.Title = "Save Binary";
		saveFileDialog.ShowDialog();
		if (saveFileDialog.FileName != "")
		{
			File.WriteAllBytes(saveFileDialog.FileName, array4);
		}
	}

	private void tcrmNvbycO_Click(object sender, EventArgs e)
	{
		if (!this.connection.disconnected())
		{
			return;
		}
		byte b = 81;
		int int_ = this.connection.lsChannelId;
		if (!chkNoCompat.Checked)
		{
			this.connection.cleanRxBufer();
			Connection connection = this.connection;
			byte[] byte_ = this.connection.testerCANID;
			byte[] array = new byte[8] { 203, 0, 185, 240, 0, 0, 0, 0 };
			array[1] = b;
			connection.sendMessage(int_, byte_, array);
			GetMessageResults getMessageResults = this.connection.readMessages(int_, 2, 1000);
			if (getMessageResults.Messages.Count() == 0)
			{
				MessageBox.Show("Unable to identify target module");
				return;
			}
			byte[] array2 = new byte[0];
			int num = 0;
			SAE.J2534.Message[] messages = getMessageResults.Messages;
			SAE.J2534.Message[] array3 = messages;
			foreach (SAE.J2534.Message message in array3)
			{
				if ((message.Data[3] & 1) == 1)
				{
					Array.Resize(ref array2, array2.Length + 7);
					array2[num] = message.Data[5];
					array2[num + 1] = message.Data[6];
					array2[num + 2] = message.Data[7];
					array2[num + 3] = message.Data[8];
					array2[num + 4] = message.Data[9];
					array2[num + 5] = message.Data[10];
					array2[num + 6] = message.Data[11];
					num += 7;
				}
			}
			string text = method_7(array2);
			if (text.Length == 0)
			{
				MessageBox.Show("Unable to identify target module");
				return;
			}
			string text2 = text.Substring(text.IndexOf("000") + 3, text.IndexOf("20") - text.IndexOf("000") - 3);
			if (text2.Length > 10)
			{
				MessageBox.Show("Unable to identify target module");
				return;
			}
			if (!isCommandSupported(text2, "readflash"))
			{
				MessageBox.Show("Operation aborted: This module (" + text2 + ") is not on the list of supported modules for this operation. If you are a tester, you can (at your own risk) override this check and report your findings to the OpenMoose team. ");
				return;
			}
		}
		showMessage("Entering Programming Mode...");
		connect("MS");
		Thread.Sleep(1000);
		this.connection.startFilters();
		Thread.Sleep(100);
		byte[] byte_2 = (byte[])Resources.ResourceManager.GetObject("dimsbl");
		List<SAE.J2534.Message> list = this.connection.method_28(byte_2);
		showMessage("Connecting to DIM...");
		this.connection.GrwByraesO(int_, b, 0, 32, 0);
		Thread.Sleep(500);
		showMessage("Uploading SBL...");
		foreach (SAE.J2534.Message item in list)
		{
			this.connection.sendMessage(int_, this.connection.testerCANID, this.connection.method_30(b, item.Data));
		}
		showMessage("Executing SBL...");
		this.connection.GrwByraesO(int_, b, 0, 32, 0);
		Thread.Sleep(100);
		this.connection.method_29(int_, b);
		Thread.Sleep(1000);
		this.connection.cleanRxBufer();
		showMessage("Reading FLASH...");
		Thread.Sleep(100);
		byte[] array4 = new byte[133120];
		int num2 = 0;
		for (int j = 0; j < 505; j += 8)
		{
			int num3 = j & 0xFF;
			int num4 = (j & 0xFF00) >> 8;
			showMessage("Reading " + num4.ToString("X2") + num3.ToString("X2"));
			int value = (int)Math.Round((double)j / 505.0 * 100.0, 0);
			progressBar_0.Value = value;
			this.connection.sendMessage(int_, new byte[4], new byte[8]
			{
				82,
				0,
				(byte)num4,
				(byte)num3,
				0,
				8,
				0,
				0
			});
			for (int k = 0; k < 5; k++)
			{
				SAE.J2534.Message[] messages2 = this.connection.readMessages(int_, 64, 500).Messages;
				SAE.J2534.Message[] array5 = messages2;
				foreach (SAE.J2534.Message message2 in array5)
				{
					array4[num2 * 8] = message2.Data[4];
					array4[num2 * 8 + 1] = message2.Data[5];
					array4[num2 * 8 + 2] = message2.Data[6];
					array4[num2 * 8 + 3] = message2.Data[7];
					array4[num2 * 8 + 4] = message2.Data[8];
					array4[num2 * 8 + 5] = message2.Data[9];
					array4[num2 * 8 + 6] = message2.Data[10];
					array4[num2 * 8 + 7] = message2.Data[11];
					num2++;
				}
			}
			Thread.Sleep(10);
		}
		this.connection.sendMessage(this.connection.lsChannelId, new byte[4], new byte[8] { 1, 0, 0, 2, 1, 0, 0, 0 });
		method_24("MS");
		showMessage("Done.");
		progressBar_0.Value = 0;
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.Filter = "Binary (*.bin)|*.bin";
		saveFileDialog.Title = "Save Binary";
		saveFileDialog.ShowDialog();
		byte[] array6 = new byte[131072];
		if (saveFileDialog.FileName != "")
		{
			Array.Copy(array4, array6, 131072);
			File.WriteAllBytes(saveFileDialog.FileName, array6);
		}
	}

	private void button_18_Click(object sender, EventArgs e)
	{
		if (!this.connection.disconnected())
		{
			return;
		}
		byte b = 81;
		int int_ = this.connection.lsChannelId;
		if (!chkNoCompat.Checked)
		{
			this.connection.cleanRxBufer();
			Connection connection = this.connection;
			byte[] byte_ = this.connection.testerCANID;
			byte[] array = new byte[8] { 203, 0, 185, 240, 0, 0, 0, 0 };
			array[1] = b;
			connection.sendMessage(int_, byte_, array);
			GetMessageResults getMessageResults = this.connection.readMessages(int_, 2, 1000);
			if (getMessageResults.Messages.Count() == 0)
			{
				MessageBox.Show("Unable to identify target module");
				return;
			}
			byte[] array2 = new byte[0];
			int num = 0;
			SAE.J2534.Message[] messages = getMessageResults.Messages;
			SAE.J2534.Message[] array3 = messages;
			foreach (SAE.J2534.Message message in array3)
			{
				if ((message.Data[3] & 1) == 1)
				{
					Array.Resize(ref array2, array2.Length + 7);
					array2[num] = message.Data[5];
					array2[num + 1] = message.Data[6];
					array2[num + 2] = message.Data[7];
					array2[num + 3] = message.Data[8];
					array2[num + 4] = message.Data[9];
					array2[num + 5] = message.Data[10];
					array2[num + 6] = message.Data[11];
					num += 7;
				}
			}
			string text = method_7(array2);
			if (text.Length == 0)
			{
				MessageBox.Show("Unable to identify target module");
				return;
			}
			string text2 = text.Substring(text.IndexOf("000") + 3, text.IndexOf("20") - text.IndexOf("000") - 3);
			if (text2.Length > 10)
			{
				MessageBox.Show("Unable to identify target module");
				return;
			}
			if (!isCommandSupported(text2, "readeep"))
			{
				MessageBox.Show("Operation aborted: This module (" + text2 + ") is not on the list of supported modules for this operation. If you are a tester, you can (at your own risk) override this check and report your findings to the OpenMoose team. ");
				return;
			}
		}
		showMessage("Entering Programming Mode...");
		connect("MS");
		Thread.Sleep(1000);
		this.connection.startFilters();
		Thread.Sleep(100);
		byte[] byte_2 = (byte[])Resources.ResourceManager.GetObject("dimsbl");
		List<SAE.J2534.Message> list = this.connection.method_28(byte_2);
		showMessage("Connecting to DIM...");
		this.connection.GrwByraesO(int_, b, 0, 32, 0);
		Thread.Sleep(500);
		showMessage("Uploading SBL...");
		foreach (SAE.J2534.Message item in list)
		{
			this.connection.sendMessage(int_, this.connection.testerCANID, this.connection.method_30(b, item.Data));
		}
		showMessage("Executing SBL...");
		this.connection.GrwByraesO(int_, b, 0, 32, 0);
		Thread.Sleep(100);
		this.connection.method_29(int_, b);
		Thread.Sleep(1000);
		this.connection.cleanRxBufer();
		showMessage("Reading EEPROM...");
		Thread.Sleep(100);
		byte[] array4 = new byte[2048];
		int num2 = 0;
		for (int j = 8; j < 15; j += 2)
		{
			showMessage("Reading " + j.ToString("X2"));
			Connection connection2 = this.connection;
			byte[] byte_3 = new byte[4];
			byte[] array5 = new byte[8] { 82, 255, 0, 0, 0, 2, 0, 0 };
			array5[3] = (byte)j;
			connection2.sendMessage(int_, byte_3, array5);
			SAE.J2534.Message[] messages2 = this.connection.readMessages(int_, 64, 250).Messages;
			SAE.J2534.Message[] array6 = messages2;
			foreach (SAE.J2534.Message message2 in array6)
			{
				array4[num2 * 8] = message2.Data[4];
				array4[num2 * 8 + 1] = message2.Data[5];
				array4[num2 * 8 + 2] = message2.Data[6];
				array4[num2 * 8 + 3] = message2.Data[7];
				array4[num2 * 8 + 4] = message2.Data[8];
				array4[num2 * 8 + 5] = message2.Data[9];
				array4[num2 * 8 + 6] = message2.Data[10];
				array4[num2 * 8 + 7] = message2.Data[11];
				num2++;
			}
			Thread.Sleep(500);
		}
		this.connection.sendMessage(int_, new byte[4], new byte[8] { 1, 0, 0, 2, 1, 0, 0, 0 });
		method_24("MS");
		showMessage("Done.");
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.Filter = "Binary (*.bin)|*.bin";
		saveFileDialog.Title = "Save Binary";
		saveFileDialog.ShowDialog();
		if (saveFileDialog.FileName != "")
		{
			File.WriteAllBytes(saveFileDialog.FileName, array4);
		}
	}

	private void button_25_Click(object sender, EventArgs e)
	{
		if (!this.connection.disconnected())
		{
			return;
		}
		int int_ = this.connection.hsChannelId;
		byte b = 122;
		if (!chkNoCompat.Checked)
		{
			this.connection.cleanRxBufer();
			Connection connection = this.connection;
			byte[] byte_ = this.connection.testerCANID;
			byte[] array = new byte[8] { 203, 0, 185, 240, 0, 0, 0, 0 };
			array[1] = b;
			connection.sendMessage(int_, byte_, array);
			GetMessageResults getMessageResults = this.connection.readMessages(int_, 2, 1000);
			if (getMessageResults.Messages.Count() == 0)
			{
				MessageBox.Show("Unable to identify target module");
				return;
			}
			byte[] array2 = new byte[0];
			int num = 0;
			SAE.J2534.Message[] messages = getMessageResults.Messages;
			SAE.J2534.Message[] array3 = messages;
			foreach (SAE.J2534.Message message in array3)
			{
				if ((message.Data[3] & 1) == 1)
				{
					Array.Resize(ref array2, array2.Length + 7);
					array2[num] = message.Data[5];
					array2[num + 1] = message.Data[6];
					array2[num + 2] = message.Data[7];
					array2[num + 3] = message.Data[8];
					array2[num + 4] = message.Data[9];
					array2[num + 5] = message.Data[10];
					array2[num + 6] = message.Data[11];
					num += 7;
				}
			}
			string text = method_7(array2);
			if (text.Length == 0)
			{
				MessageBox.Show("Unable to identify target module");
				return;
			}
			string text2 = text.Substring(text.IndexOf("000") + 3, text.IndexOf("20") - text.IndexOf("000") - 3);
			if (text2.Length > 10)
			{
				MessageBox.Show("Unable to identify target module");
				return;
			}
			if (!isCommandSupported(text2, "readflash"))
			{
				MessageBox.Show("Operation aborted: This module (" + text2 + ") is not on the list of supported modules for this operation. If you are a tester, you can (at your own risk) override this check and report your findings to the OpenMoose team. ");
				return;
			}
		}
		showMessage("Starting...");
		showMessage("Enter Programming Mode...");
		connect("HS");
		this.connection.startFilters();
		Thread.Sleep(100);
		byte[] ecmsbl = Resources.ecmsbl;
		List<SAE.J2534.Message> list = this.connection.method_28(ecmsbl);
		showMessage("Connecting to ECM...");
		this.connection.GrwByraesO(this.connection.hsChannelId, 122, 49, 192, 0);
		Thread.Sleep(500);
		showMessage("Uploading SBL...");
		foreach (SAE.J2534.Message item in list)
		{
			this.connection.sendMessage(this.connection.hsChannelId, this.connection.testerCANID, this.connection.method_30(122, item.Data));
		}
		showMessage("Executing SBL...");
		this.connection.GrwByraesO(this.connection.hsChannelId, 122, 49, 192, 0);
		Thread.Sleep(100);
		this.connection.method_29(this.connection.hsChannelId, 122);
		Thread.Sleep(1000);
		this.connection.cleanRxBufer();
		this.connection.startFilters();
		showMessage("Reading ECM...");
		Thread.Sleep(100);
		byte[] array4 = new byte[65552];
		showMessage("Reading RAM...");
		int num2 = 3145728;
		int num3 = 0;
		showMessage("Reading ECU RAM...");
		while (num2 < 3211264)
		{
			GetMessageResults getMessageResults2;
			do
			{
				byte b2 = (byte)(num2 >> 16);
				byte b3 = (byte)(num2 >> 8);
				byte b4 = (byte)num2;
				this.connection.sendMessage(this.connection.hsChannelId, new byte[4] { 0, 15, 255, 254 }, new byte[8] { 122, 188, 0, b2, b3, b4, 0, 0 });
				getMessageResults2 = this.connection.readMessages(this.connection.hsChannelId, 1, 100);
			}
			while (getMessageResults2.Messages.Count() == 0);
			SAE.J2534.Message[] messages2 = getMessageResults2.Messages;
			SAE.J2534.Message[] array5 = messages2;
			foreach (SAE.J2534.Message message2 in array5)
			{
				array4[num3] = message2.Data[6];
				array4[num3 + 1] = message2.Data[7];
				array4[num3 + 2] = message2.Data[8];
				array4[num3 + 3] = message2.Data[9];
				array4[num3 + 4] = message2.Data[10];
				array4[num3 + 5] = message2.Data[11];
				num3 += 6;
				num2 += 6;
				if (num3 % 128 == 0)
				{
					showMessage("Reading RAM 0x" + num2.ToString("X6"));
				}
			}
		}
		method_24("HS");
		progressBar_0.Value = 0;
		showMessage("Done.");
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.Filter = "Binary (*.bin)|*.bin";
		saveFileDialog.Title = "Save Binary";
		saveFileDialog.ShowDialog();
		if (saveFileDialog.FileName != "")
		{
			byte[] array6 = new byte[65536];
			Array.Copy(array4, array6, array6.Length);
			File.WriteAllBytes(saveFileDialog.FileName, array6);
		}
	}

	private void btnReadECUEEP_Click(object sender, EventArgs e)
	{
		if (!chkNoCompat.Checked && !isCommandSupported(vehicleData.ecmnum, "readeep"))
		{
			MessageBox.Show("Operation aborted: This module (" + vehicleData.ecmnum + ") is not on the list of supported modules for this operation. If you are a tester, you can (at your own risk) override this check and report your findings to the OpenMoose team. ");
			return;
		}
		showMessage("Starting...");
		connect("HS");
		this.connection.startFilters();
		Thread.Sleep(100);
		byte[] ecmsbl = Resources.ecmsbl2;
		List<SAE.J2534.Message> list = this.connection.method_28(ecmsbl);
		showMessage("Connecting to ECM...");
		this.connection.GrwByraesO(this.connection.hsChannelId, 122, 48, 0, 0);
		Thread.Sleep(500);
		showMessage("Uploading SBL...");
		foreach (SAE.J2534.Message item in list)
		{
			this.connection.sendMessage(this.connection.hsChannelId, this.connection.testerCANID, this.connection.method_30(122, item.Data));
		}
		showMessage("Executing SBL...");
		this.connection.GrwByraesO(this.connection.hsChannelId, 122, 48, 0, 0);
		Thread.Sleep(100);
		this.connection.method_29(this.connection.hsChannelId, 122);
		Thread.Sleep(1000);
		this.connection.cleanRxBufer();
		showMessage("Reading ECM EEPROM...");
		byte[] array = new byte[1024];
		int num = 0;
		for (int i = 0; i < 961; i += 64)
		{
			byte b = (byte)((i & 0xFF0000) >> 16);
			byte b2 = (byte)((i & 0xFF00) >> 8);
			byte b3 = (byte)(i & 0xFF);
			Thread.Sleep(100);
			Connection connection = this.connection;
			int int_ = this.connection.hsChannelId;
			byte[] byte_ = new byte[4];
			byte[] array2 = new byte[8] { 82, 255, 0, 0, 0, 0, 64, 0 };
			array2[2] = b;
			array2[3] = b2;
			array2[4] = b3;
			connection.sendMessage(int_, byte_, array2);
			SAE.J2534.Message[] messages = this.connection.readMessages(this.connection.hsChannelId, 8, 1000).Messages;
			SAE.J2534.Message[] array3 = messages;
			foreach (SAE.J2534.Message message in array3)
			{
				array[num * 8] = message.Data[4];
				array[num * 8 + 1] = message.Data[5];
				array[num * 8 + 2] = message.Data[6];
				array[num * 8 + 3] = message.Data[7];
				array[num * 8 + 4] = message.Data[8];
				array[num * 8 + 5] = message.Data[9];
				array[num * 8 + 6] = message.Data[10];
				array[num * 8 + 7] = message.Data[11];
				num++;
			}
		}
		method_24("HS");
		progressBar_0.Value = 0;
		showMessage("Done.");
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.Filter = "Binary (*.bin)|*.bin";
		saveFileDialog.Title = "Save Binary";
		saveFileDialog.ShowDialog();
		if (saveFileDialog.FileName != "")
		{
			File.WriteAllBytes(saveFileDialog.FileName, array);
		}
	}

	private void button_26_Click(object sender, EventArgs e)
	{
		IormisifXG.Visible = true;
		groupBox_1.Visible = false;
		FlashingBox.Visible = true;
	}

	private void groupBox_1_Enter(object sender, EventArgs e)
	{
	}

	private void timer_2_Tick(object sender, EventArgs e)
	{
		connection.Sleep(Lite: true);
		timer_2.Tag = (int)timer_2.Tag + 1;
		if ((int)timer_2.Tag > 5000)
		{
			showMessage("Connected Idle");
			timer_2.Enabled = false;
		}
	}

	private void button_27_Click(object sender, EventArgs e)
	{
		timer_2.Enabled = false;
		showMessage("Starting FLASH routine...");
		Thread.Sleep(1000);
		showMessage("Enter Programming Mode...");
		connect("HS");
		connection.startFilters();
		Thread.Sleep(100);
		byte[] ecmsbl = Resources.ecmsbl;
		List<SAE.J2534.Message> list = connection.method_28(ecmsbl);
		showMessage("Connecting to ECM...");
		connection.GrwByraesO(connection.hsChannelId, 122, 49, 192, 0);
		Thread.Sleep(500);
		showMessage("Uploading SBL...");
		foreach (SAE.J2534.Message item in list)
		{
			connection.sendMessage(connection.hsChannelId, connection.testerCANID, connection.method_30(122, item.Data));
		}
		showMessage("Executing SBL...");
		connection.GrwByraesO(connection.hsChannelId, 122, 49, 192, 0);
		Thread.Sleep(100);
		connection.cleanRxBufer();
		connection.method_29(connection.hsChannelId, 122);
		if (connection.readMessages(connection.hsChannelId, 1, 500).Messages.Count() == 0)
		{
			MessageBox.Show("SBL Failed to start!");
			return;
		}
		Thread.Sleep(1000);
		connection.cleanRxBufer();
		showMessage("Writing ECM...");
		Thread.Sleep(100);
		byte[] array = new byte[24576];
		byte[] array2 = new byte[983040];
		Array.Copy(byte_0, 32768, array, 0, 24576);
		Array.Copy(byte_0, 65536, array2, 0, 983040);
		List<SAE.J2534.Message> list2 = connection.method_28(array);
		List<SAE.J2534.Message> list3 = connection.method_28(array2);
		showMessage("Erasing Flash...");
		connection.GrwByraesO(connection.hsChannelId, 122, 0, 128, 0);
		connection.method_31(connection.hsChannelId, 122);
		Thread.Sleep(500);
		connection.GrwByraesO(connection.hsChannelId, 122, 1, 0, 0);
		connection.method_31(connection.hsChannelId, 122);
		Thread.Sleep(500);
		double num = 32768.0;
		int num2 = 0;
		showMessage("Writing ECU 0%");
		connection.GrwByraesO(connection.hsChannelId, 122, 0, 128, 0);
		foreach (SAE.J2534.Message item2 in list2)
		{
			num += 6.0;
			num2 = (int)Math.Round(num / 1048576.0 * 100.0, 0);
			if (num % 1000.0 == 0.0)
			{
				progressBar_0.Value = num2;
				showMessage("Writing ECU " + num2 + "%");
			}
			connection.sendMessage(connection.hsChannelId, connection.testerCANID, new byte[8]
			{
				122,
				174,
				item2.Data[0],
				item2.Data[1],
				item2.Data[2],
				item2.Data[3],
				item2.Data[4],
				item2.Data[5]
			});
		}
		Thread.Sleep(100);
		connection.GrwByraesO(connection.hsChannelId, 122, 0, 128, 0);
		connection.method_32(connection.hsChannelId, 122, 0, 224, 0);
		num = 65536.0;
		connection.GrwByraesO(connection.hsChannelId, 122, 1, 0, 0);
		foreach (SAE.J2534.Message item3 in list3)
		{
			num += 6.0;
			if (num % 1000.0 == 0.0)
			{
				num2 = (int)Math.Round(num / 1048576.0 * 100.0, 0);
				progressBar_0.Value = num2;
				showMessage("Writing ECU " + num2 + "%");
			}
			connection.sendMessage(connection.hsChannelId, connection.testerCANID, new byte[8]
			{
				122,
				174,
				item3.Data[0],
				item3.Data[1],
				item3.Data[2],
				item3.Data[3],
				item3.Data[4],
				item3.Data[5]
			});
		}
		connection.GrwByraesO(connection.hsChannelId, 122, 1, 0, 0);
		connection.method_32(connection.hsChannelId, 122, 16, 0, 0);
		progressBar_0.Value = 0;
		method_24("HS");
		showMessage("Done Flashing ECU");
	}

	private void button_28_Click(object sender, EventArgs e)
	{
		showMessage("Connnecting Interface...");
		if (chk250.Checked)
		{
			connect250();
		}
		if (chk500.Checked)
		{
			connect500();
		}
		showMessage("Spamming SLEEP command...");
		timer_2.Enabled = true;
		timer_2.Tag = 0;
	}

	private void button_29_Click(object sender, EventArgs e)
	{
		bool flag = false;
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "Binary (*.bin)|*.bin";
		openFileDialog.Title = "Load ECM bin";
		openFileDialog.ShowDialog();
		byte_0 = new byte[1048576];
		if (!(openFileDialog.FileName == ""))
		{
			byte_0 = File.ReadAllBytes(openFileDialog.FileName);
			if (byte_0.Length != 1048576)
			{
				byte_0 = Enumerable.Repeat((byte)0, 1048576).ToArray();
			}
			if (byte_0[0] != 234)
			{
				flag = true;
			}
			if (byte_0[1048574] != 131)
			{
				flag = true;
			}
			if (byte_0[1048575] != 131)
			{
				flag = true;
			}
			if (flag)
			{
				MessageBox.Show("This is not a valid ECM bin, flash routine aborted.");
			}
		}
	}

	private void button_13_Click(object sender, EventArgs e)
	{
		MessageBox.Show("Not yet implemented");
	}

	private void btnCEMConfig_Click(object sender, EventArgs e)
	{
		MessageBox.Show("Not yet implemented");
	}

	private void button_37_Click(object sender, EventArgs e)
	{
		if (connection.disconnected())
		{
			connect("MS");
		}
	}

	private void button_36_Click(object sender, EventArgs e)
	{
		if (connection.disconnected())
		{
			connect("HS");
		}
	}

	private void button_35_Click(object sender, EventArgs e)
	{
		if (connection.disconnected())
		{
			method_24("MS");
		}
	}

	private void button_34_Click(object sender, EventArgs e)
	{
		if (connection.disconnected())
		{
			method_24("HS");
		}
	}

	private void button_24_Click(object sender, EventArgs e)
	{
	}

	private void btnFlashECUEEP_Click(object sender, EventArgs e)
	{
		if (!connection.disconnected())
		{
			return;
		}
		DialogResult dialogResult = MessageBox.Show("This is experimental. It has only been tested on 2005-2007 vehicles. Are you absolutely sure?", "EXPERIMENTAL", MessageBoxButtons.YesNo);
		if (dialogResult != DialogResult.Yes && dialogResult == DialogResult.No)
		{
			return;
		}
		int int_ = connection.hsChannelId;
		byte byte_ = 122;
		if (!chkNoCompat.Checked && !isCommandSupported(vehicleData.ecmnum, "writeeep"))
		{
			MessageBox.Show("Operation aborted: This module (" + vehicleData.ecmnum + ") is not on the list of supported modules for this operation. If you are a tester, you can (at your own risk) override this check and report your findings to the OpenMoose team. ");
		}
		else
		{
			if (!connection.disconnected())
			{
				return;
			}
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "Binary (*.bin)|*.bin";
			openFileDialog.Title = "Save Binary";
			openFileDialog.ShowDialog();
			byte[] array = new byte[1024];
			if (!(openFileDialog.FileName != ""))
			{
				return;
			}
			array = File.ReadAllBytes(openFileDialog.FileName);
			if (array.Length != 1024)
			{
				showMessage("Not a valid ECM EEPROM file");
				array = null;
				return;
			}
			showMessage("Entering Programming Mode...");
			connection.Sleep();
			Thread.Sleep(1000);
			connection.startFilters();
			Thread.Sleep(100);
			byte[] ecmsbl = Resources.ecmsbl2;
			List<SAE.J2534.Message> list = connection.method_28(ecmsbl);
			showMessage("Connecting to ECM...");
			connection.GrwByraesO(int_, byte_, 48, 0, 0);
			Thread.Sleep(500);
			showMessage("Uploading SBL...");
			foreach (SAE.J2534.Message item in list)
			{
				connection.sendMessage(int_, connection.testerCANID, connection.method_30(byte_, item.Data));
			}
			connection.GrwByraesO(int_, byte_, 48, 0, 0);
			Thread.Sleep(100);
			showMessage("Executing SBL...");
			connection.method_29(int_, byte_);
			Thread.Sleep(1000);
			connection.cleanRxBufer();
			showMessage("Writing EEPROM...");
			Thread.Sleep(100);
			List<SAE.J2534.Message> list_ = connection.method_27(array);
			method_25(0, 0, list_, 0);
			method_25(0, 64, list_, 8);
			method_25(0, 128, list_, 16);
			method_25(0, 192, list_, 24);
			method_25(1, 0, list_, 32);
			method_25(1, 64, list_, 40);
			method_25(1, 128, list_, 48);
			method_25(1, 192, list_, 56);
			method_25(2, 0, list_, 64);
			method_25(2, 64, list_, 72);
			method_25(2, 128, list_, 80);
			method_25(2, 192, list_, 88);
			method_25(3, 0, list_, 96);
			method_25(3, 64, list_, 104);
			method_25(3, 128, list_, 112);
			method_25(3, 192, list_, 120);
			showMessage("Finished Writing EEPROM");
			connection.Wake();
			showMessage("Done.");
		}
	}

	private void method_25(byte byte_3, byte byte_4, List<SAE.J2534.Message> list_0, int int_0)
	{
		bool flag = false;
		while (true)
		{
			this.connection.cleanRxBufer();
			showMessage("Writing " + int_0 + "/255");
			this.connection.sendMessage(this.connection.hsChannelId, new byte[4], new byte[8] { 2, 0, 64, 0, 0, 0, 0, 0 });
			this.connection.sendMessage(this.connection.hsChannelId, new byte[4], list_0[int_0].Data);
			this.connection.sendMessage(this.connection.hsChannelId, new byte[4], list_0[int_0 + 1].Data);
			this.connection.sendMessage(this.connection.hsChannelId, new byte[4], list_0[int_0 + 2].Data);
			this.connection.sendMessage(this.connection.hsChannelId, new byte[4], list_0[int_0 + 3].Data);
			this.connection.sendMessage(this.connection.hsChannelId, new byte[4], list_0[int_0 + 4].Data);
			this.connection.sendMessage(this.connection.hsChannelId, new byte[4], list_0[int_0 + 5].Data);
			this.connection.sendMessage(this.connection.hsChannelId, new byte[4], list_0[int_0 + 6].Data);
			this.connection.sendMessage(this.connection.hsChannelId, new byte[4], list_0[int_0 + 7].Data);
			GetMessageResults getMessageResults = this.connection.readMessages(this.connection.hsChannelId, 1, 500);
			if (getMessageResults.Messages.Count() == 0)
			{
				flag = true;
			}
			SAE.J2534.Message[] messages = getMessageResults.Messages;
			for (int i = 0; i < messages.Length; i++)
			{
				if (messages[i].Data[4] != 2)
				{
					flag = true;
				}
			}
			if (flag)
			{
				flag = false;
				continue;
			}
			Connection connection = this.connection;
			int int_1 = this.connection.hsChannelId;
			byte[] byte_5 = new byte[4];
			byte[] array = new byte[8] { 87, 255, 0, 0, 0, 0, 64, 0 };
			array[3] = byte_3;
			array[4] = byte_4;
			connection.sendMessage(int_1, byte_5, array);
			GetMessageResults getMessageResults2 = this.connection.readMessages(this.connection.hsChannelId, 1, 500);
			if (getMessageResults2.Messages.Count() == 0)
			{
				flag = true;
			}
			messages = getMessageResults2.Messages;
			for (int j = 0; j < messages.Length; j++)
			{
				if (messages[j].Data[4] != 87)
				{
					flag = true;
				}
			}
			if (flag)
			{
				flag = false;
				continue;
			}
			break;
		}
	}

	private void button_33_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "Binary (*.bin)|*.bin";
		openFileDialog.Title = "Load ECM bin";
		openFileDialog.ShowDialog();
		byte[] array = new byte[1048576];
		if (!(openFileDialog.FileName == ""))
		{
			array = File.ReadAllBytes(openFileDialog.FileName);
			if (array.Length != 1048576)
			{
				array = Enumerable.Repeat((byte)0, 1048576).ToArray();
			}
			VolvoChecksumUpdater volvoChecksumUpdater = new VolvoChecksumUpdater(openFileDialog.FileName);
			if (!volvoChecksumUpdater.updateChecksums(checkOnly: true))
			{
				volvoChecksumUpdater.updateChecksums(checkOnly: false);
				MessageBox.Show("Checksum has been corrected");
			}
			else
			{
				MessageBox.Show("Checksum PASSED");
			}
		}
	}

	private void IormisifXG_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (IormisifXG.SelectedIndex == 0)
		{
			IormisifXG.Height = 410;
		}
		else
		{
			IormisifXG.Height = 349;
		}
	}

	private void btnConnect250_Click(object sender, EventArgs e)
	{
		if (chk250.Checked)
		{
			connect250();
		}
		else
		{
			connect500();
		}
	}

	private void chk250_CheckedChanged(object sender, EventArgs e)
	{
		if (chk250.Checked)
		{
			string_11 = "250";
		}
		else
		{
			string_11 = "500";
		}
	}

	private void button3_Click(object sender, EventArgs e)
	{
		if (vehicleData.Config != null)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "Binary (*.bin)|*.bin";
			saveFileDialog.Title = "Save Binary";
			saveFileDialog.ShowDialog();
			if (saveFileDialog.FileName != "")
			{
				File.WriteAllBytes(saveFileDialog.FileName, vehicleData.Config);
			}
		}
	}

	private void button4_Click(object sender, EventArgs e)
	{
		if (connection.disconnected())
		{
			method_26();
		}
	}

	private void method_26()
	{
		int num = (int)Math.Round(((double)DateTime.Now.Hour + (double)DateTime.Now.Minute / 60.0) * 60.0);
		byte b = (byte)(num >> 8);
		byte b2 = (byte)num;
		Connection connection = this.connection;
		int int_ = this.connection.lsChannelId;
		byte[] byte_ = this.connection.testerCANID;
		byte[] array = new byte[8] { 207, 81, 176, 7, 1, 255, 0, 0 };
		array[6] = b;
		array[7] = b2;
		connection.sendMessage(int_, byte_, array);
	}

	private void chkDebug_CheckedChanged(object sender, EventArgs e)
	{
		if (chkDebug.Checked)
		{
			connection.isDebugEnabled = true;
		}
		else
		{
			connection.isDebugEnabled = false;
		}
	}

	private void tabPage_5_Click(object sender, EventArgs e)
	{
	}

	private void btnUDSCrack_Click(object sender, EventArgs e)
	{
		if (vehicleData.ModelYear == null)
		{
			MessageBox.Show("Operation not supported: Vehicle has not been read");
		}
		else if (Convert.ToInt16(vehicleData.ModelYear) <= 2004)
		{
			MessageBox.Show("This operation is not supported on 2004 and earlier vehicles");
		}
		else
		{
			MessageBox.Show("Not yet implemented");
		}
	}

	private void btnCheckPIN_Click(object sender, EventArgs e)
	{
		if (!connection.disconnected())
		{
			return;
		}
		if (!(textBox_2.Text == "000000000000") && !(textBox_2.Text == "") && (textBox_2.Text.Length == 12 || textBox_2.Text.Length == 17 || textBox_2.Text.Replace(" ", "").Length == 12))
		{
			if (vehicleData.ModelYear == null)
			{
				MessageBox.Show("Operation not supported: Vehicle has not been read");
				return;
			}
			showMessage("Starting...");
			showMessage("Enter Programming Mode...");
			connect("HS");
			connection.cleanRxBufer();
			connection.startFilters();
			Thread.Sleep(100);
			textBox_2.Text = textBox_2.Text.Replace(" ", "");
			string s = textBox_2.Text.Substring(0, 2);
			uint num = method_22(uint.Parse(s));
			s = textBox_2.Text.Substring(2, 2);
			uint num2 = method_22(uint.Parse(s));
			s = textBox_2.Text.Substring(4, 2);
			uint num3 = method_22(uint.Parse(s));
			s = textBox_2.Text.Substring(6, 2);
			uint num4 = method_22(uint.Parse(s));
			s = textBox_2.Text.Substring(8, 2);
			uint num5 = method_22(uint.Parse(s));
			s = textBox_2.Text.Substring(10, 2);
			uint num6 = method_22(uint.Parse(s));
			int num7 = 1;
			connection.cleanRxBufer();
			GetMessageResults getMessageResults;
			do
			{
				connection.sendMessage(connection.hsChannelId, connection.testerCANID, new byte[8]
				{
					80,
					190,
					(byte)num,
					(byte)num2,
					(byte)num3,
					(byte)num4,
					(byte)num5,
					(byte)num6
				});
				num7++;
				Application.DoEvents();
				getMessageResults = connection.readMessages(connection.hsChannelId, 1, 100);
				if (num7 == 5)
				{
					throw new Exception("NO RESPONSE");
				}
			}
			while (getMessageResults == null);
			SAE.J2534.Message[] messages = getMessageResults.Messages;
			int num8 = 0;
			if (messages.Length != 0)
			{
				SAE.J2534.Message message = messages[num8];
				if (message.Data[5] == 185 && message.Data[6] == 0)
				{
					showMessage("PIN Accepted");
					method_24("HS");
				}
				else
				{
					showMessage("PIN REJECTED");
					method_24("HS");
				}
			}
		}
		else
		{
			MessageBox.Show("CEM Pin is required for this operation");
		}
	}

	private bool isCommandSupported(string ecunum, string commandType)
	{
		string text = "";
		if (ecunum == "8690719")
		{
			text = "";
		}
		if (ecunum == "8690721")
		{
			text = "";
		}
		if (ecunum == "8690720")
		{
			text = "";
		}
		if (ecunum == "8690722")
		{
			text = "";
		}
		if (ecunum == "30765471")
		{
			text = "";
		}
		if (ecunum == "30728906")
		{
			text = "";
		}
		if (ecunum == "30728906")
		{
			text = "";
		}
		if (ecunum == "31254317")
		{
			text = "";
		}
		if (ecunum == "31327215")
		{
			text = "";
		}
		if (ecunum == "31254749")
		{
			text = "";
		}
		if (ecunum == "31254903")
		{
			text = "";
		}
		if (ecunum == "31296881")
		{
			text = "";
		}
		if (ecunum == "8645716")
		{
			text = "";
		}
		if (ecunum == "8645719")
		{
			text = "";
		}
		if (ecunum == "8688434")
		{
			text = "";
		}
		if (ecunum == "8688436")
		{
			text = "";
		}
		if (ecunum == "8688513")
		{
			text = "";
		}
		if (ecunum == "30657629")
		{
			text = "";
		}
		if (ecunum == "9494336")
		{
			text = "";
		}
		if (ecunum == "9494594")
		{
			text = "";
		}
		if (ecunum == "8645171")
		{
			text = "";
		}
		if (ecunum == "9452553")
		{
			text = "";
		}
		if (ecunum == "8645205")
		{
			text = "";
		}
		if (ecunum == "9452596")
		{
			text = "";
		}
		if (ecunum == "8602436")
		{
			text = "";
		}
		if (ecunum == "9469809")
		{
			text = "";
		}
		if (ecunum == "8645200")
		{
			text = "";
		}
		if (ecunum == "30682981")
		{
			text = "readeep,readflash,writeeep,writeflash";
		}
		if (ecunum == "30682982")
		{
			text = "readeep,readflash,writeeep,writeflash";
		}
		if (ecunum == "30728356")
		{
			text = "readeep,readflash,writeeep,writeflash";
		}
		if (ecunum == "30728542")
		{
			text = "readeep,readflash,writeeep,writeflash";
		}
		if (ecunum == "30765149")
		{
			text = "readeep,readflash,writeeep,writeflash";
		}
		if (ecunum == "30765646")
		{
			text = "readeep,readflash,writeeep,writeflash";
		}
		if (ecunum == "30786475")
		{
			text = "readeep,readflash,writeeep,writeflash";
		}
		if (ecunum == "30786889")
		{
			text = "readeep,readflash,writeeep,writeflash";
		}
		if (ecunum == "31282457")
		{
			text = "readeep,readflash,writeeep,writeflash";
		}
		if (ecunum == "31314468")
		{
			text = "readeep,readflash,writeeep,writeflash";
		}
		if (ecunum == "31394158")
		{
			text = "readeep,readflash,writeeep,writeflash";
		}
		if (ecunum == "30786476")
		{
			text = "readeep,readflash,writeeep,writeflash";
		}
		if (ecunum == "30728539")
		{
			text = "readeep,readflash,writeeep,writeflash";
		}
		if (ecunum == "30682982")
		{
			text = "readeep,readflash,writeeep,writeflash";
		}
		if (ecunum == "30728357")
		{
			text = "readeep,readflash,writeeep,writeflash";
		}
		if (ecunum == "30765148")
		{
			text = "readeep,readflash,writeeep,writeflash";
		}
		if (ecunum == "30765643")
		{
			text = "readeep,readflash,writeeep,writeflash";
		}
		if (ecunum == "30786476")
		{
			text = "readeep,readflash,writeeep,writeflash";
		}
		if (ecunum == "30786890")
		{
			text = "readeep,readflash,writeeep,writeflash";
		}
		if (ecunum == "30795115")
		{
			text = "readeep,readflash,writeeep,writeflash";
		}
		if (ecunum == "31282455")
		{
			text = "readeep,readflash,writeeep,writeflash";
		}
		if (ecunum == "31394157")
		{
			text = "readeep,readflash,writeeep,writeflash";
		}
		if (ecunum == "30786579")
		{
			text = "readeep,readflash,writeeep,writeflash";
		}
		if (ecunum == "8627456")
		{
			text = "";
		}
		if (ecunum == "8601825")
		{
			text = "";
		}
		if (ecunum == "8601630")
		{
			text = "";
		}
		if (ecunum == "8602252")
		{
			text = "";
		}
		if (ecunum == "8602253")
		{
			text = "";
		}
		if (ecunum == "30668478")
		{
			text = "readeep,readflash,writeeep,writeflash";
		}
		if (ecunum == "30682290")
		{
			text = "readeep,readflash,writeeep,writeflash";
		}
		if (ecunum == "30657504")
		{
			text = "readeep,readflash,writeeep,writeflash";
		}
		if (text.Contains(commandType))
		{
			return true;
		}
		return false;
	}

	private void button_20_Click(object sender, EventArgs e)
	{
	}

	private void chkNoCompat_CheckedChanged(object sender, EventArgs e)
	{
		if (chkNoCompat.Checked)
		{
			MessageBox.Show("Bypassing the compatibility check is for testing only. It will allow operations to be performed on modules which have not been confirmed working. If you are testing, please report your findings to the OpenMoose team." + Environment.NewLine + Environment.NewLine + "Remember: This software is in BETA. Operations are performed at your own risk.");
		}
	}

	private void button_19_Click(object sender, EventArgs e)
	{
	}

	private void btnFeedback_Click(object sender, EventArgs e)
	{
		if (!connection.disconnected())
		{
			MessageBox.Show("Vehicle must be connected for this to function");
			return;
		}
		if (checkBox_6.Checked)
		{
			MessageBox.Show("This operation cannot be completed in bench mode");
			return;
		}
		if (vehicleData.Config == null)
		{
			MessageBox.Show("Vehicle has not been read");
		}
		if (MessageBox.Show("This will transmit information about your vehicle to the OpenMoose project for analysis. Continue?", "Feedback", MessageBoxButtons.YesNo) == DialogResult.Yes)
		{
			showMessage("Gathering Info...");
			string ecmnum = connection.getECUInfo(connection.hsChannelId, 122);
			string cemnum = connection.getECUInfo(connection.hsChannelId, 80);
			string dimnum = connection.getECUInfo(connection.lsChannelId, 81);
			string uemnum = connection.getECUInfo(connection.lsChannelId, 71);
			connection.getECUInfo(connection.hsChannelId, 110);
			showMessage("Sending...");
			HttpClient httpClient = new HttpClient();
			HttpContent content = new FormUrlEncodedContent(new Dictionary<string, string>
			{
				{ "vin", vehicleData.VIN },
				{
					"config",
					Convert.ToHexString(vehicleData.Config)
				},
				{ "ecunum", ecmnum },
				{ "cemnum", cemnum },
				{ "dimnum", dimnum },
				{ "uemnum", uemnum }
			});
			httpClient.PostAsync("http://www.openmoose.net/telemetry/submit.php", content);
			showMessage("Thank You");
		}
	}

	private void button_46_Click(object sender, EventArgs e)
	{
		method_10();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	private void method_28()
	{
		icontainer_0 = new Container();
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(Form1));
		btnConnect250 = new Button();
		checkBox_0 = new CheckBox();
		button_1 = new Button();
		button_2 = new Button();
		button_3 = new Button();
		toolTip_0 = new ToolTip(icontainer_0);
		checkBox_1 = new CheckBox();
		checkBox_2 = new CheckBox();
		checkBox_3 = new CheckBox();
		button_4 = new Button();
		button_5 = new Button();
		checkBox_4 = new CheckBox();
		checkBox_5 = new CheckBox();
		button_6 = new Button();
		button_7 = new Button();
		obcmrqOjQA = new Button();
		button_21 = new Button();
		button_22 = new Button();
		button_23 = new Button();
		button_24 = new Button();
		button_12 = new Button();
		checkBox_6 = new CheckBox();
		checkBox_9 = new CheckBox();
		checkBox_8 = new CheckBox();
		checkBox_7 = new CheckBox();
		button_34 = new Button();
		button_35 = new Button();
		button_36 = new Button();
		button_37 = new Button();
		button_38 = new Button();
		button_39 = new Button();
		radioButton_0 = new RadioButton();
		chkDICE = new RadioButton();
		chk250 = new RadioButton();
		chk500 = new RadioButton();
		btnAbout = new Button();
		button3 = new Button();
		btnUDSCrack = new Button();
		chkLogRaw = new CheckBox();
		chkDebug = new CheckBox();
		chkDontReadCar = new CheckBox();
		btnCheckPIN = new Button();
		chkSkipAutoTime = new CheckBox();
		btnFlashECU = new Button();
		btnReadECU = new Button();
		btnFlashECUEEP = new Button();
		btnReadECUEEP = new Button();
		button_18 = new Button();
		button_19 = new Button();
		tcrmNvbycO = new Button();
		button_20 = new Button();
		button_14 = new Button();
		button_15 = new Button();
		button_16 = new Button();
		button_17 = new Button();
		button_25 = new Button();
		button_33 = new Button();
		btnCEMConfig = new Button();
		button4 = new Button();
		chkDIMshow = new CheckBox();
		chkNoCompat = new CheckBox();
		btnFeedback = new Button();
		button_46 = new Button();
		nEimnBjcBi = new Button();
		button_13 = new Button();
		label_0 = new Label();
		indStatus = new Label();
		txtXML = new TextBox();
		textBox_1 = new TextBox();
		timer_0 = new System.Windows.Forms.Timer(icontainer_0);
		FlashingBox = new GroupBox();
		progressBar_0 = new ProgressBar();
		label22 = new Label();
		timer_1 = new System.Windows.Forms.Timer(icontainer_0);
		groupBox_1 = new GroupBox();
		label_10 = new Label();
		label21 = new Label();
		btnRecoveryLoad = new Button();
		label_7 = new Label();
		button_27 = new Button();
		label_2 = new Label();
		label_3 = new Label();
		button_28 = new Button();
		label_4 = new Label();
		label_5 = new Label();
		QyAmGqlood = new Label();
		label_6 = new Label();
		button_26 = new Button();
		timer_2 = new System.Windows.Forms.Timer(icontainer_0);
		button_31 = new Button();
		button_32 = new Button();
		label_11 = new Label();
		IormisifXG = new TabControl();
		tabPage_5 = new TabPage();
		label_12 = new Label();
		label_13 = new Label();
		label_14 = new Label();
		label_15 = new Label();
		label_16 = new Label();
		label_17 = new Label();
		label_18 = new Label();
		comboBox_1 = new ComboBox();
		comboBox_2 = new ComboBox();
		comboBox_3 = new ComboBox();
		label_19 = new Label();
		label_20 = new Label();
		label_21 = new Label();
		label_22 = new Label();
		label_23 = new Label();
		label_24 = new Label();
		progressBar_1 = new ProgressBar();
		label_25 = new Label();
		label_26 = new Label();
		progressBar_2 = new ProgressBar();
		label_27 = new Label();
		label_28 = new Label();
		label_29 = new Label();
		label_30 = new Label();
		label_31 = new Label();
		label_32 = new Label();
		label_33 = new Label();
		label_34 = new Label();
		quxmzjhEib = new TabPage();
		pictureBox_0 = new PictureBox();
		lblECMNum = new Label();
		tabPage_0 = new TabPage();
		lblCEMNum = new Label();
		label_37 = new Label();
		label_36 = new Label();
		textBox_2 = new TextBox();
		tabPage_1 = new TabPage();
		tabPage_2 = new TabPage();
		label_42 = new Label();
		lblUEMNum = new Label();
		tabPage_3 = new TabPage();
		lblDIMNum = new Label();
		tabPage_4 = new TabPage();
		groupBox_2 = new GroupBox();
		label_35 = new Label();
		comboBox_0 = new ComboBox();
		groupBox_3 = new GroupBox();
		groupBox_4 = new GroupBox();
		groupBox_5 = new GroupBox();
		FlashingBox.SuspendLayout();
		groupBox_1.SuspendLayout();
		IormisifXG.SuspendLayout();
		tabPage_5.SuspendLayout();
		quxmzjhEib.SuspendLayout();
		((ISupportInitialize)pictureBox_0).BeginInit();
		tabPage_0.SuspendLayout();
		tabPage_1.SuspendLayout();
		tabPage_2.SuspendLayout();
		tabPage_3.SuspendLayout();
		tabPage_4.SuspendLayout();
		groupBox_2.SuspendLayout();
		groupBox_3.SuspendLayout();
		groupBox_4.SuspendLayout();
		groupBox_5.SuspendLayout();
		SuspendLayout();
		btnConnect250.Location = new Point(4, 3);
		btnConnect250.Margin = new Padding(4, 3, 4, 3);
		btnConnect250.Name = "btnConnect250";
		btnConnect250.Size = new Size(175, 27);
		btnConnect250.TabIndex = 0;
		btnConnect250.Text = "Connect";
		toolTip_0.SetToolTip(btnConnect250, "Connect to the vehicle as per the settings under the Settings tab");
		btnConnect250.UseVisualStyleBackColor = true;
		btnConnect250.Click += btnConnect250_Click;
		checkBox_0.Appearance = Appearance.Button;
		checkBox_0.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		checkBox_0.Location = new Point(117, 7);
		checkBox_0.Margin = new Padding(4, 3, 4, 3);
		checkBox_0.Name = "chkQuickStart";
		checkBox_0.Size = new Size(82, 27);
		checkBox_0.TabIndex = 4;
		checkBox_0.Text = "Quick Start";
		checkBox_0.TextAlign = ContentAlignment.MiddleCenter;
		toolTip_0.SetToolTip(checkBox_0, "Start logging automatically when connected");
		checkBox_0.UseVisualStyleBackColor = true;
		checkBox_0.CheckedChanged += checkBox_0_CheckedChanged;
		button_1.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		button_1.Location = new Point(205, 7);
		button_1.Margin = new Padding(4, 3, 4, 3);
		button_1.Name = "btnStartLogging";
		button_1.Size = new Size(148, 27);
		button_1.TabIndex = 5;
		button_1.Text = "Start Logging";
		toolTip_0.SetToolTip(button_1, "Gee I wonder what this does");
		button_1.UseVisualStyleBackColor = true;
		button_1.Click += button_1_Click;
		button_2.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		button_2.Location = new Point(360, 7);
		button_2.Margin = new Padding(4, 3, 4, 3);
		button_2.Name = "btnStopLogging";
		button_2.Size = new Size(148, 27);
		button_2.TabIndex = 6;
		button_2.Text = "Stop Logging";
		toolTip_0.SetToolTip(button_2, "Reading is hard");
		button_2.UseVisualStyleBackColor = true;
		button_2.Click += button_2_Click;
		button_3.Location = new Point(186, 3);
		button_3.Margin = new Padding(4, 3, 4, 3);
		button_3.Name = "btnDisconnect";
		button_3.Size = new Size(175, 27);
		button_3.TabIndex = 7;
		button_3.Text = "Disconnect";
		toolTip_0.SetToolTip(button_3, "Just close the app");
		button_3.UseVisualStyleBackColor = true;
		button_3.Click += button_3_Click;
		checkBox_1.Appearance = Appearance.Button;
		checkBox_1.Checked = true;
		checkBox_1.CheckState = CheckState.Checked;
		checkBox_1.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		checkBox_1.Location = new Point(516, 7);
		checkBox_1.Margin = new Padding(4, 3, 4, 3);
		checkBox_1.Name = "chkShowVitals";
		checkBox_1.Size = new Size(105, 27);
		checkBox_1.TabIndex = 9;
		checkBox_1.Text = "Show Vitals";
		checkBox_1.TextAlign = ContentAlignment.MiddleCenter;
		toolTip_0.SetToolTip(checkBox_1, "Display live data while logging\r\n");
		checkBox_1.UseVisualStyleBackColor = true;
		checkBox_1.CheckedChanged += checkBox_1_CheckedChanged;
		checkBox_2.Appearance = Appearance.Button;
		checkBox_2.Enabled = false;
		checkBox_2.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		checkBox_2.Location = new Point(628, 7);
		checkBox_2.Margin = new Padding(4, 3, 4, 3);
		checkBox_2.Name = "chkWOTTrig";
		checkBox_2.Size = new Size(105, 27);
		checkBox_2.TabIndex = 10;
		checkBox_2.Text = "WOT Trigger";
		checkBox_2.TextAlign = ContentAlignment.MiddleCenter;
		toolTip_0.SetToolTip(checkBox_2, "Wait for 100% throttle event to start writing to log file\r\n\r\n");
		checkBox_2.UseVisualStyleBackColor = true;
		checkBox_2.CheckedChanged += checkBox_2_CheckedChanged;
		checkBox_3.Appearance = Appearance.Button;
		checkBox_3.Enabled = false;
		checkBox_3.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		checkBox_3.Location = new Point(740, 7);
		checkBox_3.Margin = new Padding(4, 3, 4, 3);
		checkBox_3.Name = "chkWarning";
		checkBox_3.Size = new Size(105, 27);
		checkBox_3.TabIndex = 13;
		checkBox_3.Text = "Warnings";
		checkBox_3.TextAlign = ContentAlignment.MiddleCenter;
		toolTip_0.SetToolTip(checkBox_3, "Display large warnings when problems detected\r\n");
		checkBox_3.UseVisualStyleBackColor = true;
		checkBox_3.CheckedChanged += checkBox_3_CheckedChanged;
		button_4.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		button_4.Location = new Point(1076, 39);
		button_4.Margin = new Padding(4, 3, 4, 3);
		button_4.Name = "btnChooseXML";
		button_4.Size = new Size(158, 23);
		button_4.TabIndex = 16;
		button_4.Text = "Choose XML";
		toolTip_0.SetToolTip(button_4, "Load your logging XML file.");
		button_4.UseVisualStyleBackColor = true;
		button_4.Click += button_4_Click;
		button_5.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		button_5.Location = new Point(1076, 69);
		button_5.Margin = new Padding(4, 3, 4, 3);
		button_5.Name = "btnChooseCSV";
		button_5.Size = new Size(158, 23);
		button_5.TabIndex = 18;
		button_5.Text = "Choose CSV";
		toolTip_0.SetToolTip(button_5, "If you end the filename with _raw.csv the logger will dump raw unprocessed data. Useful for troubleshooting.");
		button_5.UseVisualStyleBackColor = true;
		button_5.Click += button_5_Click;
		checkBox_4.Appearance = Appearance.Button;
		checkBox_4.Enabled = false;
		checkBox_4.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		checkBox_4.Location = new Point(964, 7);
		checkBox_4.Margin = new Padding(4, 3, 4, 3);
		checkBox_4.Name = "chkGPS";
		checkBox_4.Size = new Size(105, 27);
		checkBox_4.TabIndex = 19;
		checkBox_4.Text = "Log GPS";
		checkBox_4.TextAlign = ContentAlignment.MiddleCenter;
		toolTip_0.SetToolTip(checkBox_4, "Display large warnings when problems detected\r\n");
		checkBox_4.UseVisualStyleBackColor = true;
		checkBox_4.CheckedChanged += checkBox_4_CheckedChanged;
		checkBox_5.Appearance = Appearance.Button;
		checkBox_5.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		checkBox_5.Location = new Point(852, 7);
		checkBox_5.Margin = new Padding(4, 3, 4, 3);
		checkBox_5.Name = "chkMetric";
		checkBox_5.Size = new Size(105, 27);
		checkBox_5.TabIndex = 20;
		checkBox_5.Text = "Metric";
		checkBox_5.TextAlign = ContentAlignment.MiddleCenter;
		toolTip_0.SetToolTip(checkBox_5, "Display large warnings when problems detected\r\n");
		checkBox_5.UseVisualStyleBackColor = true;
		checkBox_5.CheckedChanged += checkBox_5_CheckedChanged;
		button_6.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		button_6.Location = new Point(1118, 3);
		button_6.Margin = new Padding(4, 3, 4, 3);
		button_6.Name = "btnLogging";
		button_6.Size = new Size(135, 30);
		button_6.TabIndex = 21;
		button_6.Text = "Logging";
		toolTip_0.SetToolTip(button_6, "Set OpenMoose to Logging Mode");
		button_6.UseVisualStyleBackColor = true;
		button_6.Visible = false;
		button_6.Click += button_31_Click;
		button_7.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		button_7.Location = new Point(975, 3);
		button_7.Margin = new Padding(4, 3, 4, 3);
		button_7.Name = "btnFlashing";
		button_7.Size = new Size(135, 30);
		button_7.TabIndex = 22;
		button_7.Text = "Flashing";
		toolTip_0.SetToolTip(button_7, "Set OpenMoose to Flashing Mode");
		button_7.UseVisualStyleBackColor = true;
		button_7.Visible = false;
		button_7.Click += button_32_Click;
		obcmrqOjQA.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		obcmrqOjQA.Location = new Point(18, 165);
		obcmrqOjQA.Margin = new Padding(4, 3, 4, 3);
		obcmrqOjQA.Name = "btnExecuteRecover";
		obcmrqOjQA.Size = new Size(225, 32);
		obcmrqOjQA.TabIndex = 2;
		obcmrqOjQA.Text = "ECU Recovery";
		toolTip_0.SetToolTip(obcmrqOjQA, "Steps for un-bricking your ECU in the event of a bad flash");
		obcmrqOjQA.UseVisualStyleBackColor = true;
		obcmrqOjQA.Click += obcmrqOjQA_Click;
		button_21.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		button_21.Location = new Point(250, 62);
		button_21.Margin = new Padding(4, 3, 4, 3);
		button_21.Name = "btnReadCEMEEP";
		button_21.Size = new Size(225, 32);
		button_21.TabIndex = 14;
		button_21.Text = "Read CEM EEPROM";
		toolTip_0.SetToolTip(button_21, "Read the contents of your CEM eeprom (encrypted)");
		button_21.UseVisualStyleBackColor = true;
		button_21.Click += button_21_Click;
		button_22.Enabled = false;
		button_22.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		button_22.Location = new Point(250, 104);
		button_22.Margin = new Padding(4, 3, 4, 3);
		button_22.Name = "btnFlashCEMEEP";
		button_22.Size = new Size(225, 32);
		button_22.TabIndex = 13;
		button_22.Text = "Write CEM EEPROM";
		toolTip_0.SetToolTip(button_22, "Write an encrypted eeprom file to your CEM");
		button_22.UseVisualStyleBackColor = true;
		button_23.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		button_23.Location = new Point(18, 62);
		button_23.Margin = new Padding(4, 3, 4, 3);
		button_23.Name = "btnReadCEM";
		button_23.Size = new Size(225, 33);
		button_23.TabIndex = 12;
		button_23.Text = "Read CEM Flash";
		toolTip_0.SetToolTip(button_23, "Read out the contents of your ECU");
		button_23.UseVisualStyleBackColor = true;
		button_23.Click += button_23_Click;
		button_24.Enabled = false;
		button_24.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		button_24.Location = new Point(18, 103);
		button_24.Margin = new Padding(4, 3, 4, 3);
		button_24.Name = "btnFlashCEM";
		button_24.Size = new Size(225, 33);
		button_24.TabIndex = 11;
		button_24.Text = "Write CEM Flash";
		toolTip_0.SetToolTip(button_24, "Upload your BIN to the ECU");
		button_24.UseVisualStyleBackColor = true;
		button_24.Click += button_24_Click;
		button_12.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		button_12.Location = new Point(250, 143);
		button_12.Margin = new Padding(4, 3, 4, 3);
		button_12.Name = "btnCEMEEPCRYPT";
		button_12.Size = new Size(225, 32);
		button_12.TabIndex = 31;
		button_12.Text = "Encrypt/Decrypt";
		toolTip_0.SetToolTip(button_12, "Encrypt or decrypt a CEM eeprom file");
		button_12.UseVisualStyleBackColor = true;
		button_12.Click += button_12_Click;
		checkBox_6.AutoSize = true;
		checkBox_6.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		checkBox_6.Location = new Point(14, 243);
		checkBox_6.Margin = new Padding(4, 3, 4, 3);
		checkBox_6.Name = "chkBench";
		checkBox_6.Size = new Size(87, 17);
		checkBox_6.TabIndex = 24;
		checkBox_6.Text = "Bench Mode";
		toolTip_0.SetToolTip(checkBox_6, "When enabled, commands will only be sent to the target CAN bus");
		checkBox_6.UseVisualStyleBackColor = true;
		checkBox_6.CheckedChanged += checkBox_6_CheckedChanged;
		checkBox_9.AutoSize = true;
		checkBox_9.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		checkBox_9.Location = new Point(16, 54);
		checkBox_9.Margin = new Padding(4, 3, 4, 3);
		checkBox_9.Name = "chkChecksum";
		checkBox_9.Size = new Size(126, 17);
		checkBox_9.TabIndex = 41;
		checkBox_9.Text = "ECM Skip Checksum";
		toolTip_0.SetToolTip(checkBox_9, "When checked, don't check or correct checksums");
		checkBox_9.UseVisualStyleBackColor = true;
		checkBox_8.AutoSize = true;
		checkBox_8.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		checkBox_8.Location = new Point(16, 28);
		checkBox_8.Margin = new Padding(4, 3, 4, 3);
		checkBox_8.Name = "chkNoFastRead";
		checkBox_8.Size = new Size(104, 17);
		checkBox_8.TabIndex = 42;
		checkBox_8.Text = "ECM Slow Read";
		toolTip_0.SetToolTip(checkBox_8, "When enabled, only slow read method will be used (fast read doesn't work on some model years)");
		checkBox_8.UseVisualStyleBackColor = true;
		checkBox_7.AutoSize = true;
		checkBox_7.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		checkBox_7.Location = new Point(16, 80);
		checkBox_7.Margin = new Padding(4, 3, 4, 3);
		checkBox_7.Name = "checkBox1";
		checkBox_7.Size = new Size(96, 17);
		checkBox_7.TabIndex = 43;
		checkBox_7.Text = "ECM Full Write";
		toolTip_0.SetToolTip(checkBox_7, "When checked, perform a full write of ECM including bootloader");
		checkBox_7.UseVisualStyleBackColor = true;
		button_34.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		button_34.Location = new Point(784, 270);
		button_34.Margin = new Padding(4, 3, 4, 3);
		button_34.Name = "btnWakeHS";
		button_34.Size = new Size(147, 25);
		button_34.TabIndex = 50;
		button_34.Text = "Wake HS";
		toolTip_0.SetToolTip(button_34, "Reset all modules on HSCAN bus");
		button_34.UseVisualStyleBackColor = true;
		button_34.Visible = true;
		button_34.Click += button_34_Click;
		button_35.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		button_35.Location = new Point(630, 270);
		button_35.Margin = new Padding(4, 3, 4, 3);
		button_35.Name = "btnWakeMS";
		button_35.Size = new Size(147, 25);
		button_35.TabIndex = 49;
		button_35.Text = "Wake MS";
		toolTip_0.SetToolTip(button_35, "Reset all modules on MSCAN bus");
		button_35.UseVisualStyleBackColor = true;
		button_35.Visible = true;
		button_35.Click += button_35_Click;
		button_36.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		button_36.Location = new Point(476, 270);
		button_36.Margin = new Padding(4, 3, 4, 3);
		button_36.Name = "btnSleepHS";
		button_36.Size = new Size(147, 25);
		button_36.TabIndex = 48;
		button_36.Text = "Sleep HS";
		toolTip_0.SetToolTip(button_36, "Put all modules on HSCAN bus to sleep");
		button_36.UseVisualStyleBackColor = true;
		button_36.Visible = true;
		button_36.Click += button_36_Click;
		button_37.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		button_37.Location = new Point(322, 270);
		button_37.Margin = new Padding(4, 3, 4, 3);
		button_37.Name = "btnSleepMS";
		button_37.Size = new Size(147, 25);
		button_37.TabIndex = 47;
		button_37.Text = "Sleep MS";
		toolTip_0.SetToolTip(button_37, "Put all modules on MSCAN bus to sleep");
		button_37.UseVisualStyleBackColor = true;
		button_37.Visible = true;
		button_37.Click += button_37_Click;
		button_38.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		button_38.Location = new Point(168, 270);
		button_38.Margin = new Padding(4, 3, 4, 3);
		button_38.Name = "btnWake";
		button_38.Size = new Size(147, 25);
		button_38.TabIndex = 46;
		button_38.Text = "Wake";
		toolTip_0.SetToolTip(button_38, "Force vehicle to wake up");
		button_38.UseVisualStyleBackColor = true;
		button_38.Click += button_38_Click;
		button_39.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		button_39.Location = new Point(14, 270);
		button_39.Margin = new Padding(4, 3, 4, 3);
		button_39.Name = "btnSleep";
		button_39.Size = new Size(147, 25);
		button_39.TabIndex = 45;
		button_39.Text = "Sleep";
		toolTip_0.SetToolTip(button_39, "Put entire vehicle to sleep");
		button_39.UseVisualStyleBackColor = true;
		button_39.Click += button_39_Click;
		radioButton_0.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		radioButton_0.Location = new Point(19, 28);
		radioButton_0.Margin = new Padding(4, 3, 4, 3);
		radioButton_0.Name = "chkMongoose";
		radioButton_0.Size = new Size(134, 27);
		radioButton_0.TabIndex = 54;
		radioButton_0.Text = "Mongoose";
		toolTip_0.SetToolTip(radioButton_0, "Use Mongoose-compatible interface. Much faster than DiCE.\r\n");
		radioButton_0.UseVisualStyleBackColor = true;
		radioButton_0.CheckedChanged += radioButton_0_CheckedChanged;
		chkDICE.Checked = true;
		chkDICE.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		chkDICE.Location = new Point(19, 60);
		chkDICE.Margin = new Padding(4, 3, 4, 3);
		chkDICE.Name = "chkDICE";
		chkDICE.Size = new Size(79, 27);
		chkDICE.TabIndex = 53;
		chkDICE.TabStop = true;
		chkDICE.Text = "DiCE";
		toolTip_0.SetToolTip(chkDICE, "Use Volvo DiCE interface");
		chkDICE.UseVisualStyleBackColor = true;
		chkDICE.CheckedChanged += chkDICE_CheckedChanged;
		chk250.Checked = true;
		chk250.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		chk250.Location = new Point(19, 28);
		chk250.Margin = new Padding(4, 3, 4, 3);
		chk250.Name = "chk250";
		chk250.Size = new Size(134, 27);
		chk250.TabIndex = 54;
		chk250.TabStop = true;
		chk250.Text = "125/250 (-2004)";
		toolTip_0.SetToolTip(chk250, "Use Mongoose-compatible interface. Much faster than DiCE.\r\n");
		chk250.UseVisualStyleBackColor = true;
		chk250.CheckedChanged += chk250_CheckedChanged;
		chk500.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		chk500.Location = new Point(19, 57);
		chk500.Margin = new Padding(4, 3, 4, 3);
		chk500.Name = "chk500";
		chk500.Size = new Size(134, 27);
		chk500.TabIndex = 53;
		chk500.Text = "250/500 (2005-)";
		toolTip_0.SetToolTip(chk500, "Use Volvo DiCE interface");
		chk500.UseVisualStyleBackColor = true;
		btnAbout.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		btnAbout.Location = new Point(1147, 270);
		btnAbout.Margin = new Padding(4, 3, 4, 3);
		btnAbout.Name = "btnAbout";
		btnAbout.Size = new Size(90, 25);
		btnAbout.TabIndex = 61;
		btnAbout.Text = "About";
		toolTip_0.SetToolTip(btnAbout, "Just close the app");
		btnAbout.UseVisualStyleBackColor = true;
		btnAbout.Click += btnAbout_Click;
		button3.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		button3.Location = new Point(18, 181);
		button3.Margin = new Padding(4, 3, 4, 3);
		button3.Name = "button3";
		button3.Size = new Size(225, 33);
		button3.TabIndex = 39;
		button3.Text = "Save Vehicle Config";
		toolTip_0.SetToolTip(button3, "Save a copy of your CEM vehicle configuration to a file.");
		button3.UseVisualStyleBackColor = true;
		button3.Click += button3_Click;
		btnUDSCrack.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		btnUDSCrack.Location = new Point(482, 22);
		btnUDSCrack.Margin = new Padding(4, 3, 4, 3);
		btnUDSCrack.Name = "btnUDSCrack";
		btnUDSCrack.Size = new Size(225, 33);
		btnUDSCrack.TabIndex = 42;
		btnUDSCrack.Text = "UDS Pin Cracker";
		toolTip_0.SetToolTip(btnUDSCrack, "Attempt to crack your CEM pin using UDS method (not all vehicles support this)");
		btnUDSCrack.UseVisualStyleBackColor = true;
		btnUDSCrack.Click += btnUDSCrack_Click;
		chkLogRaw.AutoSize = true;
		chkLogRaw.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		chkLogRaw.Location = new Point(16, 106);
		chkLogRaw.Margin = new Padding(4, 3, 4, 3);
		chkLogRaw.Name = "chkLogRaw";
		chkLogRaw.Size = new Size(117, 17);
		chkLogRaw.TabIndex = 44;
		chkLogRaw.Text = "ECM Log Raw Hex";
		toolTip_0.SetToolTip(chkLogRaw, "When checked, log file will be populated with raw data from the CAN bus");
		chkLogRaw.UseVisualStyleBackColor = true;
		chkDebug.AutoSize = true;
		chkDebug.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		chkDebug.Location = new Point(16, 132);
		chkDebug.Margin = new Padding(4, 3, 4, 3);
		chkDebug.Name = "chkDebug";
		chkDebug.Size = new Size(95, 17);
		chkDebug.TabIndex = 45;
		chkDebug.Text = "Debug Comms";
		toolTip_0.SetToolTip(chkDebug, "When checked, log file will be populated with raw hex from the CAN bus");
		chkDebug.UseVisualStyleBackColor = true;
		chkDebug.CheckedChanged += chkDebug_CheckedChanged;
		chkDontReadCar.AutoSize = true;
		chkDontReadCar.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		chkDontReadCar.Location = new Point(16, 158);
		chkDontReadCar.Margin = new Padding(4, 3, 4, 3);
		chkDontReadCar.Name = "chkDontReadCar";
		chkDontReadCar.Size = new Size(135, 17);
		chkDontReadCar.TabIndex = 46;
		chkDontReadCar.Text = "Skip CEM Read Config";
		toolTip_0.SetToolTip(chkDontReadCar, "When checked, don't attempt to identify the car after connecting (will disable some features)");
		chkDontReadCar.UseVisualStyleBackColor = true;
		btnCheckPIN.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		btnCheckPIN.Location = new Point(250, 22);
		btnCheckPIN.Margin = new Padding(4, 3, 4, 3);
		btnCheckPIN.Name = "btnCheckPIN";
		btnCheckPIN.Size = new Size(225, 33);
		btnCheckPIN.TabIndex = 44;
		btnCheckPIN.Text = "Check PIN";
		toolTip_0.SetToolTip(btnCheckPIN, "Check if your 6-byte pin is correct without attempting to read/write anything");
		btnCheckPIN.UseVisualStyleBackColor = true;
		btnCheckPIN.Click += btnCheckPIN_Click;
		chkSkipAutoTime.AutoSize = true;
		chkSkipAutoTime.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		chkSkipAutoTime.Location = new Point(16, 184);
		chkSkipAutoTime.Margin = new Padding(4, 3, 4, 3);
		chkSkipAutoTime.Name = "chkSkipAutoTime";
		chkSkipAutoTime.Size = new Size(123, 17);
		chkSkipAutoTime.TabIndex = 47;
		chkSkipAutoTime.Text = "Skip DIM Time Sync";
		toolTip_0.SetToolTip(chkSkipAutoTime, "When checked, will not automatically sync DIM time on connect");
		chkSkipAutoTime.UseVisualStyleBackColor = true;
		btnFlashECU.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		btnFlashECU.Location = new Point(18, 61);
		btnFlashECU.Margin = new Padding(4, 3, 4, 3);
		btnFlashECU.Name = "btnFlashECU";
		btnFlashECU.Size = new Size(225, 33);
		btnFlashECU.TabIndex = 0;
		btnFlashECU.Text = "Write ECU Flash";
		toolTip_0.SetToolTip(btnFlashECU, "Write your ECU flash memory from a file");
		btnFlashECU.UseVisualStyleBackColor = true;
		btnFlashECU.Click += btnFlashECU_Click;
		btnReadECU.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		btnReadECU.Location = new Point(18, 21);
		btnReadECU.Margin = new Padding(4, 3, 4, 3);
		btnReadECU.Name = "btnReadECU";
		btnReadECU.Size = new Size(225, 33);
		btnReadECU.TabIndex = 1;
		btnReadECU.Text = "Read ECU Flash";
		toolTip_0.SetToolTip(btnReadECU, "Save your ECU flash memory to a file.");
		btnReadECU.UseVisualStyleBackColor = true;
		btnReadECU.Click += btnReadECU_Click;
		btnFlashECUEEP.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		btnFlashECUEEP.Location = new Point(250, 61);
		btnFlashECUEEP.Margin = new Padding(4, 3, 4, 3);
		btnFlashECUEEP.Name = "btnFlashECUEEP";
		btnFlashECUEEP.Size = new Size(210, 33);
		btnFlashECUEEP.TabIndex = 5;
		btnFlashECUEEP.Text = "Write ECU EEPROM";
		toolTip_0.SetToolTip(btnFlashECUEEP, "Write your ECU eeprom from a file");
		btnFlashECUEEP.UseVisualStyleBackColor = true;
		btnFlashECUEEP.Click += btnFlashECUEEP_Click;
		btnReadECUEEP.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		btnReadECUEEP.Location = new Point(250, 21);
		btnReadECUEEP.Margin = new Padding(4, 3, 4, 3);
		btnReadECUEEP.Name = "btnReadECUEEP";
		btnReadECUEEP.Size = new Size(210, 33);
		btnReadECUEEP.TabIndex = 6;
		btnReadECUEEP.Text = "Read ECU EEPROM";
		toolTip_0.SetToolTip(btnReadECUEEP, "Save your ECU eeprom to a file");
		btnReadECUEEP.UseVisualStyleBackColor = true;
		btnReadECUEEP.Click += btnReadECUEEP_Click;
		button_18.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		button_18.Location = new Point(250, 21);
		button_18.Margin = new Padding(4, 3, 4, 3);
		button_18.Name = "btnReadDIMEEP";
		button_18.Size = new Size(225, 33);
		button_18.TabIndex = 19;
		button_18.Text = "Read DIM EEPROM";
		toolTip_0.SetToolTip(button_18, "Read DIM eeprom contents to a file");
		button_18.UseVisualStyleBackColor = true;
		button_18.Click += button_18_Click;
		button_19.Enabled = false;
		button_19.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		button_19.Location = new Point(250, 61);
		button_19.Margin = new Padding(4, 3, 4, 3);
		button_19.Name = "btnFlashDIMEEP";
		button_19.Size = new Size(225, 33);
		button_19.TabIndex = 18;
		button_19.Text = "Write DIM EEPROM";
		toolTip_0.SetToolTip(button_19, "Write DIM eeprom from a file");
		button_19.UseVisualStyleBackColor = true;
		button_19.Click += button_19_Click;
		tcrmNvbycO.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		tcrmNvbycO.Location = new Point(18, 21);
		tcrmNvbycO.Margin = new Padding(4, 3, 4, 3);
		tcrmNvbycO.Name = "btnReadDIM";
		tcrmNvbycO.Size = new Size(225, 33);
		tcrmNvbycO.TabIndex = 17;
		tcrmNvbycO.Text = "Read DIM Flash";
		toolTip_0.SetToolTip(tcrmNvbycO, "Read DIM flash memory to a file");
		tcrmNvbycO.UseVisualStyleBackColor = true;
		tcrmNvbycO.Click += tcrmNvbycO_Click;
		button_20.Enabled = false;
		button_20.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		button_20.Location = new Point(18, 61);
		button_20.Margin = new Padding(4, 3, 4, 3);
		button_20.Name = "btnFlashDIM";
		button_20.Size = new Size(225, 33);
		button_20.TabIndex = 16;
		button_20.Text = "Write DIM Flash";
		toolTip_0.SetToolTip(button_20, "Write DIM flash memory from a file");
		button_20.UseVisualStyleBackColor = true;
		button_20.Click += button_20_Click;
		button_14.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		button_14.Location = new Point(250, 21);
		button_14.Margin = new Padding(4, 3, 4, 3);
		button_14.Name = "btnReadUEMEEP";
		button_14.Size = new Size(225, 33);
		button_14.TabIndex = 24;
		button_14.Text = "Read UEM EEPROM";
		toolTip_0.SetToolTip(button_14, "Save your UEM eeprom to a file");
		button_14.UseVisualStyleBackColor = true;
		button_14.Click += button_14_Click;
		button_15.Enabled = false;
		button_15.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		button_15.Location = new Point(250, 61);
		button_15.Margin = new Padding(4, 3, 4, 3);
		button_15.Name = "btnFlashUEMEEP";
		button_15.Size = new Size(225, 33);
		button_15.TabIndex = 23;
		button_15.Text = "Write UEM EEPROM";
		toolTip_0.SetToolTip(button_15, "Write UEM eeprom from a file");
		button_15.UseVisualStyleBackColor = true;
		button_16.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		button_16.Location = new Point(18, 21);
		button_16.Margin = new Padding(4, 3, 4, 3);
		button_16.Name = "btnReadUEM";
		button_16.Size = new Size(225, 33);
		button_16.TabIndex = 22;
		button_16.Text = "Read UEM Flash";
		toolTip_0.SetToolTip(button_16, "Save UEM flash memory to a file");
		button_16.UseVisualStyleBackColor = true;
		button_16.Click += button_16_Click;
		button_17.Enabled = false;
		button_17.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		button_17.Location = new Point(18, 61);
		button_17.Margin = new Padding(4, 3, 4, 3);
		button_17.Name = "btnFlashUEM";
		button_17.Size = new Size(225, 33);
		button_17.TabIndex = 21;
		button_17.Text = "Write UEM Flash";
		toolTip_0.SetToolTip(button_17, "Write UEM flash memory from a file");
		button_17.UseVisualStyleBackColor = true;
		button_25.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		button_25.Location = new Point(467, 21);
		button_25.Margin = new Padding(4, 3, 4, 3);
		button_25.Name = "btnReadECURAM";
		button_25.Size = new Size(210, 33);
		button_25.TabIndex = 36;
		button_25.Text = "Read ECU RAM";
		toolTip_0.SetToolTip(button_25, "Save your ECU RAM contents to a file");
		button_25.UseVisualStyleBackColor = true;
		button_25.Click += button_25_Click;
		button_33.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		button_33.Location = new Point(18, 102);
		button_33.Margin = new Padding(4, 3, 4, 3);
		button_33.Name = "btnChecksum";
		button_33.Size = new Size(225, 32);
		button_33.TabIndex = 39;
		button_33.Text = "Checksum Tool";
		toolTip_0.SetToolTip(button_33, "Perform a checksum on an ECU flash bin file");
		button_33.UseVisualStyleBackColor = true;
		button_33.Click += button_33_Click;
		btnCEMConfig.Enabled = true;
		btnCEMConfig.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		btnCEMConfig.Location = new Point(250, 182);
		btnCEMConfig.Margin = new Padding(4, 3, 4, 3);
		btnCEMConfig.Name = "btnCEMConfig";
		btnCEMConfig.Size = new Size(225, 32);
		btnCEMConfig.TabIndex = 38;
		btnCEMConfig.Text = "CEM Config Tool";
		toolTip_0.SetToolTip(btnCEMConfig, "Modify a vehicles CEM configuration");
		btnCEMConfig.UseVisualStyleBackColor = true;
		btnCEMConfig.Click += btnCEMConfig_Click;
		button4.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		button4.Location = new Point(18, 102);
		button4.Margin = new Padding(4, 3, 4, 3);
		button4.Name = "button4";
		button4.Size = new Size(225, 33);
		button4.TabIndex = 20;
		button4.Text = "Sync Time";
		toolTip_0.SetToolTip(button4, "Sync DIM time to your PC time");
		button4.UseVisualStyleBackColor = true;
		button4.Click += button4_Click;
		chkDIMshow.AutoSize = true;
		chkDIMshow.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		chkDIMshow.Location = new Point(1023, 108);
		chkDIMshow.Name = "chkDIMshow";
		chkDIMshow.Size = new Size(46, 17);
		chkDIMshow.TabIndex = 57;
		chkDIMshow.Text = "DIM";
		toolTip_0.SetToolTip(chkDIMshow, "When checked, this data will be shown in DIM during logging");
		chkDIMshow.UseVisualStyleBackColor = true;
		chkNoCompat.AutoSize = true;
		chkNoCompat.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		chkNoCompat.Location = new Point(196, 28);
		chkNoCompat.Margin = new Padding(4, 3, 4, 3);
		chkNoCompat.Name = "chkNoCompat";
		chkNoCompat.Size = new Size(126, 17);
		chkNoCompat.TabIndex = 48;
		chkNoCompat.Text = "Override compatibility\r\n";
		toolTip_0.SetToolTip(chkNoCompat, "When checked, part numbers will not be checked for compatibility before operations are performed (not recommended)");
		chkNoCompat.UseVisualStyleBackColor = true;
		chkNoCompat.CheckedChanged += chkNoCompat_CheckedChanged;
		btnFeedback.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		btnFeedback.Location = new Point(992, 270);
		btnFeedback.Margin = new Padding(4, 3, 4, 3);
		btnFeedback.Name = "btnFeedback";
		btnFeedback.Size = new Size(147, 25);
		btnFeedback.TabIndex = 62;
		btnFeedback.Text = "Send Feedback";
		toolTip_0.SetToolTip(btnFeedback, "Transmit vehicle information to the OpenMoose project");
		btnFeedback.UseVisualStyleBackColor = true;
		btnFeedback.Click += btnFeedback_Click;
		button_46.Location = new Point(484, 3);
		button_46.Margin = new Padding(4, 3, 4, 3);
		button_46.Name = "btnReadVehicle";
		button_46.Size = new Size(175, 27);
		button_46.TabIndex = 27;
		button_46.Text = "Read Vehicle";
		toolTip_0.SetToolTip(button_46, "Read the vehicle configuration and part numbers");
		button_46.UseVisualStyleBackColor = true;
		button_46.Visible = false;
		button_46.Click += button_46_Click;
		nEimnBjcBi.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		nEimnBjcBi.Location = new Point(18, 21);
		nEimnBjcBi.Margin = new Padding(4, 3, 4, 3);
		nEimnBjcBi.Name = "btnReadTCM";
		nEimnBjcBi.Size = new Size(225, 33);
		nEimnBjcBi.TabIndex = 27;
		nEimnBjcBi.Text = "Read TCM Flash";
		nEimnBjcBi.UseVisualStyleBackColor = true;
		nEimnBjcBi.Click += nEimnBjcBi_Click;
		button_13.Enabled = false;
		button_13.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		button_13.Location = new Point(18, 61);
		button_13.Margin = new Padding(4, 3, 4, 3);
		button_13.Name = "btnFlashTCM";
		button_13.Size = new Size(225, 33);
		button_13.TabIndex = 26;
		button_13.Text = "Write TCM Flash";
		button_13.UseVisualStyleBackColor = true;
		button_13.Click += button_13_Click;
		label_0.AutoSize = true;
		label_0.BackColor = Color.Transparent;
		label_0.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		label_0.Location = new Point(12, 13);
		label_0.Margin = new Padding(4, 0, 4, 0);
		label_0.Name = "label1";
		label_0.Size = new Size(84, 13);
		label_0.TabIndex = 8;
		label_0.Text = "Logging Options";
		indStatus.BackColor = Color.FromArgb(64, 64, 64);
		indStatus.BorderStyle = BorderStyle.Fixed3D;
		indStatus.Font = new Font("Consolas", 20.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		indStatus.ForeColor = Color.FromArgb(128, 255, 128);
		indStatus.Location = new Point(675, 3);
		indStatus.Margin = new Padding(4, 0, 4, 0);
		indStatus.Name = "indStatus";
		indStatus.Size = new Size(579, 45);
		indStatus.TabIndex = 11;
		indStatus.Text = "Not Connected";
		indStatus.TextAlign = ContentAlignment.MiddleCenter;
		txtXML.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		txtXML.Location = new Point(15, 39);
		txtXML.Margin = new Padding(4, 3, 4, 3);
		txtXML.Name = "txtXML";
		txtXML.Size = new Size(1053, 20);
		txtXML.TabIndex = 15;
		textBox_1.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		textBox_1.Location = new Point(15, 69);
		textBox_1.Margin = new Padding(4, 3, 4, 3);
		textBox_1.Name = "txtCSV";
		textBox_1.Size = new Size(1053, 20);
		textBox_1.TabIndex = 17;
		timer_0.Interval = 1;
		timer_0.Tick += timer_0_Tick;
		FlashingBox.Controls.Add(progressBar_0);
		FlashingBox.Location = new Point(4, 440);
		FlashingBox.Margin = new Padding(4, 3, 4, 3);
		FlashingBox.Name = "FlashingBox";
		FlashingBox.Padding = new Padding(4, 3, 4, 3);
		FlashingBox.Size = new Size(1254, 59);
		FlashingBox.TabIndex = 23;
		FlashingBox.TabStop = false;
		FlashingBox.Text = "Progress";
		progressBar_0.Location = new Point(10, 22);
		progressBar_0.Margin = new Padding(4, 3, 4, 3);
		progressBar_0.MarqueeAnimationSpeed = 0;
		progressBar_0.Name = "BarFlashProgress";
		progressBar_0.Size = new Size(1226, 17);
		progressBar_0.Style = ProgressBarStyle.Continuous;
		progressBar_0.TabIndex = 9;
		label22.AutoSize = true;
		label22.BackColor = Color.Transparent;
		label22.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		label22.Location = new Point(14, 270);
		label22.Margin = new Padding(4, 0, 4, 0);
		label22.Name = "label22";
		label22.Size = new Size(730, 16);
		label22.TabIndex = 37;
		label22.Text = "WARNING: FLASHING immediately after READING may cause BRICK. Must do a power cycle between READ and FLASH";
		timer_1.Interval = 1;
		groupBox_1.Controls.Add(label_10);
		groupBox_1.Controls.Add(label21);
		groupBox_1.Controls.Add(btnRecoveryLoad);
		groupBox_1.Controls.Add(label_7);
		groupBox_1.Controls.Add(button_27);
		groupBox_1.Controls.Add(label_2);
		groupBox_1.Controls.Add(label_3);
		groupBox_1.Controls.Add(button_28);
		groupBox_1.Controls.Add(label_4);
		groupBox_1.Controls.Add(label_5);
		groupBox_1.Controls.Add(QyAmGqlood);
		groupBox_1.Controls.Add(label_6);
		groupBox_1.Controls.Add(button_26);
		groupBox_1.Location = new Point(1283, 85);
		groupBox_1.Margin = new Padding(4, 3, 4, 3);
		groupBox_1.Name = "boxRecovery";
		groupBox_1.Padding = new Padding(4, 3, 4, 3);
		groupBox_1.Size = new Size(1254, 410);
		groupBox_1.TabIndex = 24;
		groupBox_1.TabStop = false;
		groupBox_1.Text = "ECU Recovery";
		groupBox_1.Visible = false;
		groupBox_1.Enter += groupBox_1_Enter;
		label_10.Location = new Point(741, 93);
		label_10.Margin = new Padding(4, 0, 4, 0);
		label_10.Name = "label23";
		label_10.Size = new Size(475, 227);
		label_10.TabIndex = 14;
		label_10.Text = componentResourceManager.GetString("label23.Text");
		label21.AutoSize = true;
		label21.Location = new Point(46, 360);
		label21.Margin = new Padding(4, 0, 4, 0);
		label21.Name = "label21";
		label21.Size = new Size(250, 15);
		label21.TabIndex = 13;
		label21.Text = "7. Wait until flash completes and car wakes up";
		btnRecoveryLoad.Location = new Point(388, 147);
		btnRecoveryLoad.Margin = new Padding(4, 3, 4, 3);
		btnRecoveryLoad.Name = "btnRecoveryLoad";
		btnRecoveryLoad.Size = new Size(173, 35);
		btnRecoveryLoad.TabIndex = 12;
		btnRecoveryLoad.Text = "LOAD";
		btnRecoveryLoad.UseVisualStyleBackColor = true;
		btnRecoveryLoad.Click += button_29_Click;
		label_7.AutoSize = true;
		label_7.Location = new Point(46, 157);
		label_7.Margin = new Padding(4, 0, 4, 0);
		label_7.Name = "label20";
		label_7.Size = new Size(76, 15);
		label_7.TabIndex = 11;
		label_7.Text = "2. Load a BIN";
		button_27.Location = new Point(388, 308);
		button_27.Margin = new Padding(4, 3, 4, 3);
		button_27.Name = "btnRecoveryFlash";
		button_27.Size = new Size(173, 35);
		button_27.TabIndex = 8;
		button_27.Text = "FLASH";
		button_27.UseVisualStyleBackColor = true;
		button_27.Click += button_27_Click;
		label_2.AutoSize = true;
		label_2.Location = new Point(46, 318);
		label_2.Margin = new Padding(4, 0, 4, 0);
		label_2.Name = "label19";
		label_2.Size = new Size(83, 15);
		label_2.TabIndex = 7;
		label_2.Text = "6. Click FLASH";
		label_3.AutoSize = true;
		label_3.Location = new Point(46, 277);
		label_3.Margin = new Padding(4, 0, 4, 0);
		label_3.Name = "label18";
		label_3.Size = new Size(229, 15);
		label_3.TabIndex = 6;
		label_3.Text = "5. Insert the 2 ECM fuses in the engine bay";
		button_28.Location = new Point(388, 225);
		button_28.Margin = new Padding(4, 3, 4, 3);
		button_28.Name = "btnRecoveryProgram";
		button_28.Size = new Size(173, 35);
		button_28.TabIndex = 5;
		button_28.Text = "PROGRAM";
		button_28.UseVisualStyleBackColor = true;
		button_28.Click += button_28_Click;
		label_4.AutoSize = true;
		label_4.Location = new Point(46, 235);
		label_4.Margin = new Padding(4, 0, 4, 0);
		label_4.Name = "label17";
		label_4.Size = new Size(105, 15);
		label_4.TabIndex = 4;
		label_4.Text = "4. Click PROGRAM";
		label_5.AutoSize = true;
		label_5.Location = new Point(46, 196);
		label_5.Margin = new Padding(4, 0, 4, 0);
		label_5.Name = "label16";
		label_5.Size = new Size(243, 15);
		label_5.TabIndex = 3;
		label_5.Text = "3. Remove the 2 ECM fuses in the engine bay";
		QyAmGqlood.AutoSize = true;
		QyAmGqlood.Location = new Point(46, 119);
		QyAmGqlood.Margin = new Padding(4, 0, 4, 0);
		QyAmGqlood.Name = "label15";
		QyAmGqlood.Size = new Size(288, 15);
		QyAmGqlood.TabIndex = 2;
		QyAmGqlood.Text = "1. Make sure your Interface and Baud are set correctly";
		label_6.Location = new Point(18, 32);
		label_6.Margin = new Padding(4, 0, 4, 0);
		label_6.Name = "label14";
		label_6.Size = new Size(751, 78);
		label_6.TabIndex = 1;
		label_6.Text = componentResourceManager.GetString("label14.Text");
		button_26.Location = new Point(1110, 377);
		button_26.Margin = new Padding(4, 3, 4, 3);
		button_26.Name = "btnExitRecovery";
		button_26.Size = new Size(139, 31);
		button_26.TabIndex = 0;
		button_26.Text = "Exit Recovery";
		button_26.UseVisualStyleBackColor = true;
		button_26.Click += button_26_Click;
		timer_2.Interval = 5;
		timer_2.Tick += timer_2_Tick;
		button_31.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
		button_31.Location = new Point(1118, 3);
		button_31.Margin = new Padding(4, 3, 4, 3);
		button_31.Name = "button1";
		button_31.Size = new Size(135, 30);
		button_31.TabIndex = 21;
		button_31.Text = "Logging";
		button_31.UseVisualStyleBackColor = true;
		button_31.Visible = false;
		button_31.Click += button_31_Click;
		button_32.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
		button_32.Location = new Point(975, 3);
		button_32.Margin = new Padding(4, 3, 4, 3);
		button_32.Name = "button2";
		button_32.Size = new Size(135, 30);
		button_32.TabIndex = 22;
		button_32.Text = "Flashing";
		button_32.UseVisualStyleBackColor = true;
		button_32.Visible = false;
		button_32.Click += button_32_Click;
		label_11.AutoSize = true;
		label_11.BackColor = Color.Transparent;
		label_11.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
		label_11.ForeColor = Color.Red;
		label_11.Location = new Point(186, 46);
		label_11.Margin = new Padding(4, 0, 4, 0);
		label_11.Name = "label24";
		label_11.Size = new Size(320, 16);
		label_11.TabIndex = 25;
		label_11.Text = "INTERNAL TEST BUILD - USE AT OWN RISK";
		IormisifXG.Controls.Add(tabPage_5);
		IormisifXG.Controls.Add(quxmzjhEib);
		IormisifXG.Controls.Add(tabPage_0);
		IormisifXG.Controls.Add(tabPage_1);
		IormisifXG.Controls.Add(tabPage_2);
		IormisifXG.Controls.Add(tabPage_3);
		IormisifXG.Controls.Add(tabPage_4);
		IormisifXG.Font = new Font("Microsoft Sans Serif", 15.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		IormisifXG.ItemSize = new Size(150, 32);
		IormisifXG.Location = new Point(4, 85);
		IormisifXG.Margin = new Padding(4, 3, 4, 3);
		IormisifXG.Name = "flashTabs";
		IormisifXG.SelectedIndex = 0;
		IormisifXG.Size = new Size(1254, 410);
		IormisifXG.SizeMode = TabSizeMode.Fixed;
		IormisifXG.TabIndex = 26;
		IormisifXG.SelectedIndexChanged += IormisifXG_SelectedIndexChanged;
		tabPage_5.BackColor = Color.Transparent;
		tabPage_5.BackgroundImageLayout = ImageLayout.None;
		tabPage_5.Controls.Add(chkDIMshow);
		tabPage_5.Controls.Add(label_12);
		tabPage_5.Controls.Add(label_13);
		tabPage_5.Controls.Add(label_14);
		tabPage_5.Controls.Add(label_15);
		tabPage_5.Controls.Add(checkBox_5);
		tabPage_5.Controls.Add(label_16);
		tabPage_5.Controls.Add(label_17);
		tabPage_5.Controls.Add(label_18);
		tabPage_5.Controls.Add(checkBox_4);
		tabPage_5.Controls.Add(comboBox_1);
		tabPage_5.Controls.Add(button_5);
		tabPage_5.Controls.Add(comboBox_2);
		tabPage_5.Controls.Add(comboBox_3);
		tabPage_5.Controls.Add(label_19);
		tabPage_5.Controls.Add(textBox_1);
		tabPage_5.Controls.Add(label_20);
		tabPage_5.Controls.Add(button_4);
		tabPage_5.Controls.Add(label_21);
		tabPage_5.Controls.Add(label_22);
		tabPage_5.Controls.Add(txtXML);
		tabPage_5.Controls.Add(label_23);
		tabPage_5.Controls.Add(label_24);
		tabPage_5.Controls.Add(checkBox_3);
		tabPage_5.Controls.Add(progressBar_1);
		tabPage_5.Controls.Add(label_0);
		tabPage_5.Controls.Add(checkBox_2);
		tabPage_5.Controls.Add(label_25);
		tabPage_5.Controls.Add(label_26);
		tabPage_5.Controls.Add(checkBox_1);
		tabPage_5.Controls.Add(progressBar_2);
		tabPage_5.Controls.Add(button_2);
		tabPage_5.Controls.Add(label_27);
		tabPage_5.Controls.Add(button_1);
		tabPage_5.Controls.Add(label_28);
		tabPage_5.Controls.Add(label_29);
		tabPage_5.Controls.Add(checkBox_0);
		tabPage_5.Controls.Add(label_30);
		tabPage_5.Controls.Add(label_31);
		tabPage_5.Controls.Add(label_32);
		tabPage_5.Controls.Add(label_33);
		tabPage_5.Controls.Add(label_34);
		tabPage_5.Location = new Point(4, 36);
		tabPage_5.Margin = new Padding(4, 3, 4, 3);
		tabPage_5.Name = "tabPage0";
		tabPage_5.Size = new Size(1246, 370);
		tabPage_5.TabIndex = 6;
		tabPage_5.Text = "LOG";
		tabPage_5.Click += tabPage_5_Click;
		label_12.BackColor = Color.Transparent;
		label_12.Font = new Font("Consolas", 21.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		label_12.Location = new Point(771, 242);
		label_12.Margin = new Padding(4, 0, 4, 0);
		label_12.Name = "indKnock";
		label_12.Size = new Size(217, 36);
		label_12.TabIndex = 56;
		label_12.Text = "0.00°";
		label_12.TextAlign = ContentAlignment.MiddleRight;
		label_13.AutoSize = true;
		label_13.BackColor = Color.Transparent;
		label_13.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		label_13.Location = new Point(888, 213);
		label_13.Margin = new Padding(4, 0, 4, 0);
		label_13.Name = "label5";
		label_13.Size = new Size(71, 16);
		label_13.TabIndex = 55;
		label_13.Text = "Avg Knock";
		label_14.AutoSize = true;
		label_14.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		label_14.ForeColor = SystemColors.ControlDark;
		label_14.Location = new Point(1091, 282);
		label_14.Margin = new Padding(4, 0, 4, 0);
		label_14.Name = "indMaxSpeed";
		label_14.Size = new Size(91, 16);
		label_14.TabIndex = 54;
		label_14.Text = "Max: 120 km/h";
		label_14.Visible = false;
		label_15.AutoSize = true;
		label_15.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		label_15.ForeColor = SystemColors.ControlDark;
		label_15.Location = new Point(62, 282);
		label_15.Margin = new Padding(4, 0, 4, 0);
		label_15.Name = "indMaxBoost";
		label_15.Size = new Size(127, 16);
		label_15.TabIndex = 53;
		label_15.Text = "Max: 2150 / 14.7 / 1.0";
		label_15.Visible = false;
		label_16.BackColor = Color.Transparent;
		label_16.Font = new Font("Consolas", 21.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		label_16.Location = new Point(517, 242);
		label_16.Margin = new Padding(4, 0, 4, 0);
		label_16.Name = "indCoolant";
		label_16.Size = new Size(217, 36);
		label_16.TabIndex = 52;
		label_16.Text = "78.1°F";
		label_16.TextAlign = ContentAlignment.MiddleRight;
		label_17.AutoSize = true;
		label_17.BackColor = Color.Transparent;
		label_17.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		label_17.Location = new Point(634, 213);
		label_17.Margin = new Padding(4, 0, 4, 0);
		label_17.Name = "label4";
		label_17.Size = new Size(53, 16);
		label_17.TabIndex = 51;
		label_17.Text = "Coolant";
		label_18.BackColor = Color.Transparent;
		label_18.Font = new Font("Consolas", 21.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		label_18.Location = new Point(1006, 242);
		label_18.Margin = new Padding(4, 0, 4, 0);
		label_18.Name = "indSpeed";
		label_18.Size = new Size(217, 36);
		label_18.TabIndex = 50;
		label_18.Text = "120 km/h";
		label_18.TextAlign = ContentAlignment.MiddleRight;
		comboBox_1.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_1.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		comboBox_1.FormattingEnabled = true;
		comboBox_1.Items.AddRange(new object[1] { "Custom3" });
		comboBox_1.Location = new Point(1071, 106);
		comboBox_1.Margin = new Padding(4, 3, 4, 3);
		comboBox_1.Name = "listCustom3";
		comboBox_1.Size = new Size(140, 21);
		comboBox_1.TabIndex = 49;
		comboBox_2.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_2.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		comboBox_2.FormattingEnabled = true;
		comboBox_2.Items.AddRange(new object[1] { "Custom2" });
		comboBox_2.Location = new Point(831, 106);
		comboBox_2.Margin = new Padding(4, 3, 4, 3);
		comboBox_2.Name = "listCustom2";
		comboBox_2.Size = new Size(140, 21);
		comboBox_2.TabIndex = 48;
		comboBox_3.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_3.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		comboBox_3.FormattingEnabled = true;
		comboBox_3.Items.AddRange(new object[1] { "Custom1" });
		comboBox_3.Location = new Point(590, 106);
		comboBox_3.Margin = new Padding(4, 3, 4, 3);
		comboBox_3.Name = "listCustom1";
		comboBox_3.Size = new Size(140, 21);
		comboBox_3.TabIndex = 47;
		label_19.BackColor = Color.Transparent;
		label_19.Font = new Font("Consolas", 21.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		label_19.Location = new Point(995, 143);
		label_19.Margin = new Padding(4, 0, 4, 0);
		label_19.Name = "indCustom3";
		label_19.Size = new Size(217, 36);
		label_19.TabIndex = 46;
		label_19.Text = "0.00";
		label_19.TextAlign = ContentAlignment.MiddleRight;
		label_20.BackColor = Color.Transparent;
		label_20.Font = new Font("Consolas", 21.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		label_20.Location = new Point(755, 143);
		label_20.Margin = new Padding(4, 0, 4, 0);
		label_20.Name = "indCustom2";
		label_20.Size = new Size(217, 36);
		label_20.TabIndex = 45;
		label_20.Text = "0.00";
		label_20.TextAlign = ContentAlignment.MiddleRight;
		label_21.BackColor = Color.Transparent;
		label_21.Font = new Font("Consolas", 21.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		label_21.Location = new Point(514, 143);
		label_21.Margin = new Padding(4, 0, 4, 0);
		label_21.Name = "indCustom1";
		label_21.Size = new Size(217, 36);
		label_21.TabIndex = 44;
		label_21.Text = "0.00";
		label_21.TextAlign = ContentAlignment.MiddleRight;
		label_22.BackColor = Color.FromArgb(64, 64, 64);
		label_22.BorderStyle = BorderStyle.Fixed3D;
		label_22.Font = new Font("Consolas", 21.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		label_22.ForeColor = Color.Lime;
		label_22.Location = new Point(1157, 309);
		label_22.Margin = new Padding(4, 0, 4, 0);
		label_22.Name = "indGear";
		label_22.Size = new Size(80, 47);
		label_22.TabIndex = 43;
		label_22.Text = "P/N";
		label_22.TextAlign = ContentAlignment.MiddleCenter;
		label_23.BackColor = Color.FromArgb(64, 64, 64);
		label_23.BorderStyle = BorderStyle.Fixed3D;
		label_23.Font = new Font("Consolas", 21.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		label_23.ForeColor = Color.FromArgb(192, 255, 192);
		label_23.Location = new Point(1003, 309);
		label_23.Margin = new Padding(4, 0, 4, 0);
		label_23.Name = "indClutch";
		label_23.Size = new Size(146, 47);
		label_23.TabIndex = 42;
		label_23.Text = "CLUTCH";
		label_23.TextAlign = ContentAlignment.MiddleCenter;
		label_24.BackColor = Color.FromArgb(64, 64, 64);
		label_24.Font = new Font("Consolas", 21.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		label_24.ForeColor = Color.Red;
		label_24.Location = new Point(852, 309);
		label_24.Margin = new Padding(4, 0, 4, 0);
		label_24.Name = "indBrake";
		label_24.Size = new Size(146, 47);
		label_24.TabIndex = 41;
		label_24.Text = "BRAKE";
		label_24.TextAlign = ContentAlignment.MiddleCenter;
		progressBar_1.Location = new Point(79, 336);
		progressBar_1.Margin = new Padding(4, 3, 4, 3);
		progressBar_1.MarqueeAnimationSpeed = 0;
		progressBar_1.Maximum = 8000;
		progressBar_1.Name = "BarRPM";
		progressBar_1.Size = new Size(762, 20);
		progressBar_1.Style = ProgressBarStyle.Continuous;
		progressBar_1.TabIndex = 40;
		progressBar_1.Value = 900;
		label_25.AutoSize = true;
		label_25.BackColor = Color.Transparent;
		label_25.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		label_25.Location = new Point(8, 337);
		label_25.Margin = new Padding(4, 0, 4, 0);
		label_25.Name = "label12";
		label_25.Size = new Size(37, 16);
		label_25.TabIndex = 39;
		label_25.Text = "RPM";
		label_26.AutoSize = true;
		label_26.BackColor = Color.Transparent;
		label_26.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		label_26.Location = new Point(8, 310);
		label_26.Margin = new Padding(4, 0, 4, 0);
		label_26.Name = "label11";
		label_26.Size = new Size(52, 16);
		label_26.TabIndex = 38;
		label_26.Text = "Throttle";
		progressBar_2.Location = new Point(79, 309);
		progressBar_2.Margin = new Padding(4, 3, 4, 3);
		progressBar_2.MarqueeAnimationSpeed = 0;
		progressBar_2.Name = "BarThrottle";
		progressBar_2.Size = new Size(762, 20);
		progressBar_2.Style = ProgressBarStyle.Continuous;
		progressBar_2.TabIndex = 37;
		progressBar_2.Value = 50;
		label_27.BackColor = Color.Transparent;
		label_27.Font = new Font("Consolas", 21.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		label_27.Location = new Point(261, 242);
		label_27.Margin = new Padding(4, 0, 4, 0);
		label_27.Name = "indIgnition";
		label_27.Size = new Size(217, 36);
		label_27.TabIndex = 36;
		label_27.Text = "-22.1°";
		label_27.TextAlign = ContentAlignment.MiddleRight;
		label_28.AutoSize = true;
		label_28.BackColor = Color.Transparent;
		label_28.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		label_28.Location = new Point(374, 213);
		label_28.Margin = new Padding(4, 0, 4, 0);
		label_28.Name = "label9";
		label_28.Size = new Size(49, 16);
		label_28.TabIndex = 35;
		label_28.Text = "Ignition";
		label_29.BackColor = Color.Transparent;
		label_29.Font = new Font("Consolas", 21.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		label_29.Location = new Point(259, 143);
		label_29.Margin = new Padding(4, 0, 4, 0);
		label_29.Name = "indLambda";
		label_29.Size = new Size(217, 36);
		label_29.TabIndex = 34;
		label_29.Text = "1.03 λ";
		label_29.TextAlign = ContentAlignment.MiddleRight;
		label_30.AutoSize = true;
		label_30.BackColor = Color.Transparent;
		label_30.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		label_30.Location = new Point(372, 112);
		label_30.Margin = new Padding(4, 0, 4, 0);
		label_30.Name = "label7";
		label_30.Size = new Size(57, 16);
		label_30.TabIndex = 33;
		label_30.Text = "Lambda";
		label_31.BackColor = Color.Transparent;
		label_31.Font = new Font("Consolas", 21.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		label_31.Location = new Point(8, 242);
		label_31.Margin = new Padding(4, 0, 4, 0);
		label_31.Name = "indBoostBAR";
		label_31.Size = new Size(217, 36);
		label_31.TabIndex = 32;
		label_31.Text = "1.0 bar";
		label_31.TextAlign = ContentAlignment.MiddleRight;
		label_32.BackColor = Color.Transparent;
		label_32.Font = new Font("Consolas", 21.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		label_32.Location = new Point(8, 194);
		label_32.Margin = new Padding(4, 0, 4, 0);
		label_32.Name = "indBoostPSI";
		label_32.Size = new Size(217, 36);
		label_32.TabIndex = 31;
		label_32.Text = "14.7 psi";
		label_32.TextAlign = ContentAlignment.MiddleRight;
		label_33.BackColor = Color.Transparent;
		label_33.Font = new Font("Consolas", 21.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		label_33.Location = new Point(6, 143);
		label_33.Margin = new Padding(4, 0, 4, 0);
		label_33.Name = "indBoostHPA";
		label_33.Size = new Size(217, 36);
		label_33.TabIndex = 30;
		label_33.Text = "2150 hPa";
		label_33.TextAlign = ContentAlignment.MiddleRight;
		label_34.AutoSize = true;
		label_34.BackColor = Color.Transparent;
		label_34.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		label_34.Location = new Point(111, 112);
		label_34.Margin = new Padding(4, 0, 4, 0);
		label_34.Name = "label3";
		label_34.Size = new Size(42, 16);
		label_34.TabIndex = 29;
		label_34.Text = "Boost";
		quxmzjhEib.BackColor = SystemColors.Control;
		quxmzjhEib.BackgroundImageLayout = ImageLayout.None;
		quxmzjhEib.Controls.Add(pictureBox_0);
		quxmzjhEib.Controls.Add(lblECMNum);
		quxmzjhEib.Controls.Add(button_33);
		quxmzjhEib.Controls.Add(label22);
		quxmzjhEib.Controls.Add(btnReadECU);
		quxmzjhEib.Controls.Add(button_25);
		quxmzjhEib.Controls.Add(btnFlashECU);
		quxmzjhEib.Controls.Add(btnReadECUEEP);
		quxmzjhEib.Controls.Add(btnFlashECUEEP);
		quxmzjhEib.Controls.Add(obcmrqOjQA);
		quxmzjhEib.Location = new Point(4, 36);
		quxmzjhEib.Margin = new Padding(4, 3, 4, 3);
		quxmzjhEib.Name = "tabPage1";
		quxmzjhEib.Padding = new Padding(4, 3, 4, 3);
		quxmzjhEib.Size = new Size(1246, 370);
		quxmzjhEib.TabIndex = 0;
		quxmzjhEib.Text = "ECM";
		pictureBox_0.Image = (Image)componentResourceManager.GetObject("pictureBox1.Image");
		pictureBox_0.Location = new Point(1111, 134);
		pictureBox_0.Name = "pictureBox1";
		pictureBox_0.Size = new Size(134, 152);
		pictureBox_0.TabIndex = 41;
		pictureBox_0.TabStop = false;
		lblECMNum.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		lblECMNum.Location = new Point(1154, 12);
		lblECMNum.Name = "lblECMNum";
		lblECMNum.Size = new Size(85, 18);
		lblECMNum.TabIndex = 40;
		lblECMNum.TextAlign = ContentAlignment.TopRight;
		tabPage_0.BackColor = SystemColors.Control;
		tabPage_0.Controls.Add(lblCEMNum);
		tabPage_0.Controls.Add(btnCheckPIN);
		tabPage_0.Controls.Add(label_37);
		tabPage_0.Controls.Add(btnUDSCrack);
		tabPage_0.Controls.Add(label_36);
		tabPage_0.Controls.Add(textBox_2);
		tabPage_0.Controls.Add(button3);
		tabPage_0.Controls.Add(btnCEMConfig);
		tabPage_0.Controls.Add(button_23);
		tabPage_0.Controls.Add(button_24);
		tabPage_0.Controls.Add(button_21);
		tabPage_0.Controls.Add(button_12);
		tabPage_0.Controls.Add(button_22);
		tabPage_0.Location = new Point(4, 36);
		tabPage_0.Margin = new Padding(4, 3, 4, 3);
		tabPage_0.Name = "tabPage2";
		tabPage_0.Padding = new Padding(4, 3, 4, 3);
		tabPage_0.Size = new Size(1246, 370);
		tabPage_0.TabIndex = 1;
		tabPage_0.Text = "CEM";
		lblCEMNum.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		lblCEMNum.Location = new Point(1147, 13);
		lblCEMNum.Name = "lblCEMNum";
		lblCEMNum.Size = new Size(85, 18);
		lblCEMNum.TabIndex = 45;
		lblCEMNum.TextAlign = ContentAlignment.TopRight;
		label_37.AutoSize = true;
		label_37.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		label_37.Location = new Point(7, 350);
		label_37.Name = "label8";
		label_37.Size = new Size(597, 13);
		label_37.TabIndex = 43;
		label_37.Text = "The car will wake up during the read operation. The app will also appear to hang for a few seconds at the end. This is normal.";
		label_36.AutoSize = true;
		label_36.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
		label_36.Location = new Point(14, 31);
		label_36.Margin = new Padding(4, 0, 4, 0);
		label_36.Name = "label6";
		label_36.Size = new Size(25, 13);
		label_36.TabIndex = 41;
		label_36.Text = "Pin";
		textBox_2.Font = new Font("Consolas", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
		textBox_2.Location = new Point(50, 23);
		textBox_2.Margin = new Padding(4, 3, 4, 3);
		textBox_2.Name = "txtCEMPIN";
		textBox_2.Size = new Size(192, 26);
		textBox_2.TabIndex = 40;
		textBox_2.Text = "000000000000";
		tabPage_1.BackColor = SystemColors.Control;
		tabPage_1.Controls.Add(nEimnBjcBi);
		tabPage_1.Controls.Add(button_13);
		tabPage_1.Location = new Point(4, 36);
		tabPage_1.Margin = new Padding(4, 3, 4, 3);
		tabPage_1.Name = "tabPage3";
		tabPage_1.Size = new Size(1246, 370);
		tabPage_1.TabIndex = 2;
		tabPage_1.Text = "TCM";
		tabPage_2.BackColor = SystemColors.Control;
		tabPage_2.Controls.Add(label_42);
		tabPage_2.Controls.Add(lblUEMNum);
		tabPage_2.Controls.Add(button_16);
		tabPage_2.Controls.Add(button_17);
		tabPage_2.Controls.Add(button_14);
		tabPage_2.Controls.Add(button_15);
		tabPage_2.Location = new Point(4, 36);
		tabPage_2.Margin = new Padding(4, 3, 4, 3);
		tabPage_2.Name = "tabPage4";
		tabPage_2.Size = new Size(1246, 370);
		tabPage_2.TabIndex = 3;
		tabPage_2.Text = "UEM";
		label_42.AutoSize = true;
		label_42.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		label_42.Location = new Point(154, 111);
		label_42.Name = "label10";
		label_42.Size = new Size(211, 13);
		label_42.TabIndex = 42;
		label_42.Text = "Currently only compatible with 2003+ UEMs";
		lblUEMNum.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		lblUEMNum.Location = new Point(1147, 11);
		lblUEMNum.Name = "lblUEMNum";
		lblUEMNum.Size = new Size(85, 18);
		lblUEMNum.TabIndex = 41;
		lblUEMNum.TextAlign = ContentAlignment.TopRight;
		tabPage_3.BackColor = SystemColors.Control;
		tabPage_3.Controls.Add(lblDIMNum);
		tabPage_3.Controls.Add(button4);
		tabPage_3.Controls.Add(tcrmNvbycO);
		tabPage_3.Controls.Add(button_20);
		tabPage_3.Controls.Add(button_18);
		tabPage_3.Controls.Add(button_19);
		tabPage_3.Location = new Point(4, 36);
		tabPage_3.Margin = new Padding(4, 3, 4, 3);
		tabPage_3.Name = "tabPage5";
		tabPage_3.Size = new Size(1246, 370);
		tabPage_3.TabIndex = 4;
		tabPage_3.Text = "DIM";
		lblDIMNum.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		lblDIMNum.Location = new Point(1147, 11);
		lblDIMNum.Name = "lblDIMNum";
		lblDIMNum.Size = new Size(85, 18);
		lblDIMNum.TabIndex = 41;
		lblDIMNum.TextAlign = ContentAlignment.TopRight;
		tabPage_4.BackColor = SystemColors.Control;
		tabPage_4.Controls.Add(btnFeedback);
		tabPage_4.Controls.Add(btnAbout);
		tabPage_4.Controls.Add(groupBox_2);
		tabPage_4.Controls.Add(groupBox_3);
		tabPage_4.Controls.Add(groupBox_4);
		tabPage_4.Controls.Add(groupBox_5);
		tabPage_4.Controls.Add(button_34);
		tabPage_4.Controls.Add(button_35);
		tabPage_4.Controls.Add(button_36);
		tabPage_4.Controls.Add(button_37);
		tabPage_4.Controls.Add(button_38);
		tabPage_4.Controls.Add(button_39);
		tabPage_4.Controls.Add(checkBox_6);
		tabPage_4.Location = new Point(4, 36);
		tabPage_4.Margin = new Padding(4, 3, 4, 3);
		tabPage_4.Name = "tabPage6";
		tabPage_4.Size = new Size(1246, 370);
		tabPage_4.TabIndex = 5;
		tabPage_4.Text = "Settings";
		groupBox_2.Controls.Add(label_35);
		groupBox_2.Controls.Add(comboBox_0);
		groupBox_2.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
		groupBox_2.Location = new Point(734, 16);
		groupBox_2.Margin = new Padding(4, 3, 4, 3);
		groupBox_2.Name = "groupBox5";
		groupBox_2.Padding = new Padding(4, 3, 4, 3);
		groupBox_2.Size = new Size(498, 217);
		groupBox_2.TabIndex = 60;
		groupBox_2.TabStop = false;
		groupBox_2.Text = "Other";
		label_35.AutoSize = true;
		label_35.Location = new Point(308, 159);
		label_35.Margin = new Padding(4, 0, 4, 0);
		label_35.Name = "label2";
		label_35.Size = new Size(45, 13);
		label_35.TabIndex = 53;
		label_35.Text = "Theme";
		comboBox_0.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox_0.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
		comboBox_0.FormattingEnabled = true;
		comboBox_0.Items.AddRange(new object[1] { "Boring" });
		comboBox_0.Location = new Point(312, 178);
		comboBox_0.Margin = new Padding(4, 3, 4, 3);
		comboBox_0.Name = "listTheme";
		comboBox_0.Size = new Size(179, 21);
		comboBox_0.TabIndex = 52;
		groupBox_3.Controls.Add(chkNoCompat);
		groupBox_3.Controls.Add(chkSkipAutoTime);
		groupBox_3.Controls.Add(chkDontReadCar);
		groupBox_3.Controls.Add(chkDebug);
		groupBox_3.Controls.Add(chkLogRaw);
		groupBox_3.Controls.Add(checkBox_9);
		groupBox_3.Controls.Add(checkBox_8);
		groupBox_3.Controls.Add(checkBox_7);
		groupBox_3.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
		groupBox_3.Location = new Point(215, 16);
		groupBox_3.Margin = new Padding(4, 3, 4, 3);
		groupBox_3.Name = "groupBox4";
		groupBox_3.Padding = new Padding(4, 3, 4, 3);
		groupBox_3.Size = new Size(512, 217);
		groupBox_3.TabIndex = 59;
		groupBox_3.TabStop = false;
		groupBox_3.Text = "Overrides";
		groupBox_4.Controls.Add(chk250);
		groupBox_4.Controls.Add(chk500);
		groupBox_4.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
		groupBox_4.Location = new Point(15, 127);
		groupBox_4.Margin = new Padding(4, 3, 4, 3);
		groupBox_4.Name = "groupBox3";
		groupBox_4.Padding = new Padding(4, 3, 4, 3);
		groupBox_4.Size = new Size(192, 106);
		groupBox_4.TabIndex = 58;
		groupBox_4.TabStop = false;
		groupBox_4.Text = "Baud";
		groupBox_5.Controls.Add(radioButton_0);
		groupBox_5.Controls.Add(chkDICE);
		groupBox_5.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
		groupBox_5.Location = new Point(15, 16);
		groupBox_5.Margin = new Padding(4, 3, 4, 3);
		groupBox_5.Name = "groupBox2";
		groupBox_5.Padding = new Padding(4, 3, 4, 3);
		groupBox_5.Size = new Size(192, 106);
		groupBox_5.TabIndex = 57;
		groupBox_5.TabStop = false;
		groupBox_5.Text = "Interface";
		base.AutoScaleDimensions = new SizeF(7f, 15f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = SystemColors.Control;
		BackgroundImageLayout = ImageLayout.None;
		base.ClientSize = new Size(1259, 497);
		base.Controls.Add(button_46);
		base.Controls.Add(IormisifXG);
		base.Controls.Add(label_11);
		base.Controls.Add(groupBox_1);
		base.Controls.Add(FlashingBox);
		base.Controls.Add(button_32);
		base.Controls.Add(button_7);
		base.Controls.Add(button_31);
		base.Controls.Add(button_6);
		base.Controls.Add(indStatus);
		base.Controls.Add(button_3);
		base.Controls.Add(btnConnect250);
		base.FormBorderStyle = FormBorderStyle.Fixed3D;
		base.Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
		base.Margin = new Padding(4, 3, 4, 3);
		base.MaximizeBox = false;
		base.Name = "Form1";
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = "OpenMoose RENATUS BETA 7 test 2";
		base.FormClosing += Form1_FormClosing;
		base.Load += Form1_Load;
		FlashingBox.ResumeLayout(performLayout: false);
		groupBox_1.ResumeLayout(performLayout: false);
		groupBox_1.PerformLayout();
		IormisifXG.ResumeLayout(performLayout: false);
		tabPage_5.ResumeLayout(performLayout: false);
		tabPage_5.PerformLayout();
		quxmzjhEib.ResumeLayout(performLayout: false);
		quxmzjhEib.PerformLayout();
		((ISupportInitialize)pictureBox_0).EndInit();
		tabPage_0.ResumeLayout(performLayout: false);
		tabPage_0.PerformLayout();
		tabPage_1.ResumeLayout(performLayout: false);
		tabPage_2.ResumeLayout(performLayout: false);
		tabPage_2.PerformLayout();
		tabPage_3.ResumeLayout(performLayout: false);
		tabPage_4.ResumeLayout(performLayout: false);
		tabPage_4.PerformLayout();
		groupBox_2.ResumeLayout(performLayout: false);
		groupBox_2.PerformLayout();
		groupBox_3.ResumeLayout(performLayout: false);
		groupBox_3.PerformLayout();
		groupBox_4.ResumeLayout(performLayout: false);
		groupBox_5.ResumeLayout(performLayout: false);
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}
